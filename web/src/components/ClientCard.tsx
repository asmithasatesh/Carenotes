import type { Client } from '../types/client'

interface ClientCardProps {
  client: Client
}

export function ClientCard({ client }: ClientCardProps) {
  return (
    <article>
      <h2>{client.name}</h2>
      {client.risk === 'high' && <strong>High risk</strong>}
      <p>
        Age {client.age}, {client.area}
      </p>
      <p>Care plan: {client.carePlan}</p>
      <p>Last note: {client.lastNote ?? 'No notes yet'}</p>
    </article>
  )
}
