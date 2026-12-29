import { Link } from 'react-router'

interface NotFoundPageProps {
  title: string
}

export function NotFoundPage({ title }: NotFoundPageProps) {
  return (
    <>
      <h1>{title}</h1>
      <Link to="/">Back to clients</Link>
    </>
  )
}
