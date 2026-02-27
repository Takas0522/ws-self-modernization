import { Routes, Route } from 'react-router-dom'
import Layout from './components/Layout'
import TodoListPage from './pages/TodoListPage'
import TodoDetailPage from './pages/TodoDetailPage'
import TodoFormPage from './pages/TodoFormPage'

function App() {
  return (
    <Routes>
      <Route element={<Layout />}>
        <Route path="/" element={<TodoListPage />} />
        <Route path="/todos/new" element={<TodoFormPage />} />
        <Route path="/todos/:id" element={<TodoDetailPage />} />
        <Route path="/todos/:id/edit" element={<TodoFormPage />} />
      </Route>
    </Routes>
  )
}

export default App