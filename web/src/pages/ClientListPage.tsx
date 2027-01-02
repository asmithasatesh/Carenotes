import { useClients } from '../api/clients'
import { useCurrentUser } from '../auth/useCurrentUser'
import { ClientCard } from '../components/ClientCard'
import { LoadError } from '../components/LoadError'
import { NextVisitCard } from '../components/NextVisitCard'
import { hasEnded } from '../lib/clients'

export function ClientListPage() {
  const { isCarer } = useCurrentUser()
  const { data: clients, isPending, error, refetch } = useClients()

  if (isPending) return <p>Loading…</p>
  if (!clients) return <LoadError error={error} onRetry={refetch} />

  const today = new Date().toLocaleDateString('en-IE', {
    weekday: 'long',
    day: 'numeric',
    month: 'long',
  })
  const [next] = clients
    .flatMap((client) =>
      client.todaysVisit && !hasEnded(client.todaysVisit)
        ? [{ client, visit: client.todaysVisit }]
        : [],
    )
    .sort((a, b) => Date.parse(a.visit.startsAt) - Date.parse(b.visit.startsAt))

  return (
    <>
      <h1>{isCarer ? 'My clients' : 'Clients'}</h1>
      <p className="muted">{today}</p>

      {isCarer && next && <NextVisitCard client={next.client} visit={next.visit} />}

      <h2>{isCarer ? 'All my clients' : 'All clients'}</h2>
      <ul className="client-list">
        {clients.map((client) => (
          <li key={client.id}>
            <ClientCard client={client} />
          </li>
        ))}
      </ul>

      {isCarer && (
        <p className="muted small centred">You only see clients assigned to you.</p>
      )}
    </>
  )
}
