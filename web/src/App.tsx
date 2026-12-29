import { useState } from 'react'
import { Route, Routes } from 'react-router'
import { Layout } from './components/Layout'
import { clients as initialClients } from './data/clients'
import { ClientListPage } from './pages/ClientListPage'
import { ClientPage } from './pages/ClientPage'
import { NotFoundPage } from './pages/NotFoundPage'

function App() {
  const [clients, setClients] = useState(initialClients)

  function saveNote(clientId: number, text: string) {
    setClients((current) =>
      current.map((client) =>
        client.id === clientId ? { ...client, lastNote: text } : client,
      ),
    )
  }

  return (
    <Routes>
      <Route element={<Layout />}>
        <Route index element={<ClientListPage clients={clients} />} />
        <Route
          path="clients/:id"
          element={<ClientPage clients={clients} onSaveNote={saveNote} />}
        />
        <Route path="*" element={<NotFoundPage title="Page not found" />} />
      </Route>
    </Routes>
  )
}

export default App
