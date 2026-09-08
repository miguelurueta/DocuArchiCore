# Casos de uso

```mermaid
flowchart LR
  User[Usuario autenticado] --> Consultar[Consultar política]
  Consultar --> Gate{Feature habilitada}
  Gate -- no --> Disabled[Respuesta deshabilitada]
  Gate -- sí --> Validate[Validar pertenencia]
  Validate --> Policy[Obtener política declarativa]
```
