import { ClientCard } from '../components/ClientCard'
import { NextVisitCard } from '../components/NextVisitCard'
import type { Client } from '../types/client'

interface ClientListPageProps {
  clients: Client[]
}

export function ClientListPage({ clients }: ClientListPageProps) {
  const today = new Date().toLocaleDateString('en-IE', {
    weekday: 'long',
    day: 'numeric',
    month: 'long',
  })
  const nextClient = clients.find((client) => client.todaysVisit?.status === 'next')

  return (
    <>
      <h1>My clients</h1>
      <p className="muted">{today}</p>

      {nextClient?.todaysVisit && (
        <NextVisitCard client={nextClient} visit={nextClient.todaysVisit} />
      )}

      <h2>All my clients</h2>
      <ul className="client-list">
        {clients.map((client) => (
          <li key={client.id}>
            <ClientCard client={client} />
          </li>
        ))}
      </ul>

      <p className="muted small centred">You only see clients assigned to you.</p>
    </>
  )
}
