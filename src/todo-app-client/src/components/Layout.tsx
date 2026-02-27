import { Outlet } from 'react-router-dom'
import Header from './Header'
import Footer from './Footer'

export default function Layout() {
  return (
    <div className="min-h-screen bg-gray-50 text-gray-700">
      <div className="max-w-4xl mx-auto px-4">
        <Header />
        <main className="py-4">
          <Outlet />
        </main>
        <Footer />
      </div>
    </div>
  )
}