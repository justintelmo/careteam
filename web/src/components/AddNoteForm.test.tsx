import { cleanup, render, screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { afterEach, describe, expect, it, vi } from 'vitest'
import { AddNoteForm } from './AddNoteForm'

async function submitNote(response: Response) {
  const fetchMock = vi.fn().mockResolvedValue(response)
  vi.stubGlobal('fetch', fetchMock)
  const onAdded = vi.fn()
  const user = userEvent.setup()

  render(<AddNoteForm participantId="p1" onAdded={onAdded} />)
  await user.type(screen.getByLabelText('Your name'), 'RN Test')
  await user.type(screen.getByLabelText('Note'), 'Synthetic note')
  await user.click(screen.getByRole('button', { name: 'Add note' }))

  return { fetchMock, onAdded }
}

const noteBox = () => screen.getByLabelText<HTMLTextAreaElement>('Note')

afterEach(() => {
  cleanup()
  vi.unstubAllGlobals()
})

describe('AddNoteForm', () => {
  it('saves the note, clears the text and keeps the author', async () => {
    const { fetchMock, onAdded } = await submitNote(new Response('{}', { status: 201 }))

    await vi.waitFor(() => expect(onAdded).toHaveBeenCalled())
    expect(fetchMock.mock.calls[0][1].body).toBe(JSON.stringify({ author: 'RN Test', text: 'Synthetic note' }))
    expect(noteBox().value).toBe('')
    expect(screen.getByLabelText<HTMLInputElement>('Your name').value).toBe('RN Test')
  })

  it('keeps the text and shows the error when saving fails', async () => {
    const { onAdded } = await submitNote(new Response('{"title":"Server error"}', { status: 500 }))

    expect((await screen.findByRole('alert')).textContent).toBe('Server error')
    expect(noteBox().value).toBe('Synthetic note')
    expect(onAdded).not.toHaveBeenCalled()
  })
})
