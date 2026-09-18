# Secuencia UML AS-BUILT

Convención: `[CODE]` participantes con clase/interfaz compilada; `[EXTERNAL]` Cliente/DB/filesystem; `[CONCEPT]` bloques `alt` y transacción.

```mermaid
sequenceDiagram
    actor Cliente as [EXTERNAL] Cliente
    participant Controller as [CODE] GestionExpedientesCreateModelController
    participant UseCase as [CODE] CrearExpedienteUseCase
    participant Scope as [CODE] IInstrumentoArchivisticoScopePolicy
    participant Retention as [CODE] IInstrumentoArchivisticoRetencionRepository
    participant Repo as [CODE] ExpedienteWriteRepository
    participant Crud as [CODE] IDapperCrudTransactionalEngine
    participant Xml as [CODE] ExpedienteIndiceXmlInitializer
    participant DB as [EXTERNAL] MySQL
    participant FS as [EXTERNAL] Filesystem
    Cliente->>Controller: Create(CrearExpedienteRequestDto, CancellationToken)
    Controller->>UseCase: ExecuteAsync(request, ipAddress, requestId, cancellationToken)
    alt permiso/claims/request inválidos
        UseCase-->>Controller: AppResponses failure 400/403
    else contexto válido
        UseCase->>Scope: ResolveAsync(alias)
        alt fuera de alcance
            Scope-->>UseCase: UnauthorizedAccessException
            UseCase-->>Controller: EXPEDIENTE_SCOPE_FORBIDDEN
        else alcance autorizado
            UseCase->>Retention: GetInstrument/Series/SubSeries
            UseCase->>Repo: ResolveLookupAsync(...)
            UseCase->>Repo: CreateAsync(command, alias, initializeXml, compensateXml, token)
            Repo->>DB: BEGIN + SELECT FOR UPDATE
            Repo->>Crud: InsertLongBeginTransV2Async(expediente)
            Repo->>Crud: UpdateExactBeginTransV2Async(contador)
            Repo->>Crud: InsertExactBeginTransV2Async(log)
            Repo->>Xml: InitializeAsync(result, lookup, token)
            Xml->>FS: temp XML + atomic move
            alt XML/escritura/commit falla
                Repo->>DB: ROLLBACK
                Repo->>Xml: CompensateAsync(path, CancellationToken.None)
                Xml->>FS: delete final XML
                UseCase-->>Controller: EXPEDIENTE_CREATE_FAILED 500
            else commit exitoso
                Repo->>DB: COMMIT
                UseCase-->>Controller: AppResponses response
                Controller-->>Cliente: 201 Created
            end
        end
    end
```

