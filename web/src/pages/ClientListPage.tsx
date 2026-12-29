import { useState } from 'react'
import { ClientCard } from '../components/ClientCard'
import type { Client } from '../types/client'

interface ClientListPageProps {
  clients: Client[]
}

export function ClientListPage({ clients }: ClientListPageProps) {
  const [highRiskOnly, setHighRiskOnly] = useState(false)

  const visibleClients = highRiskOnly
    ? clients.filter((client) => client.risk === 'high')
    : clients

  return (
    <>
      <h1>Clients</h1>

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
    </>
  )
}
