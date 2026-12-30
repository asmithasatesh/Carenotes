import type { Client, RiskType, Visit } from '../types/client'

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

export function hasEnded(visit: Visit) {
  return new Date(visit.endsAt) <= new Date()
}

export function isNoteDue({ todaysVisit }: Client) {
  return todaysVisit !== null && hasEnded(todaysVisit) && !todaysVisit.hasNote
}
