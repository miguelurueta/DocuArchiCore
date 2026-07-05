# Clases

```mermaid
classDiagram
    class DocumentosAdjuntosRespuestaController
    class SolicitaDocumentosAdjuntosRespuestaRadicadoController
    class IServiceSolicitaDocumentosAdjuntosRespuestaRadicado
    class ServiceSolicitaDocumentosAdjuntosRespuestaRadicado
    class ISolicitaDocumentosAdjuntosRespuestaRadicadoRepository
    class SolicitaDocumentosAdjuntosRespuestaRadicadoRepository
    class DocumentoAdjuntoRespuestaRadicadoListDto
    class DocumentoAdjuntoRespuestaRadicadoItemDto

    DocumentosAdjuntosRespuestaController --> IServiceSolicitaDocumentosAdjuntosRespuestaRadicado
    SolicitaDocumentosAdjuntosRespuestaRadicadoController --> IServiceSolicitaDocumentosAdjuntosRespuestaRadicado
    IServiceSolicitaDocumentosAdjuntosRespuestaRadicado <|.. ServiceSolicitaDocumentosAdjuntosRespuestaRadicado
    ServiceSolicitaDocumentosAdjuntosRespuestaRadicado --> ISolicitaDocumentosAdjuntosRespuestaRadicadoRepository
    ISolicitaDocumentosAdjuntosRespuestaRadicadoRepository <|.. SolicitaDocumentosAdjuntosRespuestaRadicadoRepository
    DocumentoAdjuntoRespuestaRadicadoListDto o-- DocumentoAdjuntoRespuestaRadicadoItemDto
```
