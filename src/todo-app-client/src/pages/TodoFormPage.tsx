import { useState, useEffect } from 'react'
import { useParams, useNavigate } from 'react-router-dom'
import { TodoItem, CreateTodoDto, UpdateTodoDto } from '../types/todo'
import { todoApi } from '../api/todoApi'
import TodoForm from '../components/TodoForm'

export default function TodoFormPage() {
  const { id } = useParams<{ id: string }>()
  const navigate = useNavigate()
  const isEdit = !!id
  const [initialData, setInitialData] = useState<TodoItem | undefined>(undefined)
  const [loading, setLoading] = useState(isEdit)

  useEffect(() => {
    if (isEdit && id) {
      const fetchTodo = async () => {
        try {
          const data = await todoApi.getById(Number(id))
          setInitialData(data)
        } catch {
          navigate('/')
        } finally {
          setLoading(false)
        }
      }
      fetchTodo()
    }
  }, [id, isEdit, navigate])

  const handleSubmit = async (data: CreateTodoDto | UpdateTodoDto) => {
    if (isEdit && id) {
      await todoApi.update(Number(id), data as UpdateTodoDto)
    } else {
      await todoApi.create(data as CreateTodoDto)
    }
    navigate('/')
  }

  const handleCancel = () => {
    if (isEdit && id) {
      navigate(`/todos/${id}`)
    } else {
      navigate('/')
    }
  }

  if (loading) {
    return <div className="text-center py-8 text-gray-500">読み込み中...</div>
  }

  return (
    <div>
      <h2 className="text-xl font-bold mb-4">
        {isEdit ? 'タスクを編集' : '新しいタスクを追加'}
      </h2>
      <TodoForm
        initialData={initialData}
        onSubmit={handleSubmit}
        onCancel={handleCancel}
        isEdit={isEdit}
      />
    </div>
  )
}