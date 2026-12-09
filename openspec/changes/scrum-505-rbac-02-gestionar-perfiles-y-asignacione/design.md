## Context

- Jira issue key: SCRUM-505
- Jira summary: RBAC-02 — Gestionar perfiles y asignaciones de usuarios (6 APIs)
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-505

## Context Reference

<!-- code-readability-policy: v1 -->
<!-- documentation-local-policy: v1 -->
- Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md (LEG-01..08)
- Docs/Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md (DOC-01..08): validacion local al cierre, sin tareas nuevas en CI.
- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

OPSXJ-MANAGED-BEGIN:opsxj-prompt-91f3e25943546962e6a6834c927b0f0e Fuente: .tmp/rbac-jira-publicacion/02-perfiles-usuarios.md <!-- opsxj: {"id":"rbac-admin-02-perfiles-usuarios","group":"backend","summary":"RBAC-02 — Gestionar perfiles y asignaciones de usuarios (6 APIs)","dependsOn":["rbac-admin-01-base-consultas"]} -->

Publicación Jira del prompt: D:/imagenesda/GestorDocumental/DocuArchiCore/DocuArchiCore/Docs/Architecture/Administracion/Core/SCRUM-PENDIENTE-plan-implementacion-rbac/PROMPT-02-GESTION-PERFILES-Y-USUARIOS-RBAC.md
SHA256 original: fc83c76b06cead799de53150bd239df849400f29676bb59347a8972bc50a07ea
Las reglas comunes completas están anexas a RBAC-01, predecesor de este lote. Aplicarlas junto con este prompt; no reconstruir la base en las entregas siguientes. Resolver enlaces locales desde el archivo original indicado.

# PROMPT 02 — Gestión de perfiles y asignaciones de usuarios

Estado: instrucciones de implementación, no APIs implementadas. SCRUM pendiente. [Orden y alcance](PLAN-DE-PROMPTS.md).

Base: `/api/administracion/seguridad/rbac`.

| ID | Método y ruta relativa | Objetivo |
|---|---|---|
| R08 | POST `/usuarios/{usuarioId}/perfiles/{perfilCodigo}/asignar` | Asignar o reactivar explícitamente una relación, conservando las demás. |
| R09 | POST `/usuarios/{usuarioId}/perfiles/{perfilCodigo}/revocar` | Desactivar la relación concreta y conservar su auditoría. |
| R12 | POST `/perfiles` | Crear perfil vacío, con código único y auditoría. |
| R13 | PATCH `/perfiles/{perfilCodigo}` | Editar nombre/descripción; no cambiar código, miembros o permisos. |
| R14 | POST `/perfiles/{perfilCodigo}/activar` | Activar con revisión de impacto y de toda concesión que se recuperaría. |
| R15 | POST `/perfiles/{perfilCodigo}/desactivar` | Desactivar globalmente preservando relaciones/historia. |

## Reglas y alcance de esta entrega

Tipo: API nueva. Alcance exclusivo: R08/R09/R12..R15 (seis operaciones de perfil y usuario–perfil). Consumir los contratos y servicios del prompt 01; no volver a implementar soporte, DDL, seeds, políticas, consultas ni los comandos permiso–perfil de BE-04.

Leer y transportar [REGLAS-COMUNES-RBAC.md](REGLAS-COMUNES-RBAC.md) con el prompt; contiene las reglas transversales y la propiedad del soporte compartido. Aplicar explícitamente [ERR-01..08](../../../Core/REGLA-DIAGNOSTICO-ERRORES-API.md), [LEG-01..08](../../../Core/REGLA-LEGIBILIDAD-METODOS.md) y [DOC-01..08](../../../Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md). Exigir evidencia HTTP serializada, causa/sanitización/correlación/Production, XML y revisión semántica de métodos afectados, y documentación contrastada con fuentes vigentes. Un PASS textual o build no acredita comportamiento.

## Objetivo y dependencias

Implementar seis operaciones: crear/editar/activar/desactivar perfiles y asignar/reactivar/revocar su relación con usuarios. Consumir los contratos, seguridad y auditoría del [primer prompt](PROMPT-01-BASE-Y-CONSULTAS-RBAC.md). No volver a construir el soporte compartido ni implementar aquí permiso–perfil, que corresponde a BE-04. Las pruebas y documentación son parte de esta entrega.

### 1. Gestionar el perfil

1. R12 crea un perfil vacío con código único y actor/UTC del servidor. Probar duplicado/código ambiguo, ausencia de miembros/permisos implícitos, evento atómico, fallo de auditoría y replay de creación conforme al contrato aceptado.
2. R13 modifica únicamente nombre/descripción con comprobación de metadatos/estado esperados bajo lock. Rechazar código, activo, miembros o permisos inyectados. Probar conflicto concurrente, no-op e historia preservada.
3. R14 activa revisando todos los enlaces que recuperarían efecto, su delegabilidad y los miembros afectados; no tratarlo como perfil vacío. R15 desactiva globalmente preservando relaciones/historia. Probar perfiles protegidos, actor afectado, vías alternativas de permisos, expectativas, no-op y rollback. No borrar físicamente ni cambiar códigos.

### 2. Asignar y remover personas del perfil

4. R08 asigna una relación ausente o reactiva explícitamente una inactiva, sin sustituir otras asignaciones del usuario. Validar persona y perfil existentes/habilitados para una concesión, identidad de Gestión y todos los permisos delegados dentro de la misma transacción. Registrar asignado_por/en y motivo; limpiar la revocación al reactivar conforme al contrato, conservando la historia en eventos.
5. R09 revoca exclusivamente la relación usuario–perfil, conservando asignado_por/en y registrando revocado_por/en/motivo. No bloquear automáticamente la retirada porque la persona ya esté inactiva. Probar ausencia/inactividad con expectativa coincidente sin fabricar filas ni renovar autoría original por repetir el comando.
6. Probar un usuario con varios perfiles: unión deduplicada, perfil retirado y permiso aún concedido por otra vía. Probar autodelegación, perfil reservado, destinatario distinto del actor y cambios concurrentes del perfil/autoridad, sin concesiones indirectas inesperadas.

### 3. Aceptar y documentar esta entrega

7. Probar cada transición/no-op/replay, key divergente/cruzada, concurrencia, errores de auditoría, rollback secundario y commit incierto. Verificar filas/eventos reales del fixture y el diagnóstico HTTP sanitizado; no solo status ni mocks.
8. Reutilizar el inventario E2E y login real del proyecto para el recorrido consultar ->crear o elegir perfil ->asignar usuario ->revocar ->nuevo login. Contrastar permiso efectivo actual frente a JWT anterior; no prometer invalidación automática. Completar la integración con BE-04 cuando esté disponible.
9. Ejecutar regresión de las ocho consultas, auditoría y soporte compartido, con contrato HTTP Production y pruebas de aislamiento. Entregar inventario/firmas, casos, cuatro vistas y secuencias por endpoint con evidencia ERR/LEG/DOC, commits por repo y estado del provisionamiento manual.

**Salida:** seis operaciones aceptadas, conservando identidad, perfiles múltiples, trazabilidad y compatibilidad. Cuando se autorice publicación, aplicar ventana pública de los repositorios necesarios, verificar validación antes del merge y restaurar PRIVATE en finally, incluso ante error. Ejecutar este prompt no autoriza publicar ni modificar visibilidad por sí mismo. OPSXJ-MANAGED-END:opsxj-prompt-91f3e25943546962e6a6834c927b0f0e

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Nombrar metodos C# nuevos/modificados con verbo en espanol y objeto/finalidad; XML util encima de metodos, interfaces y constructores incluidos primarios: summary, param reales no vacios y returns cuando aplica. Conservar Async y justificar nombres impuestos por framework/dependencia/contrato compatible. Sin renombrado general historico.
- Validar codigo afectado y registrar revision semantica por miembro/hash en architecture-review.json.codeReadabilityReview; incluir norma LEG-01..08 y AGENTS.md explicitamente en traspasos a repos hermanos.
- Al construir APIs, implementar y probar ERR-01..08 de Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md; incluir estas obligaciones en traspasos a repos hermanos.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-505-rbac-02-gestionar-perfiles-y-asignacione.

## PR Composition Strategy

Strategy: pending

Topology template: none

Allowed topology templates:
- none
- dto-service-api-core

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Final integration PR: pending

Full reconstruct policy: pending

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | pending | pending | pending | pending | pending |