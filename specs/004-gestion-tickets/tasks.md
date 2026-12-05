# Tareas · Spec 004: Gestión de tickets

Generado: 2026-10-31 · Total: 8 tareas

## T-001 · Ampliar los contratos de consulta y administración de tickets
- Estado: [x] hecha
- Cubre: RF-10, RF-11, RF-12, RF-13, RF-14, RF-15, RF-16
- Depende de: 002, 003
- Archivos: `src/ComercioWeb.Negocio/Interfaces/Repositories/ITicketRepository.cs` (modificar), `src/ComercioWeb.Negocio/Interfaces/Services/ITicketService.cs` (modificar), `src/ComercioWeb.Negocio/Services/TicketService.cs` (modificar)
- Descripción: Añadir contratos y lógica de negocio para listar tickets según el usuario, obtener detalles, editar y solicitar borrado lógico. Las consultas deben respetar el alcance del usuario y las operaciones administrativas deben validarse fuera de los controladores.
- Hecho cuando:
	- [x] Solicitantes y agentes solo obtienen sus propios tickets.
  - [x] Administradores pueden obtener todos los tickets no eliminados.
  - [x] Detalle, edición y borrado validan existencia y reglas de negocio.
  - [x] Tests unitarios de los nuevos casos pasan.

## T-002 · Implementar la autorización funcional de tickets
- Estado: [x] hecha
- Cubre: RNF-4, CA-6, CA-7
- Depende de: T-001, 002
- Archivos: `src/ComercioWeb.Entidades/Security/Permisos.cs` (modificar), `src/ComercioWeb.Datos/Repositories/PermissionRepository.cs` (modificar), `src/ComercioWeb.Web/Security/AuthorizationConfiguration.cs` (modificar), `src/ComercioWeb.Web/Security/TicketAuthorization.cs` (crear), `src/ComercioWeb.Web/Controllers/TicketsController.cs` (crear con metadata de autorización; la lógica de acciones queda en T-004), `tests/ComercioWeb.Negocio.Tests/Integration/AuthorizationSeedTests.cs` (modificar), `tests/ComercioWeb.Negocio.Tests/Integration/IdentityIntegrationTests.cs` (modificar), `tests/ComercioWeb.Web.Tests/Security/AuthorizationTests.cs` (modificar), `tests/ComercioWeb.Web.Tests/Security/EndpointsPermisosTests.cs` (modificar)
- Descripción: Definir permisos de consulta, creación, detalle, edición y borrado de tickets, y proteger los endpoints. La autorización debe distinguir el acceso propio de solicitantes/agentes y el acceso total del administrador.
- Hecho cuando:
	- [x] Los permisos de tickets se crean idempotentemente.
  - [x] Los endpoints requieren autorización explícita.
  - [x] Los usuarios sin permiso reciben redirección al login o HTTP 403 según corresponda.
  - [x] Tests de autorización pasan.

## T-003 · Crear los ViewModels de tickets
- Estado: [x] hecha
- Cubre: RF-4, RF-5, RF-6, RF-7, RF-8, RF-9, RNF-3, RNF-6, CA-3, CA-4, CA-5, CA-9
- Depende de T-001
- Archivos: `src/ComercioWeb.Web/ViewModels/Tickets/CrearTicketViewModel.cs` (crear), `src/ComercioWeb.Web/ViewModels/Tickets/TicketListItemViewModel.cs` (crear), `src/ComercioWeb.Web/ViewModels/Tickets/TicketDetailsViewModel.cs` (crear), `src/ComercioWeb.Web/ViewModels/Tickets/EditarTicketViewModel.cs` (crear), `tests/ComercioWeb.Web.Tests/ViewModels/TicketsViewModelTests.cs` (crear, autorizado)
- Descripción: Crear ViewModels con propiedades mutables para model binding, Data Annotations y listas de selección. El creador no será una propiedad editable y el destinatario será nullable.
- Hecho cuando:
	- [x] Los límites de título y descripción coinciden con la spec 001.
  - [x] El formulario incluye categoría, prioridad y destinatario opcional.
  - [x] No se exponen entidades directamente a las vistas.
  - [x] La validación conserva los datos introducidos cuando falla.

## T-004 · Implementar el controlador MVC de tickets
- Estado: [x] hecha
- Cubre: RF-10, RF-11, RF-12, RF-14, RF-15, RF-16, RF-17, CA-3, CA-6, CA-7, CA-8
- Depende de T-002, T-003
- Archivos: `src/ComercioWeb.Web/Controllers/TicketsController.cs` (crear), `src/ComercioWeb.Negocio/Interfaces/Services/ITicketOptionsService.cs` (crear, autorizado), `src/ComercioWeb.Negocio/Services/TicketOptionsService.cs` (crear, autorizado), `src/ComercioWeb.Negocio/DependencyInjection.cs` (modificar), `tests/ComercioWeb.Web.Tests/Controllers/TicketsControllerTests.cs` (crear, autorizado), `tests/ComercioWeb.Negocio.Tests/Integration/ComercioWebDbContextTests.cs` (modificar, consultas adelantadas de T-007 autorizadas)
- Descripción: Implementar acciones `Index`, `Create`, `Details`, `Edit` y `Delete`, delegando toda la lógica a servicios. Las acciones deben construir ViewModels, cargar opciones de categorías/prioridades/destinatarios y redirigir después de operaciones exitosas.
- Hecho cuando:
	- [x] Los usuarios autenticados pueden abrir consultar y crear tickets.
  - [x] El creador se obtiene del contexto autenticado y no del formulario.
  - [x] Solo administradores reciben edición y borrado.
  - [x] El controlador no accede a DbContext ni repositorios.

## T-005 · Crear las vistas Razor de tickets
- Estado: [x] hecha
- Cubre: RF-3, RF-4, RF-5, RF-6, RF-7, RF-9, RF-13, RF-14, RF-15, RF-16, CA-2, CA-3, CA-6, CA-7, CA-8, CA-9
- Depende de T-004
- Archivos: `src/ComercioWeb.Web/Views/Tickets/Index.cshtml` (crear), `src/ComercioWeb.Web/Views/Tickets/Create.cshtml` (crear), `src/ComercioWeb.Web/Views/Tickets/Details.cshtml` (crear), `src/ComercioWeb.Web/Views/Tickets/Edit.cshtml` (crear), `src/ComercioWeb.Web/Views/Tickets/Delete.cshtml` (crear)
- Descripción: Crear vistas sencillas con títulos, labels, inputs, selects, tabla y botones. Consultar Tickets incluirá el botón `Crear Ticket`, detalles para todos los usuarios autorizados y edición/borrado solo cuando corresponda.
- Hecho cuando:
	- [x] Las vistas muestran los títulos exactos acordados.
  - [x] El formulario contiene validación y antiforgery.
  - [x] La tabla muestra nombre, creador, fecha y prioridad.
  - [x] Las acciones visibles respetan el rol.

## T-006 · Implementar Home y navegación del encabezado
- Estado: [x] hecha
- Cubre: RF-1, RF-2, RF-3, RNF-1, CA-1, CA-2
- Depende de 002, T-005
- Archivos: `src/ComercioWeb.Web/Controllers/HomeController.cs` (modificar), `src/ComercioWeb.Web/Views/Home/Index.cshtml` (modificar), `src/ComercioWeb.Web/Views/Shared/_Layout.cshtml` (modificar)
- Descripción: Mostrar `Bienvenido al sistema` en Home. En el encabezado público mostrar `Crear cuenta` y `Login`; cuando exista sesión mostrar el menú desplegable `Tickets` con `Consultar Tickets` y `Crear Tickets`.
- Hecho cuando:
	- [x] La navegación pública y autenticada coincide con el estado de sesión.
  - [x] Los enlaces redirigen a las acciones correctas.
  - [x] El menú no expone operaciones protegidas a visitantes.

## T-007 · Integrar categorías, prioridades y destinatarios
- Estado: [x] hecha
- Cubre: RF-6, RF-7, RF-9, CA-5
- Depende de T-003, T-004, 003
- Archivos: `src/ComercioWeb.Negocio/Interfaces/Services/ICategoríaService.cs` (modificar), `src/ComercioWeb.Negocio/Interfaces/Services/IPrioridadService.cs` (modificar), `src/ComercioWeb.Negocio/Interfaces/Repositories/IUsuarioRepository.cs` (modificar), `src/ComercioWeb.Datos/Repositories/UsuarioRepository.cs` (modificar)
- Descripción: Exponer consultas de catálogos activos y usuarios con rol Administrador o Agente para completar las listas desplegables del formulario sin acceder a EF desde Web.
- Hecho cuando:
	- [x] Solo aparecen categorías y prioridades activas.
  - [x] El destinatario puede quedar vacío.
  - [x] Solo aparecen administradores y agentes como destinatarios.
  - [x] Las consultas no devuelven eliminados.

## T-008 · Probar el flujo web de tickets
- Estado: [x] hecha
- Cubre: CA-1, CA-2, CA-3, CA-4, CA-5, CA-6, CA-7, CA-8, CA-9, CA-10
- Depende de T-005, T-006, T-007
- Archivos: `tests/ComercioWeb.Web.Tests/Controllers/TicketsControllerTests.cs` (ampliar archivo existente), `tests/ComercioWeb.Web.Tests/Views/TicketsViewTests.cs` (crear); `HomeControllerTests.cs` omitido por decisión del usuario.
- Descripción: Cubrir autorización, model binding, validaciones, redirecciones, visibilidad de acciones y persistencia mediante los servicios simulados y pruebas de integración permitidas.
- Hecho cuando:
	- [x] El flujo de creación redirige y el ticket aparece en la consulta.
  - [x] Se comprueba el aislamiento de tickets por usuario.
  - [x] Se comprueban las acciones administrativas.
  - [x] La suite de pruebas, compilación y formato pasan.
