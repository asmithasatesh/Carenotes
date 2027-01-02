import { Link, useParams } from 'react-router'
import { useClient } from '../api/clients'
import { ApiError } from '../api/http'
import { LoadError } from '../components/LoadError'
import { NoteList } from '../components/NoteList'
import { NotFoundPage } from './NotFoundPage'

export function NoteHistoryPage() {
  const { id } = useParams()
  const { data: client, isPending, error, refetch } = useClient(Number(id))

  if (isPending) return <p>Loading…</p>
  if (!client) {
    return error instanceof ApiError && error.status === 404 ? (
      <NotFoundPage title="Client not found" />
    ) : (
      <LoadError error={error} onRetry={refetch} />
    )
  }

  return (
    <>
      <Link to={`/clients/${client.id}`} className="back-link">
        {client.name}
      </Link>
      <h1>All notes</h1>
      <NoteList clientId={client.id} />
    </>
  )
}
