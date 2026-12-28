import { useCallback } from 'react'
import { Link, useParams } from 'react-router'
import { getParticipant, listNotes, listOpenTasks } from '../api/client'
import { AddNoteForm } from '../components/AddNoteForm'
import { NoteList } from '../components/NoteList'
import { SummaryPanel } from '../components/SummaryPanel'
import { TaskList } from '../components/TaskList'
import { formatDate } from '../format'
import { useLoad } from '../hooks/useLoad'

export function ParticipantPage() {
  const { participantId = '' } = useParams()
  const participant = useLoad(useCallback(() => getParticipant(participantId), [participantId]))
  const tasks = useLoad(useCallback(() => listOpenTasks(participantId), [participantId]))
  const notes = useLoad(useCallback(() => listNotes(participantId), [participantId]))

  const error = participant.error ?? tasks.error ?? notes.error

  return (
    <>
      <Link to="/">All participants</Link>
      {error && <p role="alert">{error}</p>}
      {participant.data && (
        <>
          <h1>
            {participant.data.firstName} {participant.data.lastName}
          </h1>
          <p className="muted">Born {formatDate(participant.data.dateOfBirth)}</p>

          <SummaryPanel />

          <section>
            <h2>Open tasks</h2>
            {tasks.data ? <TaskList tasks={tasks.data} /> : <p>Loading…</p>}
          </section>

          <section>
            <h2>Notes</h2>
            <AddNoteForm key={participantId} participantId={participantId} onAdded={notes.reload} />
            {notes.data ? <NoteList notes={notes.data} /> : <p>Loading…</p>}
          </section>
        </>
      )}
      {!participant.data && !error && <p>Loading…</p>}
    </>
  )
}
