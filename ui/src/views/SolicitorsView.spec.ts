import { flushPromises, mount } from '@vue/test-utils'
import { afterEach, describe, expect, it, vi } from 'vitest'

import SolicitorsView from './SolicitorsView.vue'

import { getLocations } from '@/services/locationsApi'

type LocationsApi = typeof import('@/services/locationsApi')

vi.mock('@/services/locationsApi', () => ({
  getLocations: vi.fn<LocationsApi['getLocations']>(),
}))

import { getSolicitors } from '@/services/solicitorsApi'
import type { Solicitor } from '@/types/Solicitor'

type SolicitorsApi = typeof import('@/services/solicitorsApi')

vi.mock('@/services/solicitorsApi', () => ({
  getSolicitors: vi.fn<SolicitorsApi['getSolicitors']>(),
}))

const testLocation = {
  id: '9db60865-9f12-4df8-934d-314bc00890b9',
  name: 'Bristol',
}

function solicitor(name: string, dateAdded: string): Solicitor {
  return {
    id: crypto.randomUUID(),
    name,
    address: '1 High Street',
    phoneNumber: '01234567890',
    websiteUrl: 'https://example.com',
    email: 'hello@example.com',
    description: 'Example description',
    moreInfoUrl: '/example-solicitors.html',
    qualityMarks: 'Lexcel',
    locationId: testLocation.id,
    locationName: testLocation.name,
    dateAdded,
  }
}

async function mountWithSolicitors(results: Solicitor[]) {
  vi.mocked(getLocations).mockResolvedValue([testLocation])
  vi.mocked(getSolicitors).mockResolvedValue({
    solicitors: results,
  })

  const wrapper = mount(SolicitorsView)
  await flushPromises()
  await wrapper.get(`input[value="${testLocation.id}"]`).setValue(true)
  await wrapper.get('button').trigger('click')
  await flushPromises()

  return wrapper
}

afterEach(() => {
  vi.useRealTimers()
  vi.restoreAllMocks()
})

describe('SolicitorsView', () => {
  it('prevents selecting more than five locations', async () => {
    const locations = Array.from({ length: 6 }, (_, index) => ({
      id: `00000000-0000-0000-0000-00000000000${index + 1}`,
      name: `Location ${index + 1}`,
    }))

    vi.mocked(getLocations).mockResolvedValue(locations)

    const wrapper = mount(SolicitorsView)
    await flushPromises()

    const checkboxes = wrapper.findAll('input[type="checkbox"]')

    for (const checkbox of checkboxes.slice(0, 5)) {
      await checkbox.setValue(true)
    }

    const firstCheckbox = checkboxes[0]
    const sixthCheckbox = checkboxes[5]

    if (!firstCheckbox || !sixthCheckbox) {
      throw new Error('Expected at least six checkboxes')
    }

    expect(sixthCheckbox.attributes('disabled')).toBeDefined()
    expect(firstCheckbox.attributes('disabled')).toBeUndefined()
  })

  it('shows how many locations are selected', async () => {
    const bristol = {
      id: '9db60865-9f12-4df8-934d-314bc00890b9',
      name: 'Bristol',
    }

    vi.mocked(getLocations).mockResolvedValue([bristol])

    const wrapper = mount(SolicitorsView)
    await flushPromises()

    await wrapper.get(`input[value="${bristol.id}"]`).setValue(true)

    expect(wrapper.text()).toContain('1 of 5 locations selected')
  })

  it('searches for solicitors in the selected locations', async () => {
    const bristol = {
      id: '9db60865-9f12-4df8-934d-314bc00890b9',
      name: 'Bristol',
    }

    vi.mocked(getLocations).mockResolvedValue([bristol])
    vi.mocked(getSolicitors).mockResolvedValue({
      solicitors: [],
    })

    const wrapper = mount(SolicitorsView)
    await flushPromises()

    await wrapper.get(`input[value="${bristol.id}"]`).setValue(true)

    await wrapper.get('button').trigger('click')

    expect(getSolicitors).toHaveBeenCalledWith([bristol.id])
  })

  it('displays the priority fields returned for a solicitor', async () => {
    const bristol = {
      id: '9db60865-9f12-4df8-934d-314bc00890b9',
      name: 'Bristol',
    }

    const solicitor: Solicitor = {
      id: '7be1c524-f536-47e7-bef4-d1e187cb368b',
      name: 'Example Solicitors',
      address: '1 High Street',
      phoneNumber: '01234567890',
      websiteUrl: 'https://example.com',
      email: 'hello@example.com',
      description: 'Example description',
      moreInfoUrl: '/example-solicitors.html',
      qualityMarks: 'Lexcel',
      locationId: bristol.id,
      locationName: bristol.name,
      dateAdded: new Date().toISOString(),
    }

    vi.mocked(getLocations).mockResolvedValue([bristol])
    vi.mocked(getSolicitors).mockResolvedValue({
      solicitors: [solicitor],
    })

    const wrapper = mount(SolicitorsView)
    await flushPromises()

    await wrapper.get(`input[value="${bristol.id}"]`).setValue(true)

    await wrapper.get('button').trigger('click')
    await flushPromises()

    const table = wrapper.get('table')

    expect(table.text()).toContain('Bristol')
    expect(table.text()).toContain('Example Solicitors')
    expect(table.text()).toContain('01234567890')
  })

  it('reveals additional solicitor details when expanded', async () => {
    const bristol = {
      id: '9db60865-9f12-4df8-934d-314bc00890b9',
      name: 'Bristol',
    }

    const solicitor: Solicitor = {
      id: '7be1c524-f536-47e7-bef4-d1e187cb368b',
      name: 'Example Solicitors',
      address: '1 High Street',
      phoneNumber: '01234567890',
      websiteUrl: 'https://example.com',
      email: '/enquiry-form.asp?solicitor=example',
      description: 'Example description',
      moreInfoUrl: '/example-solicitors.html',
      qualityMarks: 'Lexcel',
      locationId: bristol.id,
      locationName: bristol.name,
      dateAdded: new Date().toISOString(),
    }

    vi.mocked(getLocations).mockResolvedValue([bristol])
    vi.mocked(getSolicitors).mockResolvedValue({
      solicitors: [solicitor],
    })

    const wrapper = mount(SolicitorsView)
    await flushPromises()

    await wrapper.get(`input[value="${bristol.id}"]`).setValue(true)

    await wrapper.get('button').trigger('click')
    await flushPromises()

    expect(wrapper.text()).not.toContain('1 High Street')

    await wrapper.get('button[aria-label="Show details for Example Solicitors"]').trigger('click')

    const resultRows = wrapper.findAll('tbody > tr')
    expect(resultRows.map((row) => row.classes())).toEqual([
      ['solicitor-row'],
      ['added-row'],
      ['solicitor-details-row'],
    ])

    const details = wrapper.get('dl')

    expect(details.text()).toContain('1 High Street')
    expect(details.text()).toContain('Example description')
    expect(details.text()).toContain('Lexcel')

    expect(details.get('a[href="https://example.com"]').text()).toBe('Visit website')

    expect(
      details.get('a[href="https://www.solicitors.com/enquiry-form.asp?solicitor=example"]').text(),
    ).toBe('Email')

    expect(details.get('a[href="https://www.solicitors.com/example-solicitors.html"]').text()).toBe(
      'More information',
    )
  })

  it('displays when solicitors were added and defaults to any time', async () => {
    vi.useFakeTimers()
    vi.setSystemTime('2026-07-31T12:00:00Z')

    const wrapper = await mountWithSolicitors([
      solicitor('Added today', '2026-07-31T11:00:00Z'),
      solicitor('Added yesterday', '2026-07-30T12:00:00Z'),
      solicitor('Added earlier', '2026-06-30T12:00:00Z'),
      solicitor('Future result', '2026-08-01T12:00:00Z'),
    ])

    expect(wrapper.get<HTMLSelectElement>('#added-within-filter').element.value).toBe('any')

    const tableText = wrapper.get('table').text()
    expect(tableText).toContain('Today')
    expect(tableText).toContain('1 day ago')
    expect(tableText).toContain('31 days ago')
    expect(tableText).toContain('Future result')
  })

  it('provides desktop and phone layouts for the added value', async () => {
    vi.useFakeTimers()
    vi.setSystemTime('2026-07-31T12:00:00Z')

    const wrapper = await mountWithSolicitors([
      solicitor('Example Solicitors', '2026-07-30T12:00:00Z'),
    ])

    expect(wrapper.get('col.added-column').element.tagName).toBe('COL')
    expect(wrapper.get('th.added-column').text()).toBe('Added')
    expect(wrapper.get('td.added-column').text()).toBe('1 day ago')

    const addedRow = wrapper.get('tr.added-row')
    expect(addedRow.text()).toBe('Added: 1 day ago')
    expect(addedRow.get('em.added-value').text()).toBe('Added: 1 day ago')
    expect(addedRow.get('td').attributes('colspan')).toBe('5')
  })

  it('groups the results-filter label with its associated field', () => {
    const wrapper = mount(SolicitorsView)

    const control = wrapper.get('.filter-results-control')
    expect(control.get('label').attributes('for')).toBe('solicitor-filter')
    expect(control.get('input').attributes('id')).toBe('solicitor-filter')
  })

  it('groups the added-within label with its associated select', () => {
    const wrapper = mount(SolicitorsView)

    const control = wrapper.get('.added-within-control')
    expect(control.get('label').attributes('for')).toBe('added-within-filter')
    expect(control.get('select').attributes('id')).toBe('added-within-filter')
  })

  it('filters by inclusive rolling periods and combines with text', async () => {
    vi.useFakeTimers()
    vi.setSystemTime('2026-07-31T12:00:00Z')

    const wrapper = await mountWithSolicitors([
      solicitor('Day boundary', '2026-07-30T12:00:00Z'),
      solicitor('Older than day', '2026-07-30T11:59:59Z'),
      solicitor('Month boundary', '2026-07-01T12:00:00Z'),
      solicitor('Older than month', '2026-07-01T11:59:59Z'),
    ])
    const ageFilter = wrapper.get('#added-within-filter')

    await ageFilter.setValue('day')
    expect(wrapper.get('tbody').text()).toContain('Day boundary')
    expect(wrapper.get('tbody').text()).not.toContain('Older than day')

    await ageFilter.setValue('month')
    await wrapper.get('#solicitor-filter').setValue('month boundary')
    expect(wrapper.get('tbody').text()).toContain('Month boundary')
    expect(wrapper.get('tbody').text()).not.toContain('Day boundary')
    expect(wrapper.get('tbody').text()).not.toContain('Older than month')
  })

  it('exports all rows with the added value when the display is filtered', async () => {
    vi.useFakeTimers()
    vi.setSystemTime('2026-07-31T12:00:00Z')

    const wrapper = await mountWithSolicitors([
      solicitor('Included solicitor', '2026-07-30T12:00:00Z'),
      solicitor('Excluded solicitor', '2026-07-29T12:00:00Z'),
    ])
    await wrapper.get('#added-within-filter').setValue('day')

    let exportedBlob: Blob | undefined
    Object.defineProperty(window.URL, 'createObjectURL', {
      configurable: true,
      value: vi.fn<(blob: Blob) => string>((blob: Blob) => {
        exportedBlob = blob
        return 'blob:test'
      }),
    })
    Object.defineProperty(window.URL, 'revokeObjectURL', {
      configurable: true,
      value: vi.fn<() => void>(),
    })
    vi.spyOn(HTMLAnchorElement.prototype, 'click').mockImplementation(() => undefined)

    const exportButton = wrapper
      .findAll('button')
      .find((button) => button.text() === 'Export results...')
    if (!exportButton) {
      throw new Error('Expected export button')
    }

    await exportButton.trigger('click')

    expect(exportedBlob).toBeDefined()
    const csv = await exportedBlob!.text()
    expect(csv).toContain('Location,Name,Phone number,Added,Address')
    expect(csv).toContain('Included solicitor')
    expect(csv).toContain('1 day ago')
    expect(csv).toContain('Excluded solicitor')
    expect(csv).toContain('2 days ago')
  })

  it('shows an accessible age chart with counts for all search results', async () => {
    vi.useFakeTimers()
    vi.setSystemTime('2026-07-31T12:00:00Z')

    const wrapper = await mountWithSolicitors([
      solicitor('Recent solicitor', '2026-07-31T11:00:00Z'),
      solicitor('Monthly solicitor', '2026-07-20T12:00:00Z'),
      solicitor('Older solicitor', '2026-06-01T12:00:00Z'),
    ])

    const chart = wrapper.get('.added-within-chart')
    expect(chart.get('h2').text()).toBe('Solicitors by date added')
    expect(chart.get('[role="img"]').attributes('aria-label')).toBe(
      '1 added within 24 hours, 1 added between 24 hours and 30 days, 1 added over 30 days ago.',
    )
    expect(chart.findAll('li').map((item) => item.text())).toEqual([
      'Within 24 hours1',
      'Between 24 hours and 30 days1',
      'Over 30 days ago1',
    ])

    await wrapper.get('#solicitor-filter').setValue('Recent solicitor')
    await wrapper.get('#added-within-filter').setValue('day')

    expect(chart.findAll('li').map((item) => item.text())).toEqual([
      'Within 24 hours1',
      'Between 24 hours and 30 days1',
      'Over 30 days ago1',
    ])
  })

  it('uses the search completion time consistently across age views', async () => {
    vi.useFakeTimers()
    vi.setSystemTime('2026-07-31T12:00:00Z')

    const wrapper = await mountWithSolicitors([
      solicitor('Day boundary solicitor', '2026-07-30T12:00:00Z'),
    ])

    vi.advanceTimersByTime(1)
    await wrapper.get('#added-within-filter').setValue('day')

    expect(wrapper.get('[role="img"]').attributes('aria-label')).toContain(
      '1 added within 24 hours',
    )
    expect(wrapper.get('tbody').text()).toContain('Day boundary solicitor')
    expect(wrapper.get('td.added-column').text()).toBe('1 day ago')
  })

  it('updates the age chart after a subsequent search', async () => {
    vi.useFakeTimers()
    vi.setSystemTime('2026-07-31T12:00:00Z')
    vi.mocked(getLocations).mockResolvedValue([testLocation])
    vi.mocked(getSolicitors)
      .mockResolvedValueOnce({
        solicitors: [solicitor('Recent solicitor', '2026-07-31T11:00:00Z')],
      })
      .mockResolvedValueOnce({
        solicitors: [
          solicitor('Monthly solicitor', '2026-07-20T12:00:00Z'),
          solicitor('Older solicitor', '2026-06-01T12:00:00Z'),
        ],
      })

    const wrapper = mount(SolicitorsView)
    await flushPromises()
    await wrapper.get(`input[value="${testLocation.id}"]`).setValue(true)

    const searchButton = wrapper
      .findAll('button')
      .find((button) => button.text() === 'Search solicitors')
    if (!searchButton) {
      throw new Error('Expected search button')
    }

    await searchButton.trigger('click')
    await flushPromises()
    expect(wrapper.get('[role="img"]').attributes('aria-label')).toContain(
      '1 added within 24 hours',
    )

    await searchButton.trigger('click')
    await flushPromises()
    expect(wrapper.get('[role="img"]').attributes('aria-label')).toBe(
      '0 added within 24 hours, 1 added between 24 hours and 30 days, 1 added over 30 days ago.',
    )
  })

  it('does not show the age chart before a search or for an empty result', async () => {
    vi.mocked(getLocations).mockResolvedValue([testLocation])
    vi.mocked(getSolicitors).mockResolvedValue({ solicitors: [] })

    const wrapper = mount(SolicitorsView)
    await flushPromises()
    expect(wrapper.find('.added-within-chart').exists()).toBe(false)

    await wrapper.get(`input[value="${testLocation.id}"]`).setValue(true)
    await wrapper.get('button').trigger('click')
    await flushPromises()

    expect(wrapper.find('.added-within-chart').exists()).toBe(false)
  })
})
