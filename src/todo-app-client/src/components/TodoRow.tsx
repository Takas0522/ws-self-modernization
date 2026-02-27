import { Link } from 'react-router-dom'
import { TodoItem } from '../types/todo'
import PriorityBadge from './PriorityBadge'
import StatusToggle from './StatusToggle'
import DeleteButton from './DeleteButton'

interface TodoRowProps {
  todo: TodoItem
  onToggle: (id: number) => void
  onDelete: (id: number) => void
}

function formatDate(dateStr: string | null): string {
  if (!dateStr) return '-'
  const date = new Date(dateStr)
  const y = date.getFullYear()
  const m = String(date.getMonth() + 1).padStart(2, '0')
  const d = String(date.getDate()).padStart(2, '0')
  return `${y}/${m}/${d}`
}

export default function TodoRow({ todo, onToggle, onDelete }: TodoRowProps) {
  return (
    <tr className={todo.isCompleted ? 'bg-gray-50' : ''}>
      <td className="border border-gray-300 px-3 py-2.5">
        <Link to={`/todos/${todo.id}`} className="text-blue-500 hover:underline">
          {todo.isCompleted ? (
            <span className="line-through text-gray-400">{todo.title}</span>
          ) : (
            todo.title
          )}
        </Link>
      </td>
      <td className="border border-gray-300 px-3 py-2.5">
        {formatDate(todo.dueDate)}
      </td>
      <td className="border border-gray-300 px-3 py-2.5 text-center">
        <PriorityBadge priority={todo.priority} priorityText={todo.priorityText} />
      </td>
      <td className="border border-gray-300 px-3 py-2.5 text-center">
        <StatusToggle isCompleted={todo.isCompleted} onClick={() => onToggle(todo.id)} />
      </td>
      <td className="border border-gray-300 px-3 py-2.5 text-center">
        <DeleteButton onClick={() => onDelete(todo.id)} />
      </td>
    </tr>
  )
}