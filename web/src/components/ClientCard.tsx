import { Link } from 'react-router'
import type { Client } from '../types/client'

interface ClientCardProps {
  client: Client
}

export function ClientCard({ client }: ClientCardProps) {
  return (
    <article>
      <h2>
        <Link to={`/clients/${client.id}`}>{client.name}</Link>
      </h2>
      {client.risk === 'high' && <strong className="high-risk">High risk</strong>}
      <p>
        Age {client.age}, {client.area}
      </p>
      <p>Care plan: {client.carePlan}</p>
      <p>Last note: {client.lastNote ?? 'No notes yet'}</p>
    </article>
  )
}
