import { Link, useNavigate, useParams } from 'react-router'
import { useClient, useSaveNote } from '../api/clients'
import { ApiError } from '../api/http'
import { LoadError } from '../components/LoadError'
import { NoteForm } from '../components/NoteForm'
import { formatTime } from '../lib/dates'
import { NotFoundPage } from './NotFoundPage'

function getSaveError(error: Error | null) {
  if (!error) return undefined
  if (error instanceof ApiError && error.status === 409) return 'This visit already has a note.'
  if (error instanceof ApiError && error.status === 401) {
    return "You've been signed out. Copy your note, then reload this page to sign in again."
  }
  return "Your note wasn't saved. It's still here, so please try again."
}

export function WriteNotePage() {
  const { id } = useParams()
  const navigate = useNavigate()
  const { data: client, isPending, error, refetch } = useClient(Number(id))
  const saveNote = useSaveNote()

  if (isPending) return <main>Loading…</main>
  if (!client) {
    return (
      <main>
        {error instanceof ApiError && error.status === 404 ? (
          <NotFoundPage title="Client not found" />
        ) : (
          <LoadError error={error} onRetry={refetch} />
        )}
      </main>
    )
  }

  const { id: clientId, name, todaysVisit } = client

  if (!todaysVisit) {
    return (
      <main>
        <NotFoundPage title="No visit today" />
      </main>
    )
  }

  const { id: visitId, startsAt, endsAt } = todaysVisit

  function handleSave(text: string) {
    saveNote.mutate(
      { visitId, text },
      { onSuccess: () => navigate(`/clients/${clientId}`, { replace: true }) },
    )
  }

  return (
    <>
      <header className="note-header">
        <Link to={`/clients/${clientId}`} className="back-link">
          Cancel
        </Link>
        <h1>Care note</h1>
        <p className="muted small">
          {name}, today {formatTime(startsAt)} to {formatTime(endsAt)}
        </p>
      </header>
      <NoteForm
        onSave={handleSave}
        isSaving={saveNote.isPending}
        errorMessage={getSaveError(saveNote.error)}
      />
    </>
  )
}
