import type { CareTask } from '../api/types'
import { formatDate } from '../format'

export function TaskList({ tasks }: { tasks: CareTask[] }) {
  if (tasks.length === 0) return <p className="muted">No open tasks.</p>

  return (
    <ul>
      {tasks.map((task) => (
        <li key={task.id}>
          {task.title}
          {task.dueDate && <span className="muted"> (due {formatDate(task.dueDate)})</span>}
        </li>
      ))}
    </ul>
  )
}
