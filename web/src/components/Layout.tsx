import { Link, Outlet } from 'react-router'
import { Avatar } from './Avatar'

export function Layout() {
  return (
    <>
      <header className="app-header">
        <Link to="/" className="logo">
          <svg width="30" height="34" viewBox="0 0 30 34" aria-hidden="true">
            <rect width="30" height="34" rx="6" fill="var(--color-action)" />
            <path
              d="M7 10h16M7 17h16M7 24h9"
              stroke="white"
              strokeWidth="2.4"
              strokeLinecap="round"
            />
          </svg>
          CareNotes
        </Link>
        {/* Invented carer until login is added. */}
        <Avatar name="Mary Joyce" />
      </header>
      <main>
        <Outlet />
      </main>
    </>
  )
}
