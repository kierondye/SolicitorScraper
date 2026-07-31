import { afterEach, describe, expect, it, vi } from 'vitest'

import { createSolicitor } from '@/test/fixtures'
import { createSolicitorsCsv, downloadSolicitorsCsv } from './solicitorCsv'

const formatDateAdded = () => 'Today'

describe('createSolicitorsCsv', () => {
  it('preserves headers, field order, and CSV escaping', () => {
    const csv = createSolicitorsCsv(
      [createSolicitor({ name: 'Smith, Jones & Co' })],
      formatDateAdded,
    )

    expect(csv).toContain(
      'Location,Name,Phone number,Added,Address,Website,Email,Description,More information,Quality marks\n',
    )
    expect(csv).toContain('Bristol,"Smith, Jones & Co",01234567890,Today,1 High Street')
  })

  it.each(['=1+1', '+cmd', '-2+3', '@SUM(A1:A2)', '\tpayload', '\rpayload'])(
    'escapes a formula-like value beginning with %j',
    (name) => {
      const csv = createSolicitorsCsv([createSolicitor({ name })], formatDateAdded)

      expect(csv).toContain(`'${name}`)
    },
  )

  it('includes a UTF-8 BOM and preserves Unicode values', () => {
    const csv = createSolicitorsCsv(
      [
        createSolicitor({
          name: 'García & Müller',
          address: '10 Rue des Écoles, Zürich',
        }),
      ],
      formatDateAdded,
    )

    expect(csv.startsWith('\uFEFF')).toBe(true)
    expect(csv).toContain('García & Müller')
    expect(csv).toContain('10 Rue des Écoles, Zürich')
  })
})

describe('downloadSolicitorsCsv', () => {
  afterEach(() => {
    vi.useRealTimers()
    vi.restoreAllMocks()
    Reflect.deleteProperty(window.URL, 'createObjectURL')
    Reflect.deleteProperty(window.URL, 'revokeObjectURL')
  })

  it('downloads and releases a CSV object URL', () => {
    vi.useFakeTimers()
    vi.setSystemTime(new Date('2026-07-29T12:00:00Z'))
    const click = vi.fn<() => void>(() => {
      expect(link.isConnected).toBe(true)
    })
    const link = document.createElement('a')
    vi.spyOn(link, 'click').mockImplementation(click)
    vi.spyOn(document, 'createElement').mockReturnValue(link)
    const createObjectURL = vi.fn<(blob: Blob) => string>(() => 'blob:solicitors')
    const revokeObjectURL = vi.fn<(url: string) => void>()
    Object.defineProperty(window.URL, 'createObjectURL', {
      configurable: true,
      value: createObjectURL,
    })
    Object.defineProperty(window.URL, 'revokeObjectURL', {
      configurable: true,
      value: revokeObjectURL,
    })

    downloadSolicitorsCsv([createSolicitor()], formatDateAdded)

    expect(link.download).toBe('solicitors-2026-07-29.csv')
    expect(link.href).toBe('blob:solicitors')
    expect(link.isConnected).toBe(false)
    expect(click).toHaveBeenCalledOnce()
    expect(createObjectURL.mock.calls[0]?.[0].type).toBe('text/csv;charset=utf-8')
    expect(revokeObjectURL).not.toHaveBeenCalled()

    vi.runAllTimers()

    expect(revokeObjectURL).toHaveBeenCalledWith('blob:solicitors')
  })

  it('releases the CSV object URL when the download click fails', () => {
    const error = new Error('Download failed')
    const link = document.createElement('a')
    vi.spyOn(link, 'click').mockImplementation(() => {
      throw error
    })
    vi.spyOn(document, 'createElement').mockReturnValue(link)
    Object.defineProperty(window.URL, 'createObjectURL', {
      configurable: true,
      value: vi.fn<(blob: Blob) => string>(() => 'blob:solicitors'),
    })
    const revokeObjectURL = vi.fn<(url: string) => void>()
    Object.defineProperty(window.URL, 'revokeObjectURL', {
      configurable: true,
      value: revokeObjectURL,
    })

    expect(() => downloadSolicitorsCsv([createSolicitor()], formatDateAdded)).toThrow(error)
    expect(revokeObjectURL).toHaveBeenCalledWith('blob:solicitors')
  })
})
