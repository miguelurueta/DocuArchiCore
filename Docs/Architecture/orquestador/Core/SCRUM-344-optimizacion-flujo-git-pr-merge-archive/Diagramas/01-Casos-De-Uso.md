# Casos De Uso

```mermaid
flowchart LR
    A[Agente Codex] --> B[Consultar status]
    A --> C[Publicar cambios]
    A --> D[Archivar cambio]
    B --> E[OpenSpec active]
    B --> F[OpenSpec archive]
    C --> G[GitHub PR]
    C --> H[Ventana public/private]
    D --> I[Jira Done]
    D --> J[Cleanup final]
```
