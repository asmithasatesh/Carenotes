import type { ReactNode } from 'react'

interface TagProps {
  tone: 'risk' | 'late'
  children: ReactNode
}

export function Tag({ tone, children }: TagProps) {
  return <span className={`tag tag-${tone}`}>{children}</span>
}
