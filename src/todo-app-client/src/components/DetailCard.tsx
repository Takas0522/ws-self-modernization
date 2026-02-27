import { TodoItem } from '../types/todo'
import PriorityBadge from './PriorityBadge'

interface DetailCardProps {
  todo: TodoItem
}

function formatDateTime(dateStr: string | null): string {
  if (!dateStr) return '-'
  const date = new Date(dateStr)
  const y = date.getFullYear()
  const m = String(date.getMonth() + 1).padStart(2, '0')
  const d = String(date.getDate()).padStart(2, '0')
  const hh = String(date.getHours()).padStart(2, '0')
  const mm = String(date.getMinutes()).padStart(2, '0')
  return `${y}/${m}/${d} ${hh}:${mm}`
}

export default function DetailCard({ todo }: DetailCardProps) {
  return (
    <div className="bg-white border border-gray-300 rounded-lg p-6 shadow-sm">
      <h2 className="text-xl font-bold mb-4">
        {todo.isCompleted ? (
          <span className="line-through text-gray-400">{todo.title}</span>
        ) : (
          todo.title
        )}
      </h2>
      <dl className="grid grid-cols-1 gap-3">
        <div>
          <dt className="font-semibold text-sm text-gray-500">説明</dt>
          <dd className="mt-1 whitespace-pre-wrap">{todo.description || '（なし）'}</dd>
        </div>
        <div>
          <dt className="font-semibold text-sm text-gray-500">作成日時</dt>
          <dd className="mt-1">{formatDateTime(todo.createdAt)}</dd>
        </div>
        <div>
          <dt className="font-semibold text-sm text-gray-500">期限日時</dt>
          <dd className="mt-1">{formatDateTime(todo.dueDate)}</dd>
        </div>
        <div>
          <dt className="font-semibold text-sm text-gray-500">優先度</dt>
          <dd className="mt-1">
            <PriorityBadge priority={todo.priority} priorityText={todo.priorityText} />
          </dd>
        </div>
        <div>
          <dt className="font-semibold text-sm text-gray-500">状態</dt>
          <dd className="mt-1">
            {todo.isCompleted ? (
              <span className="text-green-600 font-semibold">完了</span>
            ) : (
              <span className="text-yellow-600 font-semibold">未完了</span>
            )}
          </dd>
        </div>
      </dl>
    </div>
  )
}