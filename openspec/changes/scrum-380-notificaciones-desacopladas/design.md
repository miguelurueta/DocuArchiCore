## Context

- Jira issue key: SCRUM-380
- Jira summary: NOTIFICACIONES-DESACOPLADAS
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-380

## Context Reference

- `openspec/context/multi-repo-context.md`
- `openspec/context/OPSXJ_BACKEND_RULES.md`
- `Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md`
- Código moderno: `CompleteWorkflowTaskService`, `WorkflowTerminationPreparationResolver`, `IServiceDespachoCorreo` y sus contratos.
- Evidencia legacy: `workflow/ClassWorkflow.vb` y `radicador/ClassCorreo.vb` del repositorio `DocuArchiNet`.

## Problem Statement

`CompleteWorkflowTaskService` ya persiste la transición Workflow, auditoría e idempotencia dentro de `IWorkflowTransitionUnitOfWork`. SCRUM-380 debe añadir una notificación de correo como efecto posterior al commit sin degradar esa atomicidad y sin introducir SMTP, secretos, repositorios legacy ni un segundo worker de correo dentro de Workflow.

La actividad final es un estado real marcado como final. Se cierra el estado vigente y se crea ese estado final; no existe una tarea sucesora. La notificación debe relacionarse con la tarea cerrada y el nuevo estado.

## Confirmed Decisions

### D-01 — Única integración de correo

Workflow consumirá directamente `IServiceDespachoCorreo`. No se creará un `INotificationGateway` paralelo, hosted service, dispatcher ni outbox de correo adicional en Workflow.

La infraestructura genérica `IWorkflowOutboxRepository`/`IWorkflowOutboxDispatcher` ya existente pertenece al motor de eventos y no se elimina. SCRUM-380 no la usará para duplicar las responsabilidades del servicio de correo.

### D-02 — Frontera poscommit

La llamada a `IServiceDespachoCorreo.SolicitarEnvioAsync` solo se realizará cuando `IWorkflowTransitionUnitOfWork.ExecuteAsync` haya retornado una terminación confirmada. El `await` espera la aceptación durable en el outbox del servicio de correo; no espera al proveedor ni la entrega física.

```text
Cliente
  -> WorkflowTaskTerminationsController
    -> CompleteWorkflowTaskService
      -> IWorkflowTransitionUnitOfWork
         [cerrar estado + crear estado destino/final + auditoría + idempotencia]
      <- COMMIT confirmado con IdTarea e IdEstadoNuevo
      -> resolver contexto y destinatarios confiables
      -> IServiceDespachoCorreo.SolicitarEnvioAsync
         -> validar catálogos y remitente empresarial
         -> guardar ra_email_outbox + idempotencia + estado
         -> publicar a la cola del servicio de correo
      <- aceptación, replay o fallo controlado
    <- terminación exitosa con resultado/alarma de notificación
```

### D-03 — Fallo no bloqueante

Un fallo del correo posterior al commit nunca convierte la terminación en error ni intenta revertirla. El resultado conserva `success=true` para la tarea e incluye una advertencia sanitizada.

Se distinguen:

1. aceptación completa;
2. aceptación parcial por descarte permitido de destinatarios;
3. outbox persistido con publicación incierta (`persisted=true`);
4. solicitud no persistida.

Los casos 2 a 4 producen alarma. El caso 3 conserva los identificadores devueltos para recuperación por el servicio de correo.

### D-04 — Destinatarios

- Destino individual: correo válido del usuario destino activo.
- Destino grupal: correos válidos, deduplicados, de todos los integrantes activos del grupo destino.
- El cliente no suministra ni sustituye destinatarios.
- Si no queda ningún destinatario válido, la tarea permanece terminada y la notificación queda en alarma.

### D-05 — Contenido

Se conserva la información funcional verificada en el legado:

- radicado;
- trámite;
- beneficiario/remitente;
- nombre de flujo cuando aplique;
- usuario o grupo destino;
- nota de asignación grupal;
- orientación para revisar la tarea.

El nuevo código genera un `HtmlBody` con valores codificados y un `TextBody` real. No reutiliza el HTML inválido ni la concatenación sin escape de `ClassCorreo`.

### D-06 — Trazabilidad e idempotencia

La solicitud utilizará:

| Campo | Valor funcional |
|---|---|
| `CodigoProceso` | `NOTIFICACION_TAREA_WORKFLOW` |
| `EntidadNegocio` | `workflow_tarea` |
| `IdEntidadNegocio` | `IdTarea` |
| `NumeroRadicado` | radicado de la tarea, cuando exista |
| `ReferenciaFuncional` | referencia a `IdTarea` e `IdEstadoNuevo` |
| `CorrelationId` | correlación determinística de tarea/estado |
| `IdempotencyKey` | clave determinística de tarea/estado/tipo de notificación |

La respuesta disponible conserva `IdEmailOutbox`, `MessageId`, `CorrelationId`, proveedor, tipo, estado y `FueIdempotente`. Un replay de la terminación reutiliza la misma identidad funcional y no produce un correo duplicado.

### D-07 — Remitente empresarial

La empresa se obtiene del claim autenticado `emp`; no se acepta desde el body. Workflow pasa el contexto contractual y no consulta `ra_email_configuracion_empresa`.

El servicio de correo resuelve `FromEmail`/`FromName` mediante `ObtenerRemitentesEmpresaAsync`:

- un remitente activo sin selector: selección automática;
- varios activos sin selector: rechazo controlado;
- cero activos: rechazo controlado;
- selector informado: debe corresponder al remitente activo de la empresa.

El remitente efectivo se guarda en `ra_email_outbox.from_email` y `from_name`.

### D-08 — Configuración operativa

Cada base objetivo debe comprobar, sin asumir ni insertar automáticamente:

- proceso `NOTIFICACION_TAREA_WORKFLOW` existente y activo;
- proveedor por defecto `AZURE_ACS` activo;
- tipo `NORMAL` activo;
- un remitente activo único por empresa o selector explícito.

La definición documental del proceso no demuestra que el registro esté aplicado en todas las bases.

### D-09 — Actividad final

El servidor localiza la única actividad marcada como final. La operación final cierra el estado actual y crea el estado final mediante `CreateStateAsync`; el resultado expone `IdEstadoCreado` y mantiene `IdTareaSucesora=null`. El correo referencia `IdTarea` e `IdEstadoCreado`.

### D-10 — Compatibilidad

Se preservan:

- contrato existente de terminación, agregando información opcional y retrocompatible;
- auditoría e idempotencia canónicas;
- selección server-side de operación Normal/Final;
- infraestructura genérica de eventos Workflow;
- `AppResponses<T>`, códigos seguros, `UserMessage` y `requestId`.

### D-11 — Capacidad instalada y rollout apagado

Mientras `EmailDispatch:EnableDispatchService` sea `false` o no esté definido, DI registra `DisabledWorkflowTaskNotificationDispatcher`. Este adaptador no consulta contexto, destinatarios, base, broker ni servicio de correo; devuelve `NotRequested` y conserva el comportamiento previo de terminar tarea.

Cuando el rollout está habilitado, DI sustituye el adaptador inerte por `WorkflowTaskNotificationDispatcher`. A partir de ese punto, si la configuración efectiva de la transición solicita correo, un rechazo, indisponibilidad o configuración operativa faltante produce la alarma no bloqueante definida en D-03. Deshabilitar el rollout no se presenta como un intento fallido de envío.

### D-12 — Corrida controlada sin proveedor

Mientras el servicio operativo no esté disponible, la integración se verifica con una corrida en proceso que usa Controller, mapping, servicio de terminación, commit, dispatcher, compositor y fábrica reales. `IServiceDespachoCorreo` se sustituye únicamente en pruebas por un capturador que no persiste outbox, no publica y no entrega correo. La prueba demuestra el orden poscommit y el contrato construido, pero no se presenta como evidencia de despacho real.

### D-13 — Cierre orquestado y gate operativo diferido

La ausencia del servicio de correo y de un ambiente autorizado no impide cerrar la implementación local porque el rollout se entrega apagado y la frontera contractual está cubierta automáticamente. El E2E real se conserva como gate obligatorio previo a habilitar `EmailDispatch:EnableDispatchService`; no se declara ejecutado, aprobado ni sustituido por la corrida controlada.

El cambio puede publicarse, mergearse, archivarse y transicionar Jira mediante el flujo orquestado cuando exista autorización explícita, sin que eso implique habilitar el correo. La evidencia, precondiciones, casos y criterio de aprobación futuros quedan en `Docs/Workflow/Terminar/Core/SCRUM-380-notificaciones-desacopladas/13-Gate-Operativo-Pendiente.md`. Si el gate no pasa, la única configuración admitida sigue siendo rollout apagado.

## Component Responsibilities

| Componente | Responsabilidad en SCRUM-380 |
|---|---|
| `WorkflowTaskTerminationsController` | Validar claims confiables, mapear comando y devolver éxito con posible alarma. |
| `CompleteWorkflowTaskService` | Coordinar commit y solicitud poscommit; no enviar físicamente correo. |
| `DisabledWorkflowTaskNotificationDispatcher` | Mantener el puerto resoluble con rollout apagado, sin I/O y con resultado `NotRequested`. |
| Repositorio de contexto de notificación | Resolver bandera, datos funcionales y destinos desde servidor. |
| Compositor/fábrica Workflow | Generar contenido seguro y `SolicitudEnvioCorreoDto`. |
| `IServiceDespachoCorreo` | Resolver remitente, validar catálogos/destinatarios, persistir outbox y publicar. |
| Worker del servicio de correo | Consumir cola, llamar proveedor y registrar estados de entrega. |

## Error and Cancellation Semantics

- Cancelación anterior al commit conserva la semántica transaccional existente.
- No se solicita correo cuando el commit falla o hace rollback.
- Después del commit, un fallo/cancelación del correo se traduce en alarma y nunca afirma que la tarea fue revertida.
- No se exponen cuerpos, destinatarios completos, SQL, secretos, tokens ni `ex.Message` crudo.

## Test Strategy

- Unidad: contenido, DTO, claves, destinatarios, resultados del servicio de correo.
- Repositorio: usuario individual, grupo activo, deduplicación y bandera efectiva.
- Servicio: orden commit→correo, ausencia de llamada en rollback, final sin sucesora y replay.
- API/contrato: claim `emp`, JSON retrocompatible y HTTP 200 con alarma.
- DI: adaptadores resueltos sin hosted service nuevo.
- Modo apagado: dispatcher inerte resoluble, sin dependencia de `IServiceDespachoCorreo` y sin alarma artificial.
- Orquestación dry-run: cadena continua desde Controller hasta la frontera capturada de correo, sin efectos externos.
- Integración: outbox aceptado, parcial, publicación incierta y rechazo.
- E2E real: usuario, grupo, final y configuración ausente; consultar estados por `MessageId`.
- Operación: preflight por base sin declarar éxito cuando no haya acceso.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

Topology template: dto-service-api-core

Final integration PR: DocuArchiCore, después de publicar y validar los PR de DTOs, Models, Repository, Services y API.

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.DTOs | implementation | repo_build | none | DTO retrocompatible y pruebas contractuales |
| 2 | MiApp.Models | implementation | repo_build | none | modelo serializable y compatible |
| 3 | MiApp.Repository | implementation | repo_build | MiApp.Models | destinos server-side verificados |
| 4 | MiApp.Services | implementation | repo_build | MiApp.DTOs + MiApp.Models + MiApp.Repository | orden poscommit y fallo no bloqueante |
| 5 | DocuArchi.Api | implementation | repo_build | MiApp.DTOs + MiApp.Models + MiApp.Repository + MiApp.Services | claim, alarma y DI seguros |
| 6 | DocuArchiCore | final_integration | full_reconstruct | all previous | OpenSpec, documentación, pruebas focales, E2E y reconstrucción completa |
