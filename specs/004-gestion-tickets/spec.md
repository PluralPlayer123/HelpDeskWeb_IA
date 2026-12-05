# Spec 004: Gestión de tickets

- Estado: terminada
- Depende de: 002-autenticacion-autorizacion, 003-catalogos-administracion

## 1. Objetivo
Permitir a los usuarios autenticados crear y consultar sus tickets mediante interfaces MVC sencillas. Los administradores podrán consultar todos los tickets y serán los únicos que podrán editar o borrar tickets.

## 2. Alcance
### Incluye
- Encabezado con la opción `Tickets` y un menú desplegable.
- Opciones del menú: `Consultar Tickets` y `Crear Tickets`.
- Formulario de creación con título, descripción, categoría, prioridad y destinatario opcional.
- El creador se obtiene del usuario autenticado; no se selecciona manualmente.
- El destinatario opcional puede ser un `Administrador` o un `Agente`.
- Listado de tickets en tabla con nombre, creador, fecha de creación y prioridad.
- Consulta de tickets propios para solicitantes y agentes.
- Consulta de todos los tickets para administradores.
- Detalle disponible para cualquier usuario que pueda consultar el ticket.
- Edición y borrado disponibles únicamente para administradores.
- Persistencia del ticket y posterior visualización en el listado.

### No incluye
- Comentarios, seguimiento o notificaciones.
- Administración de categorías, prioridades, usuarios, roles o permisos.
- Cambio de estado desde la interfaz.
- Edición o borrado por solicitantes o agentes.

## 3. Usuarios y permisos
- Solicitante: crea tickets para sí mismo, consulta sus propios tickets y ve sus detalles.
- Agente: tiene el mismo acceso que el solicitante en esta spec.
- Administrador: crea tickets para sí mismo, consulta todos los tickets, ve detalles, edita y borra tickets.

## 4. Navegación y pantallas
- Home público: muestra `Bienvenido al sistema`; el encabezado muestra `Crear cuenta` y `Login` cuando no hay sesión.
- Encabezado autenticado: muestra `Tickets` como menú desplegable con `Consultar Tickets` y `Crear Tickets`.
- `Consultar Tickets`: muestra el título, el botón `Crear Ticket`, una tabla y las acciones disponibles según el rol.
- `Crear Ticket`: muestra el título, los campos del formulario y el botón final `Crear Ticket`.
- `Detalles`: muestra la información completa del ticket sin exponer la entidad directamente a la vista.

## 5. Requisitos funcionales
- **RF-1** El sistema debe mostrar `Bienvenido al sistema` en Home.
- **RF-2** El encabezado público debe mostrar `Crear cuenta` y `Login`.
- **RF-3** El encabezado autenticado debe mostrar el menú `Tickets` con `Consultar Tickets` y `Crear Tickets`.
- **RF-4** El formulario debe exigir un título de hasta 150 caracteres.
- **RF-5** El formulario debe permitir una descripción opcional de hasta 4000 caracteres.
- **RF-6** El formulario debe permitir seleccionar una categoría activa opcionalmente.
- **RF-7** El formulario debe permitir seleccionar una prioridad activa y usar `Media` si no se selecciona otra.
- **RF-8** El creador debe ser el usuario autenticado.
- **RF-9** El destinatario debe ser opcional y limitarse a usuarios con rol `Administrador` o `Agente`.
- **RF-10** Al confirmar la creación, el ticket debe validarse mediante el servicio de negocio, guardarse en la base de datos y aparecer en la consulta.
- **RF-11** Solicitantes y agentes solo deben consultar tickets creados por ellos mismos.
- **RF-12** Administradores deben consultar todos los tickets no eliminados.
- **RF-13** La tabla debe mostrar nombre, creador, fecha de creación y prioridad.
- **RF-14** El detalle debe estar disponible para el propietario del ticket y los administradores.
- **RF-15** Solo los administradores deben poder editar tickets.
- **RF-16** Solo los administradores deben poder borrar tickets mediante borrado lógico.
- **RF-17** Tras crear, editar o borrar, la aplicación debe redirigir a una pantalla coherente y mostrar el resultado de la operación.

## 6. Requisitos no funcionales
- **RNF-1** La interfaz debe usar ASP.NET Core MVC con controladores y vistas Razor `.cshtml`.
- **RNF-2** Los controladores deben usar servicios de Negocio y no acceder a `DbContext` ni repositorios.
- **RNF-3** Las entidades no deben enviarse directamente a las vistas; se usarán ViewModels.
- **RNF-4** Las operaciones protegidas deben exigir autenticación y autorización explícitas.
- **RNF-5** La interfaz debe usar únicamente las librerías y estilos permitidos en `docs/rules.md`.
- **RNF-6** Los formularios deben incluir antiforgery y validación de servidor.

## 7. Criterios de aceptación
- **CA-1** Un visitante puede ver Home, acceder a Login y acceder a Crear cuenta.
- **CA-2** Un usuario autenticado ve el menú Tickets y puede abrir sus dos opciones.
- **CA-3** Un usuario puede crear un ticket válido con los campos definidos, incluyendo categoría opcional.
- **CA-4** La identidad del creador no puede alterarse desde el formulario.
- **CA-5** El destinatario puede quedar vacío o ser un administrador/agente.
- **CA-6** Solicitantes y agentes no visualizan tickets ajenos ni acciones de edición/borrado.
- **CA-7** El administrador visualiza todos los tickets y las acciones de detalles, edición y borrado.
- **CA-8** Un ticket creado aparece en Consultar Tickets después de guardarse.
- **CA-9** Los formularios muestran errores de validación sin perder los datos introducidos.
- **CA-10** Las pruebas unitarias, de integración y de interfaz definidas para la spec pasan.
