# Estados De Calidad

```mermaid
stateDiagram-v2
    [*] --> Pendiente
    Pendiente --> ValidandoOpenSpec
    ValidandoOpenSpec --> EjecutandoBuild
    EjecutandoBuild --> EjecutandoFocales
    EjecutandoFocales --> RevisandoArquitectura
    RevisandoArquitectura --> Publicable: sin hallazgos bloqueantes
    RevisandoArquitectura --> Bloqueado: deuda o contrato roto
    Publicable --> Archivado
```
