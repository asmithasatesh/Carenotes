export type RiskLevel = 'none' | 'low' | 'high'

export interface Client {
  id: number
  name: string
  age: number
  area: string
  carePlan: string
  risk: RiskLevel
  lastNote?: string
}
