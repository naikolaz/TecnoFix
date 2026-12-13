import type { Role } from '../interfaces/auth'

export interface MenuItem {
  title: string
  description: string
  route: string
  isAvailable: boolean
}

export const MENU_BY_ROLE: Record<Role, MenuItem[]> = {
  Administrador: [
    {
      title: 'Registrar técnico',
      description: 'Cree la cuenta de un nuevo técnico del servicio.',
      route: '/tecnicos/registrar',
      isAvailable: true,
    },
    {
      title: 'Registrar orden',
      description: 'Ingrese un nuevo equipo al taller para reparación.',
      route: '/ordenes/nueva',
      isAvailable: true,
    },
    {
      title: 'Registrar entrega',
      description: 'Registre la entrega de los equipos listos para retiro o con presupuesto rechazado.',
      route: '/ordenes/entrega',
      isAvailable: true,
    },
    {
      title: 'Tipos de equipo',
      description: 'Gestione el catálogo de tipos de equipo.',
      route: '/tipos-equipo',
      isAvailable: false,
    },
    {
      title: 'Estadísticas',
      description: 'Consulte las estadísticas de las órdenes.',
      route: '/estadisticas',
      isAvailable: false,
    },
  ],
  Técnico: [
    {
      title: 'Registrar orden',
      description: 'Ingrese un nuevo equipo al taller para reparación.',
      route: '/ordenes/nueva',
      isAvailable: true,
    },
    {
      title: 'Órdenes de reparación',
      description: 'Diagnostique las órdenes recibidas y registre su presupuesto.',
      route: '/ordenes/diagnostico',
      isAvailable: true,
    },
    {
      title: 'Actualizar estado',
      description: 'Consulte las órdenes y registre el avance de las que están en reparación.',
      route: '/ordenes/estado',
      isAvailable: true,
    },
    {
      title: 'Registrar entrega',
      description: 'Registre la entrega de los equipos listos para retiro o con presupuesto rechazado.',
      route: '/ordenes/entrega',
      isAvailable: true,
    },
  ],
  Cliente: [
    {
      title: 'Mis órdenes',
      description: 'Revise el estado y el presupuesto de sus equipos.',
      route: '/mis-ordenes',
      isAvailable: true,
    },
  ],
}
