import { Link } from 'react-router'
import type { Client, Visit } from '../types/client'

interface NextVisitCardProps {
  client: Client
  visit: Visit
}

export function NextVisitCard({ client, visit }: NextVisitCardProps) {
  return (
    <section className="next-visit">
      <p className="next-visit-time">
        Next visit, {visit.starts} to {visit.ends}
      </p>
      <h2>{client.name}</h2>
      <p className="muted">{visit.tasks}</p>
      <div className="next-visit-actions">
        <Link to={`/clients/${client.id}`} className="button button-primary">
          Open client
        </Link>
        {/* Screen 06 will switch this on. */}
        <button type="button" className="button button-late" disabled>
          Running late
        </button>
      </div>
    </section>
  )
}
