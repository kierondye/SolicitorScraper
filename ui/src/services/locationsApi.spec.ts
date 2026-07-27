import { afterEach, describe, expect, it, vi } from 'vitest'

import {
  createLocation,
  deleteLocation,
} from './locationsApi'

describe('locationsApi', () => {
  afterEach(() => {
    vi.unstubAllGlobals()
  })

  it('creates a location and returns the server response', async () => {
    const serverLocation = {
      id: 123,
      name: 'Bristol',
    }

    const fetchMock = vi.fn<typeof fetch>().mockResolvedValue(
      new Response(JSON.stringify(serverLocation), {
        status: 201,
        headers: {
          'Content-Type': 'application/json',
        },
      }),
    )

    vi.stubGlobal('fetch', fetchMock)

    const result = await createLocation('Bristol')

    expect(fetchMock).toHaveBeenCalledWith('/api/locations', {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json',
      },
      body: JSON.stringify({ name: 'Bristol' }),
    })

    expect(result).toEqual(serverLocation)
  })

  it('throws when the server cannot create the location', async () => {
    const fetchMock = vi.fn<typeof fetch>().mockResolvedValue(
        new Response(null, {
        status: 500,
        }),
    )

    vi.stubGlobal('fetch', fetchMock)

    await expect(createLocation('Bristol')).rejects.toThrow(
        'Failed to create location',
    )
  })

  it('deletes the selected location', async () => {
    const id = '9db60865-9f12-4df8-934d-314bc00890b9'

    const fetchMock = vi.fn<typeof fetch>().mockResolvedValue(
        new Response(null, {
        status: 204,
        }),
    )

    vi.stubGlobal('fetch', fetchMock)

    await deleteLocation(id)

    expect(fetchMock).toHaveBeenCalledWith(
        `/api/locations/${id}`,
        {
        method: 'DELETE',
        },
    )
  })

  it('throws when the server cannot delete the location', async () => {
    const id = '9db60865-9f12-4df8-934d-314bc00890b9'

    const fetchMock = vi.fn<typeof fetch>().mockResolvedValue(
        new Response(null, {
        status: 500,
        }),
    )

    vi.stubGlobal('fetch', fetchMock)

    await expect(deleteLocation(id)).rejects.toThrow(
        'Failed to delete location',
    )
  })
})