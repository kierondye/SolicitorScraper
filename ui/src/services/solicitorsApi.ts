import type { Solicitor } from '@/types/Solicitor'

export async function getSolicitors(
  locationIds: readonly string[],
): Promise<Solicitor[]> {
  const query = new URLSearchParams()

  for (const locationId of locationIds) {
    query.append('locationId', locationId)
  }

  const response = await fetch(
    `/api/solicitors?${query.toString()}`,
  )

  if (!response.ok) {
    throw new Error('Failed to load solicitors')
  }

  return (await response.json()) as Solicitor[]
}