# Clases

```mermaid
classDiagram
    class TercerosPlantillaValidacionController {
        +Crear(TerceroGuardarRequestDto)
        +Actualizar(int, TerceroActualizarRequestDto)
    }

    class TercerosPlantillaValidacionService {
        +CrearAsync(TerceroGuardarRequestDto, string, string, int)
        +ActualizarAsync(int, TerceroActualizarRequestDto, string, string, int)
        -ValidateCamposGuardar(...)
    }

    class CamposPlantillaValidacionR {
        +SolicitaValores(...)
    }

    class TercerosPlantillaValidacionRepository {
        +CrearRegistroAsync(...)
        +ActualizarRegistroAsync(...)
    }

    class CAMPOS_PLANTILLA_VALIDACION_PQR {
        +Nombre_Campo
        +Visible_Campo
        +Obligatorio_Campo
        +IDENTI_CAMPO
    }

    TercerosPlantillaValidacionController --> TercerosPlantillaValidacionService
    TercerosPlantillaValidacionService --> CamposPlantillaValidacionR
    TercerosPlantillaValidacionService --> TercerosPlantillaValidacionRepository
    CamposPlantillaValidacionR --> CAMPOS_PLANTILLA_VALIDACION_PQR
```
