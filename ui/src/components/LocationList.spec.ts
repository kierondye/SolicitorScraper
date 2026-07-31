import { mount } from '@vue/test-utils'
import { describe, expect, it } from 'vitest'

import LocationList from './LocationList.vue'

describe('LocationList', () => {
  it('displays the supplied locations', () => {
    const wrapper = mount(LocationList, {
      props: {
        locations: [
          {
            id: '00000000-0000-0000-0000-000000000001',
            name: 'Brighton',
          },
          {
            id: '00000000-0000-0000-0000-000000000002',
            name: 'Hove',
          },
        ],
      },
    })

    expect(wrapper.text()).toContain('Brighton')
    expect(wrapper.text()).toContain('Hove')
  })

  it('displays a message when there are no locations', () => {
    const wrapper = mount(LocationList, {
      props: {
        locations: [],
      },
    })

    expect(wrapper.text()).toContain('No locations have been added.')
  })

  it('emits the selected location ID when removal is requested', async () => {
    const bristol = {
      id: '9db60865-9f12-4df8-934d-314bc00890b9',
      name: 'Bristol',
    }

    const wrapper = mount(LocationList, {
      props: {
        locations: [bristol],
      },
    })

    await wrapper
      .get('button[aria-label="Remove Bristol"]')
      .trigger('click')

    expect(wrapper.emitted('remove')).toEqual([
      [bristol.id],
    ])
  })

  it('disables only the location currently being removed', () => {
    const bath = {
      id: '04a6678a-a2fe-4e6c-920f-671dce657fd5',
      name: 'Bath',
    }

    const bristol = {
      id: '9db60865-9f12-4df8-934d-314bc00890b9',
      name: 'Bristol',
    }

    const wrapper = mount(LocationList, {
      props: {
        locations: [bath, bristol],
        removingLocationId: bristol.id,
      },
    })

    expect(
      wrapper
        .get('button[aria-label="Removing Bristol"]')
        .attributes('disabled'),
    ).toBeDefined()

    expect(
      wrapper
        .get('button[aria-label="Remove Bath"]')
        .attributes('disabled'),
    ).toBeUndefined()

    expect(
      wrapper.get('button[aria-label="Removing Bristol"]').text(),
    ).toBe('Removing…')
  })
})
