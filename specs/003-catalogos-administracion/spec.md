# Spec 003: Catálogos y administración

- Estado: terminado
- Depende de: 002-autenticacion-autorizacion

## 1. Objetivo
Permitir al administrador gestionar categorías y prioridades, consultar la configuración existente de permisos y asignar los roles existentes a usuarios. La administración se realizará desde pantallas MVC y mantendrá consistentes los tickets históricos cuando cambien o se eliminen sus referencias de catálogo.

## 2. Alcance
### Incluye
- Pantallas administrativas MVC con vistas Razor para categorías, prioridades, permisos y asignación de roles.
- Crear, editar, activar, desactivar y eliminar definitivamente categorías.
- Crear, editar, activar, desactivar y eliminar definitivamente prioridades, excepto `Media`, protegida contra edición, desactivación y eliminación.
- Nombre único entre registros activos, permitiendo reutilizarlo si el registro previo está inactivo.
- Conservar tickets al eliminar una categoría o prioridad y establecer en `null` la referencia correspondiente.
- Mostrar catálogos inactivos en datos históricos; solo los activos se ofrecen en formularios de tickets.
- Categoría opcional al crear tickets y `Media` como prioridad predeterminada.
- Consultar roles y permisos existentes y asignaciones por rol; no crear ni modificar roles o permisos.
- Consultar permisos directos del usuario seleccionado además de los heredados por rol.
- Selector de usuarios para roles/permisos que muestra solo correo y nombre de usuario, con búsqueda y paginación de 10 elementos por página.
- Agregar/quitar individualmente roles existentes; varios simultáneos; el administrador puede seleccionarse.
- Impedir quitar el rol Administrador al último usuario que lo tenga.
- Los cambios de roles se reflejan al próximo inicio de sesión; no actualizar `SecurityStamp`.
- Todas las interfaces/operaciones requieren rol Administrador y reutilizan `Usuarios.Crear`.
- Confirmación explícita para activar/desactivar y eliminar catálogos.

### No incluye
- Crear roles o permisos personalizados, modificar asignaciones de permisos por rol ni asignar permisos directos.
- Consultar/editar otros datos de usuario, activar/desactivar cuentas o eliminarlas.
- Aplicar cambios de roles a sesiones abiertas antes del siguiente inicio de sesión.
- Correo, papelera de recuperación de catálogos o funcionalidades de tickets fuera de esta spec y la 004.

## 3. Usuarios y roles
- Administrador: gestiona categorías y prioridades, consulta permisos existentes y asigna roles existentes.
- Solicitante y Agente: no acceden a las pantallas administrativas.
- Roles asignables: `Solicitante`, `Agente`, `Administrador`; un usuario puede tener varios.

## 4. Requisitos funcionales
- **RF-1** Consultar categorías paginadas de 10 elementos con nombre, descripción, estado y orden.
- **RF-2** Crear/editar categorías; nombre obligatorio y único sin distinguir mayúsculas/minúsculas entre activas, descripción opcional y orden.
- **RF-3** Activar/desactivar categorías con confirmación; inactivas no seleccionables en tickets nuevos/editados y visibles históricamente.
- **RF-4** Eliminar categorías definitivamente con confirmación, conservando tickets y poniendo `CategoriaId` en null.
- **RF-5** Consultar prioridades paginadas de 10 elementos con nombre, descripción, estado y orden.
- **RF-6** Crear/editar prioridades con nombre obligatorio y único sin distinguir mayúsculas/minúsculas entre activas, descripción opcional y orden.
- **RF-7** Activar/desactivar prioridades con confirmación; inactivas no seleccionables y visibles en históricos.
- **RF-8** Proteger `Media` de edición, desactivación y eliminación.
- **RF-9** Eliminar definitivamente otras prioridades con confirmación, conservando tickets y poniendo `PrioridadId` en null.
- **RF-10** Permitir reutilizar nombres de catálogos inactivos o eliminados.
- **RF-11** Consultar roles, permisos existentes y asignaciones por rol, en modo de solo lectura.
- **RF-12** Seleccionar usuarios mediante lista paginada de 10 elementos y buscable por correo o nombre de usuario, mostrando solo esos campos.
- **RF-13** Búsqueda sin distinción de mayúsculas y recortando espacios extremos.
- **RF-14** Mostrar roles, permisos directos y heredados del usuario seleccionado, sin duplicados y distinguiendo su origen.
- **RF-15** Agregar/quitar individualmente roles existentes sin reemplazar el resto.
- **RF-16** Permitir que el administrador gestione sus propias asignaciones de roles.
- **RF-17** Rechazar quitar Administrador al último usuario con ese rol.
- **RF-18** Los cambios de rol surten efecto en permisos al próximo inicio de sesión, sin actualizar SecurityStamp.
- **RF-19** Proteger todas las acciones con rol Administrador y permiso existente `Usuarios.Crear`.
- **RF-20** Tickets nuevos aceptan categoría opcional, usan `Media` por defecto y solo ofrecen catálogos activos.

## 5. Requisitos no funcionales
- **RNF-1** ASP.NET Core MVC con controladores y vistas Razor `.cshtml`.
- **RNF-2** Controladores delegan a servicios; no acceden a repositorios ni `DbContext`.
- **RNF-3** Listados paginados muestran 10 elementos por página, consultan solo datos necesarios y aceptan `CancellationToken`.
- **RNF-4** POST/Redirect/GET, antiforgery e idempotencia en cambios de catálogo y roles.
- **RNF-5** Errores esperados mediante `Result`; no exponer excepciones de base de datos.
- **RNF-6** La eliminación definitiva mantiene tickets y FKs nulas según `docs/rules.md`.
- **RNF-7** Respetar stack, dependencias, arquitectura y convenciones del proyecto.

## 6. Modelo de datos
| Entidad | Campo | Tipo | Reglas |
|---------|-------|------|--------|
| `Categoría` | `Nombre` | `string` | Obligatorio, hasta 150 caracteres; único entre activos sin distinguir mayúsculas/minúsculas. |
| `Categoría` | `Descripción` | `string?` | Opcional, hasta 4000 caracteres. |
| `Categoría` | `EstaActiva` | `bool` | Solo activas seleccionables en tickets. |
| `Categoría` | `Orden` | `int` | Orden de presentación. |
| `Prioridad` | `Nombre` | `string` | Obligatorio, hasta 150 caracteres; único entre activos sin distinguir mayúsculas/minúsculas; `Media` protegida. |
| `Prioridad` | `Descripción` | `string?` | Opcional, hasta 4000 caracteres. |
| `Prioridad` | `EstaActiva` | `bool` | Solo activas seleccionables; `Media` no se desactiva. |
| `Prioridad` | `Orden` | `int` | Orden de presentación. |
| `Ticket` | `CategoriaId` | `int?` | Opcional en creación y nulo al eliminar categoría. |
| `Ticket` | `PrioridadId` | `int?` | Predeterminado a `Media`; nulo al eliminar otra prioridad. |
| `Usuario` | roles | muchos a muchos | Solo roles existentes; varios por usuario. |
| `Usuario` | permisos directos | muchos a muchos | Consulta solamente en esta spec. |

## 7. Interfaces
- `CategoríasController`: listar, crear, editar, activar/desactivar y eliminar categorías.
- `PrioridadesController`: listar, crear, editar, activar/desactivar y eliminar prioridades; protege `Media`.
- `RolesController`: listar usuarios con paginación/búsqueda y agregar/quitar roles existentes.
- `PermisosController`: consultar catálogo/asignaciones por rol y permisos directos/heredados del usuario seleccionado.
- Todas las acciones administrativas reutilizan `Usuarios.Crear`; formularios POST incluyen antiforgery y confirmaciones.

## 8. Criterios de aceptación
- **CA-1** No administrador que accede a pantalla/acción administrativa recibe acceso denegado.
- **CA-2** Administrador obtiene categorías/prioridades paginadas de 10 elementos y ordenadas.
- **CA-3** Nombres activos duplicados se rechazan sin distinguir mayúsculas/minúsculas; se pueden reutilizar nombres inactivos o eliminados.
- **CA-4** Catálogos inactivos no aparecen como opción en tickets, pero se muestran en históricos.
- **CA-5** Eliminar categoría usada conserva tickets y pone `CategoriaId` en null.
- **CA-6** `Media` no puede editarse, desactivarse ni eliminarse.
- **CA-7** Eliminar otra prioridad usada conserva tickets y pone `PrioridadId` en null.
- **CA-8** Ticket nuevo admite categoría nula y usa `Media` si no se elige prioridad.
- **CA-9** Editar catálogo usado actualiza su etiqueta en históricos.
- **CA-10** La consulta muestra roles, catálogo y asignaciones de permisos sin edición.
- **CA-11** Para usuario seleccionado se muestran permisos directos y heredados, sin duplicados.
- **CA-12** Búsqueda de usuario ignora casing y espacios extremos y pagina resultados de 10 elementos.
- **CA-13** Agregar/quitar rol modifica solo esa asignación.
- **CA-14** Administrador puede seleccionarse y gestionar sus roles.
- **CA-15** No se puede quitar Administrador al último usuario que lo tiene.
- **CA-16** Cambio de roles no actualiza permisos de una sesión abierta, pero sí en próximo inicio.
- **CA-17** POST sin antiforgery válido o confirmación requerida no ejecuta la operación.
- **CA-18** Todas las acciones nuevas pasan `EndpointPermissionVerifier`.
- **CA-19** Pruebas unitarias e integración de la spec pasan.

## 9. Casos límite y errores
- `Media` no se elimina, renombra ni desactiva.
- Eliminar repetidamente un catálogo inexistente/eliminado no provoca excepción inesperada.
- Borrado físico nunca elimina tickets ni deja referencias inválidas; la FK queda nula.
- Los duplicados se comparan sin casing y se protegen frente a concurrencia mediante índice único filtrado.
- Edición del mismo registro se refleja en tickets históricos.
- No se puede quitar el rol al último administrador, incluso si es quien se lo intenta quitar.
- Búsqueda vacía pagina resultados; búsqueda sin coincidencias presenta estado vacío.
- Permisos con origen directo y heredado se muestran una vez y distinguiendo su origen.

## 10. Preguntas abiertas
- Ninguna.
