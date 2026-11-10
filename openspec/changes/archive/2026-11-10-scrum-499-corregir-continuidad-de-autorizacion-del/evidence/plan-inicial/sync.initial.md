# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-499`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-499`
- Summary: `Corregir continuidad de autorizacion del responsable tras Terminar por Gestion`
- Coordinator change: `openspec/changes/scrum-499-corregir-continuidad-de-autorizacion-del/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | traceability_only | trazabilidad centralizada sin diff funcional | pending | n/a | pending | tracked |
| DocuArchiCore | yes | implementation_required | orquestador openspec central | pending | n/a | pending | todo |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | traceability_only | trazabilidad centralizada sin diff funcional | pending | n/a | pending | tracked |
| MiApp.Services | yes | traceability_only | trazabilidad centralizada sin diff funcional | pending | n/a | pending | tracked |
| MiApp.Repository | yes | traceability_only | trazabilidad centralizada sin diff funcional | pending | n/a | pending | tracked |
| MiApp.Models | yes | traceability_only | trazabilidad centralizada sin diff funcional | pending | n/a | pending | tracked |

## Operating Rule

### Alcance refinado de SCRUM-499

La matriz anterior refleja el estado operativo generado por orchestrate:new, consistente con orchestration-state.json: en ese momento no existían diffs productivos ni PRs satélite. Ahora hay dos commits locales revisados, conservados abajo; la clasificación persistida inicial permanece sin alterar. El alcance previsto siguiente pertenece al refinamiento; la publicación deberá resolver mediante el procedimiento permitido la clasificación inicial frente a los cambios reales; no se presume una promoción automática.

| Repo previsto | Entrega planificada | Dependencia | Fuente de decisión |
|---|---|---|---|
| MiApp.Services | Autorización del lector, asignación y diagnóstico | Lectores Repository/Models existentes sin cambios | refinement.md D-01..05 |
| DocuArchi.Api | Claims del actor y DI modular | MiApp.Services del cambio | refinement.md D-03..05 |
| DocuArchiCore | Pruebas, E2E real, documentos y evidencia | Conjunto Services/API revisado | refinement.md D-06..07 |
| MiApp.Repository | Alta con propietario=destinatario y proyección operativa de Contexto | MiApp.Services y pruebas Core | refinement.md D-08, tareas 2.7/2.8 |
| MiApp.Models, MiApp.DTOs | Contexto sin cambios productivos | No crear entregas vacías | refinement.md D-05 |

La estrategia de integración del design es un plan futuro. No reescribir las dependencias inmutables de la creación ni declarar PRs/merges inexistentes. Bases revisadas y cambios locales ajenos: evidence/baseline-repos.json. Rutas, obligaciones de traspaso y matriz D/RQ: refinement.md. La compilación/Swagger previos son baseline, no pruebas de SCRUM-499.

Plan E2E refinado: reutilizar el recorrido SCRUM-418/421 y el GET SCRUM-472, con arranque Production SCRUM-485 y helpers exportados. La entrega propia enlaza esos extremos con sesiones A/B/C antes de limpiar fixtures. Verificar primero MySQL/almacenamiento aislados existentes; Docker no es dependencia obligatoria. La evidencia histórica con login destino omitido o entorno Development conserva sus límites; no acredita las E2E de SCRUM-499. Referencia: evidence/e2e-reuse-inventory.md y refinement.md D-06.

Run `opsxj:new SCRUM-499` only in rows with `Impacta? = yes`.
Only repos marked `implementation_required` should open branch/commit/PR.
Repos marked `traceability_only` stay in `sync.md` without opening empty PRs.
Rows with `Impacta? = no` must stay as `n/a` to make scope explicit.

## Typical API Change Pattern

- `DocuArchi.Api`: usually yes
- `MiApp.Services`: usually yes
- `MiApp.Repository`: usually yes
- `MiApp.DTOs`: usually yes
- `MiApp.Models`: optional (only if model changes)
- `DocuArchiCore` / `DocuArchiCore.Web`: only if coordinator or UI is in scope


## Legibilidad en traspasos

- Incluir AGENTS.md y Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md (LEG-01..08) en cada traspaso a repos hermanos; no se heredan automaticamente. Exigir nombres descriptivos en espanol, XML util, validacion del codigo y codeReadabilityReview vigente por miembro.

- Para documentacion aplicar Docs/Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md (DOC-01..08); el coordinador valida localmente las fuentes del alcance al cierre, sin tareas nuevas en CI.

## Dependency Resolution

Schema version: 1.0
Source: opsxj:orchestrate:new

| Repo | Purpose | Selection | Remote | SHA | PR | State | Reason |
| --- | --- | --- | --- | --- | --- | --- | --- |
| none | n/a | n/a | n/a | n/a | n/a | n/a | No declared dependencies |

## Implementación comprobada y bloqueo operativo

- MiApp.Services: `ce6cb5f3c58bd2bb129572dd18c6ced230009aa5`, sobre `6382302eb362712c47aa60700d539e19325df48d`; commits locales, sin PR satélite publicado.
- DocuArchi.Api: `d1042afa543ae3fba72212aac11dc140dd12378c`; commit local, sin PR satélite publicado.
- MiApp.Repository: `71c3d8a2b44162008f91e11b728d6e6da94fa689`; commit local con alta y proyección, sin PR satélite publicado.

605 pruebas aprobadas, un smoke opcional omitido; E2E-01..05 Production aprobadas y bases propias eliminadas. Evidencia en Docs/Workflow/Terminar/Core/SCRUM-499-continuidad-autorizacion-gestion-preparacion/Evidencias/. La matriz inicial y dependencyResolution se conservan: la configuración inicial creó Services/API como traceability_only y el publicador prohíbe reclasificar durante publish. Se debe resolver ese plan antes de publicar; no usar ForceIncompleteTasks ni desactivar gates.

## Alcance adicional autorizado: D-08

MiApp.Repository tiene ahora un commit real en RegistroSolicitudRespuestaBuilder y PreparacionRespuestaRepository, sobre base bd0747f1ab29bd1ffa511ffee79d723974fb982a, en la rama SCRUM-499 de la carpeta principal. Inicializa propietario con el destinatario y conserva autor en Q07; la lectura proyecta ambos IDs desde ID_REMIT_DEST_INT. Pruebas y traspaso: Docs/Radicacion/Tramite/Core/SCRUM-499-responsable-inicial-respuesta/ y carpeta Gestión/Preparación. La matriz inicial permanece como evidencia operativa original; su clasificación traceability_only debe reconciliarse antes de publicación por el procedimiento permitido.

## Preparación: proyección de responsable y huella

Tareas 2.8/2.9 aplicadas en las carpetas principales: MiApp.Repository/.../PreparacionRespuestaRepository.cs y MiApp.Services/.../PreparacionRespuestaService.cs. IdPropietario conserva su identidad pero recibe ID_REMIT_DEST_INT, también dentro de la referencia v1. No hay reparación de datos ni cambio del HTTP. Evidencias nuevas 11/12 de Gestión/Preparación registran 317 pruebas y LEG de 16 miembros. No se altera la clasificación inicial de orquestación ni se presume publicación.

## E2E adicional desde alta real

Tarea 4.9 completada: POST real de A para B, persistencia responsable/propietario B con autor A, terminación gestionada y Preparación; cinco escenarios Production aprobados. Radicado sintético 269002900100001; esquemas propios eliminados, API detenida. Evidencia: 14-E2E-Desde-Alta-Real.json. Siguen pendientes la correlación manual 4.8, cierre arquitectónico 5.7 y publicación 6.1.
