import { afterEach, describe, expect, it, vi } from 'vitest'

import { getSolicitors } from './solicitorsApi'

describe('solicitorsApi', () => {
  afterEach(() => {
    vi.restoreAllMocks()
    vi.unstubAllGlobals()
  })

  it('returns solicitors for the selected locations', async () => {
    const locationIds = [
      '00000000-0000-0000-0000-000000000001',
      '00000000-0000-0000-0000-000000000002',
    ]

    const serverSolicitors = [
      {
        name: 'Example Solicitors',
        address: '1 High Street',
        phoneNumber: '01234567890',
        websiteUrl: 'https://example.com',
        email: 'hello@example.com',
        description: 'Example description',
        moreInfoUrl: '/example-solicitors.html',
        qualityMarks: 'Lexcel',
        locationId: locationIds[0],
        locationName: 'Bristol',
        dateAdded: '2026-07-29T12:00:00Z',
      },
    ]

    const fetchMock = vi.fn<typeof fetch>().mockResolvedValue(
      new Response(JSON.stringify({ solicitors: serverSolicitors }), {
        status: 200,
        headers: {
          'Content-Type': 'application/json',
        },
      }),
    )

    vi.stubGlobal('fetch', fetchMock)
    vi.spyOn(crypto, 'randomUUID').mockReturnValue('7be1c524-f536-47e7-bef4-d1e187cb368b')

    const result = await getSolicitors(locationIds)

    expect(fetchMock).toHaveBeenCalledWith(
      `/api/solicitors?locationId=${locationIds[0]}&locationId=${locationIds[1]}`,
    )
    expect(result).toEqual({
      solicitors: [
        {
          ...serverSolicitors[0],
          id: '7be1c524-f536-47e7-bef4-d1e187cb368b',
        },
      ],
    })
  })

  it('throws when solicitors cannot be loaded', async () => {
    const fetchMock = vi.fn<typeof fetch>().mockResolvedValue(
      new Response(null, {
        status: 500,
      }),
    )

    vi.stubGlobal('fetch', fetchMock)

    await expect(getSolicitors(['00000000-0000-0000-0000-000000000001'])).rejects.toThrow(
      'Failed to load solicitors',
    )
  })
})
