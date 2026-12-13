# Casos de prueba — Iteraciones 1 y 2

Documento de validación de los requerimientos de las primeras dos iteraciones.

**Fecha de ejecución:** 13-12-2026  
**Alcance:** validaciones de DTO, servicios de autenticación y flujo de presupuesto.  
**Resultado global:** 41/41 pruebas correctas.

> Las pruebas se ejecutaron con una suite temporal de integración sobre la capa de servicios, sin modificar la base de datos de producción. No reemplazan la validación manual en el sistema desplegado.

## USU-001 — Iniciar sesión

| # | Caso | Resultado esperado | Resultado |
|---|---|---|---|
| 1 | Login con credenciales válidas | Devuelve usuario y token | Correcto |
| 2 | Contraseña incorrecta | No autentica | Correcto |
| 3 | Correo no registrado | No autentica | Correcto |
| 4 | Correo con formato inválido | Mensaje de formato inválido | Correcto |
| 5 | Contraseña vacía | Mensaje de campo obligatorio | Correcto |

## USU-002 — Registrar cliente

| # | Caso | Resultado esperado | Resultado |
|---|---|---|---|
| 1 | Registro con datos válidos | Crea cliente con rol 2 | Correcto |
| 2 | RUT en minúscula | Se normaliza a mayúscula | Correcto |
| 3 | Teléfono válido | Se guarda en el usuario | Correcto |
| 4 | Contraseña temporal | Se guarda hasheada | Correcto |
| 5 | Envío de correo | Se envía al correo ingresado | Correcto |
| 6 | Nombre en el correo | Aparece en el HTML | Correcto |
| 7 | Correo duplicado | Mensaje de correo ya registrado | Correcto |
| 8 | RUT duplicado | Mensaje de RUT ya registrado | Correcto |
| 9 | RUT con DV inválido | Rechaza el registro | Correcto |
| 10 | Nombre con etiquetas HTML | Se escapa en el correo | Correcto |
| 11 | Campos obligatorios vacíos | Mensajes por campo | Correcto |
| 12 | RUT con puntos o guion | Mensaje de formato exacto | Correcto |
| 13 | Teléfono sin `+569` | Rechaza el formato | Correcto |

## USU-003 — Registrar técnico

| # | Caso | Resultado esperado | Resultado |
|---|---|---|---|
| 1 | Registro con datos válidos | Crea técnico con rol 3 | Correcto |
| 2 | Especialidad | Se guarda en el usuario | Correcto |
| 3 | Envío de correo | Se envía al técnico | Correcto |
| 4 | Correo duplicado | Mensaje de correo ya registrado | Correcto |
| 5 | Nombre con números | Rechaza el nombre | Correcto |
| 6 | Especialidad vacía | Mensaje de campo obligatorio | Correcto |

## ORD-001 — Registrar orden de reparación

| # | Caso | Resultado esperado | Resultado |
|---|---|---|---|
| 1 | DTO completo | Sin errores de validación | Correcto |
| 2 | Sin tipo de equipo | Mensaje de campo obligatorio | Correcto |
| 3 | Tipo de equipo inválido | Rechaza el valor | Correcto |
| 4 | Sin marca | Mensaje de marca y modelo | Correcto |
| 5 | Sin modelo | Mensaje de marca y modelo | Correcto |
| 6 | Sin descripción de falla | Mensaje de campo obligatorio | Correcto |

## ORD-002 — Registrar diagnóstico y presupuesto

| # | Caso | Resultado esperado | Resultado |
|---|---|---|---|
| 1 | Costos en cero | DTO válido | Correcto |
| 2 | Costo negativo | Mensaje de costo inválido | Correcto |
| 3 | Sin diagnóstico | Mensaje de campo obligatorio | Correcto |
| 4 | Sin costo de mano de obra | Mensaje de campo obligatorio | Correcto |
| 5 | Sin costo de repuestos | Mensaje de campo obligatorio | Correcto |

## ORD-003 — Aprobar o rechazar presupuesto

| # | Caso | Resultado esperado | Resultado |
|---|---|---|---|
| 1 | Aprobar presupuesto | Orden pasa a “En reparación” | Correcto |
| 2 | Registro en bitácora | Guarda acción y usuario | Correcto |
| 3 | Fecha de decisión | Guarda fecha y hora | Correcto |
| 4 | Rechazar presupuesto | Orden pasa a “Rechazada” | Correcto |
| 5 | Orden no presupuestada | Mensaje exacto de la ERS | Correcto |
| 6 | Orden de otro cliente | No permite la decisión | Correcto |

## Cómo repetir las pruebas

La suite temporal no está incluida en el repositorio. Para una validación manual:

1. Iniciar backend y frontend.
2. Usar un usuario de cada rol.
3. Ejecutar los casos anteriores en la interfaz desplegada.
4. Registrar fecha, resultado obtenido y estado `Correcto` o `Fallido`.

## Relación con la presentación

Los resultados de estas pruebas se reflejan en:

- Lámina 24: trazabilidad de las iteraciones 1 y 2.
- Lámina 28: regresión de las iteraciones 1 y 2.
- Lámina 26: casos de prueba de ORD-005.
