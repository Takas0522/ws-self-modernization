interface PriorityBadgeProps {
  priority: number
  priorityText: string
}

export default function PriorityBadge({ priority, priorityText }: PriorityBadgeProps) {
  const badgeClass = (() => {
    switch (priority) {
      case 0: return 'bg-green-500 text-white'
      case 1: return 'bg-orange-500 text-white'
      case 2: return 'bg-red-500 text-white'
      default: return 'bg-gray-500 text-white'
    }
  })()

  return (
    <span className={`inline-block px-2 py-0.5 rounded text-xs font-semibold ${badgeClass}`}>
      {priorityText}
    </span>
  )
}