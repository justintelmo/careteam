import type { CareTask, CreateNoteRequest, Note, Participant } from './types'

export class ApiError extends Error {
  readonly status: number

  constructor(status: number, message: string) {
    super(message)
    this.name = 'ApiError'
    this.status = status
  }
}

// The parts of ASP.NET Core's ProblemDetails body that we show.
interface ProblemDetails {
  title?: string
  errors?: Record<string, string[]>
}

async function request<T>(path: string, init?: RequestInit): Promise<T> {
  // Empty locally (Vite proxies /api). The deploy workflow sets it to the API's URL.
  const baseUrl = import.meta.env.VITE_API_BASE_URL ?? ''
  const response = await fetch(`${baseUrl}/api/participants${path}`, init)
  if (!response.ok) {
    const problem: ProblemDetails | null = await response.json().catch(() => null)
    const message = problem?.errors
      ? Object.values(problem.errors).flat().join(' ')
      : (problem?.title ?? `Request failed (${response.status})`)
    throw new ApiError(response.status, message)
  }
  return (await response.json()) as T
}

const path = (participantId: string) => `/${encodeURIComponent(participantId)}`

export const listParticipants = () => request<Participant[]>('')

export const getParticipant = (participantId: string) => request<Participant>(path(participantId))

export const listOpenTasks = (participantId: string) =>
  request<CareTask[]>(`${path(participantId)}/tasks?status=open`)

export const listNotes = (participantId: string) => request<Note[]>(`${path(participantId)}/notes`)

export const createNote = (participantId: string, note: CreateNoteRequest) =>
  request<Note>(`${path(participantId)}/notes`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(note),
  })
