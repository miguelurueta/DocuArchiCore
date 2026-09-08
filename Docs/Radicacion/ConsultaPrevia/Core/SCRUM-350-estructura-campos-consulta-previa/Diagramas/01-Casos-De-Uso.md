# Casos De Uso

```mermaid
flowchart LR
  Usuario[Usuario autenticado] --> FE[Frontend React Radicacion]
  FE --> API[GET estructura Consulta Previa]
  API --> SVC[ConsultaPreviaRadicadoService]
  SVC --> REPO[ConsultaPreviaRadicadoEstructuraRepository]
  REPO --> DB[(Metadata plantilla/campos)]
  API --> FE
```
