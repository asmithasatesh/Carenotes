export type RiskType = 'Fall' | 'MissedMedication' | 'NotEating' | 'LowMood'

// These match the API's responses. Dates arrive as ISO text.
export interface Visit {
  id: number
  startsAt: string
  endsAt: string
  hasNote: boolean
}

export interface Client {
  id: number
  name: string
  age: number
  area: string
  carePlan: string
  lastNote: { text: string; createdAt: string } | null
  todaysVisit: Visit | null
  risks: RiskType[]
}
