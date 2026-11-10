# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-499`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-499`
- Summary: `Corregir continuidad de autorizacion del responsable tras Terminar por Gestion`
- Coordinator change: `openspec/changes/scrum-499-corregir-continuidad-de-autorizacion-del/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | Claim Workflow del actor y composición DI modular de Preparación | done | https://github.com/miguelurueta/DocuArchi.Api/pull/259 | pending | merged |
| DocuArchiCore | yes | implementation_required | orquestador openspec central | done | https://github.com/miguelurueta/DocuArchiCore/pull/766 | pending | merged |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | traceability_only | trazabilidad centralizada sin diff funcional | pending | n/a | pending | tracked |
| MiApp.Services | yes | implementation_required | Autorización por responsable y asignación Workflow; huella con propietario operativo | done | https://github.com/miguelurueta/MiApp.Services/pull/332 | pending | merged |
| MiApp.Repository | yes | implementation_required | D-08: propietario inicial igual al destinatario y proyección Contexto desde ID_REMIT_DEST_INT | done | https://github.com/miguelurueta/MiApp.Repository/pull/221 | pending | merged |
| MiApp.Models | yes | traceability_only | trazabilidad centralizada sin diff funcional | pending | n/a | pending | tracked |

## Operating Rule

### Alcance refinado de SCRUM-499

La matriz anterior refleja la corrección explícitamente autorizada por el usuario dentro de SCRUM-499. Repository, Services y API tienen diffs y commits reales; DTOs y Models conservan trazabilidad sin cambios. Se conserva el plan original íntegro en evidence/plan-inicial/ y la revisión en evidence/scope-correction.json. No se creó otro ticket ni se aprobó una publicación por este ajuste.

| Repo previsto | Entrega planificada | Dependencia | Fuente de decisión |
|---|---|---|---|
| MiApp.Services | Autorización del lector, asignación y diagnóstico | Lectores Repository/Models existentes sin cambios | refinement.md D-01..05 |
| DocuArchi.Api | Claims del actor y DI modular | MiApp.Services del cambio | refinement.md D-03..05 |
| DocuArchiCore | Pruebas, E2E real, documentos y evidencia | Conjunto Services/API revisado | refinement.md D-06..07 |
| MiApp.Repository | Alta con propietario=destinatario y proyección operativa de Contexto | MiApp.Services y pruebas Core | refinement.md D-08, tareas 2.7/2.8 |
| MiApp.Models, MiApp.DTOs | Contexto sin cambios productivos | No crear entregas vacías | refinement.md D-05 |

La estrategia vigente declara Repository -> Services -> API -> Core; los PRs satélite y sus merges siguen pendientes. La corrección del plan actual fue autorizada expresamente; el snapshot y dependencyResolution originales se conservan como historia, sin atribuir resoluciones nuevas. Bases revisadas y cambios locales ajenos: evidence/baseline-repos.json. Rutas, obligaciones de traspaso y matriz D/RQ: refinement.md. La compilación/Swagger previos son baseline, no pruebas de SCRUM-499.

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

## Implementación comprobada y bloqueo operativo

- MiApp.Services: `ce6cb5f3c58bd2bb129572dd18c6ced230009aa5`, sobre `6382302eb362712c47aa60700d539e19325df48d`; commits locales, sin PR satélite publicado.
- DocuArchi.Api: `d1042afa543ae3fba72212aac11dc140dd12378c`; commit local, sin PR satélite publicado.
- MiApp.Repository: `71c3d8a2b44162008f91e11b728d6e6da94fa689`; commit local con alta y proyección, sin PR satélite publicado.

605 pruebas aprobadas, un smoke opcional omitido; E2E-01..05 Production aprobadas y bases propias eliminadas. Evidencia en Docs/Workflow/Terminar/Core/SCRUM-499-continuidad-autorizacion-gestion-preparacion/Evidencias/. El snapshot inicial y dependencyResolution se conservan; el usuario autorizó corregir el plan de este ticket antes de publish. La matriz actual coincide con el estado corregido. No usar ForceIncompleteTasks ni desactivar gates; la correlación manual y la revisión global continúan pendientes.

## Alcance adicional autorizado: D-08

MiApp.Repository tiene ahora un commit real en RegistroSolicitudRespuestaBuilder y PreparacionRespuestaRepository, sobre base bd0747f1ab29bd1ffa511ffee79d723974fb982a, en la rama SCRUM-499 de la carpeta principal. Inicializa propietario con el destinatario y conserva autor en Q07; la lectura proyecta ambos IDs desde ID_REMIT_DEST_INT. Pruebas y traspaso: Docs/Radicacion/Tramite/Core/SCRUM-499-responsable-inicial-respuesta/ y carpeta Gestión/Preparación. La matriz inicial queda en el snapshot histórico; la clasificación vigente de Repository es implementation_required por corrección expresa del usuario.

## Preparación: proyección de responsable y huella

Tareas 2.8/2.9 aplicadas en las carpetas principales: MiApp.Repository/.../PreparacionRespuestaRepository.cs y MiApp.Services/.../PreparacionRespuestaService.cs. IdPropietario conserva su identidad pero recibe ID_REMIT_DEST_INT, también dentro de la referencia v1. No hay reparación de datos ni cambio del HTTP. Evidencias nuevas 11/12 de Gestión/Preparación registran 317 pruebas y LEG de 16 miembros. La clasificación de orquestación se corrigió después por autorización expresa del usuario, con snapshot; no se presume publicación.

## E2E adicional desde alta real

Tarea 4.9 completada: POST real de A para B, persistencia responsable/propietario B con autor A, terminación gestionada y Preparación; cinco escenarios Production aprobados. Radicado sintético 269002900100001; esquemas propios eliminados, API detenida. Evidencia: 14-E2E-Desde-Alta-Real.json. Siguen pendientes la correlación manual 4.8, cierre arquitectónico 5.7 y publicación 6.1.

## Corrección del plan dentro del ticket actual

Autorización explícita: «mejor corregir el tiket actual». Revisión 1 conservando flowRunId y fecha de creación. Estado inicial y sync originales: evidence/plan-inicial/. Detalle antes/después: evidence/scope-correction.json. Secuencia actual: Repository -> Services -> API -> Core. PR #766 confirmado existente; ningún PR satélite o merge se declara realizado. El ajuste no cierra 4.8, 5.7 ni 6.1.

## Aceptación manual posterior

El usuario confirmó validación manual completada con radicado 2600456700156, desde radicación y envío a Gestión, todo OK. Tarea 4.8 cerrada por esa aceptación explícita; evidencia 17 de Gestión/Preparación. Los párrafos anteriores conservan el contexto del pendiente previo. No se afirma correlación del fallo histórico ni captura HTTP. Pendientes actuales: revisión final 5.7 y publicación 6.1.

## Revisión local final

Tarea 5.7 aprobada con controles DOC/LEG/ERR reales sobre checkouts principales, revisión de fuentes y evidencia 19. MiApp.DTOs se declara explícitamente como contexto limpio fijado a SHA, sin promoción ni PR vacío. La aceptación manual sigue atribuida al usuario. Pendiente 6.1: publicación por dependencias y comprobaciones remotas, sin certificar merges inexistentes.
## Primera publicación efectiva

Repository PR #221 publicado con exactamente dos archivos y CI aprobado en 71c3d8a2b44162008f91e11b728d6e6da94fa689. Core PR #766 actualizado; sus pruebas de tooling pasaron, pero la unidad inmutable falló tras seleccionar el manifiesto histórico de SCRUM-242. Evidencia: evidence/publication-first-pass.json. Se requiere manifiesto explícito de SCRUM-499 con las fuentes finales entregadas. Services/API esperan la integración de dependencias; no se hicieron merges, cambios de visibilidad ni despliegues. Los tres archivos API preexistentes se restauraron con hashes idénticos. Tarea 6.1 permanece pendiente hasta completar la entrega; aprobación local 5.7 conservada.

## Integración autorizada

El usuario autorizó la secuencia de merges condicionada a CI aprobado, sin despliegues. Repository #221 integrado en b70da7789961635878b96a7e2fddbcfd193d0124. Services es la siguiente entrega publicable; API y Core conservan sus dependencias. Registro actual: evidence/integration-progress.json.

## Manifiesto final SCRUM-499

Repository #221, Services #332 y API #259 están integrados con CI aprobado. El manifiesto propio fija esos merges y las dependencias de contexto sin cambios; su contrato y los siete commits remotos fueron verificados. Core #766 espera su CI final antes del merge autorizado. Evidencia: Docs/Architecture/Core/SCRUM-499-publicacion/Evidencias/02-Manifiesto-Final.json. Sin despliegue.

## Dependency Resolution

Schema version: 1.0
Source: opsxj:orchestrate:new

| Repo | Purpose | Selection | Remote | SHA | PR | State | Reason |
| --- | --- | --- | --- | --- | --- | --- | --- |
| none | n/a | n/a | n/a | n/a | n/a | n/a | No declared dependencies |

## Cierre de integración

Los cuatro PR de implementación están integrados con CI aprobado: Repository #221, Services #332, API #259 y Core #766. El merge de Core es 6151d7aac2a1e7518852058fc496932113cc4e01. SCRUM-499 conserva su ticket original y registra la validación manual reportada del radicado 2600456700156. Publicación e implementación: 40/40 tareas. No hubo despliegue. Evidencia final: Docs/Architecture/Core/SCRUM-499-publicacion/Evidencias/03-Cierre-Integracion.json.
