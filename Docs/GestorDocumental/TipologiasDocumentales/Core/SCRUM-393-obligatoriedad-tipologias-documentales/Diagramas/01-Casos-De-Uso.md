# Casos de uso
```mermaid
flowchart LR
  UI[Frontend nuevo] -->|GET versionContrato=2| API[Tipologias API]
  Legacy[Consumidor legado] -->|GET sin version| API
  API --> C1[Resolver contexto]
  API --> C2[Consultar politica]
  API --> C3[Listar reglas]
  Admin[Administrador] --> DB[(Configuracion legacy)]
  DB --> C2
  DB --> C3
```
