# Casos De Uso

```mermaid
flowchart LR
  Usuario[Usuario radicacion] --> UI[src/modules/radicacion]
  UI --> API[GET estado-activo]
  API --> Service[Service estado activo]
  Service --> Repo[Repository QueryOptions]
  Repo --> DB[(ra_rad_estados_modulo_radicacion)]
  Service --> UIResult{Tiene activo?}
  UIResult -->|Si| Docs[Panel Documentos]
  UIResult -->|No| Resumen[Formulario limpio]
```
