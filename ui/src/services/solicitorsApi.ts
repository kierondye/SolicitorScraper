import type { SolicitorsResponse } from '@/types/SolicitorsResponse'

export async function getSolicitors(
  locationIds: readonly string[],
): Promise<SolicitorsResponse> {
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

  return (await response.json()) as SolicitorsResponse
}