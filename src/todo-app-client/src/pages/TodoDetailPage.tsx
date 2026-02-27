import { useState, useEffect } from 'react'
import { useParams, useNavigate, Link } from 'react-router-dom'
import { TodoItem } from '../types/todo'
import { todoApi } from '../api/todoApi'
import DetailCard from '../components/DetailCard'

export default function TodoDetailPage() {
  const { id } = useParams<{ id: string }>()
  const navigate = useNavigate()
  const [todo, setTodo] = useState<TodoItem | null>(null)
  const [loading, setLoading] = useState(true)

  useEffect(() => {
    const fetchTodo = async () => {
      if (!id) {
        navigate('/')
        return
      }
      try {
        const data = await todoApi.getById(Number(id))
        setTodo(data)
      } catch {
        navigate('/')
      } finally {
        setLoading(false)
      }
    }
    fetchTodo()
  }, [id, navigate])

  const handleToggle = async () => {
    if (!todo) return
    try {
      const updated = await todoApi.toggleComplete(todo.id)
      setTodo(updated)
    } catch { /* silent */ }
  }

  const handleDelete = async () => {
    if (!todo) return
    if (window.confirm('本当に削除しますか？')) {
      try {
        await todoApi.delete(todo.id)
        navigate('/')
      } catch { /* silent */ }
    }
  }

  if (loading) {
    return <div className="text-center py-8 text-gray-500">読み込み中...</div>
  }

  if (!todo) {
    return null
  }

  return (
    <div>
      <div className="mb-4">
        <Link to="/" className="text-blue-500 hover:underline">
          ← 一覧に戻る
        </Link>
      </div>

      <DetailCard todo={todo} />

      <div className="flex gap-3 mt-6">
        <Link
          to={`/todos/${todo.id}/edit`}
          className="bg-blue-500 hover:bg-blue-700 text-white font-semibold px-4 py-2 rounded"
        >
          編集
        </Link>
        <button
          onClick={handleToggle}
          className={`font-semibold px-4 py-2 rounded text-white ${
            todo.isCompleted
              ? 'bg-gray-500 hover:bg-gray-600'
              : 'bg-green-500 hover:bg-green-700'
          }`}
        >
          {todo.isCompleted ? '未完了にする' : '完了にする'}
        </button>
        <button
          onClick={handleDelete}
          className="bg-red-500 hover:bg-red-700 text-white font-semibold px-4 py-2 rounded"
        >
          削除
        </button>
      </div>
    </div>
  )
}