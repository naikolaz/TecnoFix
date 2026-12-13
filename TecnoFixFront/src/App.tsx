import { Navigate, Route, Routes } from 'react-router-dom'
import Layout from './components/Layout'
import ProtectedRoute from './components/ProtectedRoute'
import HomePage from './pages/HomePage'
import LoginPage from './pages/LoginPage'
import ClientRegistrationPage from './components/ClientRegistrationPage';
import RegisterTechnicianPage from './pages/RegisterTechnicianPage';
import MyOrdersPage from './pages/MyOrdersPage'
import { RegisterOrderPage } from './pages/RegisterOrderPage';
import { DiagnosisOrderPage } from './pages/DiagnosisOrderPage';
import UpdateOrderStatusPage from './pages/UpdateOrderStatusPage'
import RegisterDeliveryPage from './pages/RegisterDeliveryPage'

function App() {
  return (
    <Routes>
      {/* Rutas Públicas */}
      <Route path="/login" element={<LoginPage />} />
      <Route path="/registro" element={<ClientRegistrationPage />} />

      {/* Rutas Autenticadas (Cualquier usuario logueado) */}
      <Route element={<ProtectedRoute />}>
        <Route element={<Layout />}>
          <Route path="/inicio" element={<HomePage />} />
        </Route>
      </Route>

      {/* Rutas para Administrador y Técnico (Registro de Órdenes) */}
      <Route element={<ProtectedRoute allowedRoles={['Administrador', 'Técnico']} />}>
        <Route element={<Layout />}>
          <Route path="/ordenes/nueva" element={<RegisterOrderPage />} />
          <Route path="/ordenes/entrega" element={<RegisterDeliveryPage />} />
        </Route>
      </Route>

      {/* Diagnóstico y presupuesto: exclusivo de Técnico */}
      <Route element={<ProtectedRoute allowedRoles={['Técnico']} />}>
        <Route element={<Layout />}>
          <Route path="/ordenes/diagnostico" element={<DiagnosisOrderPage />} />
          <Route path="/ordenes/estado" element={<UpdateOrderStatusPage />} />
        </Route>
      </Route>

      {/* Rutas Exclusivas de Administrador */}
      <Route element={<ProtectedRoute allowedRoles={['Administrador']} />}>
        <Route element={<Layout />}>
          <Route path="/tecnicos/registrar" element={<RegisterTechnicianPage />} />
        </Route>
      </Route>

      {/* Rutas Exclusivas de Cliente */}
      <Route element={<ProtectedRoute allowedRoles={['Cliente']} />}>
        <Route element={<Layout />}>
          <Route path="/mis-ordenes" element={<MyOrdersPage />} />
        </Route>
      </Route>

      {/* Redirección por defecto */}
      <Route path="*" element={<Navigate to="/inicio" replace />} />
    </Routes>
  )
}

export default App