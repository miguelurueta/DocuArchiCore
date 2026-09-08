# Casos De Uso

```mermaid
flowchart LR
  Agente[Agente IA] --> API[Consultar contexto historico]
  Usuario[Usuario autenticado] --> API
  API --> ReadModel[Read models preparados]
  API --> Fuentes[Trazabilidad de fuentes]
```
