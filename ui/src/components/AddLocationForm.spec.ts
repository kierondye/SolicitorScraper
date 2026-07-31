import { mount } from '@vue/test-utils'
import { describe, expect, it } from 'vitest'

import AddLocationForm from './AddLocationForm.vue'

describe('AddLocationForm', () => {
  it('submits the entered location name', async () => {
    const wrapper = mount(AddLocationForm)

    await wrapper.get('input').setValue('Bristol')
    await wrapper.get('form').trigger('submit')

    expect(wrapper.emitted('submit')).toEqual([['Bristol']])
  })

  it('does not submit a blank location name', async () => {
    const wrapper = mount(AddLocationForm)

    await wrapper.get('input').setValue('   ')
    await wrapper.get('form').trigger('submit')

    expect(wrapper.emitted('submit')).toBeUndefined()
    expect(wrapper.text()).toContain('Enter a location name')
  })

  it('clears the validation error when the user edits the name', async () => {
    const wrapper = mount(AddLocationForm)
    const input = wrapper.get('input')

    await input.setValue('   ')
    await wrapper.get('form').trigger('submit')

    expect(wrapper.find('[role="alert"]').exists()).toBe(true)

    await input.setValue('B')

    expect(wrapper.find('[role="alert"]').exists()).toBe(false)
  })

  it('disables the form while a location is being added', () => {
    const wrapper = mount(AddLocationForm, {
      props: {
        isSubmitting: true,
      },
    })

    expect(wrapper.get('input').attributes('disabled')).toBeDefined()
    expect(wrapper.get('button').attributes('disabled')).toBeDefined()
    expect(wrapper.get('button').text()).toBe('Adding…')
    expect(wrapper.get('form').attributes('aria-busy')).toBe('true')
  })
})
