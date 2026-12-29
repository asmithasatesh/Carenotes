import { NavLink, Outlet } from 'react-router'

export function Layout() {
  return (
    <>
      <header>
        <strong>CareNotes</strong>
        <nav>
          <NavLink to="/">Clients</NavLink>
        </nav>
      </header>
      <main>
        <Outlet />
      </main>
    </>
  )
}
