# Spec 002: Autenticación y autorización

- Estado: terminada
- Depende de: 001-base-proyecto

## 1. Objetivo
Permitir que solicitantes, agentes de soporte y administradores se autentiquen de forma segura y accedan únicamente a las operaciones permitidas por sus roles y permisos. La spec implementa las pantallas MVC propias, el modelo de autorización basado en roles y permisos, y la configuración de cookies, contraseñas y bloqueo de cuentas.

## 2. Alcance
### Incluye
- Registro público de solicitantes con correo electrónico, contraseña y confirmación.
- Inicio de sesión con correo electrónico, cierre de sesión y opción `Recordarme`.
- Cambio de contraseña y recuperación de contraseña con token visible únicamente en `Development`.
- Creación inicial idempotente del administrador mediante un comando backend explícito que solicita la contraseña con entrada oculta y confirmación; la contraseña se mantiene hasta que el administrador la cambie.
- Creación administrativa de usuarios `Solicitante` y `Agente` con contraseña temporal y cambio obligatorio en el primer inicio.
- Pantalla administrativa para crear usuarios `Solicitante` y `Agente`, sin incluir todavía la administración completa de usuarios, roles y permisos.
- Roles `Solicitante`, `Agente` y `Administrador`, permisos base de cuenta y permisos directos por usuario sumados a los permisos heredados del rol.
- Protección explícita de endpoints mediante `[TienePermiso]` o `[AllowAnonymous]`, cerrada por defecto.
- Revalidación de cookies y actualización de `SecurityStamp` conforme a las reglas del proyecto.
- Pantallas MVC de registro, inicio, cierre, cambio, recuperación y acceso denegado.
- Pruebas unitarias y de integración de autenticación, autorización, cookies, bloqueo y protección de endpoints.

### No incluye
- Administración completa de usuarios, roles y permisos desde una interfaz; queda para la spec 003.
- Permisos funcionales de tickets, categorías, prioridades, comentarios o paneles.
- Confirmación de correo electrónico o envío mediante proveedor externo.
- Integraciones externas de correo, SMS o identidad federada.
- Gestión de perfiles, nombre completo o datos adicionales del usuario.

## 3. Usuarios y roles
- Solicitante: puede registrarse públicamente y utilizar los flujos de autenticación permitidos.
- Agente: es creado por un administrador y utiliza los flujos de autenticación permitidos.
- Administrador: se crea mediante la semilla inicial o una operación especial posterior; puede crear solicitantes y agentes.

## 4. Requisitos funcionales
- **RF-1** El sistema debe permitir registrar públicamente una cuenta de solicitante con correo electrónico, contraseña y confirmación.
- **RF-2** El registro público debe asignar automáticamente el rol `Solicitante` y activar la cuenta inmediatamente.
- **RF-3** El sistema debe permitir iniciar sesión usando el correo electrónico.
- **RF-4** El sistema debe permitir cerrar la sesión autenticada y proteger las operaciones contra falsificación de solicitudes.
- **RF-5** El sistema debe aplicar una política de contraseña mínima de 8 caracteres, una mayúscula, una minúscula, un dígito y un carácter no alfanumérico.
- **RF-6** El sistema debe bloquear una cuenta durante 15 minutos después de 5 intentos fallidos en una ventana de 15 minutos.
- **RF-7** El sistema debe emitir una cookie de autenticación de 12 horas y una cookie persistente de 30 días cuando se solicite `Recordarme`.
- **RF-8** El sistema debe permitir cambiar la contraseña a usuarios autenticados y recuperar la contraseña mediante un token mostrado solo en `Development`.
- **RF-9** Las cuentas creadas por un administrador deben iniciar con contraseña temporal y exigir cambio en el primer inicio de sesión.
- **RF-10** El sistema debe crear idempotentemente el primer administrador mediante un comando backend explícito; su contraseña se solicita dos veces con entrada oculta, no se guarda en configuración ni argumentos, y se mantiene hasta que el administrador la cambie.
- **RF-11** El sistema debe crear los roles `Solicitante`, `Agente` y `Administrador`.
- **RF-12** El sistema debe definir como permisos base `Cuenta.Registrarse`, `Cuenta.IniciarSesion`, `Cuenta.CerrarSesion`, `Cuenta.CambiarContraseña` y `Cuenta.RecuperarContraseña`.
- **RF-13** Los permisos base deben estar disponibles para los tres roles, excepto `Cuenta.Registrarse`, que solo se utiliza en el flujo público.
- **RF-14** El sistema debe combinar permisos heredados por rol y permisos directos por usuario, sin permisos de denegación.
- **RF-15** Todo endpoint debe exigir explícitamente `[TienePermiso]` o `[AllowAnonymous]`; el acceso debe estar cerrado por defecto.
- **RF-16** El sistema debe redirigir al login a usuarios no autenticados y mostrar acceso denegado con HTTP 403 a usuarios autenticados sin permiso.
- **RF-17** El sistema debe actualizar el `SecurityStamp` de los usuarios afectados cuando cambien sus permisos y revalidar la cookie cada 5 minutos mediante una configuración modificable.
- **RF-18** El sistema debe mostrar mensajes específicos para usuario inexistente, contraseña incorrecta y cuenta bloqueada al fallar el inicio de sesión.
- **RF-19** El sistema debe normalizar el correo electrónico sin distinguir mayúsculas/minúsculas y garantizar su unicidad.
- **RF-20** El sistema debe incluir pantallas MVC propias para registro, inicio, cierre, cambio de contraseña, recuperación y acceso denegado.
- **RF-21** El sistema debe incluir una pantalla protegida para que un administrador cree usuarios `Solicitante` y `Agente` con contraseña temporal.

## 5. Requisitos no funcionales
- **RNF-1** La autenticación debe utilizar ASP.NET Core Identity con cookies y las clases `Usuario` y `Rol` definidas en la spec 001.
- **RNF-2** La autorización debe utilizar el atributo, handler, proveedor de políticas y verificador de endpoints definidos en `Web/Security/`.
- **RNF-3** No se deben instalar paquetes, proveedores de correo ni librerías fuera de `docs/rules.md`.
- **RNF-4** Los tokens de recuperación no deben mostrarse fuera de `Development` ni registrarse en producción.
- **RNF-5** Los controladores no deben contener lógica de autenticación o autorización; deben delegarla a servicios y componentes de seguridad.
- **RNF-6** La creación de roles, permisos y administrador inicial debe ser idempotente.
- **RNF-7** Las pruebas deben usar xUnit v3 y NSubstitute y cubrir la autorización de endpoints con la misma clase verificadora usada al arrancar.

## 6. Modelo de datos
| Entidad | Campo | Tipo | Reglas |
|---------|-------|------|--------|
| `Usuario` | `UserName` | `string` | Identificador técnico derivado del correo electrónico para Identity. |
| `Usuario` | `Email` | `string` | Obligatorio, único sin distinguir mayúsculas/minúsculas. |
| `Usuario` | `DebeCambiarContraseña` | `bool` | `true` para cuentas creadas por administradores con contraseña temporal; `false` para el administrador inicial. |
| `Usuario` | Campos de auditoría | — | Los definidos en la spec 001; no hereda de `EntidadAuditable`. |
| `Rol` | `Name` | `string` | Valores iniciales `Solicitante`, `Agente` y `Administrador`. |
| `Permiso` | `Nombre` | `string` | Formato `Modulo.Accion`; único. |
| `Permiso` | `Descripcion` | `string` | Descripción en español. |
| `Permiso` | `Modulo` | `string` | Módulo funcional del permiso. |
| `RolPermiso` | `RolId`, `PermisoId` | `int` | Relación muchos a muchos única. |
| `UsuarioPermiso` | `UsuarioId`, `PermisoId` | `int` | Permiso directo único por usuario. |

Las tablas de Identity conservarán sus nombres estándar. Las tablas propias serán `Permisos`, `RolPermisos` y `UsuarioPermisos`, según las reglas del proyecto.

## 7. Interfaces
- `RegistroController` → muestra y procesa el registro público.
- `CuentaController` → inicio, cierre, cambio y recuperación de contraseña.
- `AccesoDenegadoController` → muestra la pantalla de acceso denegado.
- `UsuariosController` → permite a un administrador crear usuarios `Solicitante` y `Agente`.
- `TienePermisoAttribute` → exige un permiso en un endpoint protegido.
- Handler y proveedor de políticas → resuelven permisos por rol y permisos directos.
- Verificador común de endpoints → valida que cada endpoint tenga `[TienePermiso]` o `[AllowAnonymous]` y se usa en pruebas y arranque.
- `IEmailSender` no se implementa en esta spec; el token de recuperación se muestra solo en `Development`.

## 8. Criterios de aceptación
- **CA-1** Dado un visitante, cuando completa un registro válido, entonces se crea un usuario activo con rol `Solicitante` y no puede elegir otro rol.
- **CA-2** Dado un registro con correo duplicado sin distinguir mayúsculas/minúsculas, cuando se procesa, entonces se rechaza con un error de validación.
- **CA-3** Dado un usuario válido, cuando inicia sesión con su correo electrónico, entonces obtiene una cookie autenticada.
- **CA-4** Dado un usuario con credenciales inválidas, cuando intenta iniciar sesión, entonces se muestra el mensaje específico correspondiente y se registra el intento.
- **CA-5** Dado un usuario con 5 intentos fallidos dentro de 15 minutos, cuando realiza otro intento, entonces queda bloqueado durante 15 minutos.
- **CA-6** Dado un inicio normal o con `Recordarme`, cuando se emite la cookie, entonces su duración es de 12 horas o 30 días respectivamente.
- **CA-7** Dado un usuario autenticado, cuando cambia su contraseña correctamente, entonces la contraseña anterior deja de funcionar y las sesiones se revalidan.
- **CA-8** Dado un usuario que solicita recuperar la contraseña en `Development`, cuando se genera el token, entonces el enlace se muestra solo en ese entorno.
- **CA-9** Dado un usuario creado por un administrador, cuando inicia sesión por primera vez, entonces debe cambiar la contraseña temporal antes de continuar.
- **CA-10** Dado un entorno inicial con configuración válida, cuando se ejecuta la semilla varias veces, entonces existe un único administrador inicial y los roles requeridos.
- **CA-11** Dado un endpoint sin atributo de autorización explícito, cuando se ejecuta el verificador, entonces la comprobación falla.
- **CA-12** Dado un usuario autenticado con permiso por rol o directo, cuando accede al endpoint correspondiente, entonces se autoriza; los permisos se suman.
- **CA-13** Dado un usuario autenticado sin permiso, cuando accede a un endpoint protegido, entonces recibe HTTP 403 y la pantalla de acceso denegado.
- **CA-14** Dado un visitante no autenticado, cuando accede a un endpoint protegido, entonces se redirige al inicio de sesión.
- **CA-15** Dado un cambio de permisos, cuando se actualiza el `SecurityStamp`, entonces la cookie se revalida como máximo en 5 minutos.
- **CA-16** Dado el conjunto de controladores de la aplicación, cuando se ejecutan las pruebas del verificador, entonces todos los endpoints tienen `[TienePermiso]` o `[AllowAnonymous]`.
- **CA-17** Dado un administrador autenticado, cuando crea un usuario desde la pantalla administrativa, entonces solo puede seleccionar `Solicitante` o `Agente` y la cuenta exige cambiar la contraseña temporal en el primer inicio.

## 9. Casos límite y errores
- El registro debe rechazar contraseñas que no cumplan cualquiera de los requisitos de Identity.
- No se debe permitir elegir roles durante el registro público.
- Un usuario bloqueado no debe autenticarse aunque la contraseña sea correcta.
- Cerrar sesión debe invalidar la cookie actual.
- El cambio de contraseña debe invalidar las sesiones anteriores mediante `SecurityStamp`.
- Un token de recuperación inválido, expirado o reutilizado debe rechazarse sin revelar información innecesaria.
- La recuperación no debe exponer tokens en entornos distintos de `Development`.
- La semilla debe actualizar descripciones de permisos sin borrar asignaciones existentes.
- Los permisos directos y heredados deben evaluarse conjuntamente; no existe una regla de denegación.
- Un endpoint sin metadata explícita de acceso debe considerarse un error de configuración.

## 10. Preguntas abiertas
- Ninguna.
