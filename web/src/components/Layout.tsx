import { useAuth } from 'react-oidc-context'
import { Link, Outlet } from 'react-router'
import { useCurrentUser } from '../auth/useCurrentUser'
import { Avatar } from './Avatar'
import { Logo } from './Logo'

export function Layout() {
  const { signoutRedirect } = useAuth()
  const { name } = useCurrentUser()

  return (
    <>
      <header className="app-header">
        <Link to="/" className="logo">
          <Logo />
        </Link>
        <div className="account">
          <Avatar name={name} />
          <button type="button" className="text-button" onClick={() => void signoutRedirect()}>
            Sign out
          </button>
        </div>
      </header>
      <main>
        <Outlet />
      </main>
    </>
  )
}
