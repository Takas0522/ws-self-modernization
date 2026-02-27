import { TodoItem } from '../types/todo'
import TodoRow from './TodoRow'

interface TodoTableProps {
  todos: TodoItem[]
  onToggle: (id: number) => void
  onDelete: (id: number) => void
}

export default function TodoTable({ todos, onToggle, onDelete }: TodoTableProps) {
  return (
    <div className="overflow-x-auto">
      <table className="w-full border-collapse">
        <thead>
          <tr>
            <th className="bg-gray-100 font-semibold border border-gray-300 px-3 py-2.5 text-left">タイトル</th>
            <th className="bg-gray-100 font-semibold border border-gray-300 px-3 py-2.5 text-left">期限</th>
            <th className="bg-gray-100 font-semibold border border-gray-300 px-3 py-2.5 text-center">優先度</th>
            <th className="bg-gray-100 font-semibold border border-gray-300 px-3 py-2.5 text-center">状態</th>
            <th className="bg-gray-100 font-semibold border border-gray-300 px-3 py-2.5 text-center">操作</th>
          </tr>
        </thead>
        <tbody>
          {todos.map((todo) => (
            <TodoRow key={todo.id} todo={todo} onToggle={onToggle} onDelete={onDelete} />
          ))}
        </tbody>
      </table>
    </div>
  )
}