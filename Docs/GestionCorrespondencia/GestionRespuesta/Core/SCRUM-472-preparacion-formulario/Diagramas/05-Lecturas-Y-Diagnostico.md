# Lecturas y preservación de causa

Relaciones de flujo diagnóstico, no herencia ni llamadas directas de DatabaseOperationDiagnostics a la fábrica. Read comprueba cancelación antes y después del motor, rechaza fallo/data nula y 501 filas; conserva causa. Los repositorios legacy usan diagnósticos detallados y el servicio llama ThrowIfFailed antes de aceptar listas vacías. No hay transacción compartida ni escrituras de preparación.

Convención: [code] es un tipo real resuelto con Roslyn; [external] es actor externo; [concept] es estado, dato o decisión conceptual. Los conceptos no son clases ni enums. Véase [convención y alcance](../08-Validacion-Documentacion.md).

```mermaid
flowchart TD
    code_PreparacionRespuestaRepository["PreparacionRespuestaRepository [code]"]
    code_IDapperCrudEngine["IDapperCrudEngine [code]"]
    code_DatabaseOperationDiagnostics["DatabaseOperationDiagnostics [code]"]
    code_PreparacionRespuestaErrorResponseFactory["PreparacionRespuestaErrorResponseFactory [code]"]
    code_WorkflowTerminationDiagnostics["WorkflowTerminationDiagnostics [code]"]
    external_SQL["Base de datos por alias [external]"]
    concept_Lecturas["Contexto identidad política solicitudes firmante y borrador [concept]"]
    concept_Error["Causa preservada y mensaje público seguro [concept]"]
    concept_Lecturas --> code_PreparacionRespuestaRepository
    code_PreparacionRespuestaRepository --> code_IDapperCrudEngine
    code_IDapperCrudEngine --> external_SQL
    code_PreparacionRespuestaRepository -->|LecturaPreparacionException| code_PreparacionRespuestaErrorResponseFactory
    code_DatabaseOperationDiagnostics -->|ThrowIfFailed en repos legacy| code_PreparacionRespuestaErrorResponseFactory
    code_PreparacionRespuestaErrorResponseFactory --> code_WorkflowTerminationDiagnostics
    code_WorkflowTerminationDiagnostics --> concept_Error
```

## Trazabilidad de fuentes

- `MiApp.Repository` / `Repositorio/DataAccess/DapperCrudEngine.cs`.
- `MiApp.Repository` / `Repositorio/DataAccess/DatabaseOperationDiagnostics.cs`.
- `MiApp.Repository` / `Repositorio/GestionCorrespondencia/GestionRespuesta/Core/Preparacion/PreparacionRespuestaRepository.cs`.
- `MiApp.Services` / `Service/GestionCorrespondencia/GestionRespuesta/Core/Preparacion/PreparacionRespuestaErrorResponseFactory.cs`.
- `MiApp.Services` / `Service/Workflow/Terminar/Errors/WorkflowTerminationDiagnostics.cs`.

- `Read<T>(options: QueryOptions, operation: LecturaPreparacion, ct: CancellationToken): Task<IReadOnlyList<T>>`.
- `GetAllAsync<T>(_Option: QueryOptions): Task<QueryResult<T>>`.
- `Capture(operation: string, cause: Exception?): void`.
- `ThrowIfFailed(): void`.
- `FromException(exception: Exception, fallback: WorkflowFailureOperation = WorkflowFailureOperation.Prepare): WorkflowTerminationDiagnostic`.
