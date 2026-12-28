import type { Note } from '../api/types'
import { formatDateTime } from '../format'

export function NoteList({ notes }: { notes: Note[] }) {
  if (notes.length === 0) return <p className="muted">No notes yet.</p>

  return (
    <ul>
      {notes.map((note) => (
        <li key={note.id}>
          <div className="muted">
            {note.author}, {formatDateTime(note.createdAt)}
          </div>
          <div className="note-text">{note.text}</div>
        </li>
      ))}
    </ul>
  )
}
