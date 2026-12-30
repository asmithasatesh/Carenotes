import { Link, useNavigate, useParams } from 'react-router'
import { NoteForm } from '../components/NoteForm'
import type { Client } from '../types/client'
import { NotFoundPage } from './NotFoundPage'

interface WriteNotePageProps {
  clients: Client[]
  onSaveNote: (clientId: number, text: string) => void
}

export function WriteNotePage({ clients, onSaveNote }: WriteNotePageProps) {
  const { id } = useParams()
  const navigate = useNavigate()
  const client = clients.find((c) => c.id === Number(id))

  if (!client?.todaysVisit) {
    return (
      <main>
        <NotFoundPage title={client ? 'No visit today' : 'Client not found'} />
      </main>
    )
  }

  const { id: clientId, name, todaysVisit } = client

  function handleSave(text: string) {
    onSaveNote(clientId, text)
    navigate(`/clients/${clientId}`, { replace: true })
  }

  return (
    <>
      <header className="note-header">
        <Link to={`/clients/${clientId}`} className="back-link">
          Cancel
        </Link>
        <h1>Care note</h1>
        <p className="muted small">
          {name}, today {todaysVisit.starts} to {todaysVisit.ends}
        </p>
      </header>
      <NoteForm onSave={handleSave} />
    </>
  )
}
