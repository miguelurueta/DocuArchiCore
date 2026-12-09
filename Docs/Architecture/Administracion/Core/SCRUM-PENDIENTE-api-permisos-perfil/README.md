# Antecedentes SQL y evidencias de BE-04

Esta carpeta conserva los antecedentes del alcance original permiso–perfil. **No contiene prompts de implementación vigentes.**

La única secuencia actual está en el [plan de tres prompts](../SCRUM-PENDIENTE-plan-implementacion-rbac/PLAN-DE-PROMPTS.md). Consultar ese índice para ejecutar base/consultas, gestión de perfiles/usuarios y permisos del perfil; este README no añade otra secuencia ni tareas duplicadas.

## Archivos de esta carpeta

| Archivo | Papel y límite |
|---|---|
| [Sql/01-bootstrap-permisos-gestion-rbac.sql](Sql/01-bootstrap-permisos-gestion-rbac.sql) | Bootstrap manual de ADMIN_SEGURIDAD_RBAC con ADM_RBAC_ASIGNAR, ADM_RBAC_REVOCAR, ADM_RBAC_CONSULTAR y ADM_RBAC_AUDITORIA_CONSULTAR. Asignación inicial desactivada por defecto y ensayo con ROLLBACK; parámetros de destino sin IDs prefijados. No instala APIs ni las cinco capacidades futuras de gestión. |
| [Sql/02-auditoria-permisos-perfil.sql](Sql/02-auditoria-permisos-perfil.sql) | Propuesta inicial de auditoría permiso–perfil; exige permiso no nulo. La ampliación de auditoría pertenece exclusivamente al prompt 01. |
| [tests/validar-sql-bootstrap.mjs](tests/validar-sql-bootstrap.mjs) | Runner SQL de fixture Docker sintético; no es un prompt ni un endpoint. |
| [architecture-review.json](architecture-review.json) | Revisión histórica del alcance de dos APIs, con implementación pendiente. |
| [evidencias/prompt-review.json](evidencias/prompt-review.json) | Revisión textual histórica del 1 de diciembre de 2026; no es un prompt para ejecutar. |
| [evidencias/contexto-y-validacion.json](evidencias/contexto-y-validacion.json) | Fuentes, rutas y hashes históricos, anteriores al traslado. |
| [evidencias/sql-docker.json](evidencias/sql-docker.json) | Antecedente de 18 casos SQL en MySQL 5.7.44; no certifica APIs ni MySQL 5.1. |
| README.md | Este índice de antecedentes. |

Los JSON conservan sus resultados y alcance históricos. El bootstrap 01 se actualizó en SCRUM-504 para las cuatro capacidades; la [versión anterior de dos capacidades](../../../../Administracion/Seguridad/Core/SCRUM-504-base-segura-consultas-rbac/evidencias/bootstrap-canonico-original-dos-capacidades.sql) y la [trazabilidad de actualización](../../../../Administracion/Seguridad/Core/SCRUM-504-base-segura-consultas-rbac/evidencias/bootstrap-canonico-cuatro-capacidades.json) se conservan en su carpeta técnica. Los scripts se revisan/aprovisionan manualmente por DBA, fuera del runtime; no ejecutar DDL/seeds automáticamente ni repetir su instalación como tarea de BE-04. La provisión ampliada y la base compartida se entregan una sola vez en el prompt 01.

Las copias Markdown antiguas que repetían instrucciones se retiraron y quedaron en el [respaldo histórico único](../SCRUM-PENDIENTE-plan-implementacion-rbac/evidencias/HISTORICO-RBAC.zip). El [índice de rutas y hashes](../SCRUM-PENDIENTE-plan-implementacion-rbac/evidencias/depuracion-solapamientos.json) identifica cada versión, incluida la original de BE-04. Los JSON históricos no deben interpretarse como ubicaciones actuales ni aprobaciones de implementación.
