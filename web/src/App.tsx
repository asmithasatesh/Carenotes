import { Route, Routes } from 'react-router'
import { Layout } from './components/Layout'
import { ClientListPage } from './pages/ClientListPage'
import { ClientPage } from './pages/ClientPage'
import { NoteHistoryPage } from './pages/NoteHistoryPage'
import { NotFoundPage } from './pages/NotFoundPage'
import { WriteNotePage } from './pages/WriteNotePage'

function App() {
  return (
    <Routes>
      <Route element={<Layout />}>
        <Route index element={<ClientListPage />} />
        <Route path="clients/:id" element={<ClientPage />} />
        <Route path="clients/:id/notes" element={<NoteHistoryPage />} />
        <Route path="*" element={<NotFoundPage title="Page not found" />} />
      </Route>
      {/* Outside Layout because this screen has its own header. */}
      <Route path="clients/:id/note" element={<WriteNotePage />} />
    </Routes>
  )
}

export default App
