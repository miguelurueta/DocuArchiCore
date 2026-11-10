# Composición y descripción OpenAPI

La extensión registra las tres parejas Scoped y configura los filtros Swagger de operación y seguridad. También conserva registros preexistentes de adjuntos; no son APIs nuevas de esta preparación. Los filtros enriquecen OpenAPI, no sustituyen la autorización del host.

Convención: [code] es un tipo real resuelto con Roslyn; [external] es actor externo; [concept] es estado, dato o decisión conceptual. Los conceptos no son clases ni enums. Véase [convención y alcance](../08-Validacion-Documentacion.md).

```mermaid
flowchart TD
    code_IWorkflowPreviewIdentityRepository["IWorkflowPreviewIdentityRepository [code]"]
    code_IWorkflowTaskPreviewRepository["IWorkflowTaskPreviewRepository [code]"]
    code_GestionCorrespondenciaRespuestaServiceCollectionExtensions["GestionCorrespondenciaRespuestaServiceCollectionExtensions [code]"]
    code_IPreparacionRespuestaService["IPreparacionRespuestaService [code]"]
    code_PreparacionRespuestaService["PreparacionRespuestaService [code]"]
    code_IPreparacionRespuestaRepository["IPreparacionRespuestaRepository [code]"]
    code_PreparacionRespuestaRepository["PreparacionRespuestaRepository [code]"]
    code_IPoliticaPreparacionRespuesta["IPoliticaPreparacionRespuesta [code]"]
    code_PoliticaPreparacionRespuesta["PoliticaPreparacionRespuesta [code]"]
    code_PreparacionRespuestaOperationFilter["PreparacionRespuestaOperationFilter [code]"]
    code_PreparacionRespuestaSecurityFilter["PreparacionRespuestaSecurityFilter [code]"]
    code_GestionCorrespondenciaRespuestaServiceCollectionExtensions --> code_IPreparacionRespuestaService
    code_IPreparacionRespuestaService -->|Scoped| code_PreparacionRespuestaService
    code_GestionCorrespondenciaRespuestaServiceCollectionExtensions --> code_IPreparacionRespuestaRepository
    code_IPreparacionRespuestaRepository -->|Scoped| code_PreparacionRespuestaRepository
    code_GestionCorrespondenciaRespuestaServiceCollectionExtensions --> code_IPoliticaPreparacionRespuesta
    code_IPoliticaPreparacionRespuesta -->|Scoped| code_PoliticaPreparacionRespuesta
    code_GestionCorrespondenciaRespuestaServiceCollectionExtensions -->|SwaggerGenOptions| code_PreparacionRespuestaOperationFilter
    code_GestionCorrespondenciaRespuestaServiceCollectionExtensions -->|SwaggerGenOptions| code_PreparacionRespuestaSecurityFilter
    code_GestionCorrespondenciaRespuestaServiceCollectionExtensions -->|TryAddScoped| code_IWorkflowPreviewIdentityRepository
    code_GestionCorrespondenciaRespuestaServiceCollectionExtensions -->|TryAddScoped| code_IWorkflowTaskPreviewRepository
```

## Trazabilidad de fuentes

- `DocuArchi.Api` / `Infrastructure/DependencyInjection/GestionCorrespondenciaRespuestaServiceCollectionExtensions.cs`.
- `DocuArchi.Api` / `Infrastructure/Swagger/PreparacionRespuestaOperationFilter.cs`.
- `MiApp.Repository` / `Repositorio/GestionCorrespondencia/GestionRespuesta/Core/Preparacion/PreparacionRespuestaRepository.cs`.
- `MiApp.Services` / `Service/GestionCorrespondencia/GestionRespuesta/Core/Preparacion/PoliticaPreparacionRespuesta.cs`.
- `MiApp.Services` / `Service/GestionCorrespondencia/GestionRespuesta/Core/Preparacion/PreparacionRespuestaService.cs`.

- `AddGestionCorrespondenciaRespuesta(services: IServiceCollection, configuration: IConfiguration): IServiceCollection`.
- `Apply(operation: OpenApiOperation, context: OperationFilterContext): void`.
- `Apply(document: OpenApiDocument, context: DocumentFilterContext): void`.

- `MiApp.Repository` / `Repositorio/Workflow/Terminar/WorkflowPreviewRepositories.cs` (interfaces de lectura).
