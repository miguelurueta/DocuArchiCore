# Casos de Uso

```mermaid
flowchart LR
    U[Usuario almacena documento] --> API[API almacenamiento existente]
    API --> SE[StorageEngine]
    SE --> P[Politica paginas por carpeta]
    P --> A[Reservar identidad]
    P --> W[Emitir warning si carpeta cercana al limite]
    P --> B[Bloquear si supera carpeta maxima]
```
