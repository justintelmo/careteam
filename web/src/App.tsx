import { BrowserRouter, Route, Routes } from 'react-router'
import { ParticipantListPage } from './pages/ParticipantListPage'
import { ParticipantPage } from './pages/ParticipantPage'

function App() {
  return (
    <BrowserRouter>
      <Routes>
        <Route path="/" element={<ParticipantListPage />} />
        <Route path="/participants/:participantId" element={<ParticipantPage />} />
      </Routes>
    </BrowserRouter>
  )
}

export default App
