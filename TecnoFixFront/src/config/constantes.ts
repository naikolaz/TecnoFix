export const SESSION_STORAGE_KEY = 'tecnofix_sesion';
export const CLAVE_SESION = SESSION_STORAGE_KEY;

export const LOGIN_MESSAGES = {
  emptyEmail: 'Debe completar el campo Correo electrónico',
  invalidEmail: 'El correo electrónico no tiene un formato válido',
  emptyPassword: 'Debe completar el campo Contraseña',
  invalidCredentials: 'Correo electrónico o contraseña incorrectos',
  networkError: 'No fue posible conectar con el servidor. Intente nuevamente.',
} as const;

export const MENSAJES_LOGIN = {
  emailVacio: LOGIN_MESSAGES.emptyEmail,
  emailInvalido: LOGIN_MESSAGES.invalidEmail,
  passwordVacia: LOGIN_MESSAGES.emptyPassword,
  credencialesIncorrectas: LOGIN_MESSAGES.invalidCredentials,
  sinConexion: LOGIN_MESSAGES.networkError,
} as const;

export const BUDGET_MESSAGES = {
  notAvailable: 'El presupuesto no está disponible para su aprobación',
  noOrders: 'Aún no tiene órdenes de reparación registradas.',
  approveConfirmTitle: '¿Está seguro de aprobar el presupuesto?',
  approveConfirmText: 'La orden pasará al estado «En reparación». Esta decisión no se puede modificar.',
  approveSuccess: 'Presupuesto aprobado. La orden pasó al estado «En reparación».',
  rejectConfirmTitle: '¿Está seguro de rechazar el presupuesto?',
  rejectConfirmText:
    'La orden pasará al estado «Rechazada» y el equipo quedará disponible para retiro sin reparar. Esta decisión no se puede modificar.',
  rejectSuccess: 'Presupuesto rechazado. El equipo queda disponible para retiro sin reparar.',
  help: 'Al aprobar, la orden pasa a «En reparación». Al rechazar, pasa a «Rechazada» y el equipo queda disponible para retiro sin reparar. La decisión no se puede modificar.',
} as const;

export const ORDER_STATUSES = {
  readyForPickup: 'Lista para retiro',
  delivered: 'Entregada',
} as const;

export const COMMENT_MAX_LENGTH = 500;

export const ORDER_STATUS_MESSAGES = {
  noOrders: 'Aún no hay órdenes de reparación registradas.',
  statusRequired: 'Debe seleccionar el nuevo estado',
  commentRequired: 'Debe ingresar un comentario del avance',
  commentMaxLength: 'El comentario del avance no puede superar los 500 caracteres',
  commentHelp:
    'El comentario queda registrado en la bitácora. El cliente lo verá en el seguimiento de su orden y en el PDF que recibe por correo.',
  readOnly: 'Esta orden es solo de consulta. El técnico solo puede actualizar órdenes en estado «En reparación».',
  delivered: 'Una orden en estado «Entregada» no puede modificarse',
  confirmTitle: '¿Está seguro de actualizar el estado de la orden?',
  emailFailed:
    'El estado se actualizó, pero no se pudo enviar el correo al cliente. Comuníquese con el cliente por otro medio.',
} as const;

export const REJECTED_STATUS = 'Rechazada';

export const DELIVERABLE_STATUSES: readonly string[] = [ORDER_STATUSES.readyForPickup, REJECTED_STATUS];

export const PICKED_UP_BY_MAX_LENGTH = 100;
export const OBSERVATIONS_MAX_LENGTH = 500;

export const DELIVERY_MESSAGES = {
  noOrders: 'No hay equipos listos para retiro.',
  pickedUpByRequired: 'Debe completar el campo Nombre de quien retira',
  pickedUpByInvalid: 'El nombre solo puede contener letras y espacios',
  pickedUpByMaxLength: 'El campo Nombre de quien retira no puede superar los 100 caracteres',
  observationsMaxLength: 'Las observaciones no pueden superar los 500 caracteres',
  pickedUpByHelp:
    'Ingrese el nombre de la persona que retira el equipo. Si no es el cliente, déjelo anotado en las observaciones.',
  observationsHelp:
    'Campo opcional. Por ejemplo, si retira otra persona en nombre del cliente. Queda registrado en la bitácora y el cliente lo verá en el seguimiento de su orden.',
  rejectedNotice: 'El cliente rechazó el presupuesto: el equipo se entrega sin reparar.',
  confirmTitle: '¿Está seguro de registrar la entrega del equipo?',
} as const;
