interface StatusToggleProps {
  isCompleted: boolean
  onClick: () => void
}

export default function StatusToggle({ isCompleted, onClick }: StatusToggleProps) {
  return (
    <button
      onClick={onClick}
      className={`text-sm px-2 py-1 rounded ${
        isCompleted
          ? 'bg-gray-500 hover:bg-gray-600 text-white'
          : 'bg-green-500 hover:bg-green-700 text-white'
      }`}
    >
      {isCompleted ? '未完了にする' : '完了にする'}
    </button>
  )
}