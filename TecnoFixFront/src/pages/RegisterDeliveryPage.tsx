import { useEffect, useRef, useState, type FormEvent } from 'react'
import FormField from '../components/CampoFormulario'
import ErrorMessage from '../components/MensajeError'
import OrderAlert from '../components/OrderAlert'
import OrderHistory from '../components/OrderHistory'
import OrderStatusBadge from '../components/OrderStatusBadge'
import Tooltip from '../components/Tooltip'
import {
  DELIVERABLE_STATUSES,
  DELIVERY_MESSAGES,
  OBSERVATIONS_MAX_LENGTH,
  PICKED_UP_BY_MAX_LENGTH,
  REJECTED_STATUS,
} from '../config/constantes'
import type { OrderResponseDto } from '../interfaces/Order'
import { getAllOrders, registerDelivery } from '../services/orderService'
import { showConfirmationDialog } from '../utils/dialogo'
import { getErrorMessage } from '../utils/errores'
import { formatCurrency, formatDateTime } from '../utils/format'
import './MyOrdersPage.css'
import './UpdateOrderStatusPage.css'

interface FieldErrors {
  pickedUpBy?: string
  observations?: string
}

const SINGLE_COLUMN_QUERY = '(max-width: 800px)'

//Solo letras, tildes, ñ y espacios
const NAME_REGEX = /^[a-zA-ZáéíóúÁÉÍÓÚñÑüÜ ]+$/

const getDeviceName = (order: OrderResponseDto): string => `${order.deviceType} · ${order.brandAndModel}`

const isDeliverable = (order: OrderResponseDto): boolean => DELIVERABLE_STATUSES.includes(order.status)

// Pide todas las órdenes al backend y deja solo las que se pueden entregar
const loadDeliverableOrders = async (): Promise<OrderResponseDto[]> => {
  const allOrders = await getAllOrders()
  return allOrders.filter(isDeliverable)
}

// Validaciones de la tarjeta ORD-006
const validateDeliveryForm = (pickedUpBy: string, observations: string): FieldErrors => {
  const errors: FieldErrors = {}
  const trimmedName = pickedUpBy.trim()

  if (!trimmedName) errors.pickedUpBy = DELIVERY_MESSAGES.pickedUpByRequired
  else if (!NAME_REGEX.test(trimmedName)) errors.pickedUpBy = DELIVERY_MESSAGES.pickedUpByInvalid
  else if (trimmedName.length > PICKED_UP_BY_MAX_LENGTH) errors.pickedUpBy = DELIVERY_MESSAGES.pickedUpByMaxLength

  if (observations.trim().length > OBSERVATIONS_MAX_LENGTH) {
    errors.observations = DELIVERY_MESSAGES.observationsMaxLength
  }

  return errors
}

function RegisterDeliveryPage() {
  const [orders, setOrders] = useState<OrderResponseDto[]>([])
  const [selectedOrderId, setSelectedOrderId] = useState<number | null>(null)
  const [isLoading, setIsLoading] = useState(true)
  const [loadError, setLoadError] = useState('')
  const [pickedUpBy, setPickedUpBy] = useState('')
  const [observations, setObservations] = useState('')
  const [fieldErrors, setFieldErrors] = useState<FieldErrors>({})
  const [isSaving, setIsSaving] = useState(false)
  const [saveError, setSaveError] = useState('')
  const [successMessage, setSuccessMessage] = useState('')
  const detailRef = useRef<HTMLElement>(null)

  // Carga inicial del listado de órdenes entregables
  useEffect(() => {
    let isMounted = true

    const loadOrders = async () => {
      try {
        const deliverableOrders = await loadDeliverableOrders()
        if (!isMounted) return

        setOrders(deliverableOrders)
        setSelectedOrderId(deliverableOrders[0]?.id ?? null)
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

  const clearMessages = () => {
    setSaveError('')
    setSuccessMessage('')
  }

  const resetForm = () => {
    setPickedUpBy('')
    setObservations('')
    setFieldErrors({})
  }

  const handleSelectOrder = (orderId: number) => {
    // La orden recién entregada se mantiene visible hasta que se elige otra; ahí sale del listado
    setOrders((current) => current.filter(isDeliverable))
    setSelectedOrderId(orderId)
    resetForm()
    clearMessages()

    if (window.matchMedia(SINGLE_COLUMN_QUERY).matches) {
      detailRef.current?.scrollIntoView({ behavior: 'smooth', block: 'start' })
    }
  }

  // Valida, pide confirmación y llama a registerDelivery
  const handleSubmit = async (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault()
    if (!selectedOrder) return

    clearMessages()
    const errors = validateDeliveryForm(pickedUpBy, observations)
    setFieldErrors(errors)
    if (Object.keys(errors).length > 0) return

    const trimmedName = pickedUpBy.trim()
    const isConfirmed = await showConfirmationDialog({
      title: DELIVERY_MESSAGES.confirmTitle,
      message: `La orden N.º ${selectedOrder.id} pasará al estado «Entregada» y quedará registrado que el equipo lo retiró ${trimmedName}. Este cambio no se puede deshacer.`,
      confirmButtonText: 'Sí, registrar',
      cancelButtonText: 'Cancelar',
    })
    if (!isConfirmed) return

    setIsSaving(true)
    try {
      const deliveredOrder = await registerDelivery(selectedOrder.id, {
        pickedUpBy: trimmedName,
        observations: observations.trim() || undefined,
      })

      // La orden queda seleccionada, ya «Entregada», para mostrar el mensaje y la bitácora actualizada.
      // Se oculta el formulario y sale del listado al elegir otra orden
      setOrders((current) =>
        current
          .filter((order) => isDeliverable(order) || order.id === deliveredOrder.id)
          .map((order) => (order.id === deliveredOrder.id ? deliveredOrder : order)),
      )
      resetForm()
      setSuccessMessage(
        `Entrega registrada. La orden N.º ${deliveredOrder.id} pasó a «${deliveredOrder.status}» y el equipo lo retiró ${trimmedName}.`,
      )
    } catch (error) {
      setSaveError(getErrorMessage(error))

      // Si otro usuario ya entregó la orden, se recargan los datos para no mostrar información vieja.
      // La orden seleccionada se mantiene en el listado para que el error se vea en su cuadro
      const refreshedOrders = await getAllOrders().catch(() => null)
      if (refreshedOrders) {
        setOrders(refreshedOrders.filter((order) => isDeliverable(order) || order.id === selectedOrder.id))
      }
    } finally {
      setIsSaving(false)
    }
  }

  if (isLoading) {
    return (
      <section className="status-update">
        <h1>Registrar entrega del equipo</h1>
        <p className="texto-suave">Cargando órdenes…</p>
      </section>
    )
  }

  return (
    <section className="status-update">
      <h1>Registrar entrega del equipo</h1>
      <p className="texto-suave">
        Seleccione una orden para registrar la entrega. Solo se muestran las órdenes en estado «Lista para retiro» o
        «Rechazada».
      </p>

      <OrderAlert type="error" message={loadError} />

      {!loadError && orders.length === 0 && <p className="status-update__empty">{DELIVERY_MESSAGES.noOrders}</p>}

      {orders.length > 0 && (
        <div className="status-update__layout">
          <ul className="status-update__list" aria-label="Listado de órdenes listas para retiro">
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

              {selectedOrder.status === REJECTED_STATUS && (
                <p className="status-update__read-only">{DELIVERY_MESSAGES.rejectedNotice}</p>
              )}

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
                {/* Se muestran los accesorios para que el técnico los devuelva junto al equipo */}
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
                <h3>Registrar entrega</h3>

                {isDeliverable(selectedOrder) && (
                  <form className="status-form" onSubmit={handleSubmit} noValidate>
                    <p className="texto-suave">Los campos con (*) son obligatorios.</p>

                    {/* CampoFormulario es el componente común del proyecto: dibuja el recuadro y el error */}
                    <FormField
                      id="picked-up-by"
                      type="text"
                      label="Nombre de quien retira el equipo *"
                      helpText={DELIVERY_MESSAGES.pickedUpByHelp}
                      error={fieldErrors.pickedUpBy}
                      autoComplete="off"
                      maxLength={PICKED_UP_BY_MAX_LENGTH}
                      value={pickedUpBy}
                      onChange={(event) => setPickedUpBy(event.target.value)}
                    />

                    <div className="campo">
                      <div className="campo__encabezado">
                        <label htmlFor="delivery-observations">Observaciones</label>
                        <Tooltip texto={DELIVERY_MESSAGES.observationsHelp} />
                      </div>
                      <textarea
                        id="delivery-observations"
                        className={`status-form__control ${fieldErrors.observations ? 'status-form__control--error' : ''}`}
                        rows={4}
                        maxLength={OBSERVATIONS_MAX_LENGTH}
                        placeholder="Por ejemplo: retira su hermano con autorización del cliente."
                        value={observations}
                        onChange={(event) => setObservations(event.target.value)}
                        aria-invalid={Boolean(fieldErrors.observations)}
                        aria-describedby={fieldErrors.observations ? 'delivery-observations-error' : undefined}
                      />
                      <span className="status-form__counter">
                        {observations.length}/{OBSERVATIONS_MAX_LENGTH}
                      </span>
                      <ErrorMessage id="delivery-observations-error" message={fieldErrors.observations} />
                    </div>

                    <div className="order-detail__actions">
                      <button type="submit" className="boton boton--primario" disabled={isSaving}>
                        {isSaving ? 'Registrando…' : 'Registrar entrega'}
                      </button>
                    </div>
                  </form>
                )}

                {/* Igual que en ORD-004: el resultado se muestra dentro del cuadro de la orden */}
                <OrderAlert type="error" message={saveError} />
                <OrderAlert type="success" message={successMessage} />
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

export default RegisterDeliveryPage
