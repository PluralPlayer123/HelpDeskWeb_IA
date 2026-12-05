# Roadmap

> Lo genera y mantiene la skill `sdd-spec`. Los números no se reutilizan nunca.
> Estados: pendiente → borrador → planificado → en curso → terminado

| ID | Carpeta | Objetivo | Depende de | Estado |
|----|---------|----------|------------|--------|
| 001 | specs/001-base-proyecto | Establecer la base de la arquitectura N capas, SQL Server, EF Core, auditoría y modelo inicial. | — | en curso |
| 002 | specs/002-autenticacion-autorizacion | Implementar autenticación con Identity, roles, permisos y protección de endpoints. | 001 | terminado |
| 003 | specs/003-catalogos-administracion | Gestionar categorías y prioridades, consultar permisos existentes y asignar roles a usuarios. | 002 | terminado |
| 004 | specs/004-gestion-tickets | Crear, consultar, listar y actualizar tickets según el rol y los permisos. | 002, 003 | terminado |
| 005 | specs/005-comentarios-seguimiento | Incorporar comentarios y seguimiento de la evolución de los tickets. | 004 | terminado |
| 006 | specs/006-paneles-notificaciones | Incorporar paneles por rol y notificaciones consultables dentro de la aplicación. | 004, 005 | pendiente |
