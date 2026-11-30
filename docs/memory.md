# Memoria del proyecto

> Claude lee este archivo al inicio de cada sesión y lo actualiza al terminar cada tarea
> o cuando el usuario toma una decisión. Las entradas nuevas van arriba en cada sección.
> Formato de fecha: AAAA-MM-DD.

## Estado actual
- Spec activo: 002 — Autenticación y autorización
- Última tarea completada: T-005 de la spec 002 — Implementar cierre, cambio y recuperación de contraseña
- Siguiente paso: implementar T-006 de la spec 002.

## Specs
| ID | Nombre | Estado | Tareas |
|----|--------|--------|--------|
| 001 | Base del proyecto | terminada | 10/10 |
| 002 | Autenticación y autorización | en curso | 5/12 |
| 003 | Catálogos y administración | pendiente | — |
| 004 | Gestión de tickets | pendiente | — |
| 005 | Comentarios y seguimiento | pendiente | — |
| 006 | Paneles y notificaciones | pendiente | — |

## Decisiones
<!-- Respuestas del usuario a preguntas y elecciones de diseño. Una por entrada. -->
<!-- - AAAA-MM-DD · [spec 001] Pregunta → Decisión. Motivo. -->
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
- 2026-10-31 · [T-001] El proveedor SQL Server arrastraba `System.Security.Cryptography.Pkcs`; el rango vulnerable terminaba en 9.0.20 y el build quedó corregido fijando 9.0.21.
- 2026-10-31 · [T-002] El paquete `Ulid` 1.4.1 expone el tipo como `System.Ulid`; no utiliza un namespace `Ulid` importable.
- 2026-10-31 · [T-003] Las validaciones de longitud y relaciones se centralizarán en los servicios de negocio de T-004; las entidades mantienen el estado inicial `Abierto` y el agente asignado opcional.
- 2026-10-31 · [T-004] Los servicios reciben records de parámetros de creación y construyen internamente las entidades; se añadió `IUsuarioRepository` para validar solicitante y agente. No había tests implementados todavía en `ComercioWeb.Negocio.Tests`.

## Pendientes y dudas abiertas
<!-- Preguntas que quedaron sin resolver o deuda técnica detectada. -->
- Definir la versión de SQL Server en producción y, si es posterior a 2022, subir el nivel de compatibilidad en rules.md.
