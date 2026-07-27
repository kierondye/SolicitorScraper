import type { Solicitor } from '@/types/Solicitor'

export async function getSolicitors(
  locationIds: readonly string[],
): Promise<Solicitor[]> {
  // const query = new URLSearchParams()

  // for (const locationId of locationIds) {
  //   query.append('locationId', locationId)
  // }

  // const response = await fetch(
  //   `/api/solicitors?${query.toString()}`,
  // )

  // if (!response.ok) {
  //   throw new Error('Failed to load solicitors')
  // }

  const solicitors: Solicitor[] = [
    {
      name: 'Test Solicitors',
      address: '',
      phoneNumber: '02012345678',
      websiteUrl: '',
      email: '',
      description: '',
      moreInfoUrl: '',
      qualityMarks: '',
      locationId: '',
      locationName: 'London',
    },
  ]

  return solicitors
  //return (await response.json()) as Solicitor[]
}