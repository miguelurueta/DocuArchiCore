# Estados

```mermaid
stateDiagram-v2
  [*] --> Activa
  Activa --> Preview: respuesta completa
  Preview --> Activa: token expira/cambia fingerprint
  Preview --> Confirmando: POST válido
  Confirmando --> Terminada: commit Workflow + Radicación
  Confirmando --> Activa: rollback
  Terminada --> Terminada: replay idempotente
```
