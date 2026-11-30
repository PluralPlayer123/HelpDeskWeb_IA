# Tareas · Spec 001: Base del proyecto

Generado: 2026-10-31 · Total: 10 tareas

## T-001 · Crear la solución y los proyectos de capas
- Estado: [x] hecha
- Cubre: RF-1, RNF-1, RNF-2, RNF-4, CA-1
- Depende de: ninguna
- Archivos: `ComercioWeb.slnx` (modificar o crear), `src/ComercioWeb.Web/ComercioWeb.Web.csproj` (crear), `src/ComercioWeb.Negocio/ComercioWeb.Negocio.csproj` (crear), `src/ComercioWeb.Datos/ComercioWeb.Datos.csproj` (crear), `src/ComercioWeb.Entidades/ComercioWeb.Entidades.csproj` (crear), `tests/ComercioWeb.Negocio.Tests/ComercioWeb.Negocio.Tests.csproj` (crear), `tests/ComercioWeb.Web.Tests/ComercioWeb.Web.Tests.csproj` (crear)
- Descripción: Crear o transformar la solución en los proyectos definidos por la arquitectura N capas. Configurar .NET 10, C# 14, nullable, advertencias como errores, referencias entre proyectos y los paquetes permitidos en cada proyecto.
- Hecho cuando:
	- [x] La solución contiene los cuatro proyectos de producción y los dos proyectos de pruebas.
  - [x] Las referencias entre proyectos coinciden con `docs/rules.md`, incluida la referencia de `Negocio.Tests` a `Datos`.
  - [x] La solución compila sin advertencias ni errores.
  - [x] Tests de CA-1 pasan.

## T-002 · Implementar las clases comunes y las entidades Identity
- Estado: [x] hecha
- Cubre: RF-3, RF-12, RNF-3
- Depende de: T-001
- Archivos: `src/ComercioWeb.Entidades/Common/EntidadAuditable.cs` (crear), `src/ComercioWeb.Entidades/Usuario.cs` (crear), `src/ComercioWeb.Entidades/Rol.cs` (crear), `src/ComercioWeb.Entidades/Enums/EstadoTicket.cs` (crear)
- Descripción: Crear la base auditable con `Id`, `UrlId`, fechas UTC, usuarios de auditoría y borrado lógico. Definir `Usuario` y `Rol` heredando de las clases Identity permitidas y crear el enum fijo de estados del ticket.
- Hecho cuando:
	- [x] Las entidades usan nombres y tipos definidos en la spec.
  - [x] `Usuario` hereda de `IdentityUser<int>` y `Rol` de `IdentityRole<int>`.
  - [x] `EstadoTicket` contiene `Abierto`, `EnProgreso`, `Resuelto` y `Cerrado`.
  - [x] El proyecto Entidades no referencia EF Core.

## T-003 · Implementar las entidades del dominio de tickets y catálogos
- Estado: [x] hecha
- Cubre: RF-4, RF-5, RF-6, RF-7, RF-8, RF-9, RF-10, CA-3, CA-4, CA-5, CA-6, CA-8
- Depende de: T-002
- Archivos: `src/ComercioWeb.Entidades/Ticket.cs` (crear), `src/ComercioWeb.Entidades/Categoría.cs` (crear), `src/ComercioWeb.Entidades/Prioridad.cs` (crear)
- Descripción: Crear las entidades auditables y sus relaciones de dominio. El ticket debe exigir título, categoría y solicitante; admitir descripción y agente asignado opcionales; iniciar con `Abierto` y prioridad `Media` cuando corresponda. Los catálogos deben incluir nombre, descripción, activación y orden.
- Hecho cuando:
	- [x] Las propiedades cumplen obligatoriedad y límites de la spec.
  - [x] El agente asignado es nullable y el solicitante no lo es.
  - [x] Un ticket nuevo no permite elegir un estado diferente de `Abierto` desde su creación.
  - [x] Categoría y prioridad pueden desactivarse conservando las referencias históricas.
  - [ ] Tests de CA-3 a CA-6 y CA-8 pasan.

## T-004 · Implementar contratos y servicios de negocio
- Estado: [x] hecha
- Cubre: RF-15, RNF-5, CA-4, CA-5, CA-6
- Depende de: T-003
- Archivos: `src/ComercioWeb.Negocio/Interfaces/Repositories/ITicketRepository.cs` (crear), `src/ComercioWeb.Negocio/Interfaces/Repositories/ICategoríaRepository.cs` (crear), `src/ComercioWeb.Negocio/Interfaces/Repositories/IPrioridadRepository.cs` (crear), `src/ComercioWeb.Negocio/Interfaces/Services/ITicketService.cs` (crear), `src/ComercioWeb.Negocio/Interfaces/Services/ICategoríaService.cs` (crear), `src/ComercioWeb.Negocio/Interfaces/Services/IPrioridadService.cs` (crear), `src/ComercioWeb.Negocio/Services/TicketService.cs` (crear), `src/ComercioWeb.Negocio/Common/Result.cs` (crear), `src/ComercioWeb.Negocio/Common/Result{T}.cs` (crear), `src/ComercioWeb.Negocio/Common/CodigosError.cs` (crear)
- Descripción: Definir las interfaces de repositorio y servicio en Negocio y centralizar las validaciones esperadas mediante `Result`. Los servicios deben validar títulos, descripciones, relaciones y catálogos activos sin acceder a EF Core.
- Hecho cuando:
	- [x] Los contratos usan métodos asíncronos con nombres conforme a las convenciones.
  - [x] Las validaciones no lanzan excepciones para errores esperados.
  - [x] Los servicios no referencian `DbContext` ni tipos de EF Core.
  - [ ] Tests de CA-4 a CA-6 pasan.

## T-005 · Configurar el contexto y el modelo de EF Core
- Estado: [x] hecha
- Cubre: RF-2, RF-3, RF-4, RF-8, RF-9, RF-10, RNF-2, RNF-3, CA-2, CA-8, CA-10
- Depende de: T-003, T-004
- Archivos: `src/ComercioWeb.Datos/Context/ComercioWebDbContext.cs` (crear), `src/ComercioWeb.Datos/Configurations/TicketConfiguration.cs` (crear), `src/ComercioWeb.Datos/Configurations/CategoríaConfiguration.cs` (crear), `src/ComercioWeb.Datos/Configurations/PrioridadConfiguration.cs` (crear), `src/ComercioWeb.Datos/Configurations/UsuarioConfiguration.cs` (crear), `src/ComercioWeb.Datos/Configurations/RolConfiguration.cs` (crear)
- Descripción: Crear el `DbContext` y las configuraciones EF Core para tablas, columnas, claves, relaciones, conversiones ULID, límites, índices únicos filtrados y nivel de compatibilidad 160. Aplicar los filtros globales de entidades auditables.
- Hecho cuando:
	- [x] `UrlId` se persiste como `CHAR(26)` con índice único.
  - [x] Las relaciones de ticket tienen las nulabilidades y restricciones definidas.
  - [x] Los índices únicos de nombre excluyen registros eliminados o inactivos según la regla acordada.
  - [x] El contexto no aparece fuera de Datos.
  - [ ] Tests de CA-2, CA-8 y CA-10 pasan.

## T-006 · Implementar auditoría y borrado lógico
- Estado: [x] hecha
- Cubre: RF-13, RF-14, RNF-5, CA-9, CA-10
- Depende de: T-005
- Archivos: `src/ComercioWeb.Datos/Interceptors/AuditoriaInterceptor.cs` (crear), `src/ComercioWeb.Negocio/Interfaces/Services/IUsuarioActual.cs` (crear), `src/ComercioWeb.Datos/Repositories/TicketRepository.cs` (crear), `src/ComercioWeb.Datos/Repositories/CategoríaRepository.cs` (crear), `src/ComercioWeb.Datos/Repositories/PrioridadRepository.cs` (crear)
- Descripción: Implementar el interceptor que rellena auditoría en UTC, transforma `Remove` en borrado lógico y mantiene la operación idempotente. Implementar los repositorios detrás de las interfaces de Negocio y hacer que las consultas respeten los filtros globales.
- Hecho cuando:
	- [x] Las altas y modificaciones actualizan los campos de auditoría sin asignarlos desde servicios.
  - [x] Eliminar un registro marca `EstaEliminado` y no borra físicamente la fila.
  - [x] Eliminar un registro ya eliminado no produce error.
  - [x] Las consultas normales excluyen registros eliminados.
  - [ ] Tests de CA-9 y CA-10 pasan.

## T-007 · Registrar las capas y configurar SQL Server
- Estado: [x] hecha
- Cubre: RF-2, RF-15, RNF-1, CA-2
- Depende de: T-006
- Archivos: `src/ComercioWeb.Negocio/DependencyInjection.cs` (crear), `src/ComercioWeb.Datos/DependencyInjection.cs` (crear), `src/ComercioWeb.Web/Program.cs` (modificar), `src/ComercioWeb.Web/appsettings.json` (modificar), `src/ComercioWeb.Web/appsettings.Development.json` (modificar), `src/ComercioWeb.Web/appsettings.Test.json` (crear)
- Descripción: Exponer `AddNegocio()` y `AddDatos(configuration)`, registrar repositorios, servicios, interceptor y `DbContext`, y configurar la cadena SQL Server. La configuración de pruebas usará `ConnectionStrings:Test`; el arranque no aplicará migraciones.
- Hecho cuando:
	- [x] La aplicación registra las capas mediante sus métodos de extensión.
  - [x] SQL Server usa compatibilidad 160.
  - [x] Existe una cadena de conexión de pruebas con la clave `ConnectionStrings:Test` sin secretos en el repositorio.
  - [x] No existe código que aplique migraciones automáticamente durante el arranque.

## T-008 · Crear la semilla y la migración inicial
- Estado: [x] hecha
- Cubre: RF-11, RF-16, CA-7, CA-11
- Depende de: T-007
- Archivos: `src/ComercioWeb.Datos/Seed/PrioridadSeed.cs` (crear), `src/ComercioWeb.Datos/Migrations/<migración inicial>.cs` (crear), `src/ComercioWeb.Datos/Migrations/<snapshot>.cs` (crear)
- Descripción: Implementar la semilla idempotente de prioridades y generar una migración EF Core versionada con el esquema, relaciones, índices, filtros y datos iniciales. La migración debe ejecutarse explícitamente mediante las herramientas de EF Core.
- Hecho cuando:
	- [x] Las cuatro prioridades iniciales tienen los nombres y órdenes acordados.
  - [x] Ejecutar la semilla repetidamente no duplica ni elimina prioridades.
  - [x] La migración crea el esquema completo y es versionada.
  - [x] El arranque de la aplicación no ejecuta la migración automáticamente.
  - [ ] Tests de CA-7 y CA-11 pasan.

## T-009 · Crear las pruebas unitarias de negocio
- Estado: [x] hecha
- Cubre: RF-5, RF-6, RF-7, RF-8, RF-10, RNF-5, CA-3, CA-4, CA-5, CA-6, CA-8
- Depende de: T-004
- Archivos: `tests/ComercioWeb.Negocio.Tests/Services/TicketServiceTests.cs` (crear), `tests/ComercioWeb.Negocio.Tests/Services/CategoríaServiceTests.cs` (crear), `tests/ComercioWeb.Negocio.Tests/Services/PrioridadServiceTests.cs` (crear)
- Descripción: Cubrir con xUnit v3 y NSubstitute las reglas de creación, validación, prioridad por defecto, estado inicial, relaciones obligatorias, agente opcional y desactivación de catálogos. Las pruebas deben aislar los servicios mediante sus interfaces.
- Hecho cuando:
	- [x] Existen pruebas para entradas válidas y cada validación esperada.
  - [x] Las dependencias se simulan con NSubstitute.
  - [x] Todas las pruebas unitarias pasan.
  - [x] Tests de CA-3 a CA-6 y CA-8 pasan.

## T-010 · Crear las pruebas de integración de persistencia
- Estado: [x] hecha
- Cubre: RF-2, RF-3, RF-10, RF-11, RF-13, RF-14, RF-16, RF-17, CA-2, CA-7, CA-8, CA-9, CA-10, CA-11, CA-12
- Depende de: T-008
- Archivos: `tests/ComercioWeb.Negocio.Tests/Integration/ComercioWebDbContextTests.cs` (crear), `tests/ComercioWeb.Negocio.Tests/Integration/MigrationTests.cs` (crear), `tests/ComercioWeb.Negocio.Tests/Integration/PrioridadSeedTests.cs` (crear)
- Descripción: Probar contra la instancia SQL Server configurada mediante `ConnectionStrings:Test` la creación del esquema, migraciones, relaciones, conversión de ULID, auditoría, filtros de borrado lógico, índices y semilla. Cada prueba debe preparar y limpiar sus datos sin compartir estado mutable.
- Hecho cuando:
	- [x] Las pruebas verifican la creación y aplicación explícita de migraciones.
  - [x] Se comprueban relaciones obligatorias y opcionales y el almacenamiento de `UrlId`.
  - [x] Se comprueban auditoría UTC, borrado lógico, filtros e idempotencia.
  - [x] La suite de integración pasa con `ConnectionStrings:Test` configurada.
  - [x] Tests de CA-2 y CA-7 a CA-12 pasan.
