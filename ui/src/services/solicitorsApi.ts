import type { SolicitorsResponse } from '@/types/SolicitorsResponse'

type ApiSolicitorsResponse = Omit<SolicitorsResponse, 'solicitors'> & {
  solicitors: Omit<SolicitorsResponse['solicitors'][number], 'id'>[]
}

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

  const result = (await response.json()) as ApiSolicitorsResponse

  return {
    ...result,
    solicitors: result.solicitors.map((solicitor) => ({
      ...solicitor,
      id: crypto.randomUUID(),
    })),
  }
}
