# Spec 001: Base del proyecto

- Estado: en curso
- Depende de: ninguno

## 1. Objetivo
Establecer la base técnica de la aplicación de tickets para una sola organización, transformando el proyecto inicial en una solución con arquitectura N capas, persistencia SQL Server y modelo de dominio preparado para las funcionalidades posteriores. La base debe incluir el modelo inicial de tickets, catálogos y usuarios, junto con las reglas comunes de auditoría y borrado lógico.

## 2. Alcance
### Incluye
- Crear la solución con las capas Web, Negocio, Datos y Entidades, además de sus proyectos de pruebas.
- Configurar SQL Server, Entity Framework Core 10, migraciones y el nivel de compatibilidad 160.
- Implementar las entidades auditables iniciales `Ticket`, `Categoría` y `Prioridad`, y el enum de estados de ticket.
- Definir `Usuario` y `Rol` compatibles con ASP.NET Core Identity, con sus campos de auditoría, sin implementar todavía autenticación ni pantallas.
- Implementar repositorios, servicios, registro de dependencias, auditoría, borrado lógico, filtros globales y la migración inicial.
- Sembrar de forma idempotente las prioridades `Baja`, `Media`, `Alta` y `Crítica`.
- Añadir pruebas unitarias de servicios y reglas de dominio y pruebas de integración de persistencia.

### No incluye
- Pantallas, controladores, páginas o endpoints de tickets, categorías o prioridades.
- Registro, inicio de sesión, gestión de sesiones, autorización, roles efectivos o permisos.
- Comentarios, archivos adjuntos, seguimiento de cambios, número visible, fecha límite o fecha de cierre de tickets.
- Valores iniciales para categorías.
- Aplicación automática de migraciones al arrancar la aplicación.

## 3. Usuarios y roles
- Solicitante: se representa en el modelo como usuario propietario obligatorio de un ticket. Sus operaciones de interfaz se implementarán en specs posteriores.
- Agente de soporte: se representa como usuario que puede quedar asignado a un ticket. Sus operaciones de interfaz se implementarán en specs posteriores.
- Administrador: se representa mediante el modelo de roles y usuarios. La administración se implementará en specs posteriores.

## 4. Requisitos funcionales
- **RF-1** El sistema debe estar organizado en proyectos de Web, Negocio, Datos, Entidades y pruebas, respetando las dependencias permitidas.
- **RF-2** El sistema debe persistir el modelo mediante SQL Server y Entity Framework Core 10 con compatibilidad 160.
- **RF-3** Toda entidad de negocio auditable debe tener `Id` interno, `UrlId` ULID y los campos definidos por `EntidadAuditable`.
- **RF-4** El sistema debe permitir representar un `Ticket` con título, descripción, estado, prioridad, categoría, solicitante y agente asignado opcional.
- **RF-5** El título de un ticket debe ser obligatorio y tener entre 1 y 150 caracteres; la descripción debe ser opcional y admitir hasta 4000 caracteres.
- **RF-6** La categoría de un ticket puede ser opcional en la entrada y la prioridad puede ser opcional, tomando `Media` como valor inicial.
- **RF-7** Todo ticket nuevo debe iniciar automáticamente en estado `Abierto`; el estado no debe ser proporcionado por quien lo crea.
- **RF-8** El solicitante de un ticket debe ser un `Usuario` obligatorio; el agente asignado debe poder quedar vacío y asignarse posteriormente.
- **RF-9** El sistema debe representar los estados `Abierto`, `En progreso`, `Resuelto` y `Cerrado` mediante un enum fijo.
- **RF-10** `Categoría` y `Prioridad` deben incluir `Nombre`, `Descripción`, `EstaActiva` y `Orden`; el nombre debe ser obligatorio y único entre registros activos.
- **RF-11** El sistema debe sembrar idempotentemente las prioridades `Baja` (1), `Media` (2), `Alta` (3) y `Crítica` (4), sin duplicarlas.
- **RF-12** Las entidades `Usuario` y `Rol` deben ser compatibles con ASP.NET Core Identity e incluir sus campos de auditoría, sin implementar autenticación en este spec.
- **RF-13** El sistema debe registrar y aplicar auditoría en UTC mediante el interceptor de EF Core, y convertir las eliminaciones en borrado lógico.
- **RF-14** El sistema debe excluir globalmente las entidades eliminadas y permitir reutilizar claves de negocio de registros inactivos mediante índices únicos filtrados.
- **RF-15** El sistema debe exponer contratos internos de repositorios y servicios y registrar cada capa mediante sus métodos de extensión de inyección de dependencias.
- **RF-16** El sistema debe incluir una migración EF Core versionada, que no se aplique automáticamente al arrancar.
- **RF-17** El sistema debe contar con pruebas unitarias de servicios y reglas de dominio y pruebas de integración de `DbContext`, migraciones, relaciones, filtros de borrado lógico y semilla de prioridades.

## 5. Requisitos no funcionales
- **RNF-1** La solución debe usar exclusivamente las tecnologías y dependencias permitidas en `docs/rules.md`.
- **RNF-2** Las capas deben respetar las dependencias definidas; `DbContext`, `DbSet` y tipos de EF Core solo pueden existir en Datos.
- **RNF-3** Las rutas, ViewModels y contratos públicos futuros deben usar `UrlId`; el `Id` interno no debe exponerse.
- **RNF-4** El código debe mantener nullable activado, advertencias como errores, namespaces de archivo, clases `sealed`, métodos de máximo 30 líneas y cuatro parámetros como máximo.
- **RNF-5** La configuración debe ser idempotente y las operaciones esperadas deben devolver el `Result` propio de Negocio en lugar de excepciones.

## 6. Modelo de datos
| Entidad | Campo | Tipo | Reglas |
|---------|-------|------|--------|
| `EntidadAuditable` | `Id` | `int` | Clave primaria interna IDENTITY. |
| `EntidadAuditable` | `UrlId` | `Ulid` | Obligatorio, único, persistido como `CHAR(26)`. |
| `EntidadAuditable` | `FechaCreacion`, `FechaModificacion` | `DateTime` | UTC; se rellenan mediante interceptor. |
| `EntidadAuditable` | `CreadoPorId`, `ModificadoPorId` | `int?` | Usuario que realiza la operación, cuando exista. |
| `EntidadAuditable` | `EstaEliminado` | `bool` | Borrado lógico; excluido por filtro global. |
| `EntidadAuditable` | `FechaEliminacion` | `DateTime?` | UTC; se informa al eliminar lógicamente. |
| `Ticket` | `Título` | `string` | Obligatorio, entre 1 y 150 caracteres. |
| `Ticket` | `Descripción` | `string?` | Opcional, máximo 4000 caracteres. |
| `Ticket` | `Estado` | `EstadoTicket` | Obligatorio; valor inicial `Abierto`. |
| `Ticket` | `PrioridadId` | `int?` | Valor inicial `Media`; puede quedar nulo si se elimina la prioridad. |
| `Ticket` | `CategoríaId` | `int?` | Opcional; puede quedar nulo si se elimina la categoría. |
| `Ticket` | `SolicitanteId` | `int` | Obligatorio; referencia a `Usuario`. |
| `Ticket` | `AgenteAsignadoId` | `int?` | Opcional; referencia a `Usuario`. |
| `Categoría` | `Nombre`, `Descripción` | `string` | Nombre obligatorio y único entre registros activos. |
| `Categoría` | `EstaActiva` | `bool` | Permite desactivar sin borrar físicamente. |
| `Categoría` | `Orden` | `int` | Orden de presentación del catálogo. |
| `Prioridad` | `Nombre`, `Descripción` | `string` | Nombre obligatorio y único entre registros activos. |
| `Prioridad` | `EstaActiva` | `bool` | Permite desactivar sin borrar físicamente. |
| `Prioridad` | `Orden` | `int` | Orden inicial: Baja 1, Media 2, Alta 3, Crítica 4. |
| `Usuario` | Identity + auditoría | — | Hereda de `IdentityUser<int>` y declara los campos de auditoría requeridos. |
| `Rol` | Identity + auditoría | — | Hereda de `IdentityRole<int>` y declara los campos de auditoría requeridos. |

Las tablas de negocio usarán nombres PascalCase plurales y columnas iguales a las propiedades. `UrlId` tendrá índice único. Las referencias a catálogos asociados se conservarán cuando estos se desactiven.

## 7. Interfaces
- `IUsuarioActual` → proporciona el usuario actual a la auditoría.
- Interfaces de repositorio y servicio para las entidades incluidas, con métodos asíncronos y uso de `UrlId` en las operaciones expuestas.
- `ComercioWebDbContext` → contexto de EF Core en la capa Datos.
- `AddNegocio()` y `AddDatos(configuration)` → registro de dependencias de las capas.
- Migración EF Core versionada → creación del esquema, relaciones, índices, filtros y semilla de prioridades.

No se incluyen endpoints, controladores, vistas MVC ni páginas de interfaz en este spec.

## 8. Criterios de aceptación
- **CA-1** Dado un repositorio nuevo, cuando se compila la solución, entonces existen las capas y proyectos definidos y se respetan sus dependencias permitidas.
- **CA-2** Dada una configuración SQL Server válida, cuando se crea el `DbContext`, entonces usa EF Core con nivel de compatibilidad 160.
- **CA-3** Dado un `Ticket` válido sin estado ni prioridad explícitos, cuando el servicio lo crea, entonces queda en estado `Abierto` y con prioridad `Media`.
- **CA-4** Dado un ticket sin categoría o sin solicitante, cuando se intenta crear, entonces la operación falla con un `Result` de validación.
- **CA-5** Dado un título de más de 150 caracteres o una descripción de más de 4000, cuando se valida el ticket, entonces la operación falla con un `Result` de validación.
- **CA-6** Dado un ticket sin agente asignado, cuando se persiste, entonces se guarda correctamente con la relación opcional vacía.
- **CA-7** Dada una prioridad existente, cuando se ejecuta la semilla una o varias veces, entonces existen exactamente las cuatro prioridades iniciales sin duplicados y con su orden correcto.
- **CA-8** Dada una categoría o prioridad asociada a tickets, cuando se desactiva, entonces no se elimina físicamente y los tickets conservan su referencia.
- **CA-9** Dado un registro auditable eliminado, cuando se consulta mediante el contexto, entonces queda excluido por el filtro global.
- **CA-10** Dado un registro eliminado con una clave de negocio, cuando se crea otro activo con esa clave, entonces el índice filtrado permite la creación.
- **CA-11** Dada una migración pendiente, cuando se inspecciona el arranque de la aplicación, entonces no se aplica automáticamente.
- **CA-12** Dadas las pruebas de infraestructura, cuando se ejecuta la suite, entonces cubre contexto, migración, relaciones, borrado lógico y semilla.

## 9. Casos límite y errores
- Un nombre vacío o duplicado entre registros activos debe producir un error de validación y no persistirse.
- Intentar crear un ticket con una categoría inexistente o eliminada debe producir un error de validación.
- Intentar asignar un agente inexistente debe producir un error de validación.
- Eliminar lógicamente un registro ya eliminado debe ser idempotente y no producir error.
- Ejecutar repetidamente la semilla no debe duplicar ni borrar prioridades existentes.
- Las fechas de auditoría deben permanecer en UTC.
- Los fallos esperados deben expresarse mediante `Result`; las excepciones quedan reservadas para fallos inesperados.

## 10. Preguntas abiertas
- Definir la versión de SQL Server en producción y, si es posterior a 2022, revisar el nivel de compatibilidad.
