interface FilterBarProps {
  status: string
  priority: string
  sortField: string
  sortDirection: string
  onStatusChange: (value: string) => void
  onPriorityChange: (value: string) => void
  onSortFieldChange: (value: string) => void
  onSortDirectionChange: (value: string) => void
}

export default function FilterBar({
  status,
  priority,
  sortField,
  sortDirection,
  onStatusChange,
  onPriorityChange,
  onSortFieldChange,
  onSortDirectionChange,
}: FilterBarProps) {
  return (
    <div className="flex flex-wrap gap-4 mb-6 items-end">
      <div>
        <label className="block font-semibold mb-1 text-sm">ステータス</label>
        <select
          value={status}
          onChange={(e) => onStatusChange(e.target.value)}
          className="px-2.5 py-2 border border-gray-300 rounded bg-white"
        >
          <option value="">すべて</option>
          <option value="incomplete">未完了</option>
          <option value="completed">完了済み</option>
        </select>
      </div>
      <div>
        <label className="block font-semibold mb-1 text-sm">優先度</label>
        <select
          value={priority}
          onChange={(e) => onPriorityChange(e.target.value)}
          className="px-2.5 py-2 border border-gray-300 rounded bg-white"
        >
          <option value="">すべて</option>
          <option value="low">低</option>
          <option value="medium">中</option>
          <option value="high">高</option>
        </select>
      </div>
      <div>
        <label className="block font-semibold mb-1 text-sm">ソート項目</label>
        <select
          value={sortField}
          onChange={(e) => onSortFieldChange(e.target.value)}
          className="px-2.5 py-2 border border-gray-300 rounded bg-white"
        >
          <option value="createdAt">作成日時</option>
          <option value="priority">優先度</option>
          <option value="duedate">期限日時</option>
        </select>
      </div>
      <div>
        <label className="block font-semibold mb-1 text-sm">ソート方向</label>
        <select
          value={sortDirection}
          onChange={(e) => onSortDirectionChange(e.target.value)}
          className="px-2.5 py-2 border border-gray-300 rounded bg-white"
        >
          <option value="ASC">昇順</option>
          <option value="DESC">降順</option>
        </select>
      </div>
    </div>
  )
}