import { Navigate, Route, Routes } from 'react-router-dom'
import Layout from './components/Layout'
import RutaProtegida from './components/RutaProtegida'
import InicioPage from './pages/InicioPage'
import LoginPage from './pages/LoginPage'
import RegistroCliente from './components/RegistroCliente';
import RegistrarTecnicoPage from './pages/RegistrarTecnicoPage';
import MyOrdersPage from './pages/MyOrdersPage'
import { RegistrarOrdenPage } from './pages/RegistrarOrderPage';
import { DiagnosticoOrderPage } from './pages/DiagnosticoOrderPage';
import UpdateOrderStatusPage from './pages/UpdateOrderStatusPage'
import RegisterDeliveryPage from './pages/RegisterDeliveryPage'

function App() {
  return (
    <Routes>
      {/* Rutas Públicas */}
      <Route path="/login" element={<LoginPage />} />
      <Route path="/registro" element={<RegistroCliente />} />

      {/* Rutas Autenticadas (Cualquier usuario logueado) */}
      <Route element={<RutaProtegida />}>
        <Route element={<Layout />}>
          <Route path="/inicio" element={<InicioPage />} />
        </Route>
      </Route>

      {/* Rutas para Administrador y Técnico (Registro de Órdenes) */}
      <Route element={<RutaProtegida rolesPermitidos={['Administrador', 'Técnico']} />}>
        <Route element={<Layout />}>
          <Route path="/ordenes/nueva" element={<RegistrarOrdenPage />} />
          {/* ORD-006: Administrador y Técnico pueden registrar la entrega */}
          <Route path="/ordenes/entrega" element={<RegisterDeliveryPage />} />
        </Route>
      </Route>

      {/* Diagnóstico y presupuesto: exclusivo de Técnico */}
      <Route element={<RutaProtegida rolesPermitidos={['Técnico']} />}>
        <Route element={<Layout />}>
          <Route path="/ordenes/diagnostico" element={<DiagnosticoOrderPage />} />
          <Route path="/ordenes/estado" element={<UpdateOrderStatusPage />} />
        </Route>
      </Route>

      {/* Rutas Exclusivas de Administrador */}
      <Route element={<RutaProtegida rolesPermitidos={['Administrador']} />}>
        <Route element={<Layout />}>
          <Route path="/tecnicos/registrar" element={<RegistrarTecnicoPage />} />
        </Route>
      </Route>

      {/* Rutas Exclusivas de Cliente */}
      <Route element={<RutaProtegida rolesPermitidos={['Cliente']} />}>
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