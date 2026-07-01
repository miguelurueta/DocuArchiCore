# Estados

```mermaid
stateDiagram-v2
  [*] --> Solicitud
  Solicitud --> JobValidado: docproc/ocr job existe
  Solicitud --> ErrorValidacion: ids o alias invalidos
  JobValidado --> TextoCanonico: plain_text existe
  JobValidado --> Chunks: lectura paginada
  TextoCanonico --> TextoRetornado: archivo leido
  TextoCanonico --> ErrorStorage: path invalido o archivo faltante
  Chunks --> PaginaRetornada
  Chunks --> ReconstruccionFallback
  ReconstruccionFallback --> TextoRetornado: secuencia completa
  ReconstruccionFallback --> ErrorChunks: indice o chars con huecos
```

