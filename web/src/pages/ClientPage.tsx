import { Link, useParams } from 'react-router'
import { NoteForm } from '../components/NoteForm'
import type { Client } from '../types/client'
import { NotFoundPage } from './NotFoundPage'

interface ClientPageProps {
  clients: Client[]
  onSaveNote: (clientId: number, text: string) => void
}

export function ClientPage({ clients, onSaveNote }: ClientPageProps) {
  const { id } = useParams()
  const client = clients.find((c) => c.id === Number(id))

  if (!client) return <NotFoundPage title="Client not found" />

  return (
    <>
      <Link to="/">Back to clients</Link>
      <h1>{client.name}</h1>
      {client.risk === 'high' && <strong className="high-risk">High risk</strong>}
      <p>
        Age {client.age}, {client.area}
      </p>
      <p>Care plan: {client.carePlan}</p>
      <p>Last note: {client.lastNote ?? 'No notes yet'}</p>

      <NoteForm onSave={(text) => onSaveNote(client.id, text)} />
    </>
  )
}
