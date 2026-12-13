# Guía de presentación — Entrega 3

Documento de apoyo para presentar la tercera iteración de TecnoFix y, especialmente, el requerimiento **ORD-005 — Consultar seguimiento de la orden**.

## Archivo de la presentación

```text
C:\Users\Naiky\Downloads\TecnoFix_Entrega3-Ver0.7.pptx
```

La versión `Ver0.7` incorpora las láminas actualizadas de ORD-005, las capturas de la aplicación, los casos de prueba, los resultados de las iteraciones 1 y 2, los datos demo limpios y la revisión ortográfica.

## Antes de presentar

- [ ] Abrir la presentación `TecnoFix_Entrega3-Ver0.7.pptx`.
- [ ] Verificar que el backend y el frontend estén disponibles para la demo.
- [ ] Tener una sesión de cliente con órdenes en distintos estados.
- [ ] Verificar que una orden tenga bitácora con comentarios del técnico.
- [ ] Tener abiertos los archivos de código:
  - `TecnoFixBack/controllers/ClientOrderController.cs`
  - `TecnoFixBack/Services/ClientOrderService.cs`
  - `TecnoFixBack/Repositories/OrderRepository.cs`
  - `TecnoFixFront/src/pages/MyOrdersPage.tsx`
  - `TecnoFixFront/src/components/OrderHistory.tsx`
- [ ] Tener preparado el plan B: capturas de la presentación si falla la conexión.
- [ ] Confirmar la fecha y hora del despliegue si se va a mostrar la lámina 30.

## Usuarios demo de la base limpia

| Rol | Correo | Contraseña |
|---|---|---|
| Administrador | `admin@tecnofix.com` | `12345678` |
| Técnico | `diego.munoz@tecnofix.cl` | `Tecnico1234` |
| Técnico | `valentina.rios@tecnofix.cl` | `Tecnico1234` |
| Cliente | `maria.gonzalez@correo.cl` | `Cliente1234` |
| Cliente | `javier.soto@correo.cl` | `Cliente1234` |
| Cliente | `camila.rojas@correo.cl` | `Cliente1234` |

La base quedó con 6 órdenes demo en estados `Recibida`, `En diagnóstico`, `Presupuestada`, `En reparación`, `Lista para retiro` y `Rechazada`.
María tiene las órdenes 1 y 4; Javier las órdenes 2 y 5; Camila las órdenes 3 y 6.

## Estructura sugerida

| Bloque | Láminas | Tiempo aproximado |
|---|---|---|
| Introducción y agenda | 1–2 | 1 min |
| Integrantes y roles | 3–5 | 2 min |
| Correcciones del Avance 2 | 6–8 | 2 min |
| Tarjetas de la Iteración 3 y aceptación | 9–11 | 2 min |
| Arquitectura y base de datos | 12–15 | 2 min |
| ORD-004 | 16–18 | 2 min |
| **ORD-005** | **19–20** | **4–5 min** |
| ORD-006 pendiente | 21–22 | 1 min |
| Trazabilidad y pruebas | 23–28 | 3–4 min |
| Git, despliegue y cierre | 29–30 | 2 min |

## Guion de ORD-005

### Lámina 19 — Implementación

Frase de entrada:

> “ORD-005 permite que el cliente consulte el seguimiento de sus propias órdenes sin salir de la página. La pantalla muestra el listado, el detalle de la orden seleccionada y la bitácora.”

Explicar las dos capturas:

- Arriba: listado de órdenes del cliente y detalle con estado, equipo, falla, fecha/hora y presupuesto.
- Abajo: bitácora con fecha/hora, estado, comentario del técnico y responsable.

Luego explicar el fragmento de código:

1. `[Authorize(Roles = "Cliente")]`: solo clientes autenticados.
2. `TryGetClientId`: el `clientId` se obtiene del JWT, no de un parámetro manipulable.
3. `GetOrdersAsync(clientId)`: el servicio consulta solo las órdenes de ese cliente.
4. `GetByClientIdAsync`: el repositorio filtra por `clientId` e incluye la bitácora.
5. `MapHistory`: transforma `OrderLog` en `OrderLogDto`.
6. `OrderByDescending`: el historial se muestra desde el evento más reciente al más antiguo.
7. `Comment`, `UserName` y `UserRole`: la bitácora muestra comentario y responsable.

Mensaje clave:

> “La vista no consulta la tabla `Loggers` directamente. Recibe la orden, el presupuesto y el historial en un mismo DTO, y el backend garantiza que solo sean las órdenes del cliente autenticado.”

### Lámina 20 — Cambio de diseño

Frase de entrada:

> “El cambio de diseño de ORD-005 es Cohesión: el DTO del cliente concentra orden, presupuesto e historial, y el mapeo de la bitácora se centraliza en `ClientOrderService`.”

Explicar:

- Antes: el DTO no incluía la bitácora y la vista tendría que consultar `Loggers` por separado.
- Después: `ClientOrderDto` incluye `History` y `MapHistory` ordena y transforma los eventos.
- Resultado: la vista no conoce la estructura de la tabla de bitácora.
- Evidencia: commit `f4bf2c4`, integrado en `main` con `466c170`.
- Pruebas: ORD-005 casos 1 a 6.

## Demo de ORD-005

1. Iniciar sesión con un usuario **Cliente**.
2. Entrar a **Mis órdenes**.
3. Mostrar que aparece el listado de órdenes del cliente.
4. Seleccionar una orden.
5. Mostrar en el panel derecho:
   - Estado actual.
   - Equipo, marca/modelo, número de serie y accesorios.
   - Falla reportada.
   - Fecha y hora de ingreso.
   - Presupuesto: diagnóstico, mano de obra, repuestos y total.
6. Bajar hasta **Historial de la orden**.
7. Señalar:
   - Fecha y hora de cada evento.
   - Estado resultante.
   - Acción o cambio realizado.
   - Comentario del técnico.
   - Responsable del evento.
8. Mencionar que el historial está ordenado desde el evento más reciente al más antiguo.
9. Mencionar que el cliente no puede consultar órdenes de otro cliente.

### Si falla la demo

Usar las capturas de la lámina 19 y decir:

> “Las capturas corresponden a la misma pantalla con datos de prueba locales. El flujo es el mismo que se ejecuta en el sistema desplegado.”

Luego mostrar el código y los resultados de las pruebas.

## Casos de prueba de ORD-005

| # | Objetivo | Resultado esperado | Resultado |
|---|---|---|---|
| 1 | Listar solo las órdenes del cliente autenticado | No aparecen órdenes de otros clientes | Correcto |
| 2 | Mostrar estado, equipo y falla | Se muestran estado, equipo, falla, serie y fecha/hora | Correcto |
| 3 | Mostrar presupuesto si existe | Se muestran diagnóstico, costos y total | Correcto |
| 4 | Mostrar bitácora con comentarios | Se muestran fecha/hora, estado, acción, comentario y responsable | Correcto |
| 5 | Ordenar historial del más reciente al más antiguo | El primer evento es el más reciente | Correcto |
| 6 | Impedir consultar una orden de otro cliente | No se devuelve la orden | Correcto |

Resultado de la suite temporal de servicios: **20/20 pruebas correctas** (ORD-004 y ORD-005).

> Las pruebas se ejecutaron sobre la capa de servicios con datos controlados. Antes de la entrega, repetir los casos 1 a 6 en el sistema desplegado.

## Casos de prueba de las iteraciones 1 y 2

Se ejecutaron 41 pruebas sobre las validaciones y servicios de los requerimientos anteriores:

| Requerimiento | Casos | Resultado |
|---|---:|---|
| USU-001 — Iniciar sesión | 5 | Correcto |
| USU-002 — Registrar cliente | 13 | Correcto |
| USU-003 — Registrar técnico | 6 | Correcto |
| ORD-001 — Registrar orden | 6 | Correcto |
| ORD-002 — Registrar diagnóstico y presupuesto | 5 | Correcto |
| ORD-003 — Aprobar o rechazar presupuesto | 6 | Correcto |
| **Total** | **41** | **41/41** |

El detalle está en [`TEST_CASES.md`](TEST_CASES.md). Las pruebas se ejecutaron sobre la capa de servicios; antes de la demo conviene repetir los flujos principales en el sistema desplegado.

## Preguntas probables

**¿Por qué no hay buscador ni filtro?**
El cliente indicó que un cliente normal tiene pocas órdenes. Se priorizó un listado directo y simple, igual que en ORD-003.

**¿Cómo se garantiza que el cliente vea solo sus órdenes?**
El `clientId` se obtiene del JWT. El repositorio filtra con `Where(o => o.clientId == clientId)`. No se acepta un ID de cliente enviado por el frontend.

**¿Por qué el historial viene dentro del DTO y no en un endpoint aparte?**
Para evitar una llamada adicional y mantener la cohesión: la vista recibe todo lo que necesita para mostrar el seguimiento en una sola respuesta.

**¿De dónde salen los comentarios?**
De `OrderLog.comment`, que ORD-004 guarda cuando el técnico actualiza el estado.

**¿Por qué el historial está al revés?**
ORD-005 pide mostrar el evento más reciente primero. Se aplica `OrderByDescending(l => l.date).ThenByDescending(l => l.id)`.

**¿Qué pasa si una orden no tiene historial?**
`OrderHistory` muestra “Sin eventos registrados”.

**¿ORD-005 está relacionado con ORD-006?**
No. ORD-005 es consulta de seguimiento. ORD-006 es el registro de entrega del equipo y está pendiente.

## Evidencias y commits

- `f4bf2c4` — `feat(ORD-005): mostrar seguimiento de la orden en mis ordenes`.
- `466c170` — merge de ORD-005 en `main`.
- `1dedc2b` — correcciones de asteriscos y confirmación de diagnóstico.
- `c3aefce` — actualización de seguridad de `Microsoft.Bcl.Cryptography`.

## Cierre

Idea final para decir:

> “ORD-005 quedó implementado reutilizando la tabla de órdenes y la bitácora existente. El backend filtra por el cliente autenticado y entrega el historial completo; el frontend solo lo presenta. Con eso el cliente puede seguir su reparación sin exponer datos de otros usuarios.”
