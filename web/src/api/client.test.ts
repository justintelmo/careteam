import { afterEach, describe, expect, it, vi } from 'vitest'
import { ApiError, createNote, getParticipant } from './client'

function respond(status: number, body: unknown) {
  const fetchMock = vi.fn().mockResolvedValue(new Response(JSON.stringify(body), { status }))
  vi.stubGlobal('fetch', fetchMock)
  return fetchMock
}

afterEach(() => {
  vi.unstubAllGlobals()
  vi.unstubAllEnvs()
})

describe('api client', () => {
  it('posts a note as JSON', async () => {
    const fetchMock = respond(201, { id: 'n1' })

    await createNote('p 1', { author: 'RN Test', text: 'Synthetic note' })

    expect(fetchMock).toHaveBeenCalledWith('/api/participants/p%201/notes', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ author: 'RN Test', text: 'Synthetic note' }),
    })
  })

  it('calls the API host set at build time', async () => {
    vi.stubEnv('VITE_API_BASE_URL', 'https://api.example')
    const fetchMock = respond(200, { id: 'p1' })

    await getParticipant('p1')

    expect(fetchMock).toHaveBeenCalledWith('https://api.example/api/participants/p1', undefined)
  })

  it('uses the validation messages from ProblemDetails', async () => {
    respond(400, {
      title: 'One or more validation errors occurred.',
      errors: { Text: ['The Text field is required.'] },
    })

    await expect(createNote('p1', { author: 'a', text: '' })).rejects.toThrow('The Text field is required.')
  })

  it('keeps the status on errors without a JSON body', async () => {
    vi.stubGlobal('fetch', vi.fn().mockResolvedValue(new Response('Bad gateway', { status: 502 })))

    const error = await getParticipant('p1').catch((e: unknown) => e)

    expect(error).toBeInstanceOf(ApiError)
    expect(error).toMatchObject({ status: 502, message: 'Request failed (502)' })
  })
})
