import type { Solicitor } from '@/types/Solicitor'

export type SolicitorAddedWithinBucket = 'withinDay' | 'withinMonth' | 'overMonth'

export interface SolicitorAddedWithinCounts {
  withinDay: number
  withinMonth: number
  overMonth: number
}

const millisecondsPerDay = 24 * 60 * 60 * 1000
const millisecondsPerMonth = 30 * millisecondsPerDay

export function elapsedMilliseconds(dateAdded: string, now: number) {
  return Math.max(0, now - new Date(dateAdded).getTime())
}

export function solicitorAddedWithinBucket(
  dateAdded: string,
  now: number,
): SolicitorAddedWithinBucket {
  const elapsed = elapsedMilliseconds(dateAdded, now)

  if (elapsed <= millisecondsPerDay) {
    return 'withinDay'
  }

  if (elapsed <= millisecondsPerMonth) {
    return 'withinMonth'
  }

  return 'overMonth'
}

export function countSolicitorsAddedWithin(
  solicitors: readonly Solicitor[],
  now: number,
): SolicitorAddedWithinCounts {
  const counts: SolicitorAddedWithinCounts = {
    withinDay: 0,
    withinMonth: 0,
    overMonth: 0,
  }

  for (const solicitor of solicitors) {
    counts[solicitorAddedWithinBucket(solicitor.dateAdded, now)] += 1
  }

  return counts
}
