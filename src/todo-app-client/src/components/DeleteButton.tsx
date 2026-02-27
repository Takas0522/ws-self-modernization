interface DeleteButtonProps {
  onClick: () => void
  confirmMessage?: string
}

export default function DeleteButton({
  onClick,
  confirmMessage = 'このタスクを削除してもよろしいですか？',
}: DeleteButtonProps) {
  const handleClick = () => {
    if (window.confirm(confirmMessage)) {
      onClick()
    }
  }

  return (
    <button
      onClick={handleClick}
      className="text-sm px-2 py-1 rounded bg-red-500 hover:bg-red-700 text-white"
    >
      削除
    </button>
  )
}