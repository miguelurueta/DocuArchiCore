# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-433`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-433`
- Summary: `AGENTE-REDACTOR-RESPUESTA-INDEXACION`
- Coordinator change: `openspec/changes/scrum-433-agente-redactor-respuesta-indexacion/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | Registro scoped de los nuevos servicios y repositorios en la extensión del módulo. | pending | https://github.com/miguelurueta/DocuArchi.Api/pull/279 | pending | merged |
| DocuArchiCore | yes | implementation_required | Pruebas, runners reutilizados, documentación y coordinación de la reconstrucción final. | completed | https://github.com/miguelurueta/DocuArchiCore/pull/822 | pending | ci_pending |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | traceability_only | trazabilidad centralizada sin diff funcional | pending | n/a | pending | tracked |
| MiApp.Services | yes | implementation_required | Caso de uso de indexación, disponibilidad persistida y envelopes internos compatibles con HTTP. | pending | https://github.com/miguelurueta/MiApp.Services/pull/352 | pending | merged |
| MiApp.Repository | yes | implementation_required | Preparación durable acotada, referencias sin texto, tarea WF y consulta exacta de eventos. | pending | https://github.com/miguelurueta/MiApp.Repository/pull/242 | pending | merged |
| MiApp.Models | yes | implementation_required | Tipos internos de seguimiento y fencing, proyección compatible e identidad por procesador; cuatro fuentes productivas revisadas. | pending | https://github.com/miguelurueta/MiApp.Models/pull/158 | pending | merged |

## Operating Rule

Run `opsxj:new SCRUM-433` only in rows with `Impacta? = yes`.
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


## Refinamiento inicial de alcance SCRUM-433 (histórico)

Implementación definitiva: Models, Repository, Services y Api contienen código productivo; Core contiene pruebas, runners y documentación. El inventario vigente contiene 39 fuentes productivas. DTOs conserva contratos sin diff funcional y no requiere PR vacío. Contexto multi-repo regenerado; ramas de código creadas, commits y PR satélite pendientes.

131 pruebas y dos integraciones MySQL aprobadas. También pasó el E2E real del indexador interno/OCR sobre CORRESPO/10077: diez HTTP, dos logins y tres fases pending→ready→ready. La propuesta SQL aislada se retiró como prerrequisito y nunca se aplicó. Office, admisión automática del indexador e invalidaciones completas siguen pendientes. No se declara CI ni cierre aprobado.

Orden de validación: Models → Repository → Services → Api → Core. Cada repositorio con código ejecuta CI; los satélites usan repo_build y Core full_reconstruct con revisiones inmutables. Los traspasos se conservan en Traspaso-Implementacion.md de la documentación propia.

## Normas para traspasos posteriores

- Incluir AGENTS.md y Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md (LEG-01..08) en cada traspaso a repos hermanos; no se heredan automaticamente. Exigir nombres descriptivos en espanol, XML util, validacion del codigo y codeReadabilityReview vigente por miembro.

- Para documentacion aplicar Docs/Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md (DOC-01..08); el coordinador valida localmente las fuentes del alcance al cierre, sin tareas nuevas en CI.

## Dependency Resolution

Schema version: 1.0
Source: opsxj:orchestrate:new

| Repo | Purpose | Selection | Remote | SHA | PR | State | Reason |
| --- | --- | --- | --- | --- | --- | --- | --- |
| none | n/a | n/a | n/a | n/a | n/a | n/a | No declared dependencies |


## Continuaci?n: observabilidad

Hallazgo433-LOG resuelto localmente. Services compilado,33 focales y235 regresiones aprobadas,1 guard live omitido. LEG46 verificado sin hallazgos; DOC mantiene ?nicamente DOC_PENDING. No se ejecut? nueva E2E, DDL ni CI remota. Falta concretar disparador de admisi?n/host, adem?s de invalidaciones/Office y cierre documental/CI/reconstrucci?n. Evidencia: Docs/GestionCorrespondencia/GestionSolicitud/AgentContext/Core/SCRUM-433-indexacion-contexto-documental-solicitud/20-Observabilidad-Indexador.md.

## Estado vigente — seguimiento en workers existentes

Se reutilizan OcrWorkerHostedService y OfficeWorkerHostedService. La admisión inicial es interna; proyección y seguimiento se confirman juntos. Los ciclos recuperan leases expirados, reconstruyen actor actual y revalidan inventario/ACL/disponibilidad. No hay host exclusivo, endpoint nuevo, otra cola OCR ni tabla nueva. Models sí cambia: tipos internos y extensión compatible de proyección.

E2E real vigente: contexto30/evento254, dos PDFs existentes, recuperación automática antes de otra llamada manual, cinco fragmentos/10.906caracteres y páginas1–4 del OCR141 verificadas. 249regresiones,53focales,7unitarias de host/Office y1aceptación MySQL controlada aprobadas; no sumar baterías solapadas. Evidencias y límites en Docs/GestionCorrespondencia/GestionSolicitud/AgentContext/Core/SCRUM-433-indexacion-contexto-documental-solicitud/21-Admision-Y-Reconciliacion.md.

Pendientes: Office/multiarchivo real, invalidaciones de negocio E2E, revisión documental/arquitectónica de commits, CI remota por todos los repos con código y reconstrucción inmutable. Sin publicación, merge ni cierre. Integración transversal de productores/lectores en454;434/435conservan lectura preparada.

## Incremento de perfiles implementado localmente

54/65 tareas completas.10.1–10.9 implementadas:604regresiones aprobadas/0fallos,LEG112,E2E Office8019 y OCR9701/9702 aprobadas con SQL independiente. Evidencia Docs/GestionCorrespondencia/GestionSolicitud/AgentContext/Core/SCRUM-433-indexacion-contexto-documental-solicitud/26-Resultado-Perfiles-Office-Y-Regresion.md. DOC_PENDING/CI/aceptación multiarchivo mixto e invalidaciones de negocio siguen pendientes; no autoriza merge/cierre.

## Aceptación multiarchivo real e inspección integral

57/65 tareas completas.611regresiones/0fallos,47focales,LEG117 y E2E real8258/8259 aprobadas: contexto42partial,cuatro archivos,cuatro fragmentos/1051caracteres,5casos/11HTTP,SQL independiente y originales intactos.121diagramas inspeccionados.9.8,5.7y5.8completadas. Persisten9.9/DOC_PENDING y commits/CI/reconstrucción inmutable. Evidencia: Docs/GestionCorrespondencia/GestionSolicitud/AgentContext/Core/SCRUM-433-indexacion-contexto-documental-solicitud/27-Validacion-Multiarchivo-Real.md.

## Duplicados/tardíos y CAS acreditados con datos reales

E2E scrum433-e2ed-3669a2ee26ff4bb59d365952eb5b1573:6casos/11HTTP,contexto43partial,4fragmentos/1051caracteres. Evento antiguo de revisión1devuelve la revisión vigente5; cuatro replays no alteran tablas y CAS obsoleto no guarda evento ni checkpoint. SQL independiente,cleanup,68focales y7modos aprobados.57/65tareas; las cuatro invalidaciones reales de negocio y CI/cierre siguen pendientes. Ver30-Aceptacion-Eventos-Duplicados-Y-Tardios.md.

## Mutación real autorizada CONTABIL16166

Caso31 ejecutado: reemplazoHTTP200,borradoHTTP409por inventario con radicado,restituciónHTTP200.12HTTP,dos auditorías,originalPDF/XMLyotros archivos verificados por hash. SQL independiente aprobado para este resultado parcial. El contexto645supera presupuesto200ysu inventarioHTTPes incompleto; sin referencias previas del índice para ese documento. No se completó aceptación9.9ni se cambiaron reglas/permisos para forzarla.57/65tareas,CI/publicación/cierre pendientes.

## Candidato confirmado por pipeline ybaseline real

32:12reglas/seis evaluaciones,4HTTP,solo lectura. Solo10077/141permite. Baseline10077real4casos/10HTTP,contexto44ready,OCR156,1fragmento/173caracteres,página1; SQL/físico ycleanup aprobados.11modos del runner y57focales aprobados. Caso33preparado con alcance exclusivo; no se mutó10077ni se asumió autorización de otro documento.57/65tareas.

## Invalidación real autorizada10077completada

33:8HTTP, reemplazo200/borrado200; contexto44empty/revisión8, asociación72stale/Linked=false, cero referencias y checkpoint8. OCR156histórico/173caracteres conservado. Auditorías57626/57627,SQL y archivos verificados. Error del test tras borrado corregido (la consulta productiva filtra no vinculados); primer fallo conservado y reverificación aprobada sin repetir mutaciones.132focales/0fallos,seis guardas,39fuentes productivas sin cambios.57/65tareas;9.9pendiente solo por desvinculación y revocación reales. Sin commits/push/CI/merge/cierre en esta continuación.

## Preparación de los dos casos restantes

34: SQL de solo lectura,19asociaciones con referencias sin enlace divergente; cuentas194/196sin permiso de Gestión de respuesta. Confirmada precedencia de permisos legacy de grupo/usuario: RBAC administrativo no sustituye esta revocación. Editor legacy de índice localizado en VB/ASMX; no se confirmó runtime local ni canal administrativo operativo. Solicitados URL local e ID de cuenta exclusiva apta. Sin cambios de permisos/relaciones/producción, sin nuevo E2E.57/65tareas;9.9ycontroles de publicación siguen pendientes.

## Corrección vinculante de alcance de la preparación34

El usuario aclara que el sistema legacy no pertenece a este desarrollo. Se retira la solicitud de URL y el bloqueo por runtime/sesión legacy; tampoco se convierte una cuenta exclusiva en requisito funcional del indexador. Reutilizar el runner, servicios, repositorios y workers .NET existentes con datos reales; concretar cambios acotados/reversibles de relación o permiso para los dos E2E pendientes. Evidencia de lectura y resultados previos conservados como históricos. Sin nuevas mutaciones ni E2E.57/65tareas.

## Aceptación9.9completada en .NET

Caso35aprobado:6HTTP,desvinculación yrevocación reales con precondiciones SQL explícitas/reversibles; contexto43revisiones5→6→7→8→9. Worker reconstruyó actor/revalidó permiso actual y retiró referencias; restitución recuperó4FragmentId originales,permiso1yenlace1800466703200.6archivos yfilas completas de origen restituídos por hash;OCR152–155reutilizados. SQL independiente,132focales/0fallos,3guardas.9.9completada,58/65tareas. Sin legacy,DDL,API nueva ni certificación del productor454. Quedan revisión final/commits/CI por repo/reconstrucción inmutable.

## Validaciones locales finales

DOC local PASS con851símbolos/121diagramas; tres funciones locales representadas como notas de su método contenedor,con seis exportaciones corregidas/inspeccionadas y243hashes visuales vigentes. LEG117 Verify PASS.39fuentes/6ensamblados productivos idénticos a los usados en las E2E.5.5y7.6completadas,60/65tareas. Pendientes revisión inmutable de commits,CI remota/reconstrucción y publicación/cierre.

## Primer PR de la secuencia de dependencias

MiApp.Models#158,commit63a190dbea0ac5af928f06aa7740c3f864b17c58:cuatro archivos/78líneas,publicado en rama SCRUM433. CI Multi Repo Backend Build188/run51064610346en ejecución. No se declara CI PASS ni merge. Core conservaPR822;Repository,Services yApi requieren sus propios commits/PR/CI yla reconstrucción final de Core sigue obligatoria.

## CI de Models aprobada

PR158/commit63a190dbea0ac5af928f06aa7740c3f864b17c58:Multi Repo Backend Build188/run51064610346success. Reconstrucción ycompilación aprobadas; Test backend solution omitido por configuración de esa ejecución. No se presenta como full_reconstruct final de Core. Repository52e6c392c660fa554da904ab259c8e0c08c3ecb2,Services0a51b529a0900ea428b94953356a6ce60b4860de yApicf0723382b66f83c90ea4f21bb1437bb6c119af7publicados en sus ramas.39fuentes coinciden con los commits revisados; configuración privada API sin cambios/nopublicada. Merge Models pendiente de aprobación; restantes CIyreconstrucción final pendientes.60/65tareas.

## Merge autorizado de Models yCI de Repository

Usuario autorizó integrar MiApp.Models#158. Se confirmó head63a190dbea0ac5af928f06aa7740c3f864b17c58yCI51064610346success; merge80ef130b6d8269de13663deed2429275430db209enmain. Fetch local ydiff de árbol contra el commit validado: sin cambios; no se cambió la rama ni archivos de trabajo. Repository#242abierto en draft sobre52e6c392c660fa554da904ab259c8e0c08c3ecb2; CI iniciada con Models disponible enmain. Sin merge de Repository/Services/Api/Core;60/65tareas.

## CI de Repository aprobada

PR [MiApp.Repository #242](https://github.com/miguelurueta/MiApp.Repository/pull/242), commit `52e6c392c660fa554da904ab259c8e0c08c3ecb2`: [ejecución 51089395474](https://github.com/miguelurueta/MiApp.Repository/actions/runs/51089395474) success. Reconstrucción, restauración y compilación aprobadas; pruebas de solución omitidas por configuración. E2E locales acreditadas por separado. Integración a main pendiente de autorización; sin merge de Services, Api o Core.

## Integración autorizada de Repository y CI de Services

Usuario autorizó Repository #242. Revalidados commit `52e6c392c660fa554da904ab259c8e0c08c3ecb2` y CI 51089395474 success; merge `79fe934c705734be372f7243f0062ae31f6600f5`. Fetch, ancestry y comparación de árbol aprobados, sin modificar archivos de trabajo. Services [#352](https://github.com/miguelurueta/MiApp.Services/pull/352), commit `0a51b529a0900ea428b94953356a6ce60b4860de`: CI 51098693994 iniciada. Su main actual fc46fb3 tiene el mismo árbol que la base d46f848 revisada; ninguna divergencia funcional nueva. Core funcional local `c4f3cf4bccebc816d08135a1278e1a0c969e437b`, sin push. Api y reconstrucción final pendientes; 60/65 tareas.

## CI de Services aprobada

Services #352, commit `0a51b529a0900ea428b94953356a6ce60b4860de`, ejecución 51098693994 success: reconstrucción/restauración/compilación aprobadas y tests de solución omitidos por configuración. PR listo para revisión; merge pendiente de autorización. Api y reconstrucción final de Core siguen pendientes. 60/65 tareas.

## Integración autorizada de Services y CI de Api

Usuario autorizó Services #352. Revalidados commit `0a51b529a0900ea428b94953356a6ce60b4860de` y CI 51098693994 success; merge `808c7436df022b53a98a90225b54a0f148a397a8`. Fetch, ancestry y comparación de árbol aprobados sin modificar archivos de trabajo. Api [#279](https://github.com/miguelurueta/DocuArchi.Api/pull/279), commit `cf0723382b66f83c90ea4f21bb1437bb6c119af7`: CI 51111746952 iniciada. Base main 8462373 conserva el árbol revisado de 3c3ab15; ninguna divergencia funcional nueva. Traspaso incluye AGENTS y enlaces explícitos DOC/LEG/ERR. Core conserva commits locales c4f3cf4bc/dda80a895, sin push; 60/65 tareas y reconstrucción final pendientes.

## CI de Api aprobada

Api #279, commit `cf0723382b66f83c90ea4f21bb1437bb6c119af7`, ejecución 51111746952 success: reconstrucción/restauración/compilación aprobadas y tests de solución omitidos por configuración. PR lista para revisión; merge pendiente de autorización. Los cuatro satélites tienen CI aprobada; Core conserva revisión/manifiesto/reconstrucción final pendientes. 60/65 tareas.

## Api integrada y preparación de Core

Merge autorizado de Api #279: `2e342162fc6406c8a630c6b6ffba43cb0fc2c7a2`, SHA validado `cf0723382b66f83c90ea4f21bb1437bb6c119af7`, CI 51111746952 success. Fetch, ancestry y comparación de árboles aprobados; configuraciones privadas conservadas. Los cuatro satélites están integrados. Se prepara candidato de CI en el PR existente de Core #822 con manifiesto de siete revisiones. El candidato no equivale a orchestrate:publish aprobado ni a merge/cierre; la revisión global sigue bloqueada hasta reconstrucción/CI final.

## Unidad Core de código aprobada

CI51154627350ytooling51154627380success; funcional5b2f3f079,head09ba53750,unidadc371de1f. Siete revisiones ycuatro perfiles/gate verificados contra atestación ypreflight.9.15confirmada,7.2/7.4/9.12registradas contra código probado;64/66tareas, terminales8.1/8.2pendientes. Evidencias yentrega en38-Entrega-Y-Validacion-Final.md. Se requiere validar el snapshot posterior de cierre; sin merge Core.

## Snapshot de cierre fijado

Coordinador `0b69d2b355a9dd5bf53579cb4d3f7ee0282e29bd`; seis dependencias sin cambios y código ejecutable idéntico a5b2f3f079.64/66tareas: solo terminales8.1/8.2diferidas por plantilla. Se liga la revisión al commit de metadatos y se ejecuta CI del snapshot final antes de merge.
