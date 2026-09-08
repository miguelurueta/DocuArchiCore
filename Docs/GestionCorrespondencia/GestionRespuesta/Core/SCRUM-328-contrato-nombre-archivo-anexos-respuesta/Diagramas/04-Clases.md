# Diagrama de clases

```mermaid
classDiagram
    class SolicitaDocumentosAdjuntosRespuestaRadicadoController {
      +Get(long idRespuestaRadicado)
    }
    class IServiceSolicitaDocumentosAdjuntosRespuestaRadicado {
      +SolicitaDocumentosAdjuntosRespuestaRadicadoAsync(long, string)
    }
    class ISolicitaDocumentosAdjuntosRespuestaRadicadoRepository {
      +SolicitaDocumentosAdjuntosRespuestaRadicadoAsync(long, string)
    }
    class DocumentoAdjuntoRespuestaRadicadoDto {
      +long IdAnexoRespuesta
      +long IdRespuestaRadicado
      +long IdImagen
      +string Gabinete
      +string NombreArchivo
      +string TipoAdjunto
    }

    SolicitaDocumentosAdjuntosRespuestaRadicadoController --> IServiceSolicitaDocumentosAdjuntosRespuestaRadicado
    IServiceSolicitaDocumentosAdjuntosRespuestaRadicado --> ISolicitaDocumentosAdjuntosRespuestaRadicadoRepository
    ISolicitaDocumentosAdjuntosRespuestaRadicadoRepository --> DocumentoAdjuntoRespuestaRadicadoDto
```

