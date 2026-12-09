import './OrderStatusBadge.css'

interface OrderStatusBadgeProps {
  status: string
}

const STATUS_STYLES: Record<string, string> = {
  Recibida: 'received',
  'En diagnóstico': 'in-diagnosis',
  Presupuestada: 'budgeted',
  'En reparación': 'in-repair',
  'Lista para retiro': 'ready-for-pickup',
  Entregada: 'delivered',
  Rechazada: 'rejected',
}

function OrderStatusBadge({ status }: OrderStatusBadgeProps) {
  const style = STATUS_STYLES[status] ?? 'unknown'

  return <span className={`status-badge status-badge--${style}`}>{status}</span>
}

export default OrderStatusBadge
