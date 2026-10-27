# Casos de uso propuestos
```mermaid
flowchart LR
  Cliente[Cliente anterior] --> API[Consulta historica]
  Tool[Consumidor comun] --> API
  API --> Legacy[Contrato existente]
  API --> Adapter[Adaptador habilitado]
  Adapter --> Envelope[Envelope y referencias]
  Validador[Validador futuro] --> Resolver[Resolver exacto y autorizado]
  Resolver --> Evidencia[Referencias por consulta]
```
