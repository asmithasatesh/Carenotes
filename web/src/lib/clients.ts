import type { Client, RiskType } from '../types/client'

export const riskLabels: Record<RiskType, string> = {
  Fall: 'Fall',
  MissedMedication: 'Missed meds',
  NotEating: 'Not eating',
  LowMood: 'Low mood',
}

export function getInitials(name: string) {
  return name
    .split(' ')
    .map((word) => word[0])
    .join('')
}

export function isNoteDue({ todaysVisit }: Client) {
  return todaysVisit?.status === 'ended' && !todaysVisit.noteSaved
}
