# Clases

```mermaid
classDiagram
    class TerceroCampoFormularioDto {
      string NombreCampo
      string AliasCampo
      string TipoCampo
      int? MaxLength
      bool ValidaCapitalText
      object Valor
    }
    class CAMPOS_PLANTILLA_VALIDACION_PQR {
      string Nombre_Campo
      string Tipo_Campo
      int valida_capital_text
      int Visible_Campo
    }
    class TercerosPlantillaValidacionService {
      MapCampo()
      ResolveMaxLength()
    }
    TercerosPlantillaValidacionService --> CAMPOS_PLANTILLA_VALIDACION_PQR
    TercerosPlantillaValidacionService --> TerceroCampoFormularioDto
```
