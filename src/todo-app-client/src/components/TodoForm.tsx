import { useState, useEffect, FormEvent } from 'react'
import { TodoItem, CreateTodoDto, UpdateTodoDto } from '../types/todo'

interface TodoFormProps {
  initialData?: TodoItem
  onSubmit: (data: CreateTodoDto | UpdateTodoDto) => Promise<void>
  onCancel: () => void
  isEdit: boolean
}

export default function TodoForm({ initialData, onSubmit, onCancel, isEdit }: TodoFormProps) {
  const [title, setTitle] = useState('')
  const [description, setDescription] = useState('')
  const [dueDate, setDueDate] = useState('')
  const [priority, setPriority] = useState(1)
  const [errors, setErrors] = useState<Record<string, string>>({})
  const [isSubmitting, setIsSubmitting] = useState(false)

  useEffect(() => {
    if (initialData) {
      setTitle(initialData.title)
      setDescription(initialData.description || '')
      if (initialData.dueDate) {
        const date = new Date(initialData.dueDate)
        const y = date.getFullYear()
        const m = String(date.getMonth() + 1).padStart(2, '0')
        const d = String(date.getDate()).padStart(2, '0')
        const hh = String(date.getHours()).padStart(2, '0')
        const mm = String(date.getMinutes()).padStart(2, '0')
        setDueDate(`${y}-${m}-${d}T${hh}:${mm}`)
      }
      setPriority(initialData.priority)
    }
  }, [initialData])

  const handleSubmit = async (e: FormEvent) => {
    e.preventDefault()
    setErrors({})

    const trimmedTitle = title.trim()
    if (!trimmedTitle) {
      setErrors({ title: 'タイトルは必須です。' })
      return
    }

    setIsSubmitting(true)
    try {
      const data: CreateTodoDto | UpdateTodoDto = {
        title: trimmedTitle,
        description: description.trim() || undefined,
        dueDate: dueDate || undefined,
        priority,
      }
      await onSubmit(data)
    } catch (err) {
      if (err && typeof err === 'object' && 'errors' in err) {
        const apiError = err as { errors: Record<string, string[]> }
        const fieldErrors: Record<string, string> = {}
        for (const [key, messages] of Object.entries(apiError.errors)) {
          fieldErrors[key.toLowerCase()] = messages[0]
        }
        setErrors(fieldErrors)
      } else {
        setErrors({ general: '保存に失敗しました。' })
      }
    } finally {
      setIsSubmitting(false)
    }
  }

  return (
    <form onSubmit={handleSubmit} className="space-y-4">
      {errors.general && (
        <div className="bg-red-100 text-red-700 border border-red-300 p-3 rounded">
          {errors.general}
        </div>
      )}

      <div>
        <label htmlFor="title" className="block font-semibold mb-1">
          タイトル <span className="text-red-500">*</span>
        </label>
        <input
          type="text"
          id="title"
          value={title}
          onChange={(e) => setTitle(e.target.value)}
          className="w-full px-2.5 py-2 border border-gray-300 rounded focus:outline-none focus:ring-2 focus:ring-blue-500"
          placeholder="タスクのタイトルを入力"
        />
        {errors.title && <span className="text-red-500 text-sm">{errors.title}</span>}
      </div>

      <div>
        <label htmlFor="description" className="block font-semibold mb-1">説明</label>
        <textarea
          id="description"
          value={description}
          onChange={(e) => setDescription(e.target.value)}
          rows={4}
          className="w-full px-2.5 py-2 border border-gray-300 rounded focus:outline-none focus:ring-2 focus:ring-blue-500"
          placeholder="タスクの説明を入力（任意）"
        />
      </div>

      <div>
        <label htmlFor="dueDate" className="block font-semibold mb-1">期限日時</label>
        <input
          type="datetime-local"
          id="dueDate"
          value={dueDate}
          onChange={(e) => setDueDate(e.target.value)}
          className="w-full px-2.5 py-2 border border-gray-300 rounded focus:outline-none focus:ring-2 focus:ring-blue-500"
        />
      </div>

      <div>
        <label htmlFor="priority" className="block font-semibold mb-1">優先度</label>
        <select
          id="priority"
          value={priority}
          onChange={(e) => setPriority(Number(e.target.value))}
          className="w-full px-2.5 py-2 border border-gray-300 rounded focus:outline-none focus:ring-2 focus:ring-blue-500 bg-white"
        >
          <option value={0}>低</option>
          <option value={1}>中</option>
          <option value={2}>高</option>
        </select>
      </div>

      <div className="flex gap-3 pt-2">
        <button
          type="submit"
          disabled={isSubmitting}
          className="bg-blue-500 hover:bg-blue-700 text-white font-semibold px-4 py-2 rounded disabled:opacity-50"
        >
          {isSubmitting ? '保存中...' : isEdit ? '更新' : '作成'}
        </button>
        <button
          type="button"
          onClick={onCancel}
          className="bg-gray-500 hover:bg-gray-600 text-white font-semibold px-4 py-2 rounded"
        >
          キャンセル
        </button>
      </div>
    </form>
  )
}