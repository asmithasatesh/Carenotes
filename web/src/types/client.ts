export type RiskType = 'Fall' | 'MissedMedication' | 'NotEating' | 'LowMood'

export interface Visit {
  starts: string
  ends: string
  tasks: string
  status: 'ended' | 'next'
  noteSaved: boolean
}

export interface Client {
  id: number
  name: string
  age: number
  area: string
  carePlan: string
  risk?: RiskType
  todaysVisit?: Visit
  lastNote?: { text: string; when: string }
}
