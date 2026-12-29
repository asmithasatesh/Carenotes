import type { Client } from '../types/client'

// Invented people for development only. Never put real client data here.
export const clients: Client[] = [
  {
    id: 1,
    name: 'Margaret Example',
    age: 82,
    area: 'North',
    carePlan: 'Morning visit: help with washing and breakfast',
    risk: 'high',
    lastNote: 'Felt dizzy when standing up. Stayed until she was settled.',
  },
  {
    id: 2,
    name: 'Harold Sample',
    age: 76,
    area: 'East',
    carePlan: 'Lunch visit: prepare a meal and check fluids',
    risk: 'low',
    lastNote: 'Ate a full lunch and was in good spirits.',
  },
  {
    id: 3,
    name: 'Joan Placeholder',
    age: 69,
    area: 'South',
    carePlan: 'Weekly visit: help with shopping',
    risk: 'none',
  },
]
