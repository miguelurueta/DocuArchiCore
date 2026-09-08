# Casos De Uso

```mermaid
flowchart LR
    Usuario[Usuario autenticado] --> API[Consultar contexto historico]
    Agente[Agente IA] --> API
    API --> ReadModel[Read model historico]
    API --> Respuesta[Contexto trazable]
```
