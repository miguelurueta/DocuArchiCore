# Estados

```mermaid
stateDiagram-v2
  [*] --> Validando
  Validando --> Resolviendo: request válido
  Validando --> Error400: inválido
  Resolviendo --> ContextoListo: único candidato/campo
  Resolviendo --> NoEncontrado: cero candidatos
  Resolviendo --> Conflicto: ambiguo o mismatch
  Resolviendo --> ErrorConfiguracion: campo inválido
  ContextoListo --> ConsultandoDocumentos
  ConsultandoDocumentos --> ListaConDatos: Rows > 0
  ConsultandoDocumentos --> ListaVacia: Rows = 0
  ListaConDatos --> [*]
```
