# Casos de uso previstos

Diseño pendiente de implementación y pruebas.

```mermaid
flowchart LR
  H[Host existente] --> C[Reclamar intención elegible]
  C --> P[Reevaluar política]
  P --> D[Despachar cada archivo asíncronamente]
  D --> R[Agregar referencias y completitud]
  A[Administrador autorizado] --> B[Ejecutor interno de backfill]
  B --> C
  Q[Consumidor autenticado] --> J[GET de job existente]
  R --> J
```
