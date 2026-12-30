import type { Client } from '../types/client'

// Invented people for development only. Never put real client data here.
export const clients: Client[] = [
  {
    id: 1,
    name: 'Nora Keane',
    age: 84,
    area: 'North',
    carePlan: 'Help with washing, breakfast and morning tablets',
    todaysVisit: {
      starts: '09:00',
      ends: '09:45',
      tasks: 'Washing, breakfast, morning tablets',
      status: 'ended',
      noteSaved: false,
    },
    lastNote: { text: 'Ate a full breakfast and was in good spirits.', when: 'yesterday, 09:50' },
  },
  {
    id: 2,
    name: 'Patrick Doyle',
    age: 79,
    area: 'East',
    carePlan: 'Prepare lunch, prompt medication and go for a short walk',
    todaysVisit: {
      starts: '11:00',
      ends: '11:45',
      tasks: 'Lunch, medication prompt, short walk',
      status: 'next',
      noteSaved: false,
    },
    lastNote: { text: 'Walked to the gate and back. Took his tablets.', when: 'yesterday, 18:20' },
  },
  {
    id: 3,
    name: 'Bridie Walsh',
    age: 88,
    area: 'South',
    carePlan: 'Prepare dinner and check fluids',
    risk: 'NotEating',
    lastNote: { text: 'Left most of her dinner. Drank some tea.', when: 'yesterday, 18:30' },
  },
  {
    id: 4,
    name: 'Tom Brennan',
    age: 73,
    area: 'West',
    carePlan: 'Company and help with shopping',
    risk: 'LowMood',
    lastNote: { text: 'Quiet today and did not want to go out.', when: 'yesterday, 17:45' },
  },
]
