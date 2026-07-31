import { stringify } from 'csv-stringify/browser/esm/sync'

import type { Solicitor } from '@/types/Solicitor'

export function createSolicitorsCsv(
  solicitors: readonly Solicitor[],
  formatDateAdded: (dateAdded: string) => string,
): string {
  return stringify(
    [
      [
        'Location',
        'Name',
        'Phone number',
        'Added',
        'Address',
        'Website',
        'Email',
        'Description',
        'More information',
        'Quality marks',
      ],
      ...solicitors.map((solicitor) => [
        solicitor.locationName,
        solicitor.name,
        solicitor.phoneNumber,
        formatDateAdded(solicitor.dateAdded),
        solicitor.address,
        solicitor.websiteUrl,
        solicitor.email,
        solicitor.description,
        solicitor.moreInfoUrl,
        solicitor.qualityMarks,
      ]),
    ],
    {
      escape_formulas: true,
      bom: true,
    },
  )
}

export function downloadSolicitorsCsv(
  solicitors: readonly Solicitor[],
  formatDateAdded: (dateAdded: string) => string,
): void {
  const blob = new Blob([createSolicitorsCsv(solicitors, formatDateAdded)], {
    type: 'text/csv;charset=utf-8',
  })
  const url = window.URL.createObjectURL(blob)
  let link: HTMLAnchorElement | undefined
  let downloadStarted = false

  try {
    link = document.createElement('a')
    link.href = url
    link.download = `solicitors-${new Date().toISOString().slice(0, 10)}.csv`
    document.body.append(link)
    link.click()
    downloadStarted = true
  } finally {
    link?.remove()

    if (downloadStarted) {
      window.setTimeout(() => window.URL.revokeObjectURL(url), 0)
    } else {
      window.URL.revokeObjectURL(url)
    }
  }
}
