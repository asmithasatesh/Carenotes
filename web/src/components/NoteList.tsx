import { useNotes } from '../api/clients'
import { formatWhen } from '../lib/dates'
import { LoadError } from './LoadError'

interface NoteListProps {
  clientId: number
  limit?: number
}

export function NoteList({ clientId, limit }: NoteListProps) {
  const { data: notes, isPending, error, refetch } = useNotes(clientId)

  if (isPending) return <p>Loading…</p>
  if (!notes) return <LoadError error={error} onRetry={refetch} />
  if (notes.length === 0) return <p>No notes yet</p>

  return (
    <ul className="note-list">
      {notes.slice(0, limit).map((note) => (
        <li key={note.id} className="note-card">
          <div className="note-card-top">
            <strong>{formatWhen(note.createdAt)}</strong>
            <span className="muted small">{note.carerName}</span>
          </div>
          <p className="note-text">{note.text}</p>
        </li>
      ))}
    </ul>
  )
}
