# Secuencia end-to-end detallada

```mermaid
sequenceDiagram
    autonumber
    actor U as Usuario
    participant FE as Frontend/AppInputTags
    participant AU as Middleware JWT
    participant C as Controller
    participant S as ExpedienteService
    participant R as ExpedienteRepository
    participant E as DapperCrudEngine
    database DB as MySQL expediente_archivo

    U->>FE: Escribe texto de búsqueda
    FE->>FE: minLength + debounce
    FE->>AU: POST /search + JWT + body
    alt JWT ausente o inválido
        AU-->>FE: 401/403
    else JWT válido
        AU->>C: Claims + request
        C->>C: Lee defaulalias y TraceIdentifier
        C->>S: SearchAsync(request, alias, requestId)
        alt texto vacío
            S-->>C: Fail SEARCH_TEXT_REQUIRED
            C-->>FE: HTTP 400 AppResponses
        else texto válido
            S->>S: Clamp limit 1..50; offset >= 0
            S->>R: SearchAsync(...)
            R->>R: QueryOptions + LIKE + OR + parámetros
            R->>E: GetAllAsync
            E->>DB: Consulta parametrizada por alias confiable
            DB-->>E: Filas
            E-->>R: OperationResult
            R->>R: Mapear DTO + id/value/label/disabled
            R-->>S: IReadOnlyList
            S-->>C: AppResponses página
            C-->>FE: HTTP 200 JSON
            FE->>FE: Render label; conservar value e item
        end
    end

    U->>FE: Selecciona opción
    FE->>FE: addSelectedOption(value)
    FE->>FE: onAddTag(value) + onSelectOption(item)
    FE->>AU: GET /{idExpediente}
    AU->>C: Request autenticado
    C->>S: GetByIdAsync
    S->>R: GetByIdAsync
    R->>E: QueryOptions ID, Limit=1
    E->>DB: Lectura parametrizada
    DB-->>E: Fila o vacío
    E-->>R: Resultado
    R-->>S: Detalle o null
    alt expediente inexistente
        S-->>C: EXPEDIENTE_NOT_FOUND
        C-->>FE: HTTP 404
        FE->>FE: Limpiar selección obsoleta
    else existe
        S-->>C: Detalle normalizado
        C-->>FE: HTTP 200
    end

    FE->>AU: POST /{id}/validar-seleccion
    AU->>C: módulo + operación + contexto
    C->>S: ValidateAsync
    alt módulo fuera de whitelist
        S-->>C: EXPEDIENTE_MODULE_INVALID
        C-->>FE: HTTP 400
    else módulo permitido
        S->>S: Reutilizar GetByIdAsync
        alt estado distinto de 1
            S-->>C: seleccionable=false + warning
            C-->>FE: HTTP 200
            FE->>FE: Bloquear persistencia
        else estado = 1
            S-->>C: seleccionable=true
            C-->>FE: HTTP 200
            FE->>FE: Habilitar persistencia del módulo
        end
    end
```
