# Clases

```mermaid
classDiagram
    class RotuloRadicacionController {
      +ObtenerPdf(long idEstadoRadicado)
    }
    class RotuloRadicacionService {
      +ObtenerPdf(long idEstadoRadicado, int usuarioId, string alias)
    }
    class RotuloRadicacionRepository {
      +SolicitaDatosRotulo(long idEstadoRadicado, int idUsuarioRadicador, string alias)
    }
    class RotuloRadicacionPdfGenerator {
      +Generar(RotuloRadicacionData data)
    }
    class RotuloRadicacionData {
      +long IdEstadoRadicado
      +int IdPlantilla
      +string ConsecutivoRadicado
      +List Campos
    }

    RotuloRadicacionController --> RotuloRadicacionService
    RotuloRadicacionService --> RotuloRadicacionRepository
    RotuloRadicacionService --> RotuloRadicacionPdfGenerator
    RotuloRadicacionRepository --> RotuloRadicacionData
    RotuloRadicacionPdfGenerator --> RotuloRadicacionData
```

