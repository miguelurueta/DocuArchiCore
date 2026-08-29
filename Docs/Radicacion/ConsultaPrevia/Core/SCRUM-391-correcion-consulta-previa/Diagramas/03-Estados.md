# Estados

```mermaid
stateDiagram-v2
  [*] --> PreviewBase
  PreviewBase --> ReferenciaValida: par permitido y ID válido
  PreviewBase --> SinReferencia: campo normal o precondición inválida
  ReferenciaValida --> RespuestaPreview
  SinReferencia --> RespuestaPreview
  RespuestaPreview --> [*]
```
