import type { Location } from '@/types/Location'

export async function getLocations(): Promise<Location[]> {
  const response = await fetch('/api/locations')

  if (!response.ok) {
    throw new Error(`Unable to load locations: ${response.status}`)
  }

  return await response.json() as Location[]
}

export async function createLocation(name: string): Promise<Location> {
  const response = await fetch('/api/locations', {
    method: 'POST',
    headers: {
      'Content-Type': 'application/json',
    },
    body: JSON.stringify({ name }),
  })

  if (!response.ok) {
    throw new Error('Failed to create location')
  }

  return (await response.json()) as Location
}

export async function deleteLocation(id: string): Promise<void> {
  const response = await fetch(
    `/api/locations/${encodeURIComponent(id)}`,
    {
      method: 'DELETE',
    },
  )

  if (!response.ok) {
    throw new Error('Failed to delete location')
  }
}
