import { useState } from 'react'
import { Route, Routes } from 'react-router'
import { Layout } from './components/Layout'
import { clients as initialClients } from './data/clients'
import { ClientListPage } from './pages/ClientListPage'
import { ClientPage } from './pages/ClientPage'
import { NotFoundPage } from './pages/NotFoundPage'
import { WriteNotePage } from './pages/WriteNotePage'

function App() {
  const [clients, setClients] = useState(initialClients)

  function saveNote(clientId: number, text: string) {
    const time = new Date().toLocaleTimeString('en-IE', {
      hour: '2-digit',
      minute: '2-digit',
      hour12: false,
    })

    setClients((current) =>
      current.map((client) =>
        client.id === clientId
          ? {
              ...client,
              lastNote: { text, when: `today, ${time}` },
              todaysVisit: client.todaysVisit && { ...client.todaysVisit, noteSaved: true },
            }
          : client,
      ),
    )
  }

  return (
    <Routes>
      <Route element={<Layout />}>
        <Route index element={<ClientListPage clients={clients} />} />
        <Route path="clients/:id" element={<ClientPage clients={clients} />} />
        <Route path="*" element={<NotFoundPage title="Page not found" />} />
      </Route>
      {/* Outside Layout because this screen has its own header. */}
      <Route
        path="clients/:id/note"
        element={<WriteNotePage clients={clients} onSaveNote={saveNote} />}
      />
    </Routes>
  )
}

export default App
