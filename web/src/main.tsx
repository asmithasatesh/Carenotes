import { StrictMode } from 'react'
import { createRoot } from 'react-dom/client'
import { QueryClient, QueryClientProvider } from '@tanstack/react-query'
import { BrowserRouter } from 'react-router'
import '@fontsource/atkinson-hyperlegible/400.css'
import '@fontsource/atkinson-hyperlegible/700.css'
import './tokens.css'
import './index.css'
import App from './App.tsx'
import { ApiError } from './api/http'

const queryClient = new QueryClient({
  defaultOptions: {
    queries: {
      // Retrying won't help when the API says "not found".
      retry: (failures, error) =>
        failures < 2 && !(error instanceof ApiError && error.status === 404),
    },
  },
})

createRoot(document.getElementById('root')!).render(
  <StrictMode>
    <QueryClientProvider client={queryClient}>
      <BrowserRouter>
        <App />
      </BrowserRouter>
    </QueryClientProvider>
  </StrictMode>,
)
