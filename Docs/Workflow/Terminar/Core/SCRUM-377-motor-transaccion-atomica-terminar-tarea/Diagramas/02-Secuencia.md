# Secuencias de terminación atómica

Los diagramas están separados por responsabilidad. Una flecha hacia un repositorio siempre
transporta el mismo `WorkflowTransitionScope`: una `IDbConnection` y una
`IDbTransaction` del motor declarado. Ningún paso representa una compensación eventual ni una segunda
conexión para Radicación.

## 2.1 Límite HTTP, identidad y comando server-bound

```mermaid
sequenceDiagram
  autonumber
  actor U as Usuario
  participant F as Frontend
  participant C as WorkflowTaskTerminationsController
  participant CL as IClaimValidationService
  participant M as AutoMapper
  participant S as ICompleteWorkflowTaskService

  U->>F: confirma transición Normal
  F->>C: POST /api/workflow/tareas/{idTarea}/terminaciones<br/>tokenVersion + selección + Idempotency-Key
  C->>C: generar requestId
  C->>C: validar idTarea, token y selección exclusiva
  alt body, ruta o header inválido
    C-->>F: 400 AppResponses seguro
  else formato válido
    C->>CL: ValidateClaim(IdUsuarioWorkflow)
    alt claim ausente, no entero o no positivo
      C-->>F: 403 WORKFLOW_TASK_ACCESS_DENIED
    else identidad válida
      C->>C: crear clave(taskId, userId, Normal, header)
      C->>C: SHA-256 de campos permitidos del body
      C->>M: DTO + contexto de ruta/claim/header/hash
      Note right of M: El body no puede aportar usuario,<br/>ruta, sucesora, alias, DA ni permisos.
      M-->>C: CompleteWorkflowTaskCommand
      C->>S: CompleteAsync(command, cancellationToken)
    end
  end
```

## 2.5 Preparación y ejecución gestionada

```mermaid
sequenceDiagram
  participant S as CompleteWorkflowTaskService
  participant I as Idempotencia
  participant P as Preparación gestionada
  participant U as UoW única
  participant W as Workflow
  participant D as Radicación
  S->>I: buscar replay por key + hash
  alt replay comprometido
    I-->>S: resultado canónico
  else intención nueva
    S->>P: validar token y recalcular destino
    P-->>S: plan sin ConnectorId
    S->>U: ejecutar atómicamente
    U->>W: lock, cierre y sucesora gestionada
    U->>D: UPDATE estado 0 a 2 por estado+tarea
    U->>I: completar resultado canónico
    U-->>S: commit único
  end
```

## 2.2 Preparación, conector, reglas y gate antes de escribir

```mermaid
sequenceDiagram
  autonumber
  participant S as CompleteWorkflowTaskService
  participant P as IWorkflowTerminationPreparationResolver
  participant R as ITransitionConnectorResolver
  participant CR as ITransitionConnectorRepository
  participant V as ITransitionRuleValidator
  participant G as IWorkflowAtomicTopologyGate
  participant MD as IWorkflowTopologyMetadataReader

  S->>P: ResolveAsync(command)
  alt adaptador configurado actualmente
    P-->>S: PreparationUnavailable
    S-->>S: no abre UoW
    S-->>S: estado PreparationUnavailable
    Note right of S: El controller devuelve 503.<br/>No existe escritura de WF ni DA.
  else lector confiable futuro
    P-->>S: tarea, propiedad, ruta, sucesora, aliases y plan DA
    S->>R: ResolveAsync(contexto confiable)
    R->>CR: GetRouteConnectorsAsync(...)
    opt contexto de Flujo aplicable
      R->>CR: GetFlowConnectorsAsync(...)
    end
    CR-->>R: conectores configurados
    R-->>S: conectores normalizados y sin duplicados
    S->>V: ValidateAsync(conector, requisitos)
    alt conector no autorizado o reglas fallidas
      V-->>S: no permitido / violaciones
      S-->>S: 409 o 422, sin UoW
    else reglas válidas
      S->>G: ResolveAsync(aliases confiables, requiere DA)
      G->>MD: ReadAsync(metadata del dialecto seleccionado)
      MD-->>G: tablas transaccionales, privilegios y DDL idempotencia
      alt G-01/G-04 no elegibles
        G-->>S: rechazo de topología
        S-->>S: 503 AtomicityUnavailable, sin UoW
      else topología elegible
        G-->>S: WorkflowAtomicTopology
      end
    end
  end
```

## 2.3 Camino exitoso: una conexión, una transacción, un commit

```mermaid
sequenceDiagram
  autonumber
  participant S as CompleteWorkflowTaskService
  participant U as IWorkflowTransitionUnitOfWork
  participant SF as SessionFactory
  participant X as WorkflowTransitionScope
  participant I as IdempotencyRepository
  participant T as TaskTransitionRepository
  participant N as SuccessorTaskRepository
  participant D as RadicacionTransitionRepository
  participant A as TerminationAuditRepository

  S->>U: ExecuteAsync(topology, operation)
  U->>SF: OpenAsync(workflowAlias)
  SF-->>U: una IDbConnection + BEGIN ReadCommitted
  U->>X: crear scope(connection, transaction)
  U->>I: ReserveAsync(key, hash, X)
  alt intención nueva: Proceed
    I-->>U: recordId reservado
    U->>T: LockActiveAsync(taskId, tokenVersion, X)
    T-->>U: una tarea activa bloqueada
    U->>T: CloseAsync(lock, X)
    T-->>U: Closed, idEstadoCerrado
    U->>N: CreateAsync(sucesora confiable, X)
    N-->>U: idTareaSucesora
    opt el plan confiable requiere DA
      U->>D: UpdateIfRequiredAsync(topología, transición DA, X)
      D-->>U: Updated exactamente una fila
    end
    U->>A: CreateAsync(auditoría confiable, X)
    A-->>U: idLogWorkflow
    U->>I: CompleteAsync(recordId, hash, resultado canónico, X)
    I-->>U: una fila completada
    U->>U: COMMIT una vez
    U-->>S: CompleteWorkflowTaskResult
  else replay compatible
    I-->>U: Replay + resultado canónico
    Note right of U: No se ejecutan lock, cierre,<br/>sucesora, DA ni auditoría nuevamente.
    U->>U: COMMIT sin una segunda transición
    U-->>S: resultado canónico previo
  else key reutilizada con otro hash
    I-->>U: Conflict
    U-->>S: IdempotencyConflict 409
  end
```

## 2.4 Concurrencia, fallas, cancelación y respuesta

```mermaid
sequenceDiagram
  autonumber
  participant S as Servicio
  participant U as UoW
  participant T as TaskRepository
  participant D as DARepository
  participant C as Controller
  participant E as ErrorCatalog/Factory
  participant F as Frontend

  alt tarea inactiva, token obsoleto o CAS no afecta una fila
    T-->>U: NotFoundOrInactive o ConcurrencyConflict
    U->>U: ROLLBACK si había reserva o bloqueo
    U-->>S: 404 o 409 tipado
  else DA falla o afecta conteo distinto de uno
    D-->>U: excepción controlada
    U->>U: ROLLBACK WF + DA + auditoría + idempotencia
    U-->>S: UnexpectedFailure o conflicto tipado
  else cancelación o excepción inesperada
    U->>U: ROLLBACK con CancellationToken.None
    U-->>S: relanza cancelación o retorna fallo sanitizado
  end
  S-->>C: CompleteWorkflowTaskServiceResult
  alt resultado exitoso o replay
    C-->>F: 200 AppResponses + completed/replayed + requestId
  else fallo tipado
    C->>E: descriptor seguro por estado
    E-->>C: HTTP, code, UserMessage y meta sanitizados
    C-->>F: 4xx/5xx AppResponses + requestId
  end
```
## Selección de estrategia

```mermaid
sequenceDiagram
  participant S as Orquestador
  participant R as StrategyResolver
  participant N as NormalConnectorStrategy
  participant X as Estrategia diferida
  S->>R: operación TerminarTarea
  alt Normal por defecto
    R-->>S: N
    S->>N: construir/ejecutar plan
  else contrato futuro explícito
    R-->>S: política propia Automática/Reasignación/Final
  end
```
