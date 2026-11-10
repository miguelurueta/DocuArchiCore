# Clases, interfaces y dependencias de constructor

Solo se dibujan implementaciones de interfaces y dependencias de constructor comprobadas por metadatos semánticos. ILogger, IConfiguration y componentes de framework se omiten del dibujo para legibilidad; sus tipos exactos están en el inventario. El motor Dapper y la fábrica se revisan únicamente en las fronteras delimitadas, no íntegramente.

Convención: [code] es un tipo real resuelto con Roslyn; [external] es actor externo; [concept] es estado, dato o decisión conceptual. Los conceptos no son clases ni enums. Véase [convención y alcance](../08-Validacion-Documentacion.md).

```mermaid
classDiagram
    class code_IWorkflowPreviewIdentityRepository["IWorkflowPreviewIdentityRepository [code]"]
    class code_IWorkflowTaskPreviewRepository["IWorkflowTaskPreviewRepository [code]"]
    class code_PreparacionRespuestaController["PreparacionRespuestaController [code]"]
    class code_IPreparacionRespuestaService["IPreparacionRespuestaService [code]"]
    class code_PreparacionRespuestaService["PreparacionRespuestaService [code]"]
    class code_IPreparacionRespuestaRepository["IPreparacionRespuestaRepository [code]"]
    class code_PreparacionRespuestaRepository["PreparacionRespuestaRepository [code]"]
    class code_IPoliticaPreparacionRespuesta["IPoliticaPreparacionRespuesta [code]"]
    class code_PoliticaPreparacionRespuesta["PoliticaPreparacionRespuesta [code]"]
    class code_ICurrentUserService["ICurrentUserService [code]"]
    class code_CurrentUserService["CurrentUserService [code]"]
    class code_ISolicitaCorreoElectronicoRemitenteRepository["ISolicitaCorreoElectronicoRemitenteRepository [code]"]
    class code_SolicitaCorreoElectronicoRemitenteRepository["SolicitaCorreoElectronicoRemitenteRepository [code]"]
    class code_ISolicitaListaFirmasAutorizadasDocumentoRepository["ISolicitaListaFirmasAutorizadasDocumentoRepository [code]"]
    class code_SolicitaListaFirmasAutorizadasDocumentoRepository["SolicitaListaFirmasAutorizadasDocumentoRepository [code]"]
    class code_ISolicitaListaTiposRespuestaRepository["ISolicitaListaTiposRespuestaRepository [code]"]
    class code_SolicitaListaTiposRespuestaRepository["SolicitaListaTiposRespuestaRepository [code]"]
    class code_IDapperCrudEngine["IDapperCrudEngine [code]"]
    class code_DapperCrudEngine["DapperCrudEngine [code]"]
    class code_IDbConnectionFactory["IDbConnectionFactory [code]"]
    class code_DbConnectionFactoryImpl["DbConnectionFactoryImpl [code]"]
    code_PreparacionRespuestaController --> code_IPreparacionRespuestaService : constructor
    code_PreparacionRespuestaController --> code_ICurrentUserService : constructor
    code_PreparacionRespuestaService ..|> code_IPreparacionRespuestaService : implements
    code_PreparacionRespuestaService --> code_ISolicitaListaFirmasAutorizadasDocumentoRepository : constructor
    code_PreparacionRespuestaService --> code_IPreparacionRespuestaRepository : constructor
    code_PreparacionRespuestaService --> code_ISolicitaCorreoElectronicoRemitenteRepository : constructor
    code_PreparacionRespuestaService --> code_ISolicitaListaTiposRespuestaRepository : constructor
    code_PreparacionRespuestaService --> code_IPoliticaPreparacionRespuesta : constructor
    code_PreparacionRespuestaRepository ..|> code_IPreparacionRespuestaRepository : implements
    code_PreparacionRespuestaRepository --> code_IDapperCrudEngine : constructor
    code_PoliticaPreparacionRespuesta ..|> code_IPoliticaPreparacionRespuesta : implements
    code_CurrentUserService ..|> code_ICurrentUserService : implements
    code_SolicitaCorreoElectronicoRemitenteRepository ..|> code_ISolicitaCorreoElectronicoRemitenteRepository : implements
    code_SolicitaCorreoElectronicoRemitenteRepository --> code_IDbConnectionFactory : constructor
    code_SolicitaListaFirmasAutorizadasDocumentoRepository ..|> code_ISolicitaListaFirmasAutorizadasDocumentoRepository : implements
    code_SolicitaListaFirmasAutorizadasDocumentoRepository --> code_IDapperCrudEngine : constructor
    code_SolicitaListaTiposRespuestaRepository ..|> code_ISolicitaListaTiposRespuestaRepository : implements
    code_SolicitaListaTiposRespuestaRepository --> code_IDapperCrudEngine : constructor
    code_DapperCrudEngine ..|> code_IDapperCrudEngine : implements
    code_DapperCrudEngine --> code_IDbConnectionFactory : constructor
    code_DbConnectionFactoryImpl ..|> code_IDbConnectionFactory : implements
    code_PreparacionRespuestaService --> code_IWorkflowPreviewIdentityRepository : constructor
    code_PreparacionRespuestaService --> code_IWorkflowTaskPreviewRepository : constructor
```

## Trazabilidad de fuentes

- `DocuArchi.Api` / `Controllers/GestionCorrespondencia/GestionRespuesta/Core/Preparacion/PreparacionRespuestaController.cs`.
- `MiApp.Repository` / `Repositorio/DataAccess/DapperCrudEngine.cs`.
- `MiApp.Repository` / `Repositorio/DataAccess/DbConnectionFactory.cs`.
- `MiApp.Repository` / `Repositorio/GestionCorrespondencia/Firmas/SolicitaListaFirmasAutorizadasDocumentoRepository.cs`.
- `MiApp.Repository` / `Repositorio/GestionCorrespondencia/GestionRespuesta/Core/Preparacion/PreparacionRespuestaRepository.cs`.
- `MiApp.Repository` / `Repositorio/GestionCorrespondencia/PlantillaValidacion/SolicitaCorreoElectronicoRemitente/SolicitaCorreoElectronicoRemitenteRepository.cs`.
- `MiApp.Repository` / `Repositorio/GestionCorrespondencia/TiposRespuesta/SolicitaListaTiposRespuestaRepository.cs`.
- `MiApp.Services` / `Service/GestionCorrespondencia/GestionRespuesta/Core/Preparacion/PoliticaPreparacionRespuesta.cs`.
- `MiApp.Services` / `Service/GestionCorrespondencia/GestionRespuesta/Core/Preparacion/PreparacionRespuestaService.cs`.
- `MiApp.Services` / `Service/Seguridad/Autorizacion/CurrentClaim/CurrentUserService.cs`.

- `MiApp.Repository` / `Repositorio/Workflow/Terminar/WorkflowPreviewRepositories.cs` (interfaces de lectura).
