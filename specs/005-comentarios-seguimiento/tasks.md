# Tareas · Spec 005: Comentarios y seguimiento

Generado: 2026-12-04 · Total: 6 tareas

## T-001 · Crear la entidad y persistencia base de comentarios
- Estado: [x] hecha
- Cubre: RF-7, RNF-6, CA-7, CA-9
- Depende de: spec 004
- Archivos: `src/ComercioWeb.Entidades/Comentario.cs` (crear), `src/ComercioWeb.Datos/Context/ComercioWebDbContext.cs` (modificar), `src/ComercioWeb.Datos/Configurations/ComentarioConfiguration.cs` (crear), `src/ComercioWeb.Datos/Migrations/<migración comentarios>.cs` (crear), `src/ComercioWeb.Datos/Migrations/ComercioWebDbContextModelSnapshot.cs` (modificar), `tests/ComercioWeb.Negocio.Tests/Integration/ComercioWebDbContextTests.cs` (modificar), `tests/ComercioWeb.Negocio.Tests/Integration/MigrationTests.cs` (modificar)
- Descripción: Crear `Comentario` como entidad auditable con `UrlId`, referencia requerida al ticket y al usuario autor, y contenido de hasta 500 caracteres. Configurar la tabla `Comentarios`, sus claves e índices, y generar una migración compatible con el esquema existente; no se deben exponer IDs internos en la interfaz.
- Hecho cuando:
	- [x] ~~El esquema persiste comentarios con referencias requeridas a tickets y usuarios.~~
  - [x] ~~La entidad aplica filtro y auditoría existentes, incluido borrado lógico.~~
  - [x] ~~La migración crea el esquema esperado y pasa la suite de migraciones.~~
  - [x] ~~Tests de CA-7 y CA-9 pasan.~~

## T-002 · Definir contratos y datos de consulta de comentarios
- Estado: [x] hecha
- Cubre: RF-1, RF-2, RF-3, RF-5, RF-8, RNF-5
- Depende de: T-001
- Archivos: `src/ComercioWeb.Negocio/Interfaces/Repositories/IComentarioRepository.cs` (crear), `src/ComercioWeb.Negocio/Interfaces/Services/IComentarioService.cs` (crear), `src/ComercioWeb.Negocio/Interfaces/Services/ComentarioData.cs` (crear), `src/ComercioWeb.Negocio/Interfaces/Services/ComentarioQuery.cs` (crear), `src/ComercioWeb.Negocio/Interfaces/Services/ComentarioCreationParameters.cs` (crear), `src/ComercioWeb.Negocio/Interfaces/Services/ComentarioTicketData.cs` (crear), `src/ComercioWeb.Negocio/Common/CodigosError.cs` (modificar)
- Descripción: Definir contratos asíncronos para consultar páginas de comentarios, validar el contexto del ticket, agregar un comentario y eliminarlo por `UrlId` restringido al ticket indicado. Los datos de lectura incluyen solo el contenido y nombre de usuario del autor; parámetros de escritura reciben la identidad autenticada y nunca un autor editable desde UI. Los errores esperados se expresan mediante `Result`.
- Hecho cuando:
	- [x] ~~Los contratos usan `UrlId`, `CancellationToken` y DTOs sin entidades expuestas.~~
  - [x] ~~La consulta admite número de página y devuelve datos mínimos ordenables de forma estable.~~
  - [x] ~~Los códigos y resultados cubren ticket/comentario inexistente, acceso denegado y estado no permitido.~~
  - [x] ~~Tests de contrato/servicio asociados a CA-1, CA-2, CA-3 y CA-8 pasan.~~

## T-003 · Implementar las consultas y operaciones de persistencia de comentarios
- Estado: [x] hecha
- Cubre: RF-1, RF-2, RF-7, RNF-3, RNF-5, CA-1, CA-2, CA-7
- Depende de: T-001, T-002
- Archivos: `src/ComercioWeb.Datos/Repositories/ComentarioRepository.cs` (crear), `src/ComercioWeb.Datos/DependencyInjection.cs` (modificar), `tests/ComercioWeb.Negocio.Tests/Integration/ComercioWebDbContextTests.cs` (modificar)
- Descripción: Implementar consultas paginadas de 10 comentarios que excluyan borrados lógicos, filtren por `Ticket.UrlId`, proyecten el nombre de usuario y ordenen por fecha descendente con desempate estable por Id descendente. Implementar alta y eliminación lógica idempotente, verificando que el `UrlId` del comentario pertenece al ticket de la ruta.
- Hecho cuando:
	- [x] ~~Las páginas contienen como máximo 10 registros y el orden es recientes primero, estable ante fechas iguales.~~
  - [x] ~~No se consultan comentarios eliminados ni de otro ticket.~~
  - [x] ~~La proyección incluye texto y UserName del autor sin cargar entidades para la interfaz.~~
  - [x] ~~Repetir una eliminación no produce error y el comentario queda excluido de consultas normales.~~
  - [x] ~~Tests de persistencia para CA-1, CA-2, CA-7 y CA-9 pasan.~~

## T-004 · Implementar las reglas de negocio de comentarios
- Estado: [x] hecha
- Cubre: RF-1, RF-3, RF-4, RF-5, RF-6, RF-7, RF-8, RNF-2, RNF-5, RNF-6, CA-1, CA-3, CA-4, CA-5, CA-6, CA-7, CA-8, CA-9
- Depende de: T-002, T-003
- Archivos: `src/ComercioWeb.Negocio/Services/ComentarioService.cs` (crear), `src/ComercioWeb.Negocio/DependencyInjection.cs` (modificar), `tests/ComercioWeb.Negocio.Tests/Services/ComentarioServiceTests.cs` (crear), `tests/ComercioWeb.Negocio.Tests/Integration/ComentarioServiceIntegrationTests.cs` (crear)
- Descripción: Implementar autorización según el acceso existente del ticket en spec 004, validación de contenido recortado y longitud, asignación del autor autenticado, y rechazo de altas en tickets Resueltos o Cerrados. Permitir eliminación solo a administradores; los comentarios publicados no son editables y las eliminaciones lógicas deben ser idempotentes. La integración debe probar persistir un comentario y recuperarlo luego del servicio.
- Hecho cuando:
	- [x] ~~Solo usuarios que pueden consultar el ticket consultan y agregan comentarios; la visibilidad de tickets no se amplía.~~
  - [x] ~~Texto vacío, solo espacios o mayor a 500 caracteres se rechaza; texto válido se recorta y persiste con el autor autenticado.~~
  - [x] ~~Solo se agrega a tickets Abiertos o EnProgreso; leer comentarios continúa disponible para tickets cerrados si el usuario tiene acceso.~~
  - [x] ~~No existe operación de edición; usuarios no administradores no pueden borrar y administradores pueden borrar cualquier comentario.~~
  - [x] ~~El flujo de crear y consultar después confirma persistencia, y pasan tests de CA-1 y CA-3 a CA-9.~~

## T-005 · Integrar comentarios en las acciones y modelos de tickets
- Estado: [x] hecha
- Cubre: RF-1, RF-2, RF-3, RF-4, RF-5, RF-7, RF-8, RNF-2, RNF-4, CA-1, CA-2, CA-3, CA-4, CA-5, CA-6, CA-7, CA-8, CA-9
- Depende de: T-004
- Archivos: `src/ComercioWeb.Web/Controllers/TicketsController.cs` (modificar), `src/ComercioWeb.Web/ViewModels/Tickets/TicketDetailsViewModel.cs` (modificar), `src/ComercioWeb.Web/ViewModels/Tickets/CrearComentarioViewModel.cs` (crear), `src/ComercioWeb.Web/ViewModels/Tickets/ComentarioViewModel.cs` (crear), `tests/ComercioWeb.Web.Tests/Controllers/TicketsControllerTests.cs` (modificar), `tests/ComercioWeb.Web.Tests/Security/EndpointsPermisosTests.cs` (modificar)
- Descripción: Enriquecer el detalle del ticket con la página solicitada del historial y añadir acciones POST para crear y eliminar comentarios. Usar `Tickets.Detalle` para lectura, `Tickets.Crear` para agregar y `Tickets.Eliminar` más rol Administrador para borrar; aplicar antiforgery, model binding y Post/Redirect/Get. Restringir el borrado al ticket y comentario identificados conjuntamente.
- Hecho cuando:
  - [x] ~~El detalle conserva la autorización de spec 004 y carga los comentarios de la página elegida.~~
  - [x] ~~Las acciones POST delegan al servicio, conservan validaciones y redirigen a un destino coherente.~~
  - [x] ~~La identidad del autor no procede del ViewModel ni del formulario.~~
  - [x] ~~Permisos, rol administrativo y antiforgery quedan comprobados por tests.~~
  - [x] ~~Tests de CA-1, CA-3, CA-5, CA-7 y CA-8 pasan.~~

## T-006 · Mostrar el historial y formularios de comentarios en el detalle
- Estado: [x] hecha
- Cubre: RF-1, RF-2, RF-3, RF-4, RF-6, RF-7, RNF-1, RNF-3, RNF-4, RNF-7, CA-1, CA-2, CA-3, CA-4, CA-5, CA-6, CA-7, CA-8, CA-9
- Depende de: T-005
- Archivos: `src/ComercioWeb.Web/Views/Tickets/Details.cshtml` (modificar), `tests/ComercioWeb.Web.Tests/Views/TicketsViewTests.cs` (modificar), `tests/ComercioWeb.Web.Tests/ViewModels/ComentarioViewModelTests.cs` (crear)
- Descripción: Mostrar el historial de comentarios con texto y nombre de usuario, páginas de 10 en orden reciente primero, y formulario de alta únicamente para tickets Abiertos o EnProgreso. Solo los administradores verán la acción de eliminación; no se mostrarán fecha/hora ni controles de edición. Incluir validación y antiforgery mediante los Tag Helpers MVC existentes.
- Hecho cuando:
  - [x] ~~La interfaz presenta el historial, paginación y formulario acorde con permisos y estado.~~
  - [x] ~~Solo el administrador ve controles de borrado y ningún usuario ve controles de edición.~~
  - [x] ~~La UI muestra errores sin perder el contenido introducido y no expone IDs internos.~~
  - [x] ~~Build, suite completa de pruebas y `dotnet format --verify-no-changes` pasan; tests de CA-1 a CA-9 pasan.~~
