# Secuencia

```mermaid
sequenceDiagram
  participant O as Operador
  participant X as OPSXJ
  participant D as design.md
  participant S as Estado JSON
  participant M as sync.md
  O->>X: orchestrate:new
  X->>D: leer PR Plan/plantilla
  X->>S: validar o crear atómicamente
  X->>M: proyectar vista compatible
  X-->>O: PR y grafo trazable
```
