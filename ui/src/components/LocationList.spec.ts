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
})