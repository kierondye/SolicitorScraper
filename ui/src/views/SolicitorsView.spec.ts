import { flushPromises, mount } from '@vue/test-utils'
import { describe, expect, it, vi } from 'vitest'

import SolicitorsView from './SolicitorsView.vue'

import { getLocations } from '@/services/locationsApi'

type LocationsApi = typeof import('@/services/locationsApi')

vi.mock('@/services/locationsApi', () => ({
  getLocations: vi.fn<LocationsApi['getLocations']>(),
}))

import { getSolicitors } from '@/services/solicitorsApi'
import type { Solicitor } from '@/types/Solicitor'

type SolicitorsApi =
  typeof import('@/services/solicitorsApi')

vi.mock('@/services/solicitorsApi', () => ({
  getSolicitors: vi.fn<SolicitorsApi['getSolicitors']>(),
}))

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

    await wrapper
        .get(`input[value="${bristol.id}"]`)
        .setValue(true)

    expect(wrapper.text()).toContain(
        '1 of 5 locations selected',
    )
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

    await wrapper
        .get(`input[value="${bristol.id}"]`)
        .setValue(true)

    await wrapper.get('button').trigger('click')

    expect(getSolicitors).toHaveBeenCalledWith([bristol.id])
  })

  it('displays the priority fields returned for a solicitor', async () => {
    const bristol = {
        id: '9db60865-9f12-4df8-934d-314bc00890b9',
        name: 'Bristol',
    }

    const solicitor: Solicitor = {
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
    }

    vi.mocked(getLocations).mockResolvedValue([bristol])
    vi.mocked(getSolicitors).mockResolvedValue({
      solicitors: [solicitor],
    })

    const wrapper = mount(SolicitorsView)
    await flushPromises()

    await wrapper
        .get(`input[value="${bristol.id}"]`)
        .setValue(true)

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
    }

    vi.mocked(getLocations).mockResolvedValue([bristol])
    vi.mocked(getSolicitors).mockResolvedValue({
      solicitors: [solicitor],
    })

    const wrapper = mount(SolicitorsView)
    await flushPromises()

    await wrapper
        .get(`input[value="${bristol.id}"]`)
        .setValue(true)

    await wrapper.get('button').trigger('click')
    await flushPromises()

    expect(wrapper.text()).not.toContain('1 High Street')

    await wrapper
        .get(
        'button[aria-label="Show details for Example Solicitors"]',
        )
        .trigger('click')

    const details = wrapper.get('dl')

    expect(details.text()).toContain('1 High Street')
    expect(details.text()).toContain('Example description')
    expect(details.text()).toContain('Lexcel')

    expect(
      details.get('a[href="https://example.com"]').text(),
    ).toBe('Visit website')

    expect(
      details.get(
        'a[href="https://www.solicitors.com/enquiry-form.asp?solicitor=example"]',
      ).text(),
    ).toBe('Email')

    expect(
      details.get(
        'a[href="https://www.solicitors.com/example-solicitors.html"]',
      ).text(),
    ).toBe('More information')
  })
})