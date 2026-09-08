# Casos De Uso

```mermaid
flowchart LR
  Usuario[Usuario gestion documental]
  UI[Frontend pendientes]
  API[API Radicacion Pendientes]
  WF[Workflow documental]
  DB[(ra_rad_estados_modulo_radicacion)]

  Usuario --> UI
  UI -->|POST tomar| API
  API -->|valida activo/estado| DB
  API -->|obtiene o crea tarea| WF
  API -->|actualiza 1 a 0| DB
  API -->|contexto documentos| UI
```
