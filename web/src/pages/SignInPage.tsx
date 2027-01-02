import { useAuth } from 'react-oidc-context'
import { Logo } from '../components/Logo'

const demoAccounts = [
  { username: 'mary', role: 'Carer', description: 'Write a note for your own clients' },
  { username: 'claire', role: 'Coordinator', description: 'See every client' },
]

export function SignInPage() {
  const { signinRedirect, error } = useAuth()

  // Passwords are only ever typed on Keycloak's page, never in this app.
  function signIn(username?: string) {
    const { pathname, search } = window.location
    // A failure ends up in "error" above.
    void signinRedirect({ login_hint: username, state: { returnTo: pathname + search } })
  }

  return (
    <div className="sign-in">
      <main>
        <p className="logo">
          <Logo />
        </p>
        <h1>Sign in</h1>
        <p className="muted">Use the account your care office gave you.</p>
        {error && (
          <p role="alert" className="error-text">
            We couldn't sign you in. Please try again.
          </p>
        )}
        <button type="button" className="button button-primary" onClick={() => signIn()}>
          Sign in
        </button>
      </main>

      <section className="demo-accounts">
        <h2>Just looking around?</h2>
        <p className="muted">Open a demo account. All data is invented.</p>
        {demoAccounts.map(({ username, role, description }) => (
          <button key={username} type="button" onClick={() => signIn(username)}>
            <strong>{role}</strong>
            <span className="muted">{description}</span>
          </button>
        ))}
      </section>
    </div>
  )
}
