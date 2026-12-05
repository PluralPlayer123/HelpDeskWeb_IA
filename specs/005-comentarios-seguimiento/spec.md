# Spec 005: Comentarios y seguimiento

- Estado: terminado
- Depende de: 004-gestion-tickets

## 1. Objetivo
Permitir la comunicación entre solicitantes y agentes mediante comentarios asociados a cada ticket, conservando el seguimiento relevante de su evolución.

## 2. Alcance
### Incluye
- Consultar y agregar comentarios únicamente en tickets que el usuario ya puede consultar según la spec 004; no amplía la visibilidad de tickets asignados a agentes.
- Mostrar comentarios con su contenido y nombre de usuario del autor, en orden cronológico inverso (los más recientes primero), con paginación de 10 elementos.
- Agregar comentarios de texto de 1 a 500 caracteres después de recortar espacios extremos.
- Permitir agregar comentarios solo cuando el ticket esté `Abierto` o `EnProgreso`.
- Obtener el autor del comentario del usuario autenticado, nunca del formulario.
- Permitir que únicamente el administrador elimine cualquier comentario mediante borrado lógico.
- Mantener comentarios inmutables una vez publicados; no se permite editarlos.
- Reutilizar permisos existentes: `Tickets.Detalle` para consultar, `Tickets.Crear` para agregar y `Tickets.Eliminar` junto al rol Administrador para eliminar.

### No incluye
- Cambios en la visibilidad de tickets definida por la spec 004.
- Adjuntar archivos, editar comentarios o registrar cambios de estado en el historial.
- Mostrar fecha u hora de publicación en la interfaz.
- Notificaciones por correo o dentro de la aplicación.

## 3. Usuarios y permisos
- Solicitante/agente con acceso al ticket según la spec 004: consulta comentarios y agrega comentarios en tickets abiertos o en progreso.
- Administrador: consulta los comentarios de tickets que puede consultar; agrega comentarios solo en tickets abiertos o en progreso y puede eliminar cualquier comentario.
- Los usuarios sin acceso al ticket no pueden consultar, agregar ni inferir la existencia de sus comentarios.
- La autoría corresponde siempre al usuario autenticado.

## 4. Requisitos funcionales
- **RF-1** El sistema debe listar los comentarios de un ticket únicamente para usuarios autorizados a consultar ese ticket según la spec 004.
- **RF-2** El historial debe mostrar el contenido y nombre de usuario del autor, ordenado del más reciente al más antiguo y paginado de 10 en 10.
- **RF-3** Un usuario autorizado puede agregar un comentario de texto cuando el ticket esté `Abierto` o `EnProgreso`.
- **RF-4** El contenido es obligatorio; se recortan espacios extremos y se rechaza texto vacío o de más de 500 caracteres.
- **RF-5** El autor se obtiene del contexto autenticado y no puede alterarse desde el formulario.
- **RF-6** Los comentarios publicados no se pueden editar.
- **RF-7** Solo un administrador puede eliminar comentarios; la eliminación es lógica, idempotente y el comentario deja de aparecer en el historial.
- **RF-8** Las acciones reutilizan permisos existentes: `Tickets.Detalle` para lectura, `Tickets.Crear` para agregar y `Tickets.Eliminar` más rol Administrador para eliminar.

## 5. Requisitos no funcionales
- **RNF-1** Usar ASP.NET Core MVC con controladores y vistas Razor `.cshtml`.
- **RNF-2** Los controladores usan servicios de Negocio y no acceden a repositorios ni a `DbContext`.
- **RNF-3** Las entidades no se envían a las vistas; se usan ViewModels y DTOs.
- **RNF-4** Las operaciones de escritura usan POST/Redirect/GET y antiforgery; la validación del servidor es obligatoria.
- **RNF-5** Las consultas paginadas devuelven solo los campos necesarios, aceptan `CancellationToken` y usan resultados `Result` para errores esperados.
- **RNF-6** Los comentarios heredan la auditoría y el borrado lógico establecidos en `docs/rules.md`; las fechas de auditoría se conservan en UTC aunque no se muestren.
- **RNF-7** No se agregan paquetes ni librerías fuera de los permitidos en `docs/rules.md`.

## 6. Modelo de datos
- Entidad `Comentario` en `ComercioWeb.Entidades`, con `UrlId`, `TicketId`, `UsuarioId` y `Contenido`, heredando de `EntidadAuditable`.
- Tabla `Comentarios`, con relaciones requeridas a `Tickets` y `Usuarios`; el contenido tiene límite de 500 caracteres.
- La consulta normal excluye comentarios con borrado lógico y ordena establemente por fecha de creación descendente y, en caso de empate, por `Id` descendente.
- La entidad no requiere propiedades de navegación para entregar sus datos; el repositorio proyecta el nombre de usuario como autor.

## 7. Criterios de aceptación
- **CA-1** Un usuario con acceso al ticket puede consultar el historial; un usuario sin acceso no obtiene los comentarios ni puede inferirlos.
- **CA-2** El historial presenta texto y nombre de usuario, con los más recientes primero y páginas de 10 elementos.
- **CA-3** Un comentario válido se guarda asociado al ticket y al usuario autenticado, y aparece en una consulta posterior.
- **CA-4** Comentarios vacíos, de solo espacios o que superan 500 caracteres se rechazan sin guardarse.
- **CA-5** No se puede suplantar al autor ni editar un comentario después de publicarlo.
- **CA-6** No se pueden agregar comentarios cuando el ticket está `Resuelto` o `Cerrado`.
- **CA-7** Un administrador puede eliminar cualquier comentario; otros usuarios no pueden eliminar y el borrado lógico es idempotente.
- **CA-8** Las operaciones respetan permisos, antiforgery, arquitectura por capas y aislamiento de tickets de la spec 004.
- **CA-9** Las pruebas unitarias, de integración y de interfaz definidas para la spec pasan.
