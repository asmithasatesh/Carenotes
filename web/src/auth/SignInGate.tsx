import type { ReactNode } from 'react'
import { useAuth } from 'react-oidc-context'
import { SignInPage } from '../pages/SignInPage'

// Nothing inside is rendered, so nothing is fetched, until someone is signed in.
export function SignInGate({ children }: { children: ReactNode }) {
  const { isLoading, isAuthenticated } = useAuth()

  if (isAuthenticated) return children
  if (isLoading) return <main>Loading…</main>
  return <SignInPage />
}
