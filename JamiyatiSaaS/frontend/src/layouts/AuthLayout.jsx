import { Outlet, Navigate } from 'react-router-dom'
import { useAuth } from '../contexts/AuthContext'

export default function AuthLayout() {
  const { user } = useAuth()
  if (user) return <Navigate to="/" />
  return (
    <div style={{ minHeight: '100vh', display: 'flex', alignItems: 'center', justifyContent: 'center', background: '#f0f2f5' }}>
      <Outlet />
    </div>
  )
}
