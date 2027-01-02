import { StrictMode } from 'react'
import type { User } from 'oidc-client-ts'
import { createRoot } from 'react-dom/client'
import { QueryClient, QueryClientProvider } from '@tanstack/react-query'
import { AuthProvider } from 'react-oidc-context'
import { BrowserRouter } from 'react-router'
import '@fontsource/atkinson-hyperlegible/400.css'
import '@fontsource/atkinson-hyperlegible/700.css'
import './tokens.css'
import './index.css'
import App from './App.tsx'
import { ApiError } from './api/http'
import { SignInGate } from './auth/SignInGate'
import { userManager } from './auth/userManager'

const queryClient = new QueryClient({
  defaultOptions: {
    queries: {
      // Retrying won't help when the API says "not signed in", "not allowed" or "not found".
      retry: (failures, error) =>
        failures < 2 && !(error instanceof ApiError && error.status < 500),
    },
  },
})

// Keycloak adds a one-time code to the address. Swap it for the page the person first asked for.
function returnToPage(user?: User) {
  const { returnTo = '/' } = (user?.state ?? {}) as { returnTo?: string }
  window.history.replaceState({}, '', returnTo)
}

createRoot(document.getElementById('root')!).render(
  <StrictMode>
    <AuthProvider userManager={userManager} onSigninCallback={returnToPage}>
      <SignInGate>
        <QueryClientProvider client={queryClient}>
          <BrowserRouter>
            <App />
          </BrowserRouter>
        </QueryClientProvider>
      </SignInGate>
    </AuthProvider>
  </StrictMode>,
)
