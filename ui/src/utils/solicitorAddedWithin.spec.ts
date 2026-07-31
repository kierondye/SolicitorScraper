import { describe, expect, it } from 'vitest'

import { solicitorAddedWithinBucket } from './solicitorAddedWithin'

const now = new Date('2026-07-31T12:00:00Z').getTime()
const hours = (value: number) => value * 60 * 60 * 1000
const dateAtAge = (age: number) => new Date(now - age).toISOString()

describe('solicitorAddedWithinBucket', () => {
  it.each([
    ['immediately before 24 hours', hours(24) - 1, 'withinDay'],
    ['exactly 24 hours', hours(24), 'withinDay'],
    ['immediately after 24 hours', hours(24) + 1, 'withinMonth'],
    ['immediately before 30 days', hours(24 * 30) - 1, 'withinMonth'],
    ['exactly 30 days', hours(24 * 30), 'withinMonth'],
    ['immediately after 30 days', hours(24 * 30) + 1, 'overMonth'],
  ])('classifies a solicitor added %s', (_description, age, expectedBucket) => {
    expect(solicitorAddedWithinBucket(dateAtAge(age), now)).toBe(expectedBucket)
  })

  it('treats a future date as being within 24 hours', () => {
    expect(solicitorAddedWithinBucket(dateAtAge(-hours(24)), now)).toBe('withinDay')
  })
})
