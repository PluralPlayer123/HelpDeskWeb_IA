# Tareas · Spec 003: Catálogos y administración

Generado: 2026-11-30 · Total: 12 tareas

## T-001 · Alinear el modelo de tickets con referencias opcionales a catálogos
- Estado: [x] hecha
- Cubre: RF-20, RNF-6, CA-5, CA-7, CA-8, CA-19
- Depende de: ninguna
- Archivos: `src/ComercioWeb.Entidades/Ticket.cs` (modificar), `src/ComercioWeb.Datos/Configurations/TicketConfiguration.cs` (modificar), `src/ComercioWeb.Negocio/Interfaces/Services/ITicketService.cs` (modificar), `src/ComercioWeb.Negocio/Services/TicketService.cs` (modificar), `src/ComercioWeb.Datos/Migrations/<migración referencias opcionales>.cs` (crear), `src/ComercioWeb.Datos/Migrations/ComercioWebDbContextModelSnapshot.cs` (modificar), `tests/ComercioWeb.Negocio.Tests/Services/TicketServiceTests.cs` (modificar), `tests/ComercioWeb.Negocio.Tests/Integration/ComercioWebDbContextTests.cs` (modificar), `tests/ComercioWeb.Negocio.Tests/Integration/MigrationTests.cs` (modificar)
- Descripción: Hacer nullable `CategoriaId` y `PrioridadId`, configurar ambas relaciones con `SetNull` al eliminar físicamente una categoría o prioridad y crear una migración compatible con datos existentes. Mantener la prioridad `Media` como valor inicial para tickets nuevos; cubrir que los históricos sobreviven con la referencia nula.
- Hecho cuando:
	- [x] El modelo y la migración permiten referencias nulas sin eliminar tickets asociados.
  - [x] La eliminación de una prioridad distinta de `Media` y de categorías deja en null la FK correspondiente.
  - [x] Ticket nuevo acepta categoría vacía y asigna `Media` como prioridad predeterminada.
  - [x] Tests de CA-5, CA-7 y CA-8 pasan.

## T-002 · Extender los contratos de servicio y repositorio de categorías
- Estado: [x] hecha
- Cubre: RF-1, RF-2, RF-3, RF-4, RNF-3, RNF-5
- Depende de: T-001
- Archivos: `src/ComercioWeb.Negocio/Interfaces/Repositories/ICategoríaRepository.cs` (modificar), `src/ComercioWeb.Negocio/Interfaces/Services/ICategoríaService.cs` (modificar), `src/ComercioWeb.Negocio/Services/CategoríaService.cs` (modificar), `src/ComercioWeb.Negocio/Common/CodigosError.cs` (modificar), `src/ComercioWeb.Negocio/Common/PagedResult.cs` (crear), `src/ComercioWeb.Negocio/Interfaces/Services/CategoríaParameters.cs` (crear), `src/ComercioWeb.Negocio/Interfaces/Services/CategoríaData.cs` (crear), `src/ComercioWeb.Datos/Repositories/CategoríaRepository.cs` (modificar; user-authorized to preserve compilation), `tests/ComercioWeb.Negocio.Tests/Services/CategoríaServiceTests.cs` (modificar)
- Descripción: Definir contratos asíncronos para consultar categorías paginadas, obtener una categoría por `UrlId`, crear, editar, activar, desactivar y eliminar definitivamente. Usar parámetros y resultados de negocio, con paginación de 10 elementos y validación de nombres activos sin distinguir mayúsculas/minúsculas.
- Hecho cuando:
	- [x] Los contratos usan `UrlId` en operaciones expuestas, `CancellationToken` en E/S y `Result` para errores esperados.
  - [x] La capa de negocio valida datos de entrada y no contiene dependencias de EF Core.
  - [x] Tests unitarios de validación y reglas de categoría pasan.

## T-003 · Implementar persistencia de categorías
- Estado: [x] hecha
- Cubre: RF-1, RF-2, RF-3, RF-4, RF-10, RNF-3, RNF-6, CA-2, CA-3, CA-4, CA-5, CA-9
- Depende de: T-002
- Archivos: `src/ComercioWeb.Datos/Repositories/CategoríaRepository.cs` (modificar), `src/ComercioWeb.Datos/Configurations/CategoríaConfiguration.cs` (modificar), `src/ComercioWeb.Datos/Migrations/<colación case-insensitive>.cs` (crear; usuario autorizó migración), `src/ComercioWeb.Datos/Migrations/ComercioWebDbContextModelSnapshot.cs` (modificar), `tests/ComercioWeb.Negocio.Tests/Integration/ComercioWebDbContextTests.cs` (modificar)
- Descripción: Implementar consultas paginadas y proyecciones acotadas, creación/edición, activación/desactivación y borrado físico idempotente. Preservar el índice único filtrado activo, garantizar comparación sin distinción de mayúsculas y asegurar que tickets relacionados queden con `CategoriaId` nulo.
- Hecho cuando:
	- [x] Listas y búsquedas devuelven 10 elementos por página con orden estable y solo los campos necesarios.
  - [x] Nombres activos duplicados se rechazan incluyendo diferencias de casing; los inactivos y eliminados permiten reutilización.
  - [x] Eliminar una categoría usada conserva tickets; repetir el borrado no provoca excepción.
  - [x] Tests de persistencia y CA-2 a CA-5 y CA-9 pasan.

## T-004 · Extender los contratos de servicio y repositorio de prioridades
- Estado: [x] hecha
- Cubre: RF-5, RF-6, RF-7, RF-8, RF-9, RNF-3, RNF-5
- Depende de: T-001
- Archivos: `src/ComercioWeb.Negocio/Interfaces/Repositories/IPrioridadRepository.cs` (modificar), `src/ComercioWeb.Negocio/Interfaces/Services/IPrioridadService.cs` (modificar), `src/ComercioWeb.Negocio/Services/PrioridadService.cs` (modificar), `src/ComercioWeb.Negocio/Interfaces/Services/PrioridadParameters.cs` (crear; usuario autorizó), `src/ComercioWeb.Negocio/Interfaces/Services/PrioridadData.cs` (crear; usuario autorizó), `src/ComercioWeb.Negocio/Common/CodigosError.cs` (modificar; usuario autorizó), `tests/ComercioWeb.Negocio.Tests/Services/PrioridadServiceTests.cs` (modificar; usuario autorizó)
- Descripción: Definir contratos para listar prioridades paginadas, obtener por `UrlId`, crear, editar, activar, desactivar y eliminar definitivamente. Aplicar paginación de 10 elementos, unicidad de nombre activo sin distinción de mayúsculas y protección integral de `Media`.
- Hecho cuando:
	- [x] Contratos usan `UrlId`, `CancellationToken` y `Result` según reglas del proyecto.
  - [x] El servicio rechaza operaciones no permitidas sobre `Media` y errores esperados.
  - [x] Tests unitarios de validación y protección de `Media` pasan.

## T-005 · Implementar persistencia de prioridades
- Estado: [x] hecha
- Cubre: RF-5, RF-6, RF-7, RF-8, RF-9, RF-10, RNF-3, RNF-6, CA-2, CA-3, CA-4, CA-6, CA-7, CA-9
- Depende de: T-004
- Archivos: `src/ComercioWeb.Datos/Repositories/PrioridadRepository.cs` (modificar), `src/ComercioWeb.Datos/Configurations/PrioridadConfiguration.cs` (modificar), `src/ComercioWeb.Datos/Migrations/<colación case-insensitive>.cs` (crear; usuario autorizó migración), `src/ComercioWeb.Datos/Migrations/ComercioWebDbContextModelSnapshot.cs` (modificar; usuario autorizó), `tests/ComercioWeb.Negocio.Tests/Integration/ComercioWebDbContextTests.cs` (modificar)
- Descripción: Implementar las operaciones paginadas de catálogo y persistencia de prioridad, incluyendo borrado físico idempotente de registros permitidos y preservación de tickets con `PrioridadId` nulo. Reforzar unicidad activa sin distinción de mayúsculas y proteger `Media` también en la capa de persistencia.
- Hecho cuando:
	- [x] Prioridades se consultan de 10 en 10 con orden estable y columnas necesarias.
  - [x] Duplicados activos sin distinción de mayúsculas se rechazan; nombres inactivos/eliminados pueden reutilizarse.
  - [x] `Media` no puede editarse, desactivarse ni eliminarse y otras prioridades eliminadas dejan tickets intactos.
  - [x] Tests de CA-2 a CA-7 y CA-9 pasan.

## T-006 · Implementar ViewModels y pantallas MVC de categorías
- Estado: [x] hecha
- Cubre: RF-1, RF-2, RF-3, RF-4, RNF-1, RNF-4, CA-1, CA-2, CA-3, CA-4, CA-5, CA-9, CA-17
- Depende de: T-003
- Archivos: `src/ComercioWeb.Web/Controllers/CategoríasController.cs` (crear), `src/ComercioWeb.Web/ViewModels/Categorías/CategoríaViewModel.cs` (crear), `src/ComercioWeb.Web/ViewModels/Categorías/CategoríasListViewModel.cs` (crear), `src/ComercioWeb.Web/Views/Categorías/Index.cshtml` (crear), `src/ComercioWeb.Web/Views/Categorías/Create.cshtml` (crear), `src/ComercioWeb.Web/Views/Categorías/Edit.cshtml` (crear), `src/ComercioWeb.Web/Views/Categorías/Delete.cshtml` (crear), `src/ComercioWeb.Web/Views/Shared/_Layout.cshtml` (modificar)
- Descripción: Crear listado de categorías con búsqueda/filtro por estado, paginación de 10 elementos, formularios validados y confirmación de activación, desactivación y eliminación definitiva. Cada acción del controlador exige rol `Administrador` y `[TienePermiso(Permisos.CrearUsuario)]`, delega a `ICategoríaService` y usa exclusivamente `UrlId` en rutas y formularios.
- Hecho cuando:
	- [x] Administrador puede listar, crear, editar, activar/desactivar y eliminar categorías.
  - [x] Formularios validan en servidor, incluyen antiforgery y confirman las operaciones destructivas.
  - [x] Los ViewModels no exponen entidades y las vistas ofrecen estado vacío/error de forma coherente.
  - [x] Los endpoints pasan `EndpointPermissionVerifier` y pruebas de controlador pasan.

## T-007 · Implementar ViewModels y pantallas MVC de prioridades
- Estado: [x] hecha
- Cubre: RF-5, RF-6, RF-7, RF-8, RF-9, RNF-1, RNF-4, CA-1, CA-2, CA-3, CA-4, CA-6, CA-7, CA-9, CA-17
- Depende de: T-005
- Archivos: `src/ComercioWeb.Web/Controllers/PrioridadesController.cs` (crear), `src/ComercioWeb.Web/ViewModels/Prioridades/PrioridadViewModel.cs` (crear), `src/ComercioWeb.Web/ViewModels/Prioridades/PrioridadesListViewModel.cs` (crear), `src/ComercioWeb.Web/Views/Prioridades/Index.cshtml` (crear), `src/ComercioWeb.Web/Views/Prioridades/Create.cshtml` (crear), `src/ComercioWeb.Web/Views/Prioridades/Edit.cshtml` (crear), `src/ComercioWeb.Web/Views/Prioridades/Delete.cshtml` (crear), `src/ComercioWeb.Web/Views/Shared/_Layout.cshtml` (modificar), `src/ComercioWeb.Negocio/Interfaces/Services/PrioridadParameters.cs` (modificar; filtro autorizado), `src/ComercioWeb.Datos/Repositories/PrioridadRepository.cs` (modificar; filtro autorizado), `tests/ComercioWeb.Web.Tests/Controllers/PrioridadesControllerTests.cs` (crear; autorizado), `tests/ComercioWeb.Negocio.Tests/Integration/ComercioWebDbContextTests.cs` (modificar; autorizado)
- Descripción: Crear listado y formularios de prioridades con filtro de estado, paginación de 10 elementos, validación y confirmación de operaciones. Cada acción del controlador exige rol `Administrador` y `[TienePermiso(Permisos.CrearUsuario)]`; proteger `Media` de cualquier edición, desactivación o eliminación, usar `UrlId` en rutas y delegar reglas al servicio de Negocio.
- Hecho cuando:
	- [x] Administrador puede gestionar prioridades permitidas y `Media` permanece protegida en interfaz y servidor.
  - [x] Formularios incluyen validación, antiforgery y confirmaciones requeridas.
  - [x] Los endpoints pasan el verificador y las pruebas de controlador pasan.

## T-008 · Implementar consultas administrativas de roles y permisos
- Estado: [x] hecha
- Cubre: RF-11, RF-14, RF-19, RNF-1, RNF-2, CA-1, CA-10, CA-11, CA-18
- Depende de: ninguna
- Archivos: `src/ComercioWeb.Negocio/Interfaces/Repositories/IPermissionRepository.cs` (modificar), `src/ComercioWeb.Negocio/Interfaces/Services/IPermissionService.cs` (modificar), `src/ComercioWeb.Negocio/Services/PermissionService.cs` (modificar), `src/ComercioWeb.Datos/Repositories/PermissionRepository.cs` (modificar), `src/ComercioWeb.Web/Controllers/PermisosController.cs` (crear), `src/ComercioWeb.Web/ViewModels/Permisos/PermisosViewModel.cs` (crear), `src/ComercioWeb.Web/Views/Permisos/Index.cshtml` (crear), `src/ComercioWeb.Web/Views/Shared/_Layout.cshtml` (modificar), `tests/ComercioWeb.Negocio.Tests/Services/PermissionServiceTests.cs` (crear), `tests/ComercioWeb.Web.Tests/Controllers/PermisosControllerTests.cs` (crear)
- Descripción: Exponer consultas de solo lectura para el catálogo de permisos, roles existentes y permisos asignados a cada rol. Para usuario seleccionado, distinguir los permisos directos de los heredados por roles, sin duplicar permisos en la presentación; cada acción exige rol `Administrador` y `[TienePermiso(Permisos.CrearUsuario)]`.
- Hecho cuando:
	- [x] La consulta muestra roles y permisos por rol sin permitir modificar asignaciones.
  - [x] Para un usuario se muestran permisos directos y heredados, se deduplican y se indica cada origen.
  - [x] Servicios y repositorios consultan proyecciones necesarias con `CancellationToken`.
  - [x] Las acciones pasan `EndpointPermissionVerifier` y pruebas de servicio/controlador pasan.

## T-009 · Implementar consulta paginada de usuarios para roles y permisos
- Estado: [x] hecha
- Cubre: RF-12, RF-13, RNF-3, CA-12
- Depende de: T-008
- Archivos: `src/ComercioWeb.Negocio/Interfaces/Repositories/IUserAdministrationRepository.cs` (modificar), `src/ComercioWeb.Negocio/Interfaces/Services/IUserAdministrationService.cs` (modificar), `src/ComercioWeb.Negocio/Services/UserAdministrationService.cs` (modificar), `src/ComercioWeb.Datos/Repositories/UserAdministrationRepository.cs` (modificar), `src/ComercioWeb.Web/ViewModels/Roles/UsuariosRolesListViewModel.cs` (crear), `tests/ComercioWeb.Negocio.Tests/Integration/UserAdministrationRepositoryTests.cs` (modificar)
- Descripción: Extender el acceso administrativo existente con una consulta paginada de usuarios limitada a correo y nombre de usuario. Permitir búsqueda por ambos campos, recortar espacios y comparar sin distinguir mayúsculas/minúsculas; incluir al administrador actual como cualquier otro usuario.
- Hecho cuando:
	- [x] Cada página contiene hasta 10 usuarios y proyecta solo correo y nombre de usuario.
  - [x] Búsqueda vacía y sin resultados se manejan correctamente y la paginación mantiene búsqueda/orden.
  - [x] La búsqueda no distingue mayúsculas y recorta espacios extremos.
  - [x] Pruebas de integración de CA-12 pasan.

## T-010 · Implementar asignación individual de roles existentes
- Estado: [x] hecha
- Cubre: RF-15, RF-16, RNF-4, RNF-5, CA-13, CA-14, CA-15, CA-16
- Depende de: T-009
- Archivos: `src/ComercioWeb.Negocio/Interfaces/Repositories/IUserAdministrationRepository.cs` (modificar), `src/ComercioWeb.Negocio/Interfaces/Services/IUserAdministrationService.cs` (modificar), `src/ComercioWeb.Negocio/Services/UserAdministrationService.cs` (modificar), `src/ComercioWeb.Datos/Repositories/UserAdministrationRepository.cs` (modificar), `src/ComercioWeb.Web/Controllers/RolesController.cs` (crear), `src/ComercioWeb.Web/ViewModels/Roles/RolUsuarioViewModel.cs` (crear), `src/ComercioWeb.Web/Views/Roles/Index.cshtml` (crear), `tests/ComercioWeb.Negocio.Tests/Integration/UserAdministrationRepositoryTests.cs` (modificar), `tests/ComercioWeb.Web.Tests/Controllers/RolesControllerTests.cs` (crear)
- Descripción: Permitir agregar y quitar de forma idempotente un rol existente por operación, sin reemplazar los demás roles del usuario. Cada acción exige rol `Administrador` y `[TienePermiso(Permisos.CrearUsuario)]`. Mostrar el selector mínimo paginado, permitir seleccionar al administrador y rechazar la eliminación del rol Administrador cuando sea el último asignado; los cambios no actualizan `SecurityStamp` y se aplican al siguiente inicio de sesión.
- Hecho cuando:
	- [x] Agregar/quitar un rol no altera otros roles y repetir la operación produce el mismo resultado.
  - [x] El administrador actual aparece en la búsqueda y puede gestionar sus asignaciones.
  - [x] No puede quitarse el rol al último administrador, incluso en solicitudes simultáneas/concurrentes.
  - [x] No se cambia `SecurityStamp`; tras nuevo login se emiten permisos según los roles actuales.
  - [x] Formularios usan antiforgery y las pruebas unitarias/integración/controlador pasan.

## T-011 · Verificar navegación, autorización y controles integrales de la spec
- Estado: [x] hecha
- Cubre: RF-19, RNF-1, RNF-4, CA-1, CA-17, CA-18
- Depende de: T-006, T-007, T-008, T-010
- Archivos: `src/ComercioWeb.Web/Views/Shared/_Layout.cshtml` (modificar), `tests/ComercioWeb.Web.Tests/Security/EndpointsPermisosTests.cs` (modificar)
- Descripción: Integrar enlaces administrativos visibles solo cuando corresponda y revisar todas las acciones nuevas con el verificador existente. Comprobar el flujo Post/Redirect/Get, antiforgery, confirmaciones, autorización administrativa y que ningún controlador acceda directamente a Datos.
- Hecho cuando:
	- [x] Enlaces administrativos solo se muestran a usuarios autorizados; los endpoints siguen protegidos en servidor.
	- [x] Cada acción nueva exige rol `Administrador` y `[TienePermiso(Permisos.CrearUsuario)]`, y pasa `EndpointPermissionVerifier`.
  - [x] Todos los POST tienen antiforgery y respetan las confirmaciones requeridas.
  - [x] Pruebas de endpoint y navegación pasan.

## T-012 · Crear pruebas unitarias e integración de administración de catálogos
- Estado: [x] hecha
- Cubre: RF-1 a RF-20, RNF-1 a RNF-7, CA-1 a CA-19
- Depende de: T-002, T-003, T-004, T-005, T-006, T-007, T-008, T-009, T-010, T-011
- Archivos: `tests/ComercioWeb.Negocio.Tests/Services/CategoríaServiceTests.cs` (modificar), `tests/ComercioWeb.Negocio.Tests/Services/PrioridadServiceTests.cs` (modificar), `tests/ComercioWeb.Negocio.Tests/Integration/ComercioWebDbContextTests.cs` (modificar), `tests/ComercioWeb.Negocio.Tests/Integration/UserAdministrationRepositoryTests.cs` (modificar), `tests/ComercioWeb.Web.Tests/Controllers/CategoríasControllerTests.cs` (crear), `tests/ComercioWeb.Web.Tests/Controllers/PrioridadesControllerTests.cs` (crear), `tests/ComercioWeb.Web.Tests/Controllers/RolesControllerTests.cs` (crear), `tests/ComercioWeb.Web.Tests/Controllers/PermisosControllerTests.cs` (crear)
- Descripción: Completar cobertura de reglas de catálogo, unicidad sin casing, reutilización de nombres, protección de `Media`, referencias nulas al borrar, consultas de permisos, paginación, búsqueda, asignación de roles, último administrador y autorización. Ejecutar build, pruebas y formato de la solución según la definición de hecho del proyecto.
- Hecho cuando:
	- [x] Cada RF y CA tiene cobertura verificable en pruebas unitarias, integración o web según corresponda.
  - [x] Las pruebas de persistencia se ejecutan con la configuración SQL Server de pruebas disponible.
  - [x] `dotnet build`, las suites de pruebas aplicables y `dotnet format --verify-no-changes` pasan.
