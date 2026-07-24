# Clases

```mermaid
classDiagram
    class TerceroFormularioResponseDto {
        List~TerceroCampoFormularioDto~ Campos
        TerceroUbicacionMetadataDto Ubicacion
    }
    class TerceroUbicacionMetadataDto {
        bool Habilitada
        List~string~ CamposRequeridos
        List~TerceroCampoSeleccionDto~ Campos
    }
    class TerceroCampoSeleccionDto {
        string NombreCampoLegacy
        string NombreCanonico
        string Etiqueta
        List~TerceroCampoOpcionDto~ Opciones
    }
    class TercerosPlantillaUbicacionService
    class TercerosPlantillaUbicacionRepository

    TerceroFormularioResponseDto --> TerceroUbicacionMetadataDto
    TerceroUbicacionMetadataDto --> TerceroCampoSeleccionDto
    TercerosPlantillaUbicacionService --> TercerosPlantillaUbicacionRepository
```
