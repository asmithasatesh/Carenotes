import { useAuth } from 'react-oidc-context'
import { ApiError } from '../api/http'

interface LoadErrorProps {
  error: Error | null
  onRetry: () => void
}

export function LoadError({ error, onRetry }: LoadErrorProps) {
  const { removeUser } = useAuth()
  const status = error instanceof ApiError ? error.status : undefined

  if (status === 403) {
    return (
      <p role="alert" className="error-text">
        Your account can't open this page.
      </p>
    )
  }

  const signedOut = status === 401

  return (
    <div role="alert">
      <p className="error-text">
        {signedOut
          ? "You've been signed out."
          : "We couldn't load this. Check your connection."}
      </p>
      <button
        type="button"
        className="button button-primary"
        // Forgetting the old login brings back the sign-in page.
        onClick={signedOut ? () => void removeUser() : onRetry}
      >
        {signedOut ? 'Sign in again' : 'Try again'}
      </button>
    </div>
  )
}
