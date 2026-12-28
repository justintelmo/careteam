// Mirrors the records in src/CareTeam.Api/Models. JSON is camelCase.
// DateOnly arrives as "yyyy-MM-dd", DateTimeOffset as ISO 8601.

export interface Participant {
  id: string
  participantId: string
  firstName: string
  lastName: string
  dateOfBirth: string
}

export interface CareTask {
  id: string
  participantId: string
  title: string
  status: 'open' | 'done'
  dueDate: string | null
  createdAt: string
}

export interface Note {
  id: string
  participantId: string
  author: string
  text: string
  createdAt: string
}

export interface CreateNoteRequest {
  author: string
  text: string
}
