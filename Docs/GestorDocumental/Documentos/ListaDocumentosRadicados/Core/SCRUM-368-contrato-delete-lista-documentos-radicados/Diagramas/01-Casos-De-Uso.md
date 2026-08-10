# Casos de uso

```mermaid
flowchart LR
  F[Frontend] -->|POST query + SourceModule| Q[ListaDocumentosRadicados]
  Q -->|Fila con metadata| F
  F -->|DELETE con IdAlmacen, Gabinete y SourceModule| D[EliminarDocumento]
  D -->|Autoriza y aplica reglas| R[Resultado]
```
