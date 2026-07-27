import type { Location } from '@/types/Location'

export async function getLocations(): Promise<Location[]> {
  const response = await fetch('/api/locations')

  if (!response.ok) {
    throw new Error(`Unable to load locations: ${response.status}`)
  }

  return await response.json() as Location[]
}