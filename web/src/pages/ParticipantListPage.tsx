import { Link } from 'react-router'
import { listParticipants } from '../api/client'
import { formatDate } from '../format'
import { useLoad } from '../hooks/useLoad'

export function ParticipantListPage() {
  const { data: participants, error } = useLoad(listParticipants)

  if (error) return <p role="alert">{error}</p>
  if (!participants) return <p>Loading…</p>

  return (
    <>
      <h1>Participants</h1>
      <ul>
        {participants.map((p) => (
          <li key={p.id}>
            <Link to={`/participants/${p.id}`}>
              {p.lastName}, {p.firstName}
            </Link>
            <span className="muted"> born {formatDate(p.dateOfBirth)}</span>
          </li>
        ))}
      </ul>
    </>
  )
}
