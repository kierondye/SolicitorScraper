import { flushPromises, mount } from '@vue/test-utils'
import { beforeEach, describe, expect, it, vi } from 'vitest'

import LocationList from '@/components/LocationList.vue'
import { createLocation, deleteLocation, getLocations } from '@/services/locationsApi'
import type { Location } from '@/types/Location'
import LocationsView from './LocationsView.vue'

type LocationsApi = typeof import('@/services/locationsApi')

vi.mock('@/services/locationsApi', () => ({
  getLocations: vi.fn<LocationsApi['getLocations']>(),
  createLocation: vi.fn<LocationsApi['createLocation']>(),
  deleteLocation: vi.fn<LocationsApi['deleteLocation']>(),
}))

describe('LocationsView', () => {
  beforeEach(() => {
    vi.resetAllMocks()
    vi.mocked(getLocations).mockResolvedValue([])
  })

  it('creates a location submitted through the form', async () => {
    vi.mocked(createLocation).mockResolvedValue({
      id: '00000000-0000-0000-0000-000000000008',
      name: 'Bristol',
    })

    const wrapper = mount(LocationsView)

    // Allow App's initial getLocations() request to finish.
    await flushPromises()

    await wrapper.get('input[name="locationName"]').setValue('Bristol')
    await wrapper.get('form').trigger('submit')

    expect(createLocation).toHaveBeenCalledWith('Bristol')
  })
  it('adds the server-created location to the displayed locations', async () => {
    const existingLocation = {
      id: '00000000-0000-0000-0000-000000000009',
      name: 'Bath',
    }

    const serverLocation = {
      id: '00000000-0000-0000-0000-000000000008',
      name: 'Bristol',
    }

    vi.mocked(getLocations).mockResolvedValue([existingLocation])
    vi.mocked(createLocation).mockResolvedValue(serverLocation)

    const wrapper = mount(LocationsView)
    await flushPromises()

    await wrapper.get('input[name="locationName"]').setValue('Bristol')
    await wrapper.get('form').trigger('submit')
    await flushPromises()

    expect(wrapper.getComponent(LocationList).props('locations')).toEqual([
      existingLocation,
      serverLocation,
    ])
  })

  it('disables the form while the location is being created', async () => {
    let resolveCreate!: (location: Location) => void
    const pendingCreate = new Promise<Location>((resolve) => {
      resolveCreate = resolve
    })

    vi.mocked(createLocation).mockReturnValue(pendingCreate)

    const wrapper = mount(LocationsView)
    await flushPromises()

    await wrapper.get('input[name="locationName"]').setValue('Bristol')
    await wrapper.get('form').trigger('submit')

    expect(wrapper.get('button[type="submit"]').attributes('disabled')).toBeDefined()
    expect(wrapper.get('button[type="submit"]').text()).toBe('Adding…')

    resolveCreate({
      id: '123',
      name: 'Bristol',
    })
    await flushPromises()

    expect(wrapper.get('button[type="submit"]').attributes('disabled')).toBeUndefined()
    expect(wrapper.get('button[type="submit"]').text()).toBe('Add location')
  })

  it('shows an error when the location cannot be created', async () => {
    vi.mocked(createLocation).mockRejectedValue(new Error('Failed to create location'))

    const wrapper = mount(LocationsView)
    await flushPromises()

    await wrapper.get('input[name="locationName"]').setValue('Bristol')
    await wrapper.get('form').trigger('submit')
    await flushPromises()

    expect(wrapper.text()).toContain('Could not add the location. Please try again.')

    expect(wrapper.get('button[type="submit"]').attributes('disabled')).toBeUndefined()
  })

  it('clears the location name after creation succeeds', async () => {
    vi.mocked(createLocation).mockResolvedValue({
      id: '9db60865-9f12-4df8-934d-314bc00890b9',
      name: 'Bristol',
    })

    const wrapper = mount(LocationsView)
    await flushPromises()

    const input = wrapper.get('input[name="locationName"]')

    await input.setValue('Bristol')
    await wrapper.get('form').trigger('submit')
    await flushPromises()

    expect((input.element as HTMLInputElement).value).toBe('')
  })

  it('deletes the location selected from the list', async () => {
    const bristol = {
      id: '9db60865-9f12-4df8-934d-314bc00890b9',
      name: 'Bristol',
    }

    vi.mocked(getLocations).mockResolvedValue([bristol])
    vi.mocked(deleteLocation).mockResolvedValue(undefined)

    const wrapper = mount(LocationsView)
    await flushPromises()

    await wrapper.get('button[aria-label="Remove Bristol"]').trigger('click')

    expect(deleteLocation).toHaveBeenCalledWith(bristol.id)
  })

  it('removes the location from the displayed list after deletion succeeds', async () => {
    const bath = {
      id: '04a6678a-a2fe-4e6c-920f-671dce657fd5',
      name: 'Bath',
    }

    const bristol = {
      id: '9db60865-9f12-4df8-934d-314bc00890b9',
      name: 'Bristol',
    }

    vi.mocked(getLocations).mockResolvedValue([bath, bristol])
    vi.mocked(deleteLocation).mockResolvedValue(undefined)

    const wrapper = mount(LocationsView)
    await flushPromises()

    await wrapper.get('button[aria-label="Remove Bristol"]').trigger('click')

    await flushPromises()

    expect(wrapper.getComponent(LocationList).props('locations')).toEqual([bath])
  })
})
