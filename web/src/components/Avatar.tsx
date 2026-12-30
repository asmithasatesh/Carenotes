import { getInitials } from '../lib/clients'

interface AvatarProps {
  name: string
}

export function Avatar({ name }: AvatarProps) {
  return (
    <span className="avatar" aria-hidden="true">
      {getInitials(name)}
    </span>
  )
}
