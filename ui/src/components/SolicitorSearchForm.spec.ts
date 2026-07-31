import { mount } from '@vue/test-utils'
import { describe, expect, it } from 'vitest'

import SolicitorSearchForm from './SolicitorSearchForm.vue'
import { bristol, createLocation } from '@/test/fixtures'

describe('SolicitorSearchForm', () => {
  it('offers locations as checkboxes and requires a selection', async () => {
    const wrapper = mount(SolicitorSearchForm, {
      props: { locations: [bristol], modelValue: [], isSearching: false },
    })
    const checkbox = wrapper.get(`input[value="${bristol.id}"]`)

    expect(checkbox.element.closest('label')?.textContent).toContain(bristol.name)
    expect(wrapper.get('[data-test="search-solicitors"]').attributes('disabled')).toBeDefined()

    await checkbox.setValue(true)

    expect(wrapper.emitted('update:modelValue')).toEqual([[[bristol.id]]])
  })

  it('submits selected location IDs', async () => {
    const wrapper = mount(SolicitorSearchForm, {
      props: { locations: [bristol], modelValue: [bristol.id], isSearching: false },
    })

    await wrapper.get('form').trigger('submit')

    expect(wrapper.emitted('search')).toEqual([[[bristol.id]]])
  })

  it('limits selection to five and displays the count', () => {
    const locations = Array.from({ length: 6 }, (_, index) =>
      createLocation({ id: `id-${index}`, name: `Location ${index}` }),
    )
    const wrapper = mount(SolicitorSearchForm, {
      props: {
        locations,
        modelValue: locations.slice(0, 5).map(({ id }) => id),
        isSearching: false,
      },
    })

    expect(wrapper.get('input[value="id-5"]').attributes('disabled')).toBeDefined()
    expect(wrapper.get('input[value="id-0"]').attributes('disabled')).toBeUndefined()
    expect(wrapper.text()).toContain('5 of 5 locations selected')
  })

  it('disables controls while searching', () => {
    const wrapper = mount(SolicitorSearchForm, {
      props: { locations: [bristol], modelValue: [bristol.id], isSearching: true },
    })

    expect(wrapper.get('[data-test="search-solicitors"]').text()).toBe('Searching…')
    expect(wrapper.get('[data-test="search-solicitors"]').attributes('disabled')).toBeDefined()
    expect(wrapper.get(`input[value="${bristol.id}"]`).attributes('disabled')).toBeDefined()
  })
})
