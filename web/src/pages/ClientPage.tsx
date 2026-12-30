import { Link, useParams } from 'react-router'
import { useClient } from '../api/clients'
import { ApiError } from '../api/http'
import { LoadError } from '../components/LoadError'
import { Tag } from '../components/Tag'
import { isNoteDue, riskLabels } from '../lib/clients'
import { formatWhen } from '../lib/dates'
import { NotFoundPage } from './NotFoundPage'

export function ClientPage() {
  const { id } = useParams()
  const { data: client, isPending, error, refetch } = useClient(Number(id))

  if (isPending) return <p>Loading…</p>
  if (!client) {
    return error instanceof ApiError && error.status === 404 ? (
      <NotFoundPage title="Client not found" />
    ) : (
      <LoadError onRetry={refetch} />
    )
  }

  const { todaysVisit, lastNote, risks } = client

  return (
    <>
      <Link to="/" className="back-link">
        My clients
      </Link>
      <h1>{client.name}</h1>
      <p className="muted">
        Age {client.age}, {client.area}
      </p>
      <p className="tags">
        {isNoteDue(client) && <Tag tone="late">Note due</Tag>}
        {risks.map((risk) => (
          <Tag key={risk} tone="risk">
            {riskLabels[risk]}
          </Tag>
        ))}
      </p>

      <h2>Care plan</h2>
      <p>{client.carePlan}</p>

      <h2>Last note</h2>
      {lastNote ? (
        <>
          <p className="muted small">Written {formatWhen(lastNote.createdAt)}</p>
          <p className="note-text">{lastNote.text}</p>
        </>
      ) : (
        <p>No notes yet</p>
      )}

      {todaysVisit && !todaysVisit.hasNote && (
        <Link to={`/clients/${client.id}/note`} className="button button-primary">
          Write note
        </Link>
      )}
    </>
  )
}
