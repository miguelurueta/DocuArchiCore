# Secuencia

```mermaid
sequenceDiagram
  participant O as Operador
  participant P as OPSXJ Publish
  participant S as Estado
  participant G as GitHub
  O->>P: -Resume
  P->>S: leer y validar
  P->>G: PR + merge + checks
  G-->>P: snapshot remoto
  P->>S: persistir transición atómica
  P->>S: proyectar sync.md
  P-->>O: JSON + siguiente acción
```
