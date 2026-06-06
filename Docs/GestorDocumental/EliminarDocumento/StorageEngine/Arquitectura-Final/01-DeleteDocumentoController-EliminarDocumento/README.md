# DeleteDocumentoController.EliminarDocumento

Ruta: `D:/imagenesda/GestorDocumental/DocuArchiCore/DocuArchi.Api/Controllers/GestorDocumental/EliminarDocumento/DeleteDocumentoController.cs`

```mermaid
flowchart TD
    A[HTTP DELETE] --> B{Validar id/nombreGabinete/sourceModule}
    B -- invalido --> C[DeleteErrorResponseFactory.Build\nDELETE_RUNTIME_INVALID]
    B -- valido --> D[Construir StorageDeleteRequest]
    D --> E[useCase.ExecuteAsync]
    E --> F[Resolver errors[0].Code]
    C --> H[DeleteHttpResultMapper]
    F --> H[DeleteHttpResultMapper]
    H --> I{HTTP}
    I -- 400 --> J[BadRequestObjectResult]
    I -- 404 --> K[NotFoundObjectResult]
    I -- 403/409/500 --> L[ObjectResult StatusCode]
    J --> G[ActionResult AppResponses]
    K --> G
    L --> G
```

## Contrato SCRUM-258

`DeleteDocumentoController` es la frontera MVC del delete. La normalizacion de errores se construye en `MiApp.Services`, pero la materializacion de `ActionResult` queda en API mediante:

```text
DocuArchi.Api/Controllers/GestorDocumental/EliminarDocumento/DeleteHttpResultMapper.cs
```

Reglas:

| HTTP | Resultado MVC | Origen tipico |
|---|---|---|
| `400` | `BadRequestObjectResult` | request invalido, claim invalido, feature flag deshabilitado |
| `404` | `NotFoundObjectResult` | documento/relacion no encontrada |
| `403` | `ObjectResult` con `StatusCode = 403` | ownership/permisos |
| `409` | `ObjectResult` con `StatusCode = 409` | bloqueo funcional o concurrencia |
| `500` | `ObjectResult` con `StatusCode = 500` | error tecnico |

El controlador no debe duplicar catalogos ni decidir mensajes. Debe resolver el codigo de error y delegar el resultado HTTP/MVC al mapper.

## Artefactos relacionados

| Artefacto | Responsabilidad |
|---|---|
| `DeleteDocumentoController.cs` | Validacion de entrada, claims, feature flag, construccion de request y delegacion al use case. |
| `DeleteHttpResultMapper.cs` | Traduccion de status HTTP entero a tipo MVC concreto. |
| `DeleteErrorResponseFactory` | Construccion del envelope `AppResponses<T?>` en Services. |
| `DeleteErrorCatalog` | Catalogo de codigos, `meta.status`, HTTP entero y mensajes. |
