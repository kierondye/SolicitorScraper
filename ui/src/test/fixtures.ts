import type { Location } from '@/types/Location'
import type { Solicitor } from '@/types/Solicitor'

export const bristol: Location = {
  id: '9db60865-9f12-4df8-934d-314bc00890b9',
  name: 'Bristol',
}

export const bath: Location = {
  id: '04a6678a-a2fe-4e6c-920f-671dce657fd5',
  name: 'Bath',
}

export const createLocation = (overrides: Partial<Location> = {}): Location => ({
  ...bristol,
  ...overrides,
})

export const createSolicitor = (overrides: Partial<Solicitor> = {}): Solicitor => ({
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
  dateAdded: '2026-07-29T12:00:00Z',
  ...overrides,
})
