import { useState, useEffect, useCallback } from 'react'
import { Link, useSearchParams } from 'react-router-dom'
import { TodoItem } from '../types/todo'
import { todoApi } from '../api/todoApi'
import FilterBar from '../components/FilterBar'
import TodoTable from '../components/TodoTable'
import EmptyState from '../components/EmptyState'

export default function TodoListPage() {
  const [todos, setTodos] = useState<TodoItem[]>([])
  const [loading, setLoading] = useState(true)
  const [searchParams, setSearchParams] = useSearchParams()

  const status = searchParams.get('status') || ''
  const priority = searchParams.get('priority') || ''
  const sortField = searchParams.get('sortField') || 'createdAt'
  const sortDirection = searchParams.get('sortDirection') || 'DESC'

  const fetchTodos = useCallback(async () => {
    setLoading(true)
    try {
      const params = {
        status: status || undefined,
        priority: priority || undefined,
        sortField: sortField || undefined,
        sortDirection: sortDirection || undefined,
      }
      const data = await todoApi.getAll(params)
      setTodos(data)
    } catch {
      setTodos([])
    } finally {
      setLoading(false)
    }
  }, [status, priority, sortField, sortDirection])

  useEffect(() => {
    fetchTodos()
  }, [fetchTodos])

  const updateParams = (key: string, value: string) => {
    const newParams = new URLSearchParams(searchParams)
    if (value) {
      newParams.set(key, value)
    } else {
      newParams.delete(key)
    }
    setSearchParams(newParams)
  }

  const handleToggle = async (id: number) => {
    try {
      await todoApi.toggleComplete(id)
    } catch { /* silent */ }
    fetchTodos()
  }

  const handleDelete = async (id: number) => {
    try {
      await todoApi.delete(id)
    } catch { /* silent */ }
    fetchTodos()
  }

  return (
    <div>
      <div className="flex justify-between items-center mb-4">
        <h2 className="text-xl font-bold">タスク一覧</h2>
        <Link
          to="/todos/new"
          className="bg-blue-500 hover:bg-blue-700 text-white font-semibold px-4 py-2 rounded"
        >
          新しいタスクを追加
        </Link>
      </div>

      <FilterBar
        status={status}
        priority={priority}
        sortField={sortField}
        sortDirection={sortDirection}
        onStatusChange={(v) => updateParams('status', v)}
        onPriorityChange={(v) => updateParams('priority', v)}
        onSortFieldChange={(v) => updateParams('sortField', v)}
        onSortDirectionChange={(v) => updateParams('sortDirection', v)}
      />

      {loading ? (
        <div className="text-center py-8 text-gray-500">読み込み中...</div>
      ) : todos.length === 0 ? (
        <EmptyState />
      ) : (
        <TodoTable todos={todos} onToggle={handleToggle} onDelete={handleDelete} />
      )}
    </div>
  )
}