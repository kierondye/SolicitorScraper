import { flushPromises, mount } from '@vue/test-utils'
import { describe, expect, it, vi } from 'vitest'

import App from './App.vue'
import router from '@/router'
import { getLocations } from '@/services/locationsApi'

type LocationsApi = typeof import('@/services/locationsApi')

vi.mock('@/services/locationsApi', () => ({
  getLocations: vi.fn<LocationsApi['getLocations']>(),
  createLocation: vi.fn<LocationsApi['createLocation']>(),
  deleteLocation: vi.fn<LocationsApi['deleteLocation']>(),
}))

describe('App routing', () => {
  it('displays location management at the locations route', async () => {
    vi.mocked(getLocations).mockResolvedValue([])

    await router.push('/locations')

    const wrapper = mount(App, {
      global: {
        plugins: [router],
      },
    })

    expect(wrapper.get('label[for="location-name"]').text()).toBe('Location name')
  })

  it('provides navigation between the two views', async () => {
    vi.mocked(getLocations).mockResolvedValue([])

    await router.push('/')

    const wrapper = mount(App, {
      global: {
        plugins: [router],
      },
    })

    await router.isReady()
    await flushPromises()

    expect(router.currentRoute.value.path).toBe('/')

    expect(wrapper.get('label[for="solicitor-filter"]').text()).toBe('Filter results')

    await wrapper.get('nav a[href="/locations"]').trigger('click')

    await flushPromises()

    expect(router.currentRoute.value.path).toBe('/locations')

    expect(wrapper.get('label[for="location-name"]').text()).toBe('Location name')

    await wrapper.get('nav a[href="/"]').trigger('click')

    await flushPromises()

    expect(router.currentRoute.value.path).toBe('/')

    expect(wrapper.get('label[for="solicitor-filter"]').text()).toBe('Filter results')

    wrapper.unmount()
  })

  it('uses one main landmark and one page heading', async () => {
    vi.mocked(getLocations).mockResolvedValue([])

    await router.push('/locations')

    const wrapper = mount(App, {
      global: {
        plugins: [router],
      },
    })

    expect(wrapper.findAll('main')).toHaveLength(1)
    expect(wrapper.findAll('h1')).toHaveLength(1)
  })
})
