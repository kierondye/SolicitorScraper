import { mount } from '@vue/test-utils'
import { beforeEach, describe, expect, it, vi } from 'vitest'

import { downloadSolicitorsCsv } from '@/services/solicitorCsv'
import type { Solicitor } from '@/types/Solicitor'
import { createSolicitor } from '@/test/fixtures'
import SolicitorResults from './SolicitorResults.vue'

vi.mock('@/services/solicitorCsv', () => ({
  downloadSolicitorsCsv: vi.fn<typeof downloadSolicitorsCsv>(),
}))

function render(solicitors: Solicitor[] = []) {
  return mount(SolicitorResults, {
    props: {
      solicitors,
      hasSearched: true,
      resultsAreOutdated: false,
      resultsAsOf: new Date('2026-07-31T12:00:00Z').getTime(),
    },
  })
}

describe('SolicitorResults', () => {
  beforeEach(() => vi.resetAllMocks())

  it('displays priority fields', () => {
    const result = createSolicitor()
    const table = render([result]).get('table')

    expect(table.text()).toContain(result.locationName)
    expect(table.text()).toContain(result.name)
    expect(table.text()).toContain(result.phoneNumber)
  })

  it('reveals additional details and resolved links', async () => {
    const result = createSolicitor({ email: '/enquiry-form.asp?solicitor=example' })
    const wrapper = render([result])

    await wrapper.get(`button[aria-label="Show details for ${result.name}"]`).trigger('click')

    const details = wrapper.get('dl')
    expect(details.text()).toContain(result.address)
    expect(details.text()).toContain(result.description)
    expect(details.text()).toContain(result.qualityMarks)
    expect(details.get('a[href="https://example.com"]').text()).toBe('Visit website')
    expect(
      details.get('a[href="https://www.solicitors.com/enquiry-form.asp?solicitor=example"]').text(),
    ).toBe('Email')
    expect(details.get('a[href="https://www.solicitors.com/example-solicitors.html"]').text()).toBe(
      'More information',
    )
  })

  const searchableFields = [
    'name',
    'address',
    'phoneNumber',
    'websiteUrl',
    'email',
    'description',
    'moreInfoUrl',
    'qualityMarks',
    'locationName',
  ] as const satisfies readonly (keyof Solicitor)[]

  it.for(searchableFields)(
    'filters solicitors by %s regardless of result position',
    async (field) => {
      const alpha = createSolicitor({
        name: 'Alpha Solicitors',
        [field]: `Unique ${field} Alpha`,
      })
      const beta = createSolicitor({
        name: 'Beta Solicitors',
        [field]: `Unique ${field} Beta`,
      })
      const wrapper = render([beta, alpha])

      await wrapper.get('#solicitor-filter').setValue(` UNIQUE ${field} Alpha`)

      expect(wrapper.get('tbody').text()).toContain(alpha.name)
      expect(wrapper.get('tbody').text()).not.toContain(beta.name)

      await wrapper.get('#solicitor-filter').setValue(` UNIQUE ${field} Beta`)

      expect(wrapper.get('tbody').text()).toContain(beta.name)
      expect(wrapper.get('tbody').text()).not.toContain(alpha.name)
    },
  )

  it('keeps expanded details associated with the same solicitor while filtering', async () => {
    const alpha = createSolicitor({
      id: '70cc8a0f-6c37-48f6-bf21-16c2085091d1',
      name: 'Alpha Solicitors',
      description: 'Alpha details',
    })
    const beta = createSolicitor({
      id: 'ca81e8c0-ecc9-4382-b659-2381ab418d3e',
      name: 'Beta Solicitors',
      description: 'Beta details',
    })
    const wrapper = render([alpha, beta])

    await wrapper.get('button[aria-label="Show details for Alpha Solicitors"]').trigger('click')
    await wrapper.get('#solicitor-filter').setValue('Beta Solicitors')

    expect(wrapper.find('dl').exists()).toBe(false)
    expect(
      wrapper
        .get('button[aria-label="Show details for Beta Solicitors"]')
        .attributes('aria-expanded'),
    ).toBe('false')

    await wrapper.get('#solicitor-filter').setValue('')

    expect(
      wrapper
        .get('button[aria-label="Hide details for Alpha Solicitors"]')
        .attributes('aria-expanded'),
    ).toBe('true')
    expect(wrapper.get('dl').text()).toContain(alpha.description)
    expect(wrapper.get('dl').text()).not.toContain(beta.description)
  })

  it('displays stale, empty-search, and empty-filter messages', async () => {
    const empty = mount(SolicitorResults, {
      props: {
        solicitors: [],
        hasSearched: true,
        resultsAreOutdated: true,
        resultsAsOf: Date.now(),
      },
    })
    expect(empty.text()).toContain('Selection changed. Search again to update results.')
    expect(empty.text()).toContain('No solicitors were found for the selected locations.')

    const filtered = render([createSolicitor()])
    await filtered.get('#solicitor-filter').setValue('not present')
    expect(filtered.text()).toContain('No solicitors match your filter.')
  })

  it('exports all results when the display is filtered', async () => {
    const alpha = createSolicitor({ name: 'Alpha Solicitors' })
    const beta = createSolicitor({ name: 'Beta Solicitors' })
    const results = [alpha, beta]
    const wrapper = render(results)
    await wrapper.get('#solicitor-filter').setValue('Alpha')

    await wrapper.get('[data-test="export-solicitors"]').trigger('click')

    expect(wrapper.get('tbody').text()).not.toContain(beta.name)
    expect(downloadSolicitorsCsv).toHaveBeenCalledWith(results, expect.any(Function))
  })
})
