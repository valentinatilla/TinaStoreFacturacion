# 🛍️ Tina Store — Sistema de Gestión y Facturación

> Sistema de administración completo para **Tina Store**: facturación, inventario, clientes, proveedores, cuentas por cobrar, egresos, reportes y más.

---

## 📋 ¿Qué es Tina Store?

Tina Store es una aplicación web desarrollada en **.NET 10** con **Blazor** que permite administrar de forma completa una tienda minorista. Nació para resolver la necesidad de tener todo el control del negocio en un solo lugar: desde registrar una venta hasta generar el PDF de la factura, controlar el stock y saber cuánto te deben los clientes.

---

## 🌸 Características del sistema

| Módulo | Descripción |
|---|---|
| 🧾 **Facturación** | Crear, editar y anular facturas; descuentos, obsequios de inventario, PDF y acceso a despachos Ever. |
| 📦 **Inventario** | Productos, categorías, control de stock, alertas de bajo stock. |
| 👥 **Clientes** | Registro, historial de compras, estado de deudas. |
| 🚚 **Proveedores** | Gestión de proveedores y relación con productos. |
| 💰 **Cuentas por cobrar** | Control de pagos pendientes y vencidos. |
| 💸 **Egresos** | Registro de gastos y salidas de dinero. |
| 📊 **Reportes** | Ventas, ingresos, egresos, deudas. |
| 📥 **Importación Excel** | Carga masiva de productos y clientes. |
| 🔐 **Autenticación** | Login con JWT, usuarios y roles. |
| 👤 **Usuarios** | Administración de usuarios del sistema, asignación de roles y reset de contraseña. |
| ⚙️ **Configuración** | Datos de la tienda, métodos de pago. |

---

## 🛠️ Tecnologías usadas

| Capa | Tecnología |
|---|---|
| Frontend | Blazor Web App (.NET 10, Server-Side) |
| Backend / API | ASP.NET Core Web API (.NET 10) |
| Base de datos (dev) | SQLite + Entity Framework Core |
| Base de datos (prod) | PostgreSQL (recomendado) |
| Autenticación | JWT (JSON Web Tokens) |
| PDF | QuestPDF |
| Excel | ClosedXML |
| Logs | Serilog |
| Estilos | Bootstrap 5 + CSS personalizado (tema kawaii rosado 🌸) |
| Tipografía | Nunito (Google Fonts) |
| Iconos | Bootstrap Icons |
| Tests | xUnit + NSubstitute + FluentAssertions |

---

## 📁 Estructura del proyecto

```
TinaStoreFacturacion/
├── src/
│   ├── TinaStore.Api/           → API REST con todos los endpoints
│   ├── TinaStore.Web/           → Frontend Blazor (panel administrativo)
│   ├── TinaStore.Application/   → Lógica de negocio y casos de uso
│   ├── TinaStore.Domain/        → Entidades y reglas del dominio
│   └── TinaStore.Infrastructure/→ Base de datos, repositorios, servicios externos
├── tests/
│   ├── TinaStore.Tests.Unit/    → Tests unitarios
│   └── TinaStore.Tests.Integration/ → Tests de integración
├── docs/                        → Documentación del proyecto
├── .gitignore                   → Archivos excluidos del repositorio
└── README.md                    → Este archivo
```

---

## 🚀 Instalación y ejecución local

Ver la guía completa en [`docs/INSTALLATION.md`](docs/INSTALLATION.md)

**Resumen rápido:**

```powershell
# 1. Clonar el repositorio
git clone https://github.com/valentinatilla/TinaStoreFacturacion.git
cd TinaStoreFacturacion

# 2. Configurar secretos de desarrollo
cd src/TinaStore.Api
dotnet user-secrets set "Jwt:Key" "mi-clave-de-desarrollo-local-32chars"

# 3. Aplicar migraciones
dotnet ef database update --project src/TinaStore.Infrastructure --startup-project src/TinaStore.Api

# 4. Ejecutar la API
dotnet run --project src/TinaStore.Api

# 5. En otra terminal, ejecutar el frontend
dotnet run --project src/TinaStore.Web
```

---

## 🌐 Ambientes

| Ambiente | Descripción | Base de datos |
|---|---|---|
| `Development` | Local en tu computadora | SQLite (`tinastore-dev.db`) |
| `Staging` | Servidor de pruebas | SQLite en servidor |
| `Production` | Servidor real de la tienda | SQLite en servidor |

Ver detalles en [`docs/ENVIRONMENTS.md`](docs/ENVIRONMENTS.md)

---

## 📦 Publicar en producción

Ver la guía completa en [`docs/DEPLOYMENT.md`](docs/DEPLOYMENT.md)

```powershell
# Publicar la API en modo Release
dotnet publish src/TinaStore.Api -c Release -o ./publish/api

# Publicar el Frontend
dotnet publish src/TinaStore.Web -c Release -o ./publish/web
```

---

## 🌿 Ramas y versionamiento

| Rama | Propósito |
|---|---|
| `master` | Versión estable de producción |
| `develop` | Desarrollo activo |
| `feature/*` | Nuevas funcionalidades |
| `bugfix/*` | Corrección de errores |
| `release/*` | Preparación de versión |
| `hotfix/*` | Correcciones urgentes en producción |

Ver la estrategia completa en [`docs/VERSIONING.md`](docs/VERSIONING.md)

---

## 🎨 Diseño visual

Tina Store usa un tema visual **kawaii rosado** 🌸:
- Paleta: rosa principal `#F472B6`, vino sidebar `#4A1942`, crema fondo `#FFF1F8`
- Tipografía: **Nunito** (Google Fonts)
- Estilo: botones redondeados, tarjetas suaves, badges de colores por estado

Ver la guía completa en [`docs/DESIGN_SYSTEM.md`](docs/DESIGN_SYSTEM.md)

---

## ✅ Checklist antes de publicar

Ver [`docs/RELEASE_CHECKLIST.md`](docs/RELEASE_CHECKLIST.md)

---

## 🔒 Seguridad

- ❌ **Nunca** subas archivos `.db` al repositorio
- ❌ **Nunca** pongas contraseñas en el código
- ✅ Usa `dotnet user-secrets` en desarrollo
- ✅ Usa variables de entorno en producción
- ✅ El `.gitignore` ya excluye archivos sensibles

---

## 📌 Versiones

| Versión | Estado | Descripción |
|---|---|---|
| `v0.1.0` | ✅ Completada | Base técnica: estructura, login, layout kawaii |
| `v0.2.0` | ✅ Completada | Clientes e inventario completo |
| `v0.3.0` | ✅ Completada | Facturación + PDF + pagos |
| `v0.4.0` | ✅ Completada | Cuentas por cobrar |
| `v0.5.0` | ✅ Completada | Egresos + proveedores + reportes |
| `v0.6.0` | ✅ Completada | Exportación Excel + importación |
| `v0.7.0` | ✅ Completada | Configuración de tienda + administración de usuarios |
| `v0.8.0` | ✅ Completada | Cobertura de tests unitarios (78 tests — todos los servicios y validadores) |
| `v1.0.0` | ✅ Completada | Primera versión estable para producción — auditoría final, seguridad y documentación |
| `v1.7.0` | ✅ Completada | Imágenes AVIF, filtro recientes, SKU editable, importación con egresos e imágenes, edición masiva categoría/proveedor, bloqueo de anulación de egresos |
| `v1.8.0` | ✅ Completada | Caja en tiempo real en dashboard, correcciones de cálculo por movimientos, búsqueda de productos corregida en nueva venta, compras de productos colapsadas y paginadas en egresos |

---

## 🗓️ Historial de cambios recientes

### v1.8.0 — 2026-09-01 — Caja en tiempo real, precisión de cálculo y mejoras UX en ventas/egresos
- **Dashboard**: nuevo KPI **Dinero actual en caja** con base inicial configurable y cálculo por movimientos reales.
- **Caja**: ajustes de cálculo para considerar pagos de ventas y egresos registrados desde la fecha base, con correcciones por desfases de fecha base históricos.
- **Visual**: el valor de caja se muestra en **rojo** cuando queda en negativo.
- **Nueva Venta**: corregido el input de búsqueda de productos para evitar pérdida de caracteres al escribir.
- **Egresos**: sección **Compras de productos** contraída por defecto y paginada (máximo 10 registros por página al desplegar).

### Unreleased — Mejoras de ventas y experiencia móvil
- **Edición de ventas**: búsqueda de productos por nombre o SKU en cada línea; al eliminar una línea, el total se recalcula de inmediato y el inventario se ajusta al guardar la edición.
- **Detalle de venta**: las imágenes de productos se cargan mediante la ruta proxy, igual que en el carrito de nueva venta.
- **Despachos Ever**: el encabezado de Ventas incluye el botón **Despachar envío**, que abre el panel externo de Ever en una nueva pestaña.
- **Obsequios**: Nueva Venta permite agregar un producto de inventario como obsequio. Se registra con descuento del 100 %, aporta $0 al total y descuenta existencias; la validación considera la cantidad conjunta de productos vendidos y obsequiados.
- **Importación de productos**: corregida la descarga de la plantilla Excel mediante la función JavaScript de descarga base64 registrada por la aplicación.

### v1.7.0 — 2026-07-02 — Imágenes, AVIF, Filtros, Importación y Egresos seguros
- **Ventas**: imágenes de productos renderizadas correctamente mediante ruta proxy.
- **AVIF**: soporte completo en API (magic bytes), cliente HTTP e inputs de archivo.
- **Productos – Recientes**: botón `🕐 Recientes` de acceso directo al filtro de productos añadidos en los últimos 7 días.
- **Productos – SKU**: editable también en modo edición, con botón ✨ de sugerencia disponible siempre.
- **Importación Excel**: crea egresos de compra automáticamente al importar; columna de imagen por fila en previsualización; duplicados descartados con reporte claro.
- **Edición masiva**: nuevas columnas Categoría y Proveedor en la tabla de edición masiva.
- **Categorías**: botón ✏️ para editar categoría existente desde el listado.
- **Egresos**: anulación bloqueada con notificación clara si el producto ya tiene ventas registradas.

### v0.8.0 — Tests unitarios
- Cobertura unitaria real con **xUnit + NSubstitute + FluentAssertions** (**78 tests**, 0 fallos).
- `CustomerServiceTests`, `ExpenseServiceTests`, `InvoiceServiceTests`, `CategoryServiceTests`, `StoreSettingsServiceTests`, `ValidatorsTests`, `SmokeTests`.
- Reglas de negocio críticas cubiertas: stock insuficiente, anulación con reversión, cuentas por cobrar, validadores de productos/clientes/categorías.

### v0.7.0 — Administración de usuarios
- Nueva pantalla `/usuarios` protegida con rol `Admin`.
- CRUD completo: crear, editar, desactivar usuario.
- Reset de contraseña desde la UI.
- Enlace **Admin → Usuarios** visible en `NavMenu` solo para administradores.
- `TinaStoreApiClient` ampliado con `GetUsuariosAsync`, `CreateUsuarioAsync`, `UpdateUsuarioAsync`, `DeleteUsuarioAsync`, `ResetPasswordUsuarioAsync`.

### v0.1.0 – v0.6.0 — Núcleo funcional
- Facturación, inventario, clientes, proveedores, CXC, egresos, reportes, exportación Excel, importación masiva, configuración de tienda y autenticación JWT.

---

## 📄 Licencia

Proyecto privado — Tina Store © 2025. Todos los derechos reservados.
