# Clases

```mermaid
classDiagram
    class SolicitaEstructuraConfiguracionUploadController {
      +Get(string? nameProceso)
    }
    class IServiceSolicitaEstructuraConfiguracionUpload {
      +SolicitaEstructuraConfiguracionUploadNameProcesoAsync(string, string, string?)
    }
    class ServiceSolicitaEstructuraConfiguracionUpload
    class ISolicitaEstructuraConfiguracionUploadNameProcesoRepository {
      +SolicitaEstructuraConfiguracionUploadNameProcesoAsync(string, string)
    }
    class SolicitaEstructuraConfiguracionUploadNameProcesoRepository
    class ConfiguracionUploadResponseDto {
      +int? IdConfigUploadGestion
      +string? ExtensionUpload
      +long? LengUpload
      +string? NameProceso
      +int? EstadoProceso
    }
    class RaConfiguracionUploadModel

    SolicitaEstructuraConfiguracionUploadController --> IServiceSolicitaEstructuraConfiguracionUpload
    ServiceSolicitaEstructuraConfiguracionUpload ..|> IServiceSolicitaEstructuraConfiguracionUpload
    ServiceSolicitaEstructuraConfiguracionUpload --> ISolicitaEstructuraConfiguracionUploadNameProcesoRepository
    SolicitaEstructuraConfiguracionUploadNameProcesoRepository ..|> ISolicitaEstructuraConfiguracionUploadNameProcesoRepository
    ServiceSolicitaEstructuraConfiguracionUpload --> ConfiguracionUploadResponseDto
    SolicitaEstructuraConfiguracionUploadNameProcesoRepository --> RaConfiguracionUploadModel
```
