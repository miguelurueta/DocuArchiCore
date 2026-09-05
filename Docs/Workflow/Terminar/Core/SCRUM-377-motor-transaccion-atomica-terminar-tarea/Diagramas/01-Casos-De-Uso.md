# Casos de uso

```mermaid
flowchart LR
  U[Usuario autenticado] --> P[Consultar preview SCRUM-376]
  U --> T[Terminar tarea Normal]
  T --> V[Servidor valida identidad, tarea, token y reglas]
  V --> G{G-01/G-04 y preparación disponibles}
  G -- no --> E[Respuesta segura 503 sin escritura]
  G -- sí --> A[Transacción atómica WF + DA]
  A --> R[Resultado canónico]
```
## Estrategias

```mermaid
flowchart LR
 U[Usuario autenticado] --> O[Orquestador atómico]
 O --> N[NormalConnector habilitada]
 O --> A[Automática diferida]
 O --> R[Reasignación diferida]
 O --> F[Final diferida]
 A --> X[Rechazo controlado]
 R --> X
 F --> X
```
