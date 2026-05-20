import { Routes, Route, Navigate } from 'react-router-dom'
import { useAuth } from './contexts/AuthContext'
import MainLayout from './layouts/MainLayout'
import AuthLayout from './layouts/AuthLayout'
import LoginPage from './pages/auth/LoginPage'
import RegisterPage from './pages/auth/RegisterPage'
import DashboardPage from './pages/DashboardPage'
import AssociationsList from './pages/associations/AssociationsList'
import AssociationDetail from './pages/associations/AssociationDetail'
import DonationsList from './pages/donations/DonationsList'
import DonationDetail from './pages/donations/DonationDetail'
import DonorsList from './pages/donors/DonorsList'
import DriversList from './pages/drivers/DriversList'
import SupervisorsList from './pages/supervisors/SupervisorsList'
import NotificationsPage from './pages/notifications/NotificationsPage'
import ReportsPage from './pages/reports/ReportsPage'

function PrivateRoute({ children }) {
  const { user, loading } = useAuth()
  if (loading) return null
  return user ? children : <Navigate to="/login" />
}

function App() {
  return (
    <Routes>
      <Route element={<AuthLayout />}>
        <Route path="/login" element={<LoginPage />} />
        <Route path="/register" element={<RegisterPage />} />
      </Route>
      <Route element={<PrivateRoute><MainLayout /></PrivateRoute>}>
        <Route path="/" element={<DashboardPage />} />
        <Route path="/associations" element={<AssociationsList />} />
        <Route path="/associations/:id" element={<AssociationDetail />} />
        <Route path="/donations" element={<DonationsList />} />
        <Route path="/donations/:id" element={<DonationDetail />} />
        <Route path="/donors" element={<DonorsList />} />
        <Route path="/drivers" element={<DriversList />} />
        <Route path="/supervisors" element={<SupervisorsList />} />
        <Route path="/notifications" element={<NotificationsPage />} />
        <Route path="/reports" element={<ReportsPage />} />
      </Route>
    </Routes>
  )
}

export default App
