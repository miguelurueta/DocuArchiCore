# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-488`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-488`
- Summary: `RADICACION-ACTUALIZACION-POLITICA-ERRORES-TERMINACION`
- Coordinator change: `openspec/changes/scrum-488-radicacion-actualizacion-politica-errore/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | diagnostico HTTP y correlacion de frontera del GET | done | https://github.com/miguelurueta/DocuArchi.Api/pull/270 | done | archived |
| DocuArchiCore | yes | implementation_required | OpenSpec pruebas documentacion y evidencia de integracion | done | https://github.com/miguelurueta/DocuArchiCore/pull/798 | done | archived |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | traceability_only | compatibilidad de AppMeta.Metadata existente sin cambios de codigo | pending | n/a | done | archived |
| MiApp.Services | yes | implementation_required | propagacion de motivos y proyeccion segura del GET | done | https://github.com/miguelurueta/MiApp.Services/pull/344 | done | archived |
| MiApp.Repository | yes | implementation_required | captura compatible de causa en lectura de politica | done | https://github.com/miguelurueta/MiApp.Repository/pull/234 | done | archived |
| MiApp.Models | yes | implementation_required | transporte interno tipado del diagnostico de politica | done | https://github.com/miguelurueta/MiApp.Models/pull/150 | done | archived |

## Operating Rule

OpenSpec permanece centralizado. El plan explícito SCRUM-488 requiere implementación en Models, Repository, Services y API; DTOs conserva solo trazabilidad. No abrir PRs vacíos ni incorporar cambios ajenos. El detalle de orden y verificación está en design.md.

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

## Refinamiento SCRUM-488

El refinamiento en fase planning corrigió los valores genéricos iniciales conforme al alcance original; no promueve repos por diffs ajenos. Snapshot y motivo en la documentación SCRUM-488. FlowRunId, creación y dependencyResolution originales se conservan. La auditoría remota posterior encontró abierto el PR coordinador #798 y CI bloqueado antes de iniciar por facturación; la implementación actual no se publicó.

## Implementación local

Cuatro commits ejecutores en `Docs/Radicacion/Terminar/Core/SCRUM-488-diagnostico-errores-politica/evidencias/commits-satelites.json`. Se conservan configuraciones API y prompt previos. Pasan 143 pruebas .NET y 182 React, LEG de 41 miembros y DOC de 333 símbolos/cuatro diagramas. Por instrucción posterior del usuario, el runner usa datos existentes reales y retira Docker/fixtures fabricadas. Pasan cinco registros y cuatro controles sobre Kestrel Production con login y MySQL reales; informe y brechas en `evidencias/live-real-data.json` y `ejecucion-real.json` de la carpeta propia. La cuenta configurada no tiene activos gestionados ni de módulo 3: la aceptación completa y ERR final siguen pendientes. No hay PRs satélite nuevos ni merges; repos privados hasta la ventana de merge final autorizada.

La corrección local autorizada añadió UserSecretsId en API (`0f7af005892c09ca2ed437ab917393f9f2610000`) y la exclusión del perfil privado Production (`13e2f8a653c35bc3a5eb70599f82cfc402aa3bcc`). Las credenciales no se versionan. Los documentos 08/09 y sus evidencias de esta implementación distinguen Development, paquete Production y proxy React. Se confirmó funcionamiento local con el usuario; no se certifica todo IIS. La incorporación de estos commits y del directorio de artefactos del runner requiere actualizar manifiesto y checkpoint, conservando los pendientes live.

## Continuación vigente: mensajes e integración Docker

La instrucción posterior del usuario autorizó completar casos sintéticos en Docker. Pasan 173/173 pruebas .NET, incluidas 24/24 integraciones con Program/Kestrel Production, JwtBearer, servicios, repositorios y MySQL reales; no certifican login, navegador, datos productivos o MySQL legado. Pasan 182/182 React. Se ampliaron los mensajes funcionales por condición y causa tipadas sin cambiar códigos/HTTP/message. LEG revisa 42 miembros y DOC 334 símbolos/cuatro diagramas; evidencia y límites en 11-Matriz-Sintetica-Docker.md, 12-Mensajes-Funcionales-Detallados.md y evidencias/docker-vigente.json de la carpeta propia. Los estados parciales descritos anteriormente conservan su alcance histórico.

El manifiesto de integración fija Core 171d24626a20b757c7ebf1a1cabc2453e8e1551f y los seis satélites por SHA completo. Se trabaja desde los checkouts principales sin worktrees temporales. La reconstrucción verificará esos commits en un directorio aislado de clones, sin cambiar los repositorios de Visual Studio. La entrega local final se ejecutará después de los merges porque exige que cada SHA esté contenido en origin/main. Los repositorios seguirán privados hasta iniciar la ventana final de CI/merge autorizada por el usuario.

## Estado de la ventana final de CI/merge

Models #150 pasó CI y se mergeó en 2f98bdd1560cd75017df8b7b0257db8b2836458c. Repository #234 y Core #798 fallaron en checkout por autenticación antes de compilar. Services/API esperan sus dependencias. Los cinco repositorios se devolvieron a privados al quedar bloqueada la ventana. No se cambiaron secretos; está pendiente resolver la credencial de lectura de Actions. Evidencia y siguientes pasos en Docs/Radicacion/Terminar/Core/SCRUM-488-diagnostico-errores-politica/13-Estado-Entrega-Y-CI.md.

## Corrección posterior: github.token

El usuario indicó usar github.token. Los cinco workflows modificados usan el token automático para checkout y acceso anónimo para dependencias públicas. Se amplía la ventana final a los siete repositorios requeridos por el catálogo, sin cambios ni PR en DTOs/Abstractions. La continuación pasó 25 focales, análisis YAML y reconstrucción por SHAs exactos; falta comprobar CI remoto. No se cambian secretos ni se copia la credencial de gh. Evidencia: 14-CI-Github-Token.md y evidencias/ci-github-token/.

## Resultado de CI con github.token

Los tres satélites restantes pasaron checkout, reconstrucción y build en sus HEAD finales y se integraron en orden. Core pasó el conjunto inmutable sobre 719e55f627eb30774690695f70f9d10ea07d36b3; esta actualización solo agrega metadatos y evidencia. Detalle en 15-Entrega-Remota.md. Faltan merge coordinador, checkpoint final y restitución PRIVATE, que se registrarán solo cuando ocurran.

## Entrega final local verificada

Los cinco PRs de implementación están merged con CI success; los siete repositorios de la ventana están PRIVATE. Checkpoint final PASS en los checkouts principales, con diez archivos personales preservados y sin nuevos worktrees. Evidencia: 15-Entrega-Remota.md y evidencias/ci-github-token/. Archivo OpenSpec/cierre administrativo pendientes como etapa posterior.
