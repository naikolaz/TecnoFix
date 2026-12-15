# TecnoFix

Sistema de gestión de servicio técnico para registrar clientes, técnicos, órdenes de reparación, diagnósticos, presupuestos y seguimiento de órdenes.

Proyecto del curso **Ingeniería de Software — DAIS 00518**, Universidad Católica del Norte.

## Estado de la Iteración 3

| Requerimiento | Estado |
|---|---|
| USU-001 — Iniciar sesión | Implementado |
| USU-002 — Registrar cliente | Implementado |
| USU-003 — Registrar técnico | Implementado |
| ORD-001 — Registrar orden de reparación | Implementado |
| ORD-002 — Registrar diagnóstico y presupuesto | Implementado |
| ORD-003 — Aprobar o rechazar presupuesto | Implementado |
| ORD-004 — Actualizar estado de la orden | Implementado |
| ORD-005 — Consultar seguimiento de la orden | Implementado |
| ORD-006 — Registrar entrega del equipo | Implementado |
| USU-004, ADM-001 y ADM-002 | No asignados |

## Aplicación desplegada

| Parte | URL |
|---|---|
| Aplicación (frontend en Vercel) | https://techno-fix-ochre.vercel.app |
| API REST (backend en Render) | https://tecnofix-n6p6.onrender.com |
| Estado de la API | https://tecnofix-n6p6.onrender.com/health |

El backend corre en el plan gratuito de Render: si estuvo inactivo, la primera petición puede tardar cerca de un minuto.

### Usuarios de prueba

| Rol | Nombre | Correo | Contraseña |
|---|---|---|---|
| Administrador | Administrador TecnoFix | `admin@tecnofix.com` | `12345678` |
| Técnico | Diego Muñoz Soto | `diego.munoz@tecnofix.cl` | `Tecnico1234` |
| Técnico | Valentina Ríos Castro | `valentina.rios@tecnofix.cl` | `Tecnico1234` |
| Cliente | María González Rojas | `maria.gonzalez@correo.cl` | `Cliente1234` |
| Cliente | Javier Soto Pérez | `javier.soto@correo.cl` | `Cliente1234` |
| Cliente | Camila Rojas Díaz | `camila.rojas@correo.cl` | `Cliente1234` |
| Cliente | Andrés Pérez Silva | `andres.perez@correo.cl` | `Cliente1234` |

## Funcionalidades principales

- Autenticación con JWT y roles: `Administrador`, `Técnico` y `Cliente`.
- Registro de clientes con validación de RUT chileno y contraseña temporal por correo.
- Registro de técnicos por parte del administrador.
- Registro de órdenes con cliente, equipo, marca/modelo, falla y accesorios.
- Diagnóstico técnico, costos de mano de obra/repuestos y cálculo del total.
- Aprobación o rechazo de presupuesto por parte del cliente.
- Actualización de estado por parte del técnico, con comentario obligatorio y bitácora.
- Envío de correo con PDF de bitácora cuando la orden queda “Lista para retiro”.
- Consulta de seguimiento del cliente: estado, equipo, falla, presupuesto e historial.
- Registro de la entrega del equipo por el técnico o el administrador, con el nombre de quien retira; la orden pasa a «Entregada».

## Tecnologías

### Backend

- .NET 10 / ASP.NET Core
- Entity Framework Core 10
- PostgreSQL en Neon
- Npgsql
- JWT Bearer
- BCrypt.Net-Next
- SendGrid o Brevo (proveedor de correo configurable)
- Migraciones automáticas al iniciar

### Frontend

- React 19
- TypeScript
- Vite
- React Router
- Axios
- React Select
- SweetAlert2
- Oxlint

## Estructura del repositorio

```text
TecnoFix/
├── TecnoFixBack/
│   ├── controllers/
│   ├── Services/
│   ├── Repositories/
│   ├── DTOs/
│   ├── Models/
│   ├── Data/
│   ├── Interfaces/
│   ├── Migrations/
│   └── Program.cs
├── TecnoFixFront/
│   ├── src/
│   │   ├── components/
│   │   ├── config/
│   │   ├── pages/
│   │   ├── services/
│   │   ├── interfaces/
│   │   ├── context/
│   │   └── utils/
│   └── package.json
├── Dockerfile
├── CONVENTIONS.md
└── README.md
```

## Requisitos previos

- .NET SDK 10
- Node.js 20.19 o superior
- npm
- Acceso a una base PostgreSQL/Neon
- API key de SendGrid o Brevo para el envío de correos
- `dotnet-ef` para administrar migraciones:

```bash
dotnet tool install --global dotnet-ef
```

## Configuración local

### 1. Clonar el repositorio

```bash
git clone https://github.com/naikolaz/TecnoFix.git
cd TecnoFix
```

### 2. Configurar el backend

El archivo `appsettings.json` está excluido por `.gitignore` porque contiene credenciales. Crea uno localmente o usa User Secrets.

Ejemplo de estructura de `TecnoFixBack/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "NeonDB": "Host=...;Database=...;Username=...;Password=...;SSL Mode=VerifyFull;"
  },
  "Jwt": {
    "Key": "UNA_CLAVE_SEGURA_DE_AL_MENOS_32_CARACTERES",
    "Issuer": "TecnoFixBack",
    "Audience": "TecnoFixFront",
    "ExpiracionMinutos": 120
  },
  "Email": {
    "Provider": "Brevo"
  },
  "SendGrid": {
    "ApiKey": "TU_API_KEY",
    "FromEmail": "correo@dominio.cl",
    "FromName": "Sistema TecnoFix"
  },
  "Brevo": {
    "ApiKey": "TU_API_KEY",
    "FromEmail": "correo@dominio.cl",
    "FromName": "Sistema TecnoFix"
  }
}
```

El proveedor se elige con `Email:Provider`:

- `SendGrid`: usa `SendGrid:ApiKey`, `SendGrid:FromEmail` y `SendGrid:FromName`.
- `Brevo`: usa `Brevo:ApiKey`, `Brevo:FromEmail` y `Brevo:FromName`.

También puedes usar User Secrets:

```bash
cd TecnoFixBack
dotnet user-secrets set "ConnectionStrings:NeonDB" "cadena-de-conexion"
dotnet user-secrets set "Jwt:Key" "clave-segura"
dotnet user-secrets set "Email:Provider" "Brevo"
dotnet user-secrets set "Brevo:ApiKey" "api-key"
```

Ejecutar el backend:

```bash
cd TecnoFixBack
dotnet restore
dotnet run
```

La API queda disponible en:

```text
http://localhost:5199
```

`Program.cs` ejecuta `Database.Migrate()` al iniciar, por lo que las migraciones pendientes se aplican automáticamente.

### 3. Configurar el frontend

```bash
cd TecnoFixFront
npm install
```

Crear `TecnoFixFront/.env.local`:

```env
VITE_API_URL=http://localhost:5199/api
```

Ejecutar el frontend:

```bash
npm run dev
```

La aplicación queda disponible en:

```text
http://localhost:5173
```

## Endpoints principales

### Autenticación y usuarios

| Método | Ruta | Descripción |
|---|---|---|
| POST | `/api/auth/login` | Iniciar sesión |
| GET | `/api/auth/sesion` | Consultar sesión actual |
| POST | `/api/auth/registrar-cliente` | Registrar cliente |
| POST | `/api/auth/registrar-tecnico` | Registrar técnico (Administrador) |
| GET | `/api/auth/clientes` | Listar clientes (Administrador/Técnico) |
| GET | `/api/Users/clients` | Listar clientes (Administrador/Técnico) |

### Órdenes

| Método | Ruta | Descripción |
|---|---|---|
| GET | `/api/Order` | Listar órdenes (Administrador/Técnico) |
| GET | `/api/Order/{id}` | Obtener orden |
| GET | `/api/Order/cliente/{clientId}` | Órdenes de un cliente |
| POST | `/api/Order` | Registrar orden |
| PUT | `/api/Order/{id}/start-diagnosis` | Iniciar diagnóstico |
| PUT | `/api/Order/{id}/diagnosis` | Guardar diagnóstico y presupuesto |
| PUT | `/api/Order/{id}/status` | Actualizar estado con comentario |
| PUT | `/api/Order/{id}/delivery` | Registrar entrega del equipo (Administrador/Técnico) |

### Cliente

| Método | Ruta | Descripción |
|---|---|---|
| GET | `/api/ClientOrder` | Órdenes del cliente autenticado |
| GET | `/api/ClientOrder/{id}` | Detalle de una orden propia |
| POST | `/api/ClientOrder/{id}/approve-budget` | Aprobar presupuesto |
| POST | `/api/ClientOrder/{id}/reject-budget` | Rechazar presupuesto |

### Catálogo

| Método | Ruta | Descripción |
|---|---|---|
| GET | `/api/Brand` | Listar marcas |
| GET | `/api/Brand/{brandId}/models` | Listar modelos de una marca |

## Base de datos

Tablas principales:

- `Users`: administradores, técnicos y clientes.
- `Roles`: Administrador, Cliente y Técnico.
- `Orders`: órdenes de reparación.
- `Loggers`: bitácora interna de eventos.
- `Brands`: catálogo de marcas.
- `Models`: modelos asociados a marcas.

Relaciones:

- `Users.idRole → Roles.ID`
- `Orders.clientId → Users.ID`
- `Loggers.orderId → Orders.id`
- `Loggers.userId → Users.ID`
- `Models.BrandId → Brands.Id`

La tabla `Loggers` almacena la bitácora con fecha, estado resultante, usuario responsable y comentario del avance (ORD-004).

## Compilación y verificación

Backend:

```bash
cd TecnoFixBack
dotnet build
```

Frontend:

```bash
cd TecnoFixFront
npm run build
npm run lint
```

Pruebas de seguridad de paquetes:

```bash
cd TecnoFixBack
dotnet list package --include-transitive --vulnerable
```

Actualmente el repositorio no incluye un proyecto de pruebas automatizadas versionado. Las pruebas funcionales de las iteraciones 1 y 2 están documentadas en [`TEST_CASES.md`](TEST_CASES.md) (41/41 casos correctos) y el guion de la Iteración 3 en [`README_PRESENTACION.md`](README_PRESENTACION.md).

## Despliegue

### Backend

El repositorio incluye un `Dockerfile` para el backend .NET. En Render se deben configurar las variables de entorno:

```text
ASPNETCORE_ENVIRONMENT=Production
ConnectionStrings__NeonDB=...
Jwt__Key=...
Jwt__Issuer=TecnoFixBack
Jwt__Audience=TecnoFixFront
Jwt__ExpiracionMinutos=120
Email__Provider=Brevo
Brevo__ApiKey=...
Brevo__FromEmail=...
Brevo__FromName=Sistema TecnoFix
```

Si se usa SendGrid en lugar de Brevo:

```text
Email__Provider=SendGrid
SendGrid__ApiKey=...
SendGrid__FromEmail=...
SendGrid__FromName=Sistema TecnoFix
```

El backend aplica las migraciones al iniciar y expone `/health` para el health check.

### Proveedor de correo

El envío de correos se usa para:

- Enviar la contraseña temporal al registrar un cliente o técnico.
- Enviar la bitácora en PDF cuando una orden pasa a «Lista para retiro».

Si se agota la cuota de SendGrid, se puede cambiar a Brevo sin modificar código:

1. Crear una cuenta gratuita en [brevo.com](https://www.brevo.com) (plan gratuito: 300 correos al día).
2. Verificar la dirección remitente en **Senders & IP**.
3. Crear una API key en **SMTP & API → API Keys**.
4. En Render, configurar `Email__Provider=Brevo`, `Brevo__ApiKey` y `Brevo__FromEmail` con la dirección verificada.
5. Volver a desplegar el backend.

Tanto el registro de usuarios como el envío de la bitácora adjunta funcionan igual con cualquiera de los dos proveedores.

### Frontend

En Vercel se debe configurar:

```text
VITE_API_URL=https://tecnofix-n6p6.onrender.com/api
```

Cada merge a `main` se despliega solo: Vercel compila el frontend y Render construye la imagen del backend con el `Dockerfile`.

## Seguridad

- No subir `appsettings.json`, `.env` ni claves al repositorio.
- Usar variables de entorno o User Secrets.
- Rotar las credenciales si alguna vez estuvieron expuestas en Git.
- El backend valida roles y obtiene el `clientId` desde el JWT, no desde parámetros del frontend.
- El registro de clientes valida RUT chileno, correo único, RUT único y teléfono con formato `+569XXXXXXXX`.

## Equipo

- Ignacio Peñailillo — Líder de programación
- Nicolás Suárez — Líder de calidad
- Luis Leyton — Líder de equipo

## Documentación relacionada

- [`CONVENTIONS.md`](CONVENTIONS.md): estándar de programación y estilo visual del equipo.
- [`TEST_CASES.md`](TEST_CASES.md): casos de prueba de las iteraciones 1 y 2.
- [`README_PRESENTACION.md`](README_PRESENTACION.md): guía y guion para presentar la Iteración 3 y ORD-005.
