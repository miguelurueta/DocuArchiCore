# Plan de impacto — SCRUM-509

Jira: https://contasoftcompany.atlassian.net/browse/SCRUM-509.
Cambio: openspec/changes/scrum-509-migrar-nueve-apis-administrativas-de-sto/.
PR coordinador: https://github.com/miguelurueta/DocuArchiCore/pull/815.

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | metadatos OpenAPI implementados y probados; commit local, PR pendiente | pending | n/a | pending | todo |
| DocuArchiCore | yes | implementation_required | SQL, pruebas y documentación SCRUM-509; integración final | done | https://github.com/miguelurueta/DocuArchiCore/pull/815 | pending | pr_created |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | traceability_only | dependencia existente de contexto; sin cambio productivo previsto | pending | n/a | pending | tracked |
| MiApp.Services | yes | implementation_required | guardas granulares implementadas y probadas; commit local, PR pendiente | pending | n/a | pending | todo |
| MiApp.Repository | yes | traceability_only | dependencia existente de contexto; sin cambio productivo previsto | pending | n/a | pending | tracked |
| MiApp.Models | yes | traceability_only | dependencia existente de contexto; sin cambio productivo previsto | pending | n/a | pending | tracked |

## Operating Rule

OpenSpec vive en Core. El PR Plan prevé implementación en Services/API. Ambos tienen ahora diffs funcionales comprobados y commits locales: el impacto pasa a implementation_required. Sus PR siguen pendientes; no se atribuye publicación por esta promoción. No abrir PR vacíos de Repository/DTOs/Models/Abstractions ni copiar OpenSpec a satélites.

La planificación ya identifica el PR Core 815 real, abierto y no fusionado. No marcar CI, pruebas, entrega local o merges como terminados. La entrega local de desarrollo/final sigue pendiente.

## Legibilidad y normas en traspasos

Incluir explícitamente AGENTS.md y Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md (LEG-01..08), REGLA-DIAGNOSTICO-ERRORES-API.md (ERR-01..08) y REGLA-VALIDACION-DOCUMENTAL-LOCAL.md (DOC-01..08/radiografia-v1), resueltos desde el coordinador. Enlazar commits, rutas y evidencia por miembro/requisito; no se heredan automáticamente.

## Dependency Resolution

Schema version: 1.0
Source: SCRUM-509-refinement

| Repo | Purpose | Selection | Remote | SHA | PR | State | Reason |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | development_dependency | merged_base | https://github.com/miguelurueta/DocuArchi.Api.git | 20bc26338af01d62f86a56b35430f0f7b23abf2e | n/a | merged | MERGED_BASELINE |
| MiApp.Services | development_dependency | merged_base | https://github.com/miguelurueta/MiApp.Services.git | 45a32a4111aaad6cb56e200549100e3d12186a4b | n/a | merged | MERGED_BASELINE |

Estas bases de desarrollo fueron verificadas contra GitHub durante el refinamiento. Sustituyen la resolución inicial vacía sin alterar flowRunId ni inventar PR funcionales. El manifiesto final deberá fijar los commits realmente integrados de los siete repos backend; estas bases no acreditan la implementación.

## Candidata local de implementación (2026-12-15)

Services: `176877f353dc478750f35cb213b90ca859b10f37`. API: `63429a2030f8311455fb74122f11fa2d19b06c0b`. Ambos commits son locales, sin push ni PR funcional. Las 437 pruebas actuales aprobaron sobre sus bytes (hashes en la carpeta SCRUM-509/Evidencias/Regresion); no son todavía evidencia del cierre E2E, publicación o entrega local. Las configuraciones ajenas de API se conservaron.

## Evidencia local actualizada — 2026-12-17

Entrega development verificada con Core 964dc9d6fd7a55dab167ead0d86964d6d0fb1cb9 y los mismos commits funcionales API/Services. Recibos de compilación en Evidencias/Integracion/Development-20261217. E2E-A ya ejecutado: seis escenarios/98 HTTP/diez logins normales. Lecturas existentes: dos recorridos/54 HTTP/seis logins, treinta GET 200 y seis GET 404 según ACL SQL independiente; respuestas excluded, sin certificar extracción. Avance 71/81, sin publicación, PR satélite ni integración final. La propuesta de ampliar backfill o exigir otro Jira está retirada. Permanecen pendientes el plan de escrituras y los comandos durables de E2E-D, además de las aprobaciones y etapas finales.
