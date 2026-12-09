import { useEffect, useRef, useState, type FormEvent } from 'react'
import ErrorMessage from '../components/MensajeError'
import OrderAlert from '../components/OrderAlert'
import OrderHistory from '../components/OrderHistory'
import OrderStatusBadge from '../components/OrderStatusBadge'
import Tooltip from '../components/Tooltip'
import { COMMENT_MAX_LENGTH, ORDER_STATUSES, ORDER_STATUS_MESSAGES } from '../config/constantes'
import type { OrderResponseDto } from '../interfaces/Order'
import { getAllOrders, updateOrderStatus } from '../services/orderService'
import { showConfirmationDialog } from '../utils/dialogo'
import { getErrorMessage } from '../utils/errores'
import { formatCurrency, formatDateTime } from '../utils/format'
import './MyOrdersPage.css'
import './UpdateOrderStatusPage.css'

interface FieldErrors {
  newStatus?: string
  comment?: string
}

const SINGLE_COLUMN_QUERY = '(max-width: 800px)'

const getDeviceName = (order: OrderResponseDto): string => `${order.deviceType} · ${order.brandAndModel}`

const validateStatusForm = (newStatus: string, comment: string): FieldErrors => {
  const errors: FieldErrors = {}
  const trimmedComment = comment.trim()

  if (!newStatus) errors.newStatus = ORDER_STATUS_MESSAGES.statusRequired

  if (!trimmedComment) errors.comment = ORDER_STATUS_MESSAGES.commentRequired
  else if (trimmedComment.length > COMMENT_MAX_LENGTH) errors.comment = ORDER_STATUS_MESSAGES.commentMaxLength

  return errors
}

function UpdateOrderStatusPage() {
  const [orders, setOrders] = useState<OrderResponseDto[]>([])
  const [selectedOrderId, setSelectedOrderId] = useState<number | null>(null)
  const [isLoading, setIsLoading] = useState(true)
  const [loadError, setLoadError] = useState('')
  const [newStatus, setNewStatus] = useState('')
  const [comment, setComment] = useState('')
  const [fieldErrors, setFieldErrors] = useState<FieldErrors>({})
  const [isSaving, setIsSaving] = useState(false)
  const [saveError, setSaveError] = useState('')
  const [successMessage, setSuccessMessage] = useState('')
  const [emailWarning, setEmailWarning] = useState('')
  const detailRef = useRef<HTMLElement>(null)

  useEffect(() => {
    let isMounted = true

    const loadOrders = async () => {
      try {
        const loadedOrders = await getAllOrders()
        if (!isMounted) return

        const firstUpdatableOrder = loadedOrders.find((order) => order.nextStatuses.length > 0)
        setOrders(loadedOrders)
        setSelectedOrderId((firstUpdatableOrder ?? loadedOrders[0])?.id ?? null)
      } catch (error) {
        if (isMounted) setLoadError(getErrorMessage(error))
      } finally {
        if (isMounted) setIsLoading(false)
      }
    }

    loadOrders()

    return () => {
      isMounted = false
    }
  }, [])

  const selectedOrder = orders.find((order) => order.id === selectedOrderId) ?? null
  const canUpdateStatus = (selectedOrder?.nextStatuses.length ?? 0) > 0

  const clearMessages = () => {
    setSaveError('')
    setSuccessMessage('')
    setEmailWarning('')
  }

  const resetForm = () => {
    setNewStatus('')
    setComment('')
    setFieldErrors({})
  }

  const handleSelectOrder = (orderId: number) => {
    setSelectedOrderId(orderId)
    resetForm()
    clearMessages()

    if (window.matchMedia(SINGLE_COLUMN_QUERY).matches) {
      detailRef.current?.scrollIntoView({ behavior: 'smooth', block: 'start' })
    }
  }

  const handleSubmit = async (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault()
    if (!selectedOrder) return

    clearMessages()
    const errors = validateStatusForm(newStatus, comment)
    setFieldErrors(errors)
    if (Object.keys(errors).length > 0) return

    const sendsEmail = newStatus === ORDER_STATUSES.readyForPickup
    const emailNotice = sendsEmail ? ' y se enviará un correo al cliente con la bitácora en PDF' : ''
    const isConfirmed = await showConfirmationDialog({
      title: ORDER_STATUS_MESSAGES.confirmTitle,
      message: `La orden N.º ${selectedOrder.id} pasará al estado «${newStatus}»${emailNotice}. Este cambio no se puede deshacer.`,
      confirmButtonText: 'Sí, actualizar',
      cancelButtonText: 'Cancelar',
    })
    if (!isConfirmed) return

    setIsSaving(true)
    try {
      const { order: updatedOrder, emailSent } = await updateOrderStatus(selectedOrder.id, {
        newStatus,
        comment: comment.trim(),
      })
      setOrders((current) => current.map((order) => (order.id === updatedOrder.id ? updatedOrder : order)))
      resetForm()

      const emailResult = emailSent ? ' y se envió el correo al cliente con la bitácora en PDF' : ''
      setSuccessMessage(`Estado actualizado. La orden N.º ${updatedOrder.id} pasó a «${updatedOrder.status}»${emailResult}.`)
      if (sendsEmail && !emailSent) setEmailWarning(ORDER_STATUS_MESSAGES.emailFailed)
    } catch (error) {
      setSaveError(getErrorMessage(error))
      const refreshedOrders = await getAllOrders().catch(() => null)
      if (refreshedOrders) setOrders(refreshedOrders)
    } finally {
      setIsSaving(false)
    }
  }

  if (isLoading) {
    return (
      <section className="status-update">
        <h1>Actualizar estado de órdenes</h1>
        <p className="texto-suave">Cargando órdenes…</p>
      </section>
    )
  }

  return (
    <section className="status-update">
      <h1>Actualizar estado de órdenes</h1>
      <p className="texto-suave">
        Seleccione una orden para consultar su detalle. Solo las órdenes «En reparación» pueden pasar a «Lista para
        retiro».
      </p>

      <OrderAlert type="error" message={loadError} />

      {!loadError && orders.length === 0 && <p className="status-update__empty">{ORDER_STATUS_MESSAGES.noOrders}</p>}

      {orders.length > 0 && (
        <div className="status-update__layout">
          <ul className="status-update__list" aria-label="Listado de órdenes">
            {orders.map((order) => (
              <li key={order.id}>
                <button
                  type="button"
                  className={`order-item ${order.id === selectedOrderId ? 'order-item--selected' : ''}`}
                  aria-current={order.id === selectedOrderId}
                  onClick={() => handleSelectOrder(order.id)}
                >
                  <span className="order-item__header">
                    <strong>Orden N.º {order.id}</strong>
                    <OrderStatusBadge status={order.status} />
                  </span>
                  <span className="order-item__device">{getDeviceName(order)}</span>
                  <span className="order-item__client">Cliente: {order.clientName}</span>
                  <span className="order-item__date">Ingresada el {formatDateTime(order.createdAt)}</span>
                  {order.nextStatuses.length > 0 && (
                    <span className="order-item__updatable">Puede actualizar su estado</span>
                  )}
                </button>
              </li>
            ))}
          </ul>

          {selectedOrder && (
            <article className="order-detail" aria-live="polite" ref={detailRef}>
              <header className="order-detail__header">
                <h2>Orden N.º {selectedOrder.id}</h2>
                <OrderStatusBadge status={selectedOrder.status} />
              </header>

              <dl className="order-detail__data">
                <div>
                  <dt>Cliente</dt>
                  <dd>{selectedOrder.clientName}</dd>
                </div>
                <div>
                  <dt>Correo electrónico</dt>
                  <dd>{selectedOrder.clientEmail}</dd>
                </div>
                <div>
                  <dt>Equipo</dt>
                  <dd>{getDeviceName(selectedOrder)}</dd>
                </div>
                {selectedOrder.serialNumber && (
                  <div>
                    <dt>Número de serie</dt>
                    <dd>{selectedOrder.serialNumber}</dd>
                  </div>
                )}
                <div>
                  <dt>Falla reportada</dt>
                  <dd>{selectedOrder.issueDescription}</dd>
                </div>
                {selectedOrder.accessories && (
                  <div>
                    <dt>Accesorios entregados</dt>
                    <dd>{selectedOrder.accessories}</dd>
                  </div>
                )}
                <div>
                  <dt>Fecha de ingreso</dt>
                  <dd>{formatDateTime(selectedOrder.createdAt)}</dd>
                </div>
              </dl>

              {selectedOrder.budget && (
                <div className="status-update__section">
                  <h3>Presupuesto</h3>
                  <p className="status-update__budget">
                    <strong>Diagnóstico técnico:</strong> {selectedOrder.budget.diagnosis}
                  </p>
                  <p className="status-update__budget">
                    <strong>Total:</strong> {formatCurrency(selectedOrder.budget.totalCost)}
                  </p>
                </div>
              )}

              <div className="status-update__section">
                <h3>Actualizar estado</h3>

                {canUpdateStatus && (
                  <form className="status-form" onSubmit={handleSubmit} noValidate>
                    <p className="texto-suave">Los campos con (*) son obligatorios.</p>

                    <div className="campo">
                      <label htmlFor="new-status">Nuevo estado *</label>
                      <select
                        id="new-status"
                        className={`status-form__control ${fieldErrors.newStatus ? 'status-form__control--error' : ''}`}
                        value={newStatus}
                        onChange={(event) => setNewStatus(event.target.value)}
                        aria-invalid={Boolean(fieldErrors.newStatus)}
                        aria-describedby={fieldErrors.newStatus ? 'new-status-error' : undefined}
                      >
                        <option value="">Seleccione el nuevo estado</option>
                        {selectedOrder.nextStatuses.map((status) => (
                          <option key={status} value={status}>
                            {status}
                          </option>
                        ))}
                      </select>
                      <ErrorMessage id="new-status-error" message={fieldErrors.newStatus} />
                    </div>

                    <div className="campo">
                      <div className="campo__encabezado">
                        <label htmlFor="progress-comment">Comentario del avance *</label>
                        <Tooltip texto={ORDER_STATUS_MESSAGES.commentHelp} />
                      </div>
                      <textarea
                        id="progress-comment"
                        className={`status-form__control ${fieldErrors.comment ? 'status-form__control--error' : ''}`}
                        rows={4}
                        maxLength={COMMENT_MAX_LENGTH}
                        placeholder="Describa el avance con palabras que el cliente pueda entender."
                        value={comment}
                        onChange={(event) => setComment(event.target.value)}
                        aria-invalid={Boolean(fieldErrors.comment)}
                        aria-describedby={fieldErrors.comment ? 'progress-comment-error' : undefined}
                      />
                      <span className="status-form__counter">
                        {comment.length}/{COMMENT_MAX_LENGTH}
                      </span>
                      <ErrorMessage id="progress-comment-error" message={fieldErrors.comment} />
                    </div>

                    <div className="order-detail__actions">
                      <button type="submit" className="boton boton--primario" disabled={isSaving}>
                        {isSaving ? 'Actualizando…' : 'Actualizar estado'}
                      </button>
                    </div>
                  </form>
                )}

                {!canUpdateStatus && !successMessage && (
                  <p className="status-update__read-only">
                    {selectedOrder.status === ORDER_STATUSES.delivered
                      ? ORDER_STATUS_MESSAGES.delivered
                      : ORDER_STATUS_MESSAGES.readOnly}
                  </p>
                )}

                <OrderAlert type="error" message={saveError} />
                <OrderAlert type="success" message={successMessage} />
                <OrderAlert type="error" message={emailWarning} />
              </div>

              <div className="status-update__section">
                <h3>Bitácora de la orden</h3>
                <OrderHistory entries={selectedOrder.history} />
              </div>
            </article>
          )}
        </div>
      )}
    </section>
  )
}

export default UpdateOrderStatusPage
