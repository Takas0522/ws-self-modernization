import { Link } from 'react-router-dom'

export default function Header() {
  return (
    <header className="border-b-2 border-blue-500 py-4 mb-6">
      <h1 className="text-2xl font-bold">
        <Link to="/" className="text-blue-500 hover:underline">
          Todo アプリケーション
        </Link>
      </h1>
    </header>
  )
}