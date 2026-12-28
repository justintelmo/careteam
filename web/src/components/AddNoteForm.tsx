import { useState, type SubmitEvent } from 'react'
import { createNote } from '../api/client'

interface Props {
  participantId: string
  onAdded: () => void
}

export function AddNoteForm({ participantId, onAdded }: Props) {
  const [author, setAuthor] = useState('')
  const [text, setText] = useState('')
  const [error, setError] = useState('')
  const [saving, setSaving] = useState(false)

  async function handleSubmit(event: SubmitEvent) {
    event.preventDefault()
    setSaving(true)
    setError('')
    try {
      await createNote(participantId, { author, text })
      setText('')
      onAdded()
    } catch (e) {
      setError((e as Error).message)
    } finally {
      setSaving(false)
    }
  }

  // maxLength matches CreateNoteRequest in the API, which stays the real check.
  return (
    <form onSubmit={handleSubmit}>
      <label htmlFor="note-author">Your name</label>
      <input id="note-author" value={author} onChange={(e) => setAuthor(e.target.value)} required maxLength={100} />

      <label htmlFor="note-text">Note</label>
      <textarea id="note-text" value={text} onChange={(e) => setText(e.target.value)} required maxLength={4000} rows={4} />

      {error && <p role="alert">{error}</p>}
      <button type="submit" disabled={saving}>
        Add note
      </button>
    </form>
  )
}
