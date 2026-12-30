import { Link, useParams } from 'react-router'
import { Tag } from '../components/Tag'
import { isNoteDue, riskLabels } from '../lib/clients'
import type { Client } from '../types/client'
import { NotFoundPage } from './NotFoundPage'

interface ClientPageProps {
  clients: Client[]
}

export function ClientPage({ clients }: ClientPageProps) {
  const { id } = useParams()
  const client = clients.find((c) => c.id === Number(id))

  if (!client) return <NotFoundPage title="Client not found" />

  const { todaysVisit, lastNote, risk } = client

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
        {risk && <Tag tone="risk">{riskLabels[risk]}</Tag>}
      </p>

      <h2>Care plan</h2>
      <p>{client.carePlan}</p>

      <h2>Last note</h2>
      {lastNote ? (
        <>
          <p className="muted small">Written {lastNote.when}</p>
          <p className="note-text">{lastNote.text}</p>
        </>
      ) : (
        <p>No notes yet</p>
      )}

      {todaysVisit && !todaysVisit.noteSaved && (
        <Link to={`/clients/${client.id}/note`} className="button button-primary">
          Write note
        </Link>
      )}
    </>
  )
}
