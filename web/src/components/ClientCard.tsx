import { Link } from 'react-router'
import { isNoteDue, riskLabels } from '../lib/clients'
import type { Client } from '../types/client'
import { Avatar } from './Avatar'
import { Tag } from './Tag'

interface ClientCardProps {
  client: Client
}

export function ClientCard({ client }: ClientCardProps) {
  const noteDue = isNoteDue(client)

  return (
    <Link to={`/clients/${client.id}`} className="client-card">
      <Avatar name={client.name} />
      <span className="client-card-text">
        <strong>{client.name}</strong>
        <span className="muted">
          {noteDue
            ? `Visit ended ${client.todaysVisit?.ends}`
            : `Last note ${client.lastNote?.when ?? 'not written yet'}`}
        </span>
      </span>
      <span className="tags">
        {noteDue && <Tag tone="late">Note due</Tag>}
        {client.risk && <Tag tone="risk">{riskLabels[client.risk]}</Tag>}
      </span>
    </Link>
  )
}
