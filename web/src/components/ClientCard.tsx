import { Link } from 'react-router'
import { isNoteDue, riskLabels } from '../lib/clients'
import { formatTime, formatWhen } from '../lib/dates'
import type { Client } from '../types/client'
import { Avatar } from './Avatar'
import { Tag } from './Tag'

interface ClientCardProps {
  client: Client
}

export function ClientCard({ client }: ClientCardProps) {
  const { todaysVisit, lastNote, risks } = client
  const noteDue = isNoteDue(client)

  return (
    <Link to={`/clients/${client.id}`} className="client-card">
      <Avatar name={client.name} />
      <span className="client-card-text">
        <strong>{client.name}</strong>
        <span className="muted">
          {noteDue && todaysVisit
            ? `Visit ended ${formatTime(todaysVisit.endsAt)}`
            : lastNote
              ? `Last note ${formatWhen(lastNote.createdAt)}`
              : 'No notes yet'}
        </span>
      </span>
      <span className="tags">
        {noteDue && <Tag tone="late">Note due</Tag>}
        {risks.map((risk) => (
          <Tag key={risk} tone="risk">
            {riskLabels[risk]}
          </Tag>
        ))}
      </span>
    </Link>
  )
}
