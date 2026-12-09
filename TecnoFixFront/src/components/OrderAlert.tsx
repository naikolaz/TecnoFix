interface OrderAlertProps {
  type: 'success' | 'error'
  message: string
}

function OrderAlert({ type, message }: OrderAlertProps) {
  if (!message) return null

  return (
    <p className={`order-alert order-alert--${type}`} role={type === 'error' ? 'alert' : 'status'}>
      {message}
    </p>
  )
}

export default OrderAlert
