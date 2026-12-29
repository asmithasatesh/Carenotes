import { useState } from 'react'
import { ClientCard } from './components/ClientCard'
import { NoteForm } from './components/NoteForm'
import { clients } from './data/clients'

function App() {
  const [highRiskOnly, setHighRiskOnly] = useState(false)

  const visibleClients = highRiskOnly
    ? clients.filter((client) => client.risk === 'high')
    : clients

  return (
    <main>
      <h1>CareNotes</h1>

      <NoteForm onSave={(text) => alert(`Note saved: ${text}`)} />

      <p>Clients: {visibleClients.length}</p>
      <label>
        <input
          type="checkbox"
          checked={highRiskOnly}
          onChange={(event) => setHighRiskOnly(event.target.checked)}
        />
        Show high-risk only
      </label>

      {visibleClients.map((client) => (
        <ClientCard key={client.id} client={client} />
      ))}
    </main>
  )
}

export default App
