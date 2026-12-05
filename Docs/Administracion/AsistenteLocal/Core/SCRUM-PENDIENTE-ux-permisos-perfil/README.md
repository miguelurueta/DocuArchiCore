# Administrador de permisos por vistas y lotes

Extensión del mismo asistente en **Área de trabajo → Perfiles y permisos**. Sustituye los desplegables repetidos por tabla compacta, vistas por estado, consulta de25 filas, filtro por módulo, búsqueda, selección de página, acciones por lote y resumen persistente. Creación de perfil vacío y ciclo de revisión/paquete/verificación se conservan.

Antecedente obligatorio: [perfiles independientes](../SCRUM-PENDIENTE-perfiles-independientes/README.md). Los contratos de auditoría, snapshots de planes, impacto y SQL se reutilizan; sus evidencias anteriores son históricas. Este documento registra únicamente el incremento UX de las [tareas13 del cambio existente](../../../../../openspec/changes/asistente-local-administracion-html-powershell/tasks.md).

- [Manual de uso](../../../../../Tools/administracion-local/ayuda-perfiles.html#perfiles-independientes).
- [Contrato y funciones](04-Funciones-Y-Contrato.md).
- [Casos y diagramas](02-Casos-Y-Diagramas.md).
- [Pruebas y revisión local](05-Pruebas.md).
- [Evidencia vigente](evidencias/revision-local.json).

No hay nueva tabla ni DDL en esta extensión UX. Los cambios de relación siguen requiriendo `adm_rbac_evento` compatible, provisionada por el DBA según el [script existente](../../../../Architecture/Administracion/Core/SCRUM-PENDIENTE-api-permisos-perfil/Sql/02-auditoria-permisos-perfil.sql). No se instaló en bases del usuario. El asistente consulta y genera archivos, sin DML HTTP. Propuesta sin aplicar nunca significa permiso ya asignado/revocado ni invalidación inmediata de JWT.

Límites:100 cambios por plan,200 filas máximas por petición (UI25). La exploración deja de descargar todos los permisos; el listado histórico de perfiles y la preparación/revalidación de planes conservan sus límites de snapshot previos (20.000 filas por tabla). No se promete crecimiento ilimitado. Pruebas contra MySQL5.7 Docker con datos sintéticos; no acreditan MySQL5.1 ni E2E de producto. Sin React, C# nuevo, CI o publicación.
