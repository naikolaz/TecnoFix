import { Navigate, Outlet, useLocation } from 'react-router-dom'
import { useAuth } from '../context/useAuth'
import type { Role } from '../interfaces/auth'

interface ProtectedRouteProps {
  allowedRoles?: Role[]
}

const normalizeText = (text: string = '') =>
  text
    .toLowerCase()
    .normalize('NFD')
    .replace(/[\u0300-\u036f]/g, '')

function ProtectedRoute({ allowedRoles }: ProtectedRouteProps) {
  const { isAuthenticated, user } = useAuth()
  const location = useLocation()

  if (!isAuthenticated || !user) {
    return <Navigate to="/login" replace state={{ desde: location.pathname }} />
  }

  if (allowedRoles && allowedRoles.length > 0) {
    const userRoleNormalized = normalizeText(user.role)

    const hasPermission = allowedRoles.some(
      (role) => normalizeText(role) === userRoleNormalized
    )

    if (!hasPermission) {
      return <Navigate to="/inicio" replace />
    }
  }

  return <Outlet />
}

export default ProtectedRoute
