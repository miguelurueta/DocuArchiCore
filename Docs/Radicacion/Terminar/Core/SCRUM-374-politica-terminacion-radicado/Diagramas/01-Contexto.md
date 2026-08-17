# Contexto de componentes

```mermaid
flowchart LR
  UI[Frontend] --> API[API: política de terminación]
  API --> Gate{Feature flag}
  Gate -- apagada --> Error[503 AppResponses]
  Gate -- activa --> Service[Servicio Radicación]
  Service --> Owner[Relación de usuario]
  Service --> Repo[Repositorio DA de lectura]
  Service --> Port[Puerto Workflow]
  Port -. P00 .-> Unavailable[Adaptador sin capacidad]
  Service --> Policy[Política declarativa]
```
