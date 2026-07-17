# Secuencia

```mermaid
sequenceDiagram
    participant FE as Frontend
    participant API as DocuArchi.Api
    participant Plantilla as PlantillaRadicacionL
    participant Policy as RadicacionCampoFijoPolicyService
    participant Valida as ValidaDimensionCamposService
    participant Repo as Repository existente

    FE->>API: Solicita estructura radicacion
    API->>Plantilla: Construir campos
    Plantilla->>Policy: ResolverMaxLengthOrDefault(Asunto/Anexos_Cor)
    Policy-->>Plantilla: MaxLength funcional
    Plantilla-->>FE: Campos con max_leng_campo
    FE->>API: Registrar radicacion
    API->>Valida: Validar dimensiones
    Valida->>Repo: Solicitar longitudes fisicas/detalle
    Repo-->>Valida: Longitudes
    Valida->>Policy: Resolver canonico y longitud funcional
    Policy-->>Valida: Politica efectiva
    Valida-->>API: OK o Validacion fallida
```
