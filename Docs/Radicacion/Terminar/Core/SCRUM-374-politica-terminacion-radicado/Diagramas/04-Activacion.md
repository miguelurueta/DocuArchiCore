# Activación y rollback

```mermaid
stateDiagram-v2
  [*] --> Deshabilitada
  Deshabilitada: flag=false / sólo 503
  Deshabilitada --> Validacion: Prompts 01–03 integrados
  Validacion --> Piloto: pruebas integradas aprobadas
  Piloto --> Habilitada: evidencia operacional
  Habilitada --> Deshabilitada: rollback flag=false
  Piloto --> Deshabilitada: error o regresión
```
