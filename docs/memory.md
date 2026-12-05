# Memoria del proyecto

> Claude lee este archivo al inicio de cada sesión y lo actualiza al terminar cada tarea
> o cuando el usuario toma una decisión. Las entradas nuevas van arriba en cada sección.
> Formato de fecha: AAAA-MM-DD.

## Estado actual
- Spec activo: 005 — Comentarios y seguimiento
- Última tarea completada: T-006 de la spec 005 — Mostrar el historial y formularios de comentarios en el detalle.
- Siguiente paso: revisar la siguiente spec pendiente del roadmap, spec 006 — Paneles y notificaciones.

## Specs
| ID | Nombre | Estado | Tareas |
|----|--------|--------|--------|
| 001 | Base del proyecto | terminada | 10/10 |
| 002 | Autenticación y autorización | terminada | 12/12 |
| 003 | Catálogos y administración | terminada | 12/12 |
| 004 | Gestión de tickets | terminada | 8/8 |
| 005 | Comentarios y seguimiento | terminada | 6/6 |
| 006 | Paneles y notificaciones | pendiente | — |

## Decisiones
<!-- Respuestas del usuario a preguntas y elecciones de diseño. Una por entrada. -->
<!-- - AAAA-MM-DD · [spec 001] Pregunta → Decisión. Motivo. -->
- 2026-12-05 · [spec 005/T-006] Validación → build correcto; Web.Tests 100/100, Negocio.Tests 146/146 y `dotnet format --verify-no-changes` correctos. La spec 005 quedó terminada (6/6); siguiente, revisar spec 006.
- 2026-12-05 · [spec 005/T-005] Validación → build correcto; Web.Tests 97/97, Negocio.Tests 146/146 y `dotnet format --verify-no-changes` correctos. Details carga la página solicitada; POST de alta deriva el autor de IUsuarioActual, POST de borrado exige administrador y limita por ambos UrlId. T-006 es la siguiente tarea.
- 2026-12-05 · [spec 005/T-006] Binding del formulario → autorizado un ajuste mínimo a `TicketsController.CreateComment` para enlazar el prefijo `NuevoComentario` y permitir mostrar errores de validación por campo.
- 2026-12-05 · [spec 005/T-004] Códigos de validación → autorizado ampliar el alcance para agregar a `CodigosError.cs` los códigos de comentario vacío y contenido mayor a 500 caracteres.
- 2026-12-05 · [spec 005/T-002] Pruebas de contratos → autorizado crear pruebas de contrato en `ComercioWeb.Negocio.Tests`, aunque no aparezca un archivo de pruebas en la lista de T-002.
- 2026-12-04 · [spec 005] Acceso a comentarios → solo usuarios con acceso existente al ticket según la spec 004 pueden ver y agregar comentarios; no se amplía acceso a agentes asignados.
- 2026-12-04 · [spec 005] Borrado de comentarios → solo el administrador puede borrar comentarios publicados.
- 2026-12-04 · [spec 005] Edición de comentarios → los comentarios publicados no se editan; solo se agregan y pueden borrarse según permisos.
- 2026-12-04 · [spec 005] Alcance de seguimiento → comprende solo el historial de comentarios, no cambios de estado.
- 2026-12-04 · [spec 005] Contenido de comentarios → solo texto, sin archivos adjuntos.
- 2026-12-04 · [spec 005] Longitud de comentarios → máximo 500 caracteres.
- 2026-12-04 · [spec 005] Presentación de comentarios → mostrar texto y autor; no se requiere mostrar fecha y hora.
- 2026-12-04 · [spec 005] Borrado administrativo → el administrador puede borrar cualquier comentario, no solo los propios.
- 2026-12-04 · [spec 005] Alcance de tickets → mantener spec 004; los comentarios se limitan a tickets que el usuario ya puede ver. No ampliar acceso de agentes a tickets asignados en este spec.
- 2026-12-04 · [spec 005] Permisos de comentarios → reutilizar permisos existentes: `Tickets.Detalle` para leer, `Tickets.Crear` para agregar y `Tickets.Eliminar` para borrar como administrador.
- 2026-12-04 · [spec 005] Autor visible → identificar al autor mediante el nombre de usuario.
- 2026-12-04 · [spec 005] Validación de comentarios → rechazar texto vacío o compuesto solo por espacios, después de recortarlos.
- 2026-12-04 · [spec 005] Estados del ticket → permitir agregar comentarios solo cuando el ticket esté Abierto o EnProgreso.
- 2026-12-04 · [spec 004/T-008] Pruebas Home → omitir `HomeControllerTests.cs`; el usuario autorizó no cubrir Home durante T-008.
- 2026-12-04 · [spec 004/T-008] Validación → Web.Tests 92/92, Negocio.Tests 120/120, build y formato correctos; flujo create→listado verificado con servicio simulado, aislamiento de propietario, usuario ajeno y administrador comprobado. No se añadieron pruebas Home por decisión del usuario.
- 2026-12-04 · [spec 004/T-006] Alcance de cambios → limitar implementación a HomeController.cs, Views/Home/Index.cshtml y Views/Shared/_Layout.cshtml; no crear HomeControllerTests.cs.
- 2026-12-04 · [spec 004/T-001] Ámbito de listado de tickets → el controlador pasará usuarioId y esAdministrador a TicketService para que el servicio solicite el alcance correcto; no se inyectará usuario actual en el servicio.
- 2026-12-04 · [spec 004/T-002] Permisos por rol → Solicitante y Agente reciben `Tickets.Ver`, `Tickets.Crear` y `Tickets.Detalle`; Administrador recibe esos tres más `Tickets.Editar` y `Tickets.Eliminar`.
- 2026-12-04 · [spec 004/T-002] Ampliación de alcance → autorizado modificar `PermissionRepository.cs`, pruebas de semilla/autorización y registro DI necesario para implementar y validar la autorización funcional de tickets.
- 2026-12-04 · [spec 004/T-002] Adelanto de endpoints → autorizado crear `TicketsController` con acciones y metadata explícita de permisos en T-002; la lógica de acciones queda para T-004.
- 2026-12-04 · [spec 004/T-002] Validación → build correcto; Negocio.Tests 117/117, Web.Tests 73/73 y `dotnet format --verify-no-changes` correcto.
- 2026-12-04 · [spec 004/T-003] Alcance ampliado → autorizado añadir pruebas de ViewModels en `ComercioWeb.Web.Tests` para validar Data Annotations, listas de selección y ausencia del creador editable.
- 2026-12-04 · [spec 004/T-003] Validación → build correcto; Web.Tests 77/77, Negocio.Tests 117/117 y `dotnet format --verify-no-changes` correcto.
- 2026-12-04 · [spec 004/T-004] Adelanto de T-007 → autorizado ampliar contratos, servicios/repositorios y pruebas para cargar categorías/prioridades activas y destinatarios con rol Administrador o Agente.
- 2026-12-04 · [spec 004/T-004] Identificadores de selecciones → autorizado cambiar los campos de categoría, prioridad y destinatario a `UrlId` (ULID) en ViewModels, contratos/servicios, repositorios y pruebas, conforme a la regla de no exponer IDs internos.
- 2026-12-04 · [spec 004/T-004] Pruebas del controlador → autorizado crear `TicketsControllerTests.cs` y adelantar pruebas de flujo previstas en T-008 para validar T-004.
- 2026-12-04 · [spec 004/T-004] Implementación y validación → controlador sin acceso a repositorios, selecciones con `UrlId`, consultas de opciones adelantadas y protegidas por servicio; build y formato correctos, Negocio.Tests 120/120 y Web.Tests 86/86.
- 2026-12-04 · [spec 004/T-005] Implementación y validación → creadas las vistas Index, Create, Details, Edit y Delete con validación, antiforgery, campos y enlaces por UrlId; build, Web.Tests 86/86 y formato correctos.
- 2026-12-04 · [spec 004/T-006] Implementación y validación → Home muestra “Bienvenido al sistema”; el encabezado público muestra Login/Crear cuenta y usuarios autenticados con claims de permisos acceden al menú Tickets. Build, Web.Tests 86/86 y formato correctos; no se creó archivo de pruebas por decisión del usuario.
- 2026-12-04 · [spec 004/T-007] Validación → se verificaron las consultas adelantadas para categorías/prioridades activas y destinatarios Administrador/Agente; pruebas SQL Server cubren orden, exclusión de inactivos/eliminados y validación individual de roles. Build, Negocio.Tests 120/120, Web.Tests 86/86 y formato pasaron.
- 2026-12-04 · [spec 004/T-001] Campos editables del ticket → el administrador puede editar todos los campos salvo creador y estado.
- 2026-12-04 · [spec 003/T-011] Acceso a creación de usuarios → autorizado exigir también Administrador en `UsuariosController` y condicionar el enlace “Crear usuario” a Administrador + `Usuarios.Crear`, alineando la implementación con la regla administrativa de la spec.
- 2026-12-04 · [spec 003/T-010] Contratos de asignación de roles → autorizado crear DTOs separados en `ComercioWeb.Negocio/Interfaces/Services` y ampliar `UserAdministrationServiceTests.cs` para completar la consulta y operaciones de roles.
- 2026-12-04 · [spec 003/T-009] Consulta paginada → autorizado crear records auxiliares separados en `ComercioWeb.Negocio/Interfaces/Services` y ampliar `UserAdministrationServiceTests.cs` para completar contrato y validación de la consulta paginada.
- 2026-12-04 · [spec 003/T-009] DTOs y prueba de servicio → autorizado crear records auxiliares separados en `ComercioWeb.Negocio/Interfaces/Services` y ampliar `UserAdministrationServiceTests.cs` para completar contrato y validación de la consulta paginada.
- 2026-12-04 · [spec 003/T-008] DTOs de consulta → autorizado crear DTOs separados en `ComercioWeb.Negocio/Interfaces/Services` para respetar la convención de un tipo por archivo.
- 2026-12-04 · [spec 003/T-008] ViewModels auxiliares → autorizado conservar ViewModels de permisos en archivos separados dentro de `ViewModels/Permisos`, conforme a la convención de un tipo por archivo.
- 2026-12-04 · [spec 003/T-008] Selección de usuario → el controlador recibirá `UrlId`; el selector paginado se implementará en T-009.
- 2026-12-04 · [spec 003/T-007] Prueba de persistencia del filtro → autorizado añadir una prueba de integración a `ComercioWebDbContextTests.cs`.
- 2026-12-04 · [spec 003/T-007] Alcance ampliado → autorizado ampliar el contrato/servicio/repositorio de prioridades para filtrar por estado y crear pruebas de controlador fuera de los archivos enumerados.
- 2026-12-04 · [spec 003] Continuación → el usuario eligió implementar T-006, pantallas MVC de categorías.
- 2026-11-30 · [spec 003] Paginación → mostrar 10 elementos por página en los listados paginados.
- 2026-11-30 · [spec 003/T-001] Alcance ampliado → autorizado modificar `TicketService`, `TicketCreationParameters` y pruebas relacionadas para aceptar tickets sin categoría.
- 2026-11-30 · [spec 003/T-002] Alcance ampliado → autorizado añadir tipos auxiliares de parámetros/resultados y pruebas unitarias para completar contratos y validaciones de categorías.
- 2026-11-30 · [spec 003/T-002] Errores de negocio → autorizado ampliar `CodigosError.cs` con códigos de validación y duplicidad de categorías.
- 2026-11-30 · [spec 003/T-002] Persistencia de contratos → autorizado modificar `CategoríaRepository` para implementar los miembros nuevos de `ICategoríaRepository` y mantener compilable la solución; se adelantará parte de T-003.
- 2026-12-04 · [spec 003/T-003] Migración de collation → autorizado añadir una migración EF Core para garantizar unicidad de nombres de categoría sin distinguir mayúsculas/minúsculas.
- 2026-12-04 · [spec 003/T-003] Collation de categorías → `Latin1_General_100_CI_AS` para ignorar casing y distinguir acentos.
- 2026-12-04 · [spec 003/T-004] Alcance ampliado → autorizado crear los records de parámetros/datos para prioridades, actualizar `PrioridadServiceTests.cs` y ampliar `CodigosError.cs` si se requieren para completar contratos y validaciones.
- 2026-12-04 · [spec 003/T-004] Compilación del repositorio → autorizado modificar mínimamente `PrioridadRepository.cs` para implementar los nuevos miembros de `IPrioridadRepository`; las reglas y pruebas de persistencia quedan para T-005.
- 2026-12-04 · [spec 003/T-005] Unicidad case-insensitive → autorizado añadir collation case-insensitive a `Prioridad.Nombre` y generar la migración EF Core con actualización del snapshot.
- 2026-12-04 · [spec 003/T-006] Alcance ampliado → autorizado ampliar los contratos de Negocio/repositorio para búsqueda y filtro por estado de categorías y crear pruebas de controlador fuera de los archivos enumerados.
- 2026-12-04 · [spec 003/T-006] Confirmación de estado → autorizado crear `Views/Categorías/ConfirmarEstado.cshtml` para confirmar activar/desactivar antes del POST protegido con antiforgery.
- 2026-12-04 · [spec 003/T-005] Collation de prioridades → `Latin1_General_100_CI_AS`, consistente con categorías.
- 2026-12-04 · [spec 003/T-004] Regla sobre Media → La capa de negocio compara el nombre canónico `Media` ignorando mayúsculas/minúsculas y rechaza editar, desactivar o eliminar esa prioridad.
- 2026-11-30 · [spec 003] Unicidad de catálogos → comparar nombres de categorías y prioridades sin distinguir mayúsculas/minúsculas.
- 2026-11-30 · [rules.md] Excepción de borrado → autorizado documentar borrado físico definitivo de categorías y prioridades, manteniendo tickets con FK nulas y protegiendo la prioridad `Media`.
- 2026-11-30 · [spec 003] Roles y permisos → el administrador solo gestionará los roles y permisos existentes; no se crearán roles ni permisos personalizados.
- 2026-11-30 · [spec 003] Categorías y prioridades → el administrador también podrá eliminarlas.
- 2026-11-30 · [spec 003] Eliminación de catálogos → permitir eliminación física definitiva de categorías y prioridades incluso cuando ya tengan tickets relacionados; tickets conservados y FKs nulas.
- 2026-11-30 · [spec 003] Referencias al eliminar catálogos → conservar los tickets y dejar nula la referencia a la categoría o prioridad eliminada.
- 2026-11-30 · [spec 003/004] Categoría de tickets → el modelo permite referencias nulas al eliminar y la categoría es opcional al crear tickets; esta decisión sustituye la regla previa de categoría obligatoria.
- 2026-11-30 · [spec 003] Prioridad de tickets → el modelo debe permitir `PrioridadId = null` después de eliminar la prioridad; al crear, se conserva `Media` como valor predeterminado.
- 2026-11-30 · [spec 003] Roles por usuario → un usuario puede tener varios roles existentes asignados simultáneamente.
- 2026-11-30 · [spec 003] Operaciones de catálogos → categorías y prioridades permiten crear, editar, activar/desactivar y eliminar definitivamente.
- 2026-11-30 · [spec 003] Selección para asignar roles → incluir selector/listado mínimo de usuarios; no mostrar ni editar otros datos de usuario.
- 2026-11-30 · [spec 003] Usuario administrador en selección → el usuario autenticado también aparece en el selector para asignarse roles.
- 2026-11-30 · [spec 003] Autorización administrativa → las operaciones de categorías, prioridades, consulta de permisos y asignación de roles son exclusivas del rol `Administrador`.
- 2026-11-30 · [spec 003] Catálogos inactivos → solo categorías y prioridades activas se pueden seleccionar en formularios de tickets; las inactivas se conservan para mostrar historial.
- 2026-11-30 · [spec 003/004] Categoría en nuevos tickets → la categoría también será opcional al crear tickets, sustituyendo la regla anterior de categoría obligatoria.
- 2026-11-30 · [spec 003] Asignación de roles → agregar o quitar roles existentes individualmente, sin reemplazar el conjunto completo de roles del usuario.
- 2026-11-30 · [spec 003] Interfaz de administración → usar pantallas ASP.NET Core MVC con vistas Razor `.cshtml`.
- 2026-11-30 · [spec 003] Datos del selector de usuarios → mostrar solo correo electrónico y nombre de usuario.
- 2026-11-30 · [spec 003] Último administrador → impedir quitar el rol `Administrador` al último usuario que lo tenga.
- 2026-11-30 · [spec 003] Prioridad predeterminada → impedir eliminar `Media`; las demás prioridades pueden eliminarse y sus referencias históricas en tickets quedan nulas.
- 2026-11-30 · [spec 003] Prioridad `Media` → protegerla de edición, desactivación y eliminación para preservar el valor predeterminado.
- 2026-11-30 · [spec 003] Cambio de roles → no actualizar el `SecurityStamp`; los permisos del cambio se reflejan al próximo inicio de sesión.
- 2026-11-30 · [spec 003] Consulta de permisos → mostrar permisos por rol y permisos directos por usuario, sin edición.
- 2026-11-30 · [spec 003] Consulta de permisos directos → reutilizar el selector mínimo de usuarios y mostrar los permisos del usuario seleccionado.
- 2026-11-30 · [spec 003] Selector de usuarios → búsqueda por correo o nombre de usuario y paginación.
- 2026-11-30 · [spec 003] Unicidad de catálogos → nombre único entre registros activos; reutilizable si el registro previo está inactivo.
- 2026-11-30 · [spec 003] Búsqueda de usuarios → ignorar mayúsculas/minúsculas y recortar espacios al inicio y final.
- 2026-11-30 · [spec 003] Autorización de pantallas → reutilizar el permiso existente `Usuarios.Crear`; no agregar nuevos permisos al catálogo.
- 2026-11-30 · [spec 003] Edición de catálogos usados → editar el mismo registro existente; los cambios se reflejan en tickets históricos asociados.
- 2026-11-30 · [spec 003] Activación de catálogos → activar/desactivar requiere confirmación explícita en la interfaz.
- 2026-11-30 · [spec 003] Eliminación de catálogos → eliminar definitivamente requiere confirmación explícita en la interfaz.
- 2026-11-30 · [spec 003] Scope de catálogos y roles → decisiones confirmadas para gestionar categorías, prioridades, consulta de permisos y asignaciones de roles; el objetivo es incorporar estas decisiones en el spec y revisar contradicciones con las reglas anteriores.
- 2026-11-30 · [spec 003] Administración de usuarios → para usuarios existentes solo se gestionará la asignación de roles existentes; se excluyen listado/consulta administrativa, edición de datos, activación/desactivación y eliminación.
- 2026-11-30 · [spec 003] Roles asignables → se permite asignar cualquiera de los roles predefinidos, incluido `Administrador`.
- 2026-11-30 · [spec 003] Permisos → el administrador solo consultará los permisos existentes y sus asignaciones actuales por rol; no modificará estas asignaciones.
- 2026-11-30 · [spec 002] Alcance del administrador inicial → autorizado ampliar el límite anterior y avanzar en orden las tareas pendientes necesarias hasta T-011.
- 2026-11-30 · [spec 002/T-011] Alcance solicitado → terminar T-011 y crear el administrador inicial; no completar T-008, T-010 ni T-012 en esta solicitud.
- 2026-11-30 · [spec 002/T-012] Alcance de tests → autorizado ampliar la lista de archivos de T-012 para crear `AccountServiceTests.cs` y cubrir registro, cambio y recuperación de contraseña.
- 2026-11-30 · [spec 002/T-011] Correo del administrador inicial → usar el correo proporcionado por el usuario como UserName y Email; la contraseña se solicita solo mediante el comando interactivo, sin variable de entorno ni archivo.
- 2026-11-30 · [spec 002/T-011] Pruebas CA-10 → autorizado modificar `tests/ComercioWeb.Web.Tests/Security/AuthorizationTests.cs` para incluir cobertura de la semilla del administrador.
- 2026-11-30 · [spec 002/T-011] Contraseña inicial del administrador → solicitarla dos veces mediante entrada de consola oculta; no incluir credenciales en repositorio, argumentos, configuración ni memoria, y no forzar cambio en el primer inicio. La contraseña compartida previamente se considera expuesta y no se reutiliza.
- 2026-11-30 · [spec 002/T-011] Pruebas de idempotencia → probar idempotencia de creación del administrador en la suite unitaria y diferir la idempotencia de roles a pruebas de integración con base de datos.
- 2026-11-30 · [spec 002/T-011] Base del administrador inicial → autorizado aplicar las migraciones pendientes y crear el administrador en la base LocalDB predeterminada `ComercioWeb`.
- 2026-11-30 · [spec 002/T-008] Acciones de `HomeController` → marcar `Index`, `Privacy` y `Error` con `[AllowAnonymous]` para que las páginas del sitio sean públicas.
- 2026-11-30 · [spec 002/T-010] Permiso de creación de usuarios → añadir `Usuarios.Crear` al catálogo y asignarlo exclusivamente al rol `Administrador`.
- 2026-11-30 · [spec 002/T-010] Ampliación de alcance → autorizado continuar con los archivos auxiliares de catálogo/siembra, servicio/persistencia, DI y pruebas necesarios para asegurar que `Usuarios.Crear` sea exclusivo de Administrador.
- 2026-11-30 · [spec 002/T-010] Servicio administrativo → solo admite los roles Solicitante y Agente, y las cuentas requieren cambio de contraseña en primer inicio.
- 2026-11-30 · [spec 002/T-010] Próxima tarea → continuar con la creación administrativa de usuarios después de cerrar T-008; T-010 no requiere la creación del administrador inicial.
- 2026-11-30 · [spec 002/T-007] Archivos auxiliares de autorización → autorizado crear un claims principal factory para cargar permisos al iniciar sesión y la página MVC de acceso denegado requerida por la configuración de cookies.
- 2026-11-30 · [spec 002/T-009] `PermissionRepository.EnsureAuthorizationDataAsync` → autorizado dividirlo en métodos auxiliares para cumplir el máximo de 30 líneas y actualizar los `SecurityStamp` afectados.
- 2026-11-30 · [spec 002/T-009] `PermissionRepository.EnsureAuthorizationDataAsync` → autorizado dividirlo en métodos auxiliares para cumplir el máximo de 30 líneas y actualizar los `SecurityStamp` afectados.
- 2026-11-30 · [spec 002] Orden de prerrequisitos para administrador inicial → T-008 se difiere porque T-011 depende de T-006 y T-009, y T-009 depende de T-007.
- 2026-11-30 · [interfaces de tickets] Consulta de tickets → título «Consultar Tickets»; tabla con nombre, prioridad, creador y asignado; botones «Detalles», «Eliminar» y «Editar» juntos al final de cada fila. Detalles muestra la información completa y puede verlo cualquier usuario o administrador; editar y eliminar solo el administrador.
- 2026-11-30 · [spec 002/T-006] Alcance actualizado → autorizado modificar el repositorio de permisos y añadir pruebas de integración para completar CA-10 y CA-12.
- 2026-11-30 · [spec 002/T-006] Alcance de implementación → limitar los cambios a los archivos enumerados en T-006; no modificar `IPermissionRepository`/`PermissionRepository` ni añadir `PermissionServiceTests.cs`.
- 2026-10-31 · [interfaces de tickets] Campos de creación → se conservan los campos ya definidos: título obligatorio, descripción opcional, categoría obligatoria, prioridad opcional con Media por defecto, creador tomado del usuario autenticado y destinatario/agente asignado opcional entre Administrador o Agente. No se añaden campos adicionales.
- 2026-10-31 · [interfaces de tickets] Acceso del Agente → tendrá el mismo acceso que un usuario normal: podrá consultar únicamente sus propios tickets y crear tickets; no podrá consultar todos ni editar o borrar tickets.
- 2026-10-31 · [interfaces web] Navegación pública y autenticada → Home mostrará "Bienvenido al sistema"; sin sesión se mostrarán "Crear cuenta" y "Login" en el encabezado; después de iniciar sesión se habilitará el acceso a "Tickets".
- 2026-10-31 · [interfaces de tickets] Destinatario → puede seleccionarse un usuario con rol Administrador o Agente; el campo es opcional y puede quedar vacío. Se conserva `AgenteAsignadoId` como relación de destino.
- 2026-10-31 · [interfaces de tickets] Creador y destinatario → el creador del ticket será siempre el usuario autenticado, sea solicitante o administrador; el destinatario será opcional y podrá ser un administrador o quedar vacío.
- 2026-10-31 · [spec 001/T-004] Repositorio de usuarios → autorizado añadir `IUsuarioRepository` en Negocio para validar solicitante y agente antes de crear tickets.
- 2026-10-31 · [spec 001/T-009] Servicios de catálogos → autorizado ampliar T-004 creando `CategoríaService` y `PrioridadService` con validación y desactivación para poder cubrir las pruebas unitarias de T-009.
- 2026-10-31 · [spec 001/T-004] Parámetros de creación → los servicios reciben parámetros explícitos y construyen internamente las entidades; no reciben entidades completas.
- 2026-10-31 · [spec 001/T-007] Implementación de usuario actual → autorizado añadir `Web/Security/UsuarioActual.cs` basada en `IHttpContextAccessor` para implementar `IUsuarioActual`.
- 2026-10-31 · [spec 001/T-008] Herramientas EF Core → autorizado añadir `Microsoft.EntityFrameworkCore.Design` 10.0.3 en Datos y usar `dotnet-ef` 10.x para generar la migración inicial.
- 2026-10-31 · [spec 001/T-007] Repositorio de usuarios → autorizado añadir `UsuarioRepository.cs` en Datos para implementar `IUsuarioRepository` y resolver `TicketService` mediante DI.
- 2026-10-31 · [spec 001/T-005] Identity EF Core → autorizado volver a añadir `Microsoft.AspNetCore.Identity.EntityFrameworkCore` en Datos para que el contexto herede de `IdentityDbContext<Usuario, Rol, int>`.
- 2026-10-31 · [T-005] `UrlId` se configura mediante conversión de `System.Ulid` a texto fijo de longitud 26 e índice único; el modelo aplica filtros globales de borrado lógico.
- 2026-10-31 · [T-006] El interceptor transforma eliminaciones EF en borrado lógico idempotente y usa `IUsuarioActual` para asignar el usuario de auditoría; las pruebas de infraestructura siguen pendientes.
- 2026-10-31 · [T-007] Las capas se registran mediante `AddNegocio()` y `AddDatos(configuration)`; SQL Server usa compatibilidad 160 y el arranque no aplica migraciones automáticamente. Los tests de CA-2 siguen pendientes.
- 2026-10-31 · [T-008] La migración inicial se generó con `dotnet-ef` 10.0.3 y `UrlId` quedó persistido explícitamente como `char(26)` en las cinco entidades configuradas; la aplicación no ejecuta migraciones al arrancar. Los tests de CA-7/CA-11 siguen pendientes.
- 2026-10-31 · [T-009] La suite unitaria usa xUnit v3 y NSubstitute; se ampliaron CategoríaService y PrioridadService para cubrir validación y desactivación. Resultado: 18 pruebas correctas.
- 2026-10-31 · [spec 002] Creación de cuentas → habrá registro público de solicitantes; agentes y administradores serán creados por un administrador.
- 2026-10-31 · [spec 002] Identificador de acceso → se permitirá iniciar sesión indistintamente con correo electrónico o nombre de usuario.
- 2026-10-31 · [spec 002] Contraseñas → incluir recuperación mediante correo electrónico y cambio de contraseña para usuarios autenticados; queda pendiente definir el mecanismo de envío porque el proyecto no tiene integraciones externas aprobadas.
- 2026-10-31 · [spec 002] Recuperación de contraseña → no se implementará fuera de desarrollo; en `Development` se mostrará el token de recuperación únicamente para pruebas.
- 2026-10-31 · [spec 002] Roles iniciales → crear `Solicitante`, `Agente` y `Administrador`, y sembrar solo permisos base de autenticación y autorización; los permisos de tickets y catálogos quedan para specs posteriores.
- 2026-10-31 · [spec 002] Permisos base → `Cuenta.Registrarse`, `Cuenta.IniciarSesion`, `Cuenta.CerrarSesion`, `Cuenta.CambiarContraseña` y `Cuenta.RecuperarContraseña`.
- 2026-10-31 · [spec 002] Rol del registro público → asignar automáticamente `Solicitante`, sin permitir elegir otro rol durante el registro.
- 2026-10-31 · [spec 002] Política de contraseñas → mínimo 8 caracteres, una mayúscula, una minúscula, un dígito y un carácter no alfanumérico; sin exigir cambios periódicos.
- 2026-10-31 · [spec 002] Bloqueo por intentos fallidos → bloquear la cuenta durante 15 minutos después de 5 intentos fallidos en 15 minutos.
- 2026-10-31 · [spec 002] Cookie de autenticación → sesión de 12 horas y opción `Recordarme` de 30 días.
- 2026-10-31 · [spec 002] Confirmación de cuenta → no será obligatoria; la cuenta queda activa inmediatamente y la confirmación queda para una futura integración.
- 2026-10-31 · [spec 002] Campos de registro público → nombre de usuario, correo electrónico, contraseña y confirmación; el nombre completo se completará después.
- 2026-10-31 · [spec 002] Contraseña de cuentas creadas por administrador → el administrador define una contraseña temporal y el usuario debe cambiarla en su primer inicio de sesión.
- 2026-10-31 · [spec 002] Permisos base por rol → los permisos de autenticación son iguales para todos los roles; `Cuenta.Registrarse` queda disponible únicamente para el flujo público.
- 2026-10-31 · [spec 002] Permisos directos → implementar permisos directos por usuario además de los heredados por rol; ambos se suman y no existen denegaciones.
- 2026-10-31 · [spec 002] Pantallas de autenticación → incluir registro, inicio de sesión, cierre de sesión, cambio de contraseña, recuperación de contraseña y acceso denegado; la administración de usuarios, roles y permisos queda para la spec 003.
- 2026-10-31 · [spec 002] Acceso no autorizado → redirigir al login si no está autenticado y mostrar `Acceso denegado` con HTTP 403 si está autenticado pero no tiene permiso.
- 2026-10-31 · [spec 002] Mensajes de inicio de sesión fallido → mostrar mensajes específicos para usuario inexistente, contraseña incorrecta y cuenta bloqueada.
- 2026-10-31 · [spec 002] Normalización de credenciales → nombre de usuario y correo electrónico serán únicos y se compararán sin distinguir mayúsculas/minúsculas mediante la normalización de Identity.
- 2026-10-31 · [spec 002] Roles asignables por administrador → solo `Solicitante` o `Agente`; la creación de cuentas `Administrador` queda restringida a una operación especial posterior.
- 2026-10-31 · [spec 002] Primer administrador → crear mediante configuración inicial segura y semilla idempotente; debe cambiar la contraseña en el primer inicio de sesión.
- 2026-10-31 · [spec 001] Transformación del proyecto inicial → mover `Proyecto_Agentes.csproj` y su código MVC existente a `src/ComercioWeb.Web`, conservando su funcionalidad mientras se crean las demás capas.
- 2026-10-31 · [spec 001] Dependencia aprobada excepcionalmente → permitir `Microsoft.Data.SqlClient` en Datos para fijar la versión segura de la dependencia transitiva vulnerable de `Microsoft.EntityFrameworkCore.SqlServer`.
- 2026-10-31 · [spec 001] Dependencia de seguridad aprobada excepcionalmente → permitir `System.Security.Cryptography.Pkcs` 9.0.5 en Datos y ambos proyectos de pruebas para corregir NU1902/NU1903.
- 2026-10-31 · [spec 001] Corrección de vulnerabilidad → `System.Security.Cryptography.Pkcs` debe actualizarse a 9.0.21 o posterior porque el rango afectado llega hasta 9.0.20.
- 2026-10-31 · [spec 002] Creación administrativa de usuarios → incluir también la pantalla administrativa en la spec 002; no se pospone a la spec 003.
- 2026-10-31 · [spec 002] Token de recuperación → duración de 1 hora, permitiendo regenerarlo; cada nuevo token invalida el anterior.
- 2026-10-31 · [spec 002] Configuración del administrador inicial → usar `Identity:BootstrapAdmin:UserName`, `Identity:BootstrapAdmin:Email` y `Identity:BootstrapAdmin:TemporaryPassword`.
- 2026-10-31 · [spec 001] Alcance de la base técnica → incluir la solución N capas, proyectos, configuración SQL Server/EF Core, migración inicial, entidades base de auditoría, `Usuario`/`Rol`, pruebas de infraestructura y las entidades iniciales `Ticket`, `Categoría`, `Prioridad` y sus estados.
- 2026-10-31 · [spec 001] Campos iniciales de `Ticket` → título, descripción, estado, prioridad, categoría, solicitante, agente asignado y fechas de auditoría; se dejan fuera número visible, fecha límite, fecha de cierre, archivos adjuntos y seguimiento de cambios.
- 2026-10-31 · [spec 001] Catálogos iniciales → estados `Abierto`, `En progreso`, `Resuelto`, `Cerrado`; prioridades `Baja`, `Media`, `Alta`, `Crítica`; categorías administrables sin valores predefinidos.
- 2026-10-31 · [spec 001] Almacenamiento de estados y prioridades → los estados serán un `enum` fijo; las prioridades serán una entidad administrable con los valores iniciales definidos.
- 2026-10-31 · [spec 001] Campos de `Categoría` y `Prioridad` → `Nombre`, `Descripción`, `EstaActiva` y `Orden`; `Nombre` es obligatorio y único entre registros activos.
- 2026-10-31 · [spec 001] Prioridades iniciales → insertar `Baja` (1), `Media` (2), `Alta` (3) y `Crítica` (4) mediante una semilla idempotente.
- 2026-10-31 · [spec 001] Alcance de `Usuario` y `Rol` → definir entidades compatibles con ASP.NET Core Identity y sus campos de auditoría, sin pantallas ni autenticación; esas funcionalidades quedan para la spec 002.
- 2026-10-31 · [spec 001] Asignación de tickets → el agente asignado es opcional al crear el ticket y puede asignarse posteriormente por un agente o administrador.
- 2026-10-31 · [spec 001] Catálogo requerido al crear tickets → la categoría es obligatoria y la prioridad es opcional, con valor inicial `Media`.
- 2026-10-31 · [spec 001] Validación de `Ticket` → título obligatorio de 1–150 caracteres y descripción opcional de hasta 4000 caracteres.
- 2026-10-31 · [spec 001] Estado inicial de tickets → todo `Ticket` nuevo se crea automáticamente con estado `Abierto`; quien lo crea no puede elegirlo.
- 2026-10-31 · [spec 001] Interfaces → incluir solo infraestructura y contratos internos: entidades, repositorios, servicios, `DbContext`, inyección de dependencias y migración; las pantallas y endpoints quedan para specs posteriores.
- 2026-10-31 · [spec 001] Migraciones → generar una migración EF Core versionada; la aplicación no modifica el esquema automáticamente al arrancar.
- 2026-10-31 · [spec 001] Pruebas → incluir pruebas unitarias de servicios y reglas de dominio, más pruebas de integración del `DbContext`, migraciones, relaciones, filtros de borrado lógico y semilla de prioridades.
- 2026-10-31 · [spec 001] Entorno de integración → usar una instancia SQL Server local configurada mediante `ConnectionStrings:Test`.
- 2026-10-31 · [spec 001] Proyecto para integración → `ComercioWeb.Negocio.Tests` podrá referenciar también `ComercioWeb.Datos` para probar `DbContext`, migraciones y persistencia.
- 2026-10-31 · [spec 001] Cambio confirmado en `rules.md` → `ComercioWeb.Negocio.Tests` puede referenciar `Datos` para las pruebas de integración requeridas.
- 2026-10-31 · [spec 001] Solicitante de tickets → todo `Ticket` debe tener un `Usuario` solicitante obligatorio.
- 2026-10-31 · [spec 001] Catálogos asociados a tickets → `Categoría` y `Prioridad` no se eliminan físicamente; se marcan inactivas mediante borrado lógico y los tickets existentes conservan la referencia.
- 2026-10-31 · [proyecto] Tipos de usuario → solicitante, agente de soporte y administrador. El administrador gestionará usuarios, categorías, prioridades y permisos; el solicitante creará y consultará sus tickets; el agente los atenderá y actualizará.
- 2026-10-31 · [proyecto] Alcance de la primera versión → autenticación, creación y consulta de tickets, bandeja de agentes, estados, prioridades, categorías, comentarios y administración de usuarios, roles, permisos, categorías y prioridades.
- 2026-10-31 · [proyecto] Integraciones externas → ninguna en la primera versión; la aplicación será autocontenida y las notificaciones se consultarán dentro del sistema.
- 2026-10-31 · [proyecto] Organización → una sola organización en el MVP; todos los usuarios pertenecerán al mismo entorno y no habrá aislamiento multi-organización.
- 2026-10-31 · [rules] Stack base → C# 14, .NET 10, aplicación web con ASP.NET Core, Bootstrap 5 en el frontend.
- 2026-10-31 · [rules] Arquitectura → patrón N capas.
- 2026-10-31 · [rules] Modelo de interfaz → ASP.NET Core MVC con vistas Razor.
- 2026-10-31 · [rules] Principios obligatorios → todo el código debe ser mantenible, idempotente y escalable (criterios concretos en rules.md §4).
- 2026-10-31 · [rules] Idioma de los nombres → mixto: el negocio en español y la mecánica técnica en inglés (tabla en rules.md §2.1). Se aplican las convenciones de mayúsculas estándar de C#.
- 2026-10-31 · [rules] Comentarios y mensajes de commit → en español.
- 2026-10-31 · [rules] Base de datos → SQL Server.
- 2026-10-31 · [rules] Acceso a datos → Entity Framework Core 10 con migraciones. El `DbContext` solo vive en la capa de datos, detrás de repositorios.
- 2026-10-31 · [rules] Nombre del proyecto → ComercioWeb.
- 2026-10-31 · [rules] Estructura de capas → Web, Negocio, Datos y Entidades. Las interfaces de repositorio viven en Negocio y las implementa Datos (rules.md §3).
- 2026-10-31 · [rules] Carpetas dentro de cada proyecto → organizadas por tipo (rules.md §3.4).
- 2026-10-31 · [rules] Framework de pruebas → xUnit.
- 2026-10-31 · [rules] Simulación en pruebas → NSubstitute.
- 2026-10-31 · [rules] Nombres en la base de datos → convención por defecto de EF Core: tablas en PascalCase plural y columnas iguales a las propiedades.
- 2026-10-31 · [rules] Claves primarias → `int` IDENTITY. Las URLs visibles usan un campo `UrlId` con un ULID; el `Id` interno no se expone. ULID con la librería `Ulid` de Cysharp, guardado como `CHAR(26)` con índice único y generado en la capa de negocio (rules.md §3.3).
- 2026-10-31 · [rules] Errores esperados → patrón Result propio en la capa de negocio. Las excepciones solo se usan para fallos inesperados, con un manejador global (rules.md §5.1).
- 2026-10-31 · [rules] Validación → Data Annotations en los ViewModels con validación en el cliente (jQuery Validation de la plantilla MVC) y reglas de negocio en los servicios mediante Result (rules.md §5.2).
- 2026-10-31 · [rules] Autenticación → ASP.NET Core Identity con cookies y vistas MVC propias.
- 2026-10-31 · [rules] Autorización → roles con permisos más permisos directos por usuario (se suman, sin denegar). Tablas propias `Permisos`, `RolPermisos` y `UsuarioPermisos`. Cada endpoint exige `[TienePermiso]` o `[AllowAnonymous]` explícito, todo está cerrado por defecto (rules.md §3.5).
- 2026-10-31 · [rules] Verificación de permisos en endpoints → doble: una prueba en el nuevo proyecto `ComercioWeb.Web.Tests` y una comprobación al arrancar en `Program.cs`, ambas con la misma clase verificadora.
- 2026-10-31 · [rules] Aplicación de cambios de permisos → se actualiza el `SecurityStamp` de los usuarios afectados y la cookie se revalida cada 5 minutos (configurable).
- 2026-10-31 · [rules] `Usuario` y `Rol` → viven en Entidades y heredan de `IdentityUser<int>` e `IdentityRole<int>` (paquete `Microsoft.Extensions.Identity.Stores`).
- 2026-10-31 · [rules] Claves de Data Protection → en SQL Server mediante EF Core, para poder escalar a varias instancias.
- 2026-10-31 · [rules] Campos comunes → auditoría y borrado lógico mediante la clase base `EntidadAuditable`, un interceptor de EF Core y un filtro global. Fechas en UTC (rules.md §3.3).
- 2026-10-31 · [rules] Logs → solo `ILogger` nativo con mensajes estructurados (rules.md §5.3).
- 2026-10-31 · [rules] Versiones → la versión de SQL Server en producción aún no está definida; se usa el nivel de compatibilidad 160 (2022). xUnit v3 (paquete `xunit.v3`), Bootstrap 5.3.x y paquetes de Microsoft en 10.x.
- 2026-10-31 · [rules] Estilo de C# → nullable activado, advertencias como errores, namespaces de archivo, constructores primarios, clases sealed, métodos de máximo 30 líneas y 4 parámetros, llaves siempre (rules.md §5.4).

## Aprendizajes
<!-- Cosas descubiertas al implementar que conviene recordar: errores, trucos, limitaciones. -->
<!-- - AAAA-MM-DD · [T-003] Descripción breve. -->
- 2026-12-05 · [spec 005/T-004] ComentarioService valida acceso del solicitante/administrador, mide el máximo después de recortar, permite lectura de tickets cerrados y crea solo en Abierto/EnProgreso; el borrado se limita a administradores. Build, 238/238 tests y formato pasaron.
- 2026-12-05 · [spec 005/T-003] El repositorio pagina por Ticket.UrlId y ordena FechaCreacion/Id descendente; para borrar, resuelve primero el ticket con filtros y luego ignora solo el filtro de comentario, manteniendo idempotencia y aislamiento. Build, 221/221 tests y formato pasaron.
- 2026-12-05 · [spec 005/T-002] `ComentarioTicketData` es la proyección interna para acceso/estado; los parámetros de alta llevan UsuarioId y EsAdministrador, y el repositorio limita el borrado por ticket y comentario. Build, 217/217 tests y formato pasaron.
- 2026-12-05 · [spec 005/T-001] `Comentario` hereda el filtro global y el borrado lógico de `EntidadAuditable`; la migración crea FKs restrictivas e índices convencionales para TicketId/UsuarioId más UrlId único. Build, suite completa 213/213 y formato pasaron.
- 2026-12-04 · [spec 004/T-001] TicketRepository proyecta listados y detalle sin exponer entidades; TicketService recibe explícitamente usuarioId/esAdministrador para determinar alcance y requiere administración para editar/borrar. Build, Negocio.Tests 117/117, Web.Tests 69/69 y formato completo pasaron.
- 2026-12-04 · [spec 003/T-012] Se ampliaron unitarias, SQL Server LocalDB y controladores; `GetAdministrationDataAsync` fusiona permisos directos/heredados y deduplica por nombre conservando origen/roles. Build, Negocio.Tests 106/106, Web.Tests 69/69 y formato completo pasaron.
- 2026-12-04 · [spec 003/T-007] `PrioridadesQuery.EstaActiva` se filtra en el repositorio antes del conteo y la paginación; la protección de `Media` sigue en servicio/repositorio y la interfaz oculta las operaciones correspondientes. Build, 126 tests y formato pasaron.
- 2026-12-04 · [spec 003/T-006] Las pantallas de categorías ya existían aunque la tarea seguía pendiente; se completó el control explícito de rol, la presentación del error de consulta y las pruebas MVC. La suite completa pasó y `dotnet format --verify-no-changes` quedó limpio.
- 2026-11-30 · [T-006] La evaluación y semilla de permisos existentes residen en `IPermissionRepository`/`PermissionRepository`; no hay pruebas de permisos, y T-006 sigue en curso porque el alcance autorizado no permite añadirlas ni modificar esos archivos.
- 2026-10-31 · [T-001] El proveedor SQL Server arrastraba `System.Security.Cryptography.Pkcs`; el rango vulnerable terminaba en 9.0.20 y el build quedó corregido fijando 9.0.21.
- 2026-10-31 · [T-002] El paquete `Ulid` 1.4.1 expone el tipo como `System.Ulid`; no utiliza un namespace `Ulid` importable.
- 2026-10-31 · [T-003] Las validaciones de longitud y relaciones se centralizarán en los servicios de negocio de T-004; las entidades mantienen el estado inicial `Abierto` y el agente asignado opcional.
- 2026-10-31 · [T-004] Los servicios reciben records de parámetros de creación y construyen internamente las entidades; se añadió `IUsuarioRepository` para validar solicitante y agente. No había tests implementados todavía en `ComercioWeb.Negocio.Tests`.
- 2026-11-30 · [T-006] `AuthorizationSeed` es la fuente única de roles; la semilla es idempotente y acumula permisos heredados y directos. Las pruebas de integración crean bases LocalDB únicas y las eliminan al terminar.
- 2026-12-04 · [spec 003/T-002] Se adelantó la implementación base de `CategoríaRepository` por autorización del usuario; T-003 debe completar unicidad robusta ante casing/concurrencia y pruebas de persistencia.
- 2026-12-04 · [spec 003/T-003] La migración `CategoriaNombreCaseInsensitive` configura collation CI_AS en `Categorías.Nombre`; el índice único filtrado activo existente hace cumplir duplicidad en base de datos. Tres pruebas de integración pasaron (unicidad/reutilización, paginación, borrado idempotente/SetNull); el build completo pasó. La verificación de formato se canceló y quedó sin validar.
- 2026-12-04 · [spec 003/T-004] Se añadieron contratos y servicio de administración de prioridades; 13 pruebas unitarias, build completo y formato de Negocio, Datos y Negocio.Tests pasaron. `PrioridadRepository` contiene el CRUD/paginación base autorizado; la integridad de persistencia y protección de `Media` se validarán en T-005.
- 2026-12-04 · [spec 003/T-005] Migración `PrioridadNombreCaseInsensitive` configura la collation CI_AS de `Prioridades.Nombre`. El repositorio protege `Media` también ante llamadas directas; cuatro pruebas LocalDB cubren unicidad/reutilización, paginación, protección e idempotencia/SetNull. Build y formato de Datos y Negocio.Tests pasaron.
- 2026-11-30 · [T-007] ASP.NET Core Identity usa `IUserClaimsPrincipalFactory<Usuario>` al crear la identidad; el handler de permisos debe consultar solo claims, no la base de datos por petición.
- 2026-11-30 · [T-009] La semilla de permisos actualiza el `SecurityStamp` de los usuarios de roles afectados; `ChangePasswordAsync` de Identity también lo actualiza y la validación de cookie usa el intervalo configurable de `Authentication:Cookie:SecurityStampValidationMinutes`.
- 2026-11-30 · [T-008] `EndpointPermissionVerifier` inspecciona la metadata de acciones MVC mediante `IActionDescriptorCollectionProvider`; el verificador se ejecuta en `Program.cs` y las pruebas reutilizan la misma clase. La comprobación de startup pasó antes de fallar la conexión SQL Server 4060 durante la semilla.
- 2026-11-30 · [T-010] `Usuarios.Crear` se asigna solo a Administrador; la prueba de integración de la semilla verifica exclusividad, y el repositorio de Identity marca cuentas administrativamente creadas con `DebeCambiarContraseña = true`.

## Pendientes y dudas abiertas
<!-- Preguntas que quedaron sin resolver o deuda técnica detectada. -->
- T-011: falta configurar una contraseña nueva como `Identity__BootstrapAdmin__Password` fuera del repositorio y disponer de la base SQL Server/migraciones para crear y verificar el administrador real. El secret de arranque de aplicación no se guarda en Git.
- T-011: las migraciones pendientes ya se aplicaron a LocalDB `ComercioWeb` y se sembraron roles/permisos; la creación del administrador falló con `PasswordRequiresDigit` y `PasswordRequiresUpper`. Configurar una contraseña local que cumpla la política y reintentar la semilla idempotente.
- T-011: la idempotencia de roles requiere prueba de integración con base de datos.
- T-011: falta configurar una contraseña nueva como `Identity__BootstrapAdmin__Password` fuera del repositorio y disponer de la base SQL Server/migraciones para crear y verificar el administrador real.
- Definir la versión de SQL Server en producción y, si es posterior a 2022, subir el nivel de compatibilidad en rules.md.
