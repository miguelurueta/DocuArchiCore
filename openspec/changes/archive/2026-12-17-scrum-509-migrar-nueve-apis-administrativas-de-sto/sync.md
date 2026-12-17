# Plan de impacto — SCRUM-509

Jira: https://contasoftcompany.atlassian.net/browse/SCRUM-509.
Cambio: openspec/changes/scrum-509-migrar-nueve-apis-administrativas-de-sto/.
PR coordinador: https://github.com/miguelurueta/DocuArchiCore/pull/815.

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | implementación publicada e integrada, evidencia local vigente; CI no solicitado | done | https://github.com/miguelurueta/DocuArchi.Api/pull/277 | done | archived |
| DocuArchiCore | yes | implementation_required | SQL, pruebas y documentación SCRUM-509; integración final | done | https://github.com/miguelurueta/DocuArchiCore/pull/815 | done | archived |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | traceability_only | dependencia existente de contexto; sin cambio productivo previsto | pending | n/a | done | archived |
| MiApp.Services | yes | implementation_required | implementación publicada e integrada, evidencia local vigente; CI no solicitado | done | https://github.com/miguelurueta/MiApp.Services/pull/350 | done | archived |
| MiApp.Repository | yes | traceability_only | dependencia existente de contexto; sin cambio productivo previsto | pending | n/a | done | archived |
| MiApp.Models | yes | traceability_only | dependencia existente de contexto; sin cambio productivo previsto | pending | n/a | done | archived |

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
| DocuArchi.Api | yes | implementation_required | https://github.com/miguelurueta/DocuArchi.Api.git | 2ea8e6320aa6717ca2c2d1c71dea9118566f374d | https://github.com/miguelurueta/DocuArchi.Api/pull/277 | done | archived |
| MiApp.Services | yes | implementation_required | https://github.com/miguelurueta/MiApp.Services.git | a9772ae6aae9fc7b9cd47cc44e9ad34bcb534036 | https://github.com/miguelurueta/MiApp.Services/pull/350 | done | archived |

Estas bases de desarrollo fueron verificadas contra GitHub durante el refinamiento. Sustituyen la resolución inicial vacía sin alterar flowRunId ni inventar PR funcionales. El manifiesto final deberá fijar los commits realmente integrados de los siete repos backend; estas bases no acreditan la implementación.

## Candidata local de implementación (2026-12-15)

Services: `176877f353dc478750f35cb213b90ca859b10f37`. API: `63429a2030f8311455fb74122f11fa2d19b06c0b`. Ambos commits son locales, sin push ni PR funcional. Las 437 pruebas actuales aprobaron sobre sus bytes (hashes en la carpeta SCRUM-509/Evidencias/Regresion); no son todavía evidencia del cierre E2E, publicación o entrega local. Las configuraciones ajenas de API se conservaron.

## Evidencia local actualizada — 2026-12-17

Entrega development verificada con Core 964dc9d6fd7a55dab167ead0d86964d6d0fb1cb9 y los mismos commits funcionales API/Services. Recibos de compilación en Evidencias/Integracion/Development-20261217. E2E-A ya ejecutado: seis escenarios/98 HTTP/diez logins normales. Lecturas existentes: dos recorridos/54 HTTP/seis logins, treinta GET 200 y seis GET 404 según ACL SQL independiente; respuestas excluded, sin certificar extracción. Avance 71/81, sin publicación, PR satélite ni integración final. La propuesta de ampliar backfill o exigir otro Jira está retirada. Permanecen pendientes el plan de escrituras y los comandos durables de E2E-D, además de las aprobaciones y etapas finales.

## E2E-D verificado — 2026-12-17

## E2E-D ejecutado — 2026-12-17

[Resultado real de PROTOCOLO](../../../../Docs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-509-autorizacion-administrativa-rbac/Evidencias/E2E/D/scrum509-e2ed-751992b03c8c47d08336f555411d89f5/README.md): siete escenarios/106 HTTP/tres logins normales. Backfill/replay/reinicio/checkpoint/resume y timeout nativo/retry completados; jobs 230/130 conservados, intentos 1→2, mismo snapshot de configuración. Texto 5009 ready y búsqueda positiva con 141/136; 140 recibe 404 por ACL. Backfill completed con uno procesado y tres fallos de formato ya identificados en los conjuntos .00000; no se afirma extracción de los cuatro documentos ni se amplía el contrato. Política propia restaurada a inherit/sin pausa/revisión 5; cinco eventos auditados, huellas de filas previas y originales iguales, host detenido y derivados conservados. Los dos intentos previos de preflight se conservan separados, con cero HTTP y ninguna escritura.

Los E2E-R/A/D ya tienen ejecución; aprobación OpenSpec, publicación, integración y full_reconstruct final permanecen pendientes.

## Satélites integrados — 2026-12-17

Services PR 350: a9772ae6aae9fc7b9cd47cc44e9ad34bcb534036. API PR 277: 2ea8e6320aa6717ca2c2d1c71dea9118566f374d. GitHub confirmó ambos merges con expected head revisado; git confirmó main y árboles idénticos a los commits funcionales probados. Publicación/merge mediante GitHub conectado, refs revisadas y skip ci por instrucción del usuario; no se simulan checks. El snapshot opsxj:orchestrate:publish -Resume contrasta su estado remoto. Las cuatro dependencias intactas siguen en los SHA aprobados. Core y full_reconstruct permanecen pendientes.

## Entrega final verificada — 2026-12-17

Core PR 815 fusionado en `fd1ecb371db94ada3284dd9b3620ff07146523a2`; Services 350 y API 277 ya fusionados. Siete repositorios habituales en main, compilación Debug PASS y configuraciones personales intactas. Recibo en `Evidencias/Integracion/EntregaFinal-20261217/recibo.json`. Este checkpoint sustituye los estados históricos anteriores: 80/81 tareas completas; solo resta archivo y cierre Jira. Sin CI ni workflows de GitHub.
## Cierre confirmado — 2026-12-17

Archivo PR 816 fusionado en `425fde8f9fb55d8286cfe124bbff716245894e01`; archivo remoto verificado y Jira confirmado en `Finalizado` por el finalizador nativo. 81/81 tareas completas. Los estados anteriores son históricos; evidencia en `Docs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-509-autorizacion-administrativa-rbac/Evidencias/Cierre-20261217/resultado-native.json`. Sin CI ni workflows de GitHub.

## Conciliación de la tarea 9.4

PR 815/816/277/350 y Jira Finalizado revalidados por lectura remota. Estados de archivo, Jira y entrega final conciliados; CI no ejecutado por instrucción del usuario. Evidencia: [revisión 9.4](../../../../Docs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-509-autorizacion-administrativa-rbac/Evidencias/Cierre-20261217/Revision-9.4/README.md).
