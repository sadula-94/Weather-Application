import { BrowserRouter } from 'react-router-dom'
import NavigationBar from './components/NavigationBar'
import AppRoutes from './routes/AppRoutes'
import './App.css'

export default function App() {
  return (
    <BrowserRouter>
      <header>
        <NavigationBar />
      </header>
      <AppRoutes />
    </BrowserRouter>
  )
}
