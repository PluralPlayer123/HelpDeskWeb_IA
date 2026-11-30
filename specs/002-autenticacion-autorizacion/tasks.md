# Tareas · Spec 002: Autenticación y autorización

Generado: 2026-10-31 · Total: 12 tareas

## T-001 · Configurar Identity y el almacenamiento de autorización
- Estado: [x] hecha
- Cubre: RF-11, RF-12, RNF-1, RF-19, CA-10
- Depende de: ninguna
- Archivos: `src/ComercioWeb.Datos/Context/ComercioWebDbContext.cs` (modificar), `src/ComercioWeb.Datos/Configurations/IdentityConfiguration.cs` (crear), `src/ComercioWeb.Entidades/Usuario.cs` (modificar), `src/ComercioWeb.Entidades/Rol.cs` (modificar), `src/ComercioWeb.Datos/Migrations/<migración Identity>.cs` (crear)
- Descripción: Integrar `Usuario` y `Rol` con ASP.NET Core Identity y configurar las tablas propias `Permisos`, `RolPermisos` y `UsuarioPermisos`. Establecer unicidad y normalización del correo electrónico y preparar la migración necesaria sobre la base de la spec 001.
- Hecho cuando:
	- [x] `ComercioWebDbContext` hereda de la base Identity correspondiente y conserva el modelo de la spec 001.
  - [x] Las relaciones de roles, permisos y usuarios tienen claves e índices únicos.
  - [x] La migración se genera sin modificar otras tablas fuera del alcance.
  - [x] Tests de CA-10 pasan.

## T-002 · Configurar políticas de contraseña, bloqueo y cookies
- Estado: [x] hecha
- Cubre: RF-5, RF-6, RF-7, RNF-1, CA-5, CA-6
- Depende de: T-001
- Archivos: `src/ComercioWeb.Web/Security/IdentityOptionsConfiguration.cs` (crear), `src/ComercioWeb.Web/Security/CookieConfiguration.cs` (crear), `src/ComercioWeb.Web/Program.cs` (modificar), `src/ComercioWeb.Web/appsettings.json` (modificar)
- Descripción: Configurar Identity para exigir 8 caracteres, mayúscula, minúscula, dígito y carácter no alfanumérico. Configurar bloqueo tras 5 intentos en 15 minutos durante 15 minutos y cookies de 12 horas o 30 días con `Recordarme`.
- Hecho cuando:
	- [x] La política rechaza contraseñas que incumplen cualquiera de las reglas.
  - [x] Los intentos fallidos activan el bloqueo con los límites acordados.
  - [x] Las duraciones de cookie coinciden con la spec.
  - [x] La configuración compila y las pruebas existentes pasan.

## T-003 · Implementar los servicios de cuenta y contratos de autenticación
- Estado: [x] hecha
- Cubre: RF-1, RF-2, RF-3, RF-4, RF-8, RF-9, RF-18, RF-19, RNF-5, CA-1, CA-2, CA-3, CA-4, CA-7, CA-8, CA-9
- Depende de: T-002
- Archivos: `src/ComercioWeb.Negocio/Interfaces/Services/IAccountService.cs` (crear), `src/ComercioWeb.Negocio/Interfaces/Services/IAuthenticationService.cs` (crear), `src/ComercioWeb.Negocio/Services/AccountService.cs` (crear), `src/ComercioWeb.Negocio/Services/AuthenticationService.cs` (crear), `src/ComercioWeb.Negocio/Common/CodigosError.cs` (modificar)
- Descripción: Crear los contratos y servicios de negocio para registro, inicio, cierre, cambio y recuperación de contraseña. El registro asigna `Solicitante`, la autenticación acepta correo electrónico y los errores esperados se devuelven mediante `Result`.
- Hecho cuando:
	- [x] Los servicios no contienen lógica en controladores ni acceden directamente a `DbContext`.
  - [x] El registro no permite elegir roles y activa inmediatamente la cuenta.
  - [x] El inicio acepta correo electrónico y diferencia los errores definidos.
  - [x] Las cuentas temporales fuerzan el cambio de contraseña.
  - [x] La solución compila, las pruebas existentes pasan y el formato Web es correcto.

## T-004 · Implementar el registro y el inicio de sesión MVC
- Estado: [x] hecha
- Cubre: RF-1, RF-2, RF-3, RF-4, RF-20, CA-1, CA-2, CA-3, CA-4
- Depende de: T-003
- Archivos: `src/ComercioWeb.Web/Controllers/RegistroController.cs` (crear), `src/ComercioWeb.Web/Controllers/CuentaController.cs` (crear), `src/ComercioWeb.Web/ViewModels/Cuenta/RegistroViewModel.cs` (crear), `src/ComercioWeb.Web/ViewModels/Cuenta/LoginViewModel.cs` (crear), `src/ComercioWeb.Web/Views/Registro/Index.cshtml` (crear), `src/ComercioWeb.Web/Views/Cuenta/Login.cshtml` (crear)
- Descripción: Crear las acciones MVC y ViewModels para registro e inicio de sesión usando únicamente correo electrónico y contraseña. Aplicar Data Annotations, antiforgery, mensajes de validación y redirección segura después del inicio.
- Hecho cuando:
	- [x] Los formularios contienen los campos definidos y validan en servidor y cliente.
  - [x] El registro siempre crea un solicitante.
  - [x] El login funciona con correo electrónico y muestra los mensajes acordados.
  - [x] Los controladores delegan la lógica a servicios.
  - [x] La solución compila, las pruebas existentes pasan y el formato Web es correcto.

## T-005 · Implementar cierre, cambio y recuperación de contraseña
- Estado: [x] hecha
- Cubre: RF-4, RF-8, RF-9, RF-20, RNF-4, CA-7, CA-8, CA-9
- Depende de: T-003, T-004
- Archivos: `src/ComercioWeb.Web/Controllers/CuentaController.cs` (modificar), `src/ComercioWeb.Web/ViewModels/Cuenta/CambiarContraseñaViewModel.cs` (crear), `src/ComercioWeb.Web/ViewModels/Cuenta/RecuperarContraseñaViewModel.cs` (crear), `src/ComercioWeb.Web/Views/Cuenta/Logout.cshtml` (crear), `src/ComercioWeb.Web/Views/Cuenta/CambiarContraseña.cshtml` (crear), `src/ComercioWeb.Web/Views/Cuenta/RecuperarContraseña.cshtml` (crear), `src/ComercioWeb.Web/Views/Cuenta/RestablecerContraseña.cshtml` (crear)
- Descripción: Implementar cierre de sesión, cambio autenticado y recuperación con tokens de una hora. En `Development` se mostrará el token; en otros entornos no se expondrá ni se registrará, y cada nuevo token invalidará el anterior.
- Hecho cuando:
	- [x] Cerrar sesión invalida la cookie actual.
  - [x] Cambiar contraseña invalida las sesiones anteriores mediante `SecurityStamp`.
  - [x] El token expira en una hora, es de un solo uso y se invalida al regenerar otro.
  - [x] El token solo se muestra en `Development`.
  - [x] La solución compila, las pruebas existentes pasan y el formato Web es correcto.

## T-006 · Implementar permisos, roles y evaluación acumulativa
- Estado: [~] en curso
- Cubre: RF-11, RF-12, RF-13, RF-14, RNF-2, RNF-6, CA-10, CA-12
- Depende de: T-001
- Archivos: `src/ComercioWeb.Entidades/Security/Permisos.cs` (crear), `src/ComercioWeb.Entidades/Permiso.cs` (crear), `src/ComercioWeb.Entidades/RolPermiso.cs` (crear), `src/ComercioWeb.Entidades/UsuarioPermiso.cs` (crear), `src/ComercioWeb.Negocio/Interfaces/Services/IPermissionService.cs` (crear), `src/ComercioWeb.Negocio/Services/PermissionService.cs` (crear), `src/ComercioWeb.Datos/Seed/AuthorizationSeed.cs` (crear)
- Descripción: Definir el catálogo de permisos base y la semilla idempotente de roles, permisos y relaciones. Implementar la evaluación que suma permisos de roles y permisos directos, sin soportar denegaciones.
- Hecho cuando:
  - [ ] Existen los cinco permisos `Cuenta.*` definidos en la spec.
  - [ ] Se crean los tres roles requeridos sin duplicados.
  - [ ] Los tres roles reciben los permisos base y el registro solo se usa en el flujo público.
  - [ ] Un permiso directo o heredado autoriza y no existe una denegación.
  - [ ] Tests de CA-10 y CA-12 pasan.

## T-007 · Implementar el atributo y la política de permisos
- Estado: [ ] pendiente
- Cubre: RF-15, RF-16, RNF-2, CA-11, CA-13, CA-14
- Depende de: T-006
- Archivos: `src/ComercioWeb.Web/Security/TienePermisoAttribute.cs` (crear), `src/ComercioWeb.Web/Security/TienePermisoAuthorizationHandler.cs` (crear), `src/ComercioWeb.Web/Security/PermisoPolicyProvider.cs` (crear), `src/ComercioWeb.Web/Security/AuthorizationConfiguration.cs` (crear)
- Descripción: Crear el atributo y los componentes de políticas para exigir permisos en endpoints MVC. Configurar el comportamiento de autenticación y autorización para redirigir al login o mostrar HTTP 403 según corresponda.
- Hecho cuando:
  - [ ] Un endpoint protegido requiere el permiso declarado en `[TienePermiso]`.
  - [ ] Un visitante se redirige al login.
  - [ ] Un usuario autenticado sin permiso recibe HTTP 403.
  - [ ] La política no concede acceso por ausencia de permiso.
  - [ ] Tests de CA-13 y CA-14 pasan.

## T-008 · Implementar el verificador de endpoints protegidos
- Estado: [ ] pendiente
- Cubre: RF-15, RF-16, RNF-2, RNF-7, CA-11, CA-16
- Depende de: T-007
- Archivos: `src/ComercioWeb.Web/Security/EndpointPermissionVerifier.cs` (crear), `src/ComercioWeb.Web/Program.cs` (modificar), `tests/ComercioWeb.Web.Tests/Security/EndpointsPermisosTests.cs` (crear)
- Descripción: Crear la clase verificadora común que inspecciona todos los endpoints MVC y exige `[TienePermiso]` o `[AllowAnonymous]`. Ejecutarla al arrancar y reutilizarla en las pruebas, sin excepciones para endpoints nuevos.
- Hecho cuando:
  - [ ] Un endpoint sin metadata explícita provoca un fallo de verificación.
  - [ ] La misma clase se usa en `Program.cs` y en `EndpointsPermisosTests`.
  - [ ] Todos los endpoints de autenticación tienen metadata explícita.
  - [ ] Tests de CA-11 y CA-16 pasan.

## T-009 · Implementar revalidación de cookie y SecurityStamp
- Estado: [ ] pendiente
- Cubre: RF-17, RNF-6, CA-7, CA-15
- Depende de: T-006, T-007
- Archivos: `src/ComercioWeb.Web/Security/PermissionCookieEvents.cs` (crear), `src/ComercioWeb.Web/Security/SecurityStampConfiguration.cs` (crear), `src/ComercioWeb.Web/Program.cs` (modificar)
- Descripción: Configurar la revalidación de la cookie cada 5 minutos y actualizar el `SecurityStamp` cuando cambien permisos o contraseñas. Mantener el intervalo configurable sin duplicar la configuración de Identity.
- Hecho cuando:
  - [ ] Los cambios relevantes invalidan o revalidan las sesiones afectadas.
  - [ ] La revalidación ocurre como máximo cada 5 minutos por configuración predeterminada.
  - [ ] El cambio de contraseña obliga a revalidar la cookie.
  - [ ] Tests de CA-7 y CA-15 pasan.

## T-010 · Implementar la creación administrativa de usuarios
- Estado: [ ] pendiente
- Cubre: RF-9, RF-20, RF-21, RNF-5, CA-9, CA-17
- Depende de: T-003, T-006, T-007
- Archivos: `src/ComercioWeb.Negocio/Interfaces/Services/IUserAdministrationService.cs` (crear), `src/ComercioWeb.Negocio/Services/UserAdministrationService.cs` (crear), `src/ComercioWeb.Web/Controllers/UsuariosController.cs` (crear), `src/ComercioWeb.Web/ViewModels/Usuarios/CreateUsuarioViewModel.cs` (crear), `src/ComercioWeb.Web/Views/Usuarios/Create.cshtml` (crear)
- Descripción: Implementar el servicio y la pantalla protegida para que un administrador cree solicitantes o agentes con contraseña temporal. El formulario no debe permitir crear administradores y la cuenta debe forzar cambio de contraseña.
- Hecho cuando:
  - [ ] Solo un administrador con el permiso requerido puede acceder.
  - [ ] El formulario solo ofrece `Solicitante` y `Agente`.
  - [ ] La cuenta creada queda marcada para cambio de contraseña inicial.
  - [ ] Los controladores delegan las reglas al servicio.
  - [ ] Tests de CA-9 y CA-17 pasan.

## T-011 · Implementar el administrador inicial y la configuración segura
- Estado: [ ] pendiente
- Cubre: RF-10, RF-11, RF-13, RNF-6, CA-10
- Depende de: T-006, T-009
- Archivos: `src/ComercioWeb.Web/Security/BootstrapAdminOptions.cs` (crear), `src/ComercioWeb.Web/Security/IdentitySeeder.cs` (crear), `src/ComercioWeb.Web/appsettings.json` (modificar), `src/ComercioWeb.Web/Program.cs` (modificar)
- Descripción: Leer `Identity:BootstrapAdmin:UserName`, `Identity:BootstrapAdmin:Email` y `Identity:BootstrapAdmin:TemporaryPassword` desde configuración segura. Crear idempotentemente roles, permisos y el primer administrador, marcándolo para cambio de contraseña.
- Hecho cuando:
  - [ ] La semilla no contiene credenciales codificadas en el código.
  - [ ] La semilla crea un único administrador inicial y no duplica datos al ejecutarse varias veces.
  - [ ] La contraseña inicial obliga a cambiarla en el primer inicio.
  - [ ] Los secretos no se incluyen en configuración versionada.
  - [ ] Tests de CA-10 pasan.

## T-012 · Crear las pruebas unitarias y de integración de autenticación
- Estado: [ ] pendiente
- Cubre: RF-1 a RF-21, RNF-1 a RNF-7, CA-1 a CA-17
- Depende de: T-004, T-005, T-008, T-009, T-010, T-011
- Archivos: `tests/ComercioWeb.Negocio.Tests/Services/AuthenticationServiceTests.cs` (crear), `tests/ComercioWeb.Negocio.Tests/Services/PermissionServiceTests.cs` (crear), `tests/ComercioWeb.Web.Tests/Controllers/CuentaControllerTests.cs` (crear), `tests/ComercioWeb.Web.Tests/Controllers/UsuariosControllerTests.cs` (crear), `tests/ComercioWeb.Web.Tests/Security/AuthorizationTests.cs` (crear), `tests/ComercioWeb.Negocio.Tests/Integration/IdentityIntegrationTests.cs` (crear)
- Descripción: Cubrir con xUnit v3 y NSubstitute los flujos de registro, login, cookies, bloqueo, contraseñas, recuperación, roles, permisos, SecurityStamp, creación administrativa y verificación de endpoints. Usar la instancia SQL Server de pruebas definida en la spec 001 para las pruebas de persistencia.
- Hecho cuando:
  - [ ] Se cubren los casos válidos, inválidos y límites de todos los criterios de aceptación.
  - [ ] Las pruebas de autorización reutilizan `EndpointPermissionVerifier`.
  - [ ] Las pruebas de integración validan migración, roles, permisos, relaciones y semilla idempotente.
  - [ ] La suite unitaria e integración pasa sin advertencias ni errores.
  - [ ] Tests de CA-1 a CA-17 pasan.
