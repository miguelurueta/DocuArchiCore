# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-377`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-377`
- Summary: `MOTOR-TRANSACCION-ATOMICA`
- Coordinator change: `openspec/changes/scrum-377-motor-transaccion-atomica/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | endpoint HTTP y composicion DI del motor de terminacion | done | https://github.com/miguelurueta/DocuArchi.Api/pull/208 | done | archived |
| DocuArchiCore | yes | implementation_required | orquestador openspec central | done | https://github.com/miguelurueta/DocuArchiCore/pull/560 | done | archived |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | implementation_required | contratos HTTP de terminacion e idempotencia | done | https://github.com/miguelurueta/MiApp.DTOs/pull/153 | done | archived |
| MiApp.Services | yes | implementation_required | caso de uso, validaciones, errores y coordinacion transaccional | done | https://github.com/miguelurueta/MiApp.Services/pull/269 | done | archived |
| MiApp.Repository | yes | implementation_required | unidad de trabajo y persistencia WF/DA, auditoria e idempotencia | done | https://github.com/miguelurueta/MiApp.Repository/pull/164 | done | archived |
| MiApp.Models | yes | implementation_required | comandos, resultados y modelos internos de transicion | done | https://github.com/miguelurueta/MiApp.Models/pull/119 | done | archived |

## Operating Rule

Run `opsxj:new SCRUM-377` only in rows with `Impacta? = yes`.
Only repos marked `implementation_required` should open branch/commit/PR.
Repos marked `traceability_only` stay in `sync.md` without opening empty PRs.
Rows with `Impacta? = no` must stay as `n/a` to make scope explicit.

## Evidencia de compuertas — 2026-09-01

La inspeccion usa solo metadatos MySQL y no registra cadenas de conexion, credenciales ni datos de negocio.

| Compuerta | Hecho confirmado | Estado |
|---|---|---|
| G-01 / topologia | En la instancia local inspeccionada, `WF -> workflowtconta` y `DA -> docuarchi`; ambos abren contra el mismo endpoint configurado. Son valores de evidencia local, no constantes del producto. La conexion WF puede calificar la tabla DA efectiva. | parcial |
| G-01 / capacidad transaccional | `workflowtconta.estados_tarea_workflow` y `docuarchi.ra_rad_estados_modulo_radicacion` son InnoDB. La cuenta efectiva declara `UPDATE` para ambas y `INSERT` para la persistencia WF. | parcial |
| G-01 / fixture | Ejecutada el 2026-09-05 sobre Docker 28.5.1: MySQL y SQL Server confirmaron commit y rollback conjunto de WF/Radicación usando una conexión/transacción por motor. | confirmado |
| G-04 / antecedente | `workflow_notas_idempotencia` tiene unicidad `(tarea, usuario, Client_Request_Id)`, pero el esquema vivo no contiene `Version_Resultado`, campo que espera el adaptador de notas. No se reutiliza ni se modifica para terminaciones. | confirmado: no reutilizar |
| G-04 / contrato requerido | La tabla propia `workflow_terminaciones_idempotencia` fue verificada físicamente por motor con reserva, resultado canónico, replay y concurrencia. | confirmado |

El legado es evidencia de comportamiento, no fuente de implementacion: usa conexiones separadas y confirma WF antes de actualizar Radicacion. El nuevo corte abrira una unica conexion sobre el alias logico `WF` y usara el esquema DA efectivo, resuelto exclusivamente desde configuracion/metadata de servidor y validado por allowlist. No codificara nombres de base de datos, no aceptara alias ni esquemas del cliente, ni usara dos transacciones o compensacion manual.

## Avance de implementación — 4.9

- Se agregó `WorkflowRadicacionTransitionRepository`: omite DA cuando la topología confiable no lo requiere; de aplicar, usa la misma `WorkflowTransitionScope` y actualiza la tabla fija `ra_rad_estados_modulo_radicacion` calificada sólo con el esquema efectivo que emitió la compuerta.
- El `UPDATE` parametrizado exige `id_estado_radicado`, `id_tarea_workflow` y `estado` esperado. Un conteo distinto de una fila arroja error y la UoW revierte la transacción completa.
- Evidencia unitaria focal: `WorkflowRadicacionTransitionRepositoryTests` verifica no mutación DA, actualización única y rollback por conteo inesperado. Batería focal: 23 aprobadas, 0 fallidas (2026-09-01). Esto no sustituye G-01 ni las pruebas funcionales/concurrentes pendientes de G-04.

## Avance de implementación — 4.10

- Se agregó `WorkflowTerminationAuditRepository`: construye datos de auditoría de terminación Normal sólo con hechos confiables de la transición, inserta una fila de `wf_log_workflow` y devuelve su identificador antes de `COMMIT`.
- Usa exclusivamente la `WorkflowTransitionScope` recibida. Si la inserción falla o no genera un identificador persistente, la excepción hace que la UoW ejecute `ROLLBACK`; no hay confirmación parcial de auditoría.
- Evidencia unitaria focal: `WorkflowTerminationAuditRepositoryTests` comprueba orden previo a commit, rollback inducido y rechazo de un registro no persistente. Batería focal ampliada: 26 aprobadas, 0 fallidas (2026-09-01).

## Avance de implementación — 4.11

- Se agregó `CompleteWorkflowTaskService`: antes de mutar exige comando ligado a tarea/usuario/idempotencia, preparación confiable de autorización/alias/plan, conector único y reglas satisfechas. Las operaciones diferidas, el destino gestionado no válido, la selección ambigua y las reglas fallidas se rechazan sin abrir UoW.
- Dentro de una sola UoW, reserva idempotencia, bloquea y revalida tarea/ruta/actividad/usuario, cierra la tarea, crea la sucesora, actualiza DA sólo cuando aplica, registra auditoría y completa el resultado canónico. Todo rechazo posterior a la reserva provoca rollback.
- El nuevo puerto `IWorkflowTerminationPreparationResolver` separa la resolución server-side de permisos, ruta, aliases y sucesora de la orquestación. Su adaptador y registro DI se completarán en 4.15; el controller no podrá proporcionar esos valores.
- Evidencia unitaria focal: `CompleteWorkflowTaskServiceTests` cubre éxito, tarea inactiva con rollback, conector no disponible, regla fallida y operación diferida. Batería focal: 33 aprobadas, 0 fallidas (2026-09-01).

## Avance de implementación — 4.12

- Se agregó `WorkflowTerminationErrorCatalog` y `WorkflowTerminationErrorResponseFactory`. Los resultados tipados se asignan a los códigos estables de atomicidad, tarea, acceso, conector, reglas, operación no soportada, destino gestionado, concurrencia, idempotencia y error inesperado.
- La fábrica no acepta excepciones ni texto de infraestructura. Conserva `Message` y `UserMessage` aprobados por catálogo, genera un `requestId` seguro si el recibido no cumple el allowlist y entrega el código HTTP/meta necesario para el controller.
- Evidencia unitaria focal: 503, 404, 403, 409, 422 y 500, más reemplazo de requestId con contenido de conexión. Batería focal de errores/orquestador: 18 aprobadas, 0 fallidas (2026-09-01).

## Avance de implementación — 4.13

- Se registraron los mapeos `CompleteWorkflowTaskRequestDto -> CompleteWorkflowTaskCommand` y `CompleteWorkflowTaskResult -> CompleteWorkflowTaskResponseDto` en el perfil central de AutoMapper. El response comunica siempre consistencia atómica; no acepta un modo aportado por el cliente.
- Los valores de tarea, usuario WF, clave de idempotencia y hash son items de contexto obligatorios. El controller los aportará desde ruta, claims y header/cuerpo ya validados; la solicitud JSON no los declara ni puede reemplazarlos. Si faltan, el perfil rechaza el mapeo de forma explícita antes de llamar al caso de uso.
- Evidencia unitaria focal: mapeo de request/command y result/response, más rechazo sin contexto server-bound. Batería focal de mapeo, orquestador, errores y conector: 16 aprobadas, 0 fallidas (2026-09-01). El merge temporal con SCRUM-376 fue abortado al finalizar; no hubo cambio persistente en ese repositorio.

## Avance de implementación — 4.14

- Se expuso `POST /api/workflow/tareas/{idTarea}/terminaciones` en un controller `[ApiController]` y `[Authorize]`. Recibe sólo el identificador de tarea de la ruta, selección Normal permitida, versión de token y `Idempotency-Key` obligatorio; toma el usuario Workflow únicamente del claim `IdUsuarioWorkflow`.
- El controller compone los valores server-bound para AutoMapper (tarea, usuario, clave y hash SHA-256 del cuerpo permitido), delega a `ICompleteWorkflowTaskService` y no consulta repositorios ni recibe alias, esquema, ruta, actividad, destino, permisos o modo de consistencia desde el cliente.
- Los errores funcionales usan la fábrica sanitizada y los códigos HTTP 400/403/404/409/422/500/503. OpenAPI declara también 401, gestionado por autenticación. Los logs incluyen únicamente fase, correlación generada, tarea, usuario y estado; no incluyen token, header de idempotencia, payload, SQL ni conexión.
- Evidencia unitaria focal: contrato de atributos/OpenAPI, header obligatorio, claim ausente, composición server-side, éxito y fallos tipados. Batería focal de controller, mapeo, orquestador y errores: 23 aprobadas, 0 fallidas (2026-09-01). El merge temporal con SCRUM-376 fue abortado al finalizar.

## Avance de implementación — 4.15

- `AddWorkflowTerminar` centraliza todos los registros scoped: conectores/reglas, compuerta y metadata MySQL, UoW/sesión, idempotencia, bloqueo/cierre, sucesora, DA, auditoría y `ICompleteWorkflowTaskService`. `Program.cs` conserva solamente su llamada modular existente; la extensión no usa `BuildServiceProvider`.
- La composición incorpora `WorkflowTerminationPreparationResolver`. Reconstruye tarea activa, pertenencia del usuario Workflow, ruta/actividad, sucesora y requisitos mediante puertos modernos; las lecturas convencionales usan DapperCrud y aliases efectivos de los claims confiables.
- La preparación permanece fail-closed cuando una política obligatoria no tiene lector o datos suficientes. En particular, un marcador de sincronización de Radicación no define por sí mismo los estados esperado/destino y se rechaza antes de abrir la UoW.
- Evidencia unitaria focal: el proveedor DI valida todos los contratos con dependencias de prueba sin abrir conexión; controller/errores exponen el 503 nuevo. Batería focal: 24 aprobadas, 0 fallidas (2026-09-01). El merge temporal con SCRUM-376 fue abortado al finalizar.

## Matriz de motores aprobada — 2026-09-02

Con autorización del usuario, SQL Server 2022 queda incluido como segundo motor
objetivo. WF y DA residirán en la misma base de datos y utilizarán los mismos
contratos de tablas; la habilitación efectiva queda condicionada a dialecto,
DDL y fixture física G-01/G-04.

La inspección fue de sólo lectura y no expone cadenas de conexión, usuarios ni secretos.
Esta tabla es evidencia técnica; no constituye aprobación de soporte ni habilita escrituras.

| Motor | Fábrica general | Configuración activa encontrada | Driver .NET referenciado | Estado para SCRUM-377 |
|---|---|---|---|---|
| `mysql` | Sí; prefijo `MySqlConnection_` | MySQL 5.1; aliases configurados localmente | `MySql.Data` 9.5.0 | Fixture G-01/G-04 3/3 aprobada. |
| `postgresql` | Sí; prefijo `PostgresConnection_` | No se encontró alias PostgreSQL | `Npgsql` 10.0.0 | No habilitado: faltan configuración, dialecto, DDL y fixture. |
| `sqlserver` | Sí; prefijo `SqlServerConnection_` | SQL Server 2022 Developer; una base y namespaces confiables | `Microsoft.Data.SqlClient` 6.1.3 | Fixture integral G-01/G-04 1/1 aprobada. |

`DbConnectionFactory` admite los tres identificadores anteriores, pero
`AddWorkflowTerminar` selecciona explícitamente el dialecto declarado para `mysql` o
`sqlserver`, sin fallback. La habilitación productiva de cada motor sigue condicionada
a su fixture descartable G-01/G-04.

## Typical API Change Pattern

- `DocuArchi.Api`: usually yes
- `MiApp.Services`: usually yes
- `MiApp.Repository`: usually yes
- `MiApp.DTOs`: usually yes
- `MiApp.Models`: optional (only if model changes)
- `DocuArchiCore` / `DocuArchiCore.Web`: only if coordinator or UI is in scope

## Revisión arquitectónica fallida — 2026-09-02

La revisión estática y la evidencia se registraron en `architecture-review.json` con
estado `passed`; la integración coordinadora quedó ligada al SHA `7673d236` y está
habilitada la publicación. Pasaron la validación OpenSpec estricta, `docs-review`, el
guard de cambios, 125/125 pruebas focales y 4/4 fixtures físicas multi-motor.
La revisión confirmó que el controller/service no contienen SQL ni acceso directo a
repositorios y que los stores reciben el mismo `WorkflowTransitionScope`.

Los dos primeros hallazgos de esa revisión quedaron corregidos: existe preparación
server-side productiva y la persistencia común usa dialectos/UoW provider-neutral con
DapperCrud transaccional. G-01/G-04 quedaron demostradas físicamente en fixtures
descartables por motor. Los SHA de cada satélite y de la integración coordinadora están
incluidos en la evidencia; únicamente queda pendiente la procedencia de publicación.
## Estrategias de terminación

La arquitectura aprobada usa un orquestador atómico común y estrategias por tipo.
`NormalConnector` es la única estrategia habilitada en SCRUM-377. Automático,
Reasignación y Final permanecen diferidos; no existe fallback entre estrategias ni
transacciones propias por variante.

## Actividades virtuales y alcance aprobado

La evidencia del legado confirma comportamiento especial para `USUARIORESPONSABLE` y
`USUARIORESPONSABLERADICADOR`: el destino se deriva server-side desde plantilla/radicado,
relaciones de usuario de gestión, usuario Workflow, grupo y actividad; el segundo tipo
requiere además la relación del radicador. Ambos son incompatibles con flujos externos y
no aceptan destino enviado por el cliente.

SCRUM-377 implementa el contrato, las fuentes y los criterios de rechazo mediante
`WorkflowTerminationPreparationResolver`. El endpoint permanece fail-closed cuando una
relación o requisito obligatorio no puede resolverse, sin destinos inferidos.

**Regla confirmada por el propietario:** estas dos actividades virtuales deben resolver
su destino exclusivamente en server-side; no se aceptan destinos del cliente ni flujos
externos, y cualquier relación faltante se rechaza sin mutación.

**Regla aprobada por el propietario:** `wf.wf_registro_conectores_actividades_envio_flujo_trabajo`
es la fuente de configuración para resolver conector Ruta/Flujo, actividad destino,
reglas vigentes y usuario/grupo sucesor. La resolución se recalcula en server-side antes
de abrir la UoW; conectores inexistentes, ambiguos, deshabilitados o sin sucesora válida
se rechazan sin escrituras.

**Regla aprobada por el propietario:** `da.ra_rad_estados_modulo_radicacion` sólo se
actualiza cuando existe radicado asociado y la configuración efectiva ordena una
transición DA. El estado actual se valida contra el esperado; el plan DA se ejecuta en
la misma UoW que Workflow, con actualización condicional de exactamente una fila. La
ausencia de radicado no es error por sí misma y cualquier conflicto provoca rollback
completo.
## Decisiones funcionales aprobadas

1. `NormalConnector` exige que el actor autenticado coincida con `estados_tarea_workflow.Id_Usuario`.
2. `inicio_tareas_workflow.Flag_sistema` es informativo sobre el arranque del flujo y no es una precondición de terminación.
3. `NormalConnector` solo puede continuar cuando `wf.rutas_workflow.Estado_Ruta = 1` y la ruta coincide con la tarea.

## Dependency Resolution

Schema version: 1.0
Source: opsxj:orchestrate:new

| Repo | Purpose | Selection | Remote | SHA | PR | State | Reason |
| --- | --- | --- | --- | --- | --- | --- | --- |
| none | n/a | n/a | n/a | n/a | n/a | n/a | No declared dependencies |
