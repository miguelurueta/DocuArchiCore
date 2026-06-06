# EliminarDocumentoUseCase.ExecuteAsync

Ruta: `D:/imagenesda/GestorDocumental/DocuArchiCore/MiApp.Services/Service/GestorDocumental/EliminarDocumento/EliminarDocumentoUseCase.cs`

```mermaid
flowchart TD
    A[StorageDeleteRequest] --> V{Request valido}
    V -- no --> VF[DeleteErrorResponseFactory.Build\nDELETE_RUNTIME_INVALID]
    V -- si --> B[Build RestrictionContext]
    B --> C[restrictionPipeline.EvaluateAsync]
    C --> D{CanDelete}
    D -- no --> E[DeleteErrorResponseFactory.BuildFromRestriction]
    D -- si --> F[orchestrator.ExecuteAsync]
    F --> G{Success}
    G -- si --> H[AppResponses success]
    G -- no --> I[DeleteErrorResponseFactory.BuildFromTransaction]
    VF --> R[AppResponses fail]
    E --> R
    I --> R
```

## Contrato SCRUM-258

`EliminarDocumentoUseCase` conserva la responsabilidad de aplicacion:

- validar request nulo;
- construir `StorageDeleteRestrictionContext`;
- ejecutar pipeline de restricciones;
- ejecutar orquestador DB/fisico cuando las restricciones permiten;
- retornar `AppResponses<StorageDeleteResult?>`.

No debe ser propietario de:

- catalogo de codigos;
- mapeo de `meta.status`;
- mapeo HTTP;
- sanitizacion manual de mensajes;
- construccion repetida de `AppError`.

Estas responsabilidades quedan centralizadas en:

```text
MiApp.Services/Service/GestorDocumental/EliminarDocumento/Errors/DeleteErrorResponseFactory.cs
MiApp.Services/Service/GestorDocumental/EliminarDocumento/Errors/DeleteErrorCatalog.cs
MiApp.Services/Service/GestorDocumental/EliminarDocumento/Errors/DeleteErrorDescriptor.cs
```

## Antes y despues

| Antes | Despues | Beneficio |
|---|---|---|
| `MapRestrictionBlocked` privado en UseCase | `DeleteErrorResponseFactory.BuildFromRestriction` | Unifica restricciones con catalogo global. |
| `MapTransactionError` privado en UseCase | `DeleteErrorResponseFactory.BuildFromTransaction` | Evita divergencia entre codigos DB/fisicos. |
| `Validation` privado en UseCase | `DeleteErrorResponseFactory.Build` | Mantiene envelope y fallback uniforme. |
| `SanitizeTechnicalMessage` privado limitado a paths | `DeleteErrorResponseFactory.Sanitize` | Redacta paths, SQL, tokens, secrets, stack traces y longitud. |
| Mensajes de usuario derivados del error tecnico | `UserMessage` desde descriptor | UX estable y menor exposicion tecnica. |

## Boundary de arquitectura

`MiApp.Services` no devuelve `ActionResult` ni usa `ControllerBase`. El use case retorna `AppResponses<T?>`; la capa API decide el `ActionResult`.

El status HTTP del descriptor es un entero de contrato, no una dependencia a `Microsoft.AspNetCore.Http.StatusCodes`.
