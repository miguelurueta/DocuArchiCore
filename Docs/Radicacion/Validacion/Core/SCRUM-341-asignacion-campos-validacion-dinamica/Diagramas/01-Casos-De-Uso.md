```mermaid
flowchart LR
  U[Usuario Radicacion] --> F[Formulario React]
  F --> M[listaPlantilla metadata]
  F --> A[POST asignar-campos]
  A --> S[Service validacion dinamica]
  S --> R[Repositorios Radicacion]
  R --> DB[(MySQL)]
  S --> F
```
