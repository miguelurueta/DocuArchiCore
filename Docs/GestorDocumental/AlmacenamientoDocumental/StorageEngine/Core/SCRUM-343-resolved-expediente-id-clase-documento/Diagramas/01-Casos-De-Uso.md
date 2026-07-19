# Casos De Uso

```mermaid
flowchart TD
  A[Gestion Respuesta adjunta anexo] --> B[Upload temporal]
  B --> C[POST almacenamiento]
  C --> D[CabinetIndex RADICACION]
  D --> E[Resolver IdExpediente]
  E --> F{IdClaseDocumento resuelto?}
  F -- si --> G[Aplicar expediente]
  F -- no --> H[Tomar StorageTrd.IdTipoDocumento]
  H --> G
  G --> I[Validacion Storage]
  I --> J[Persistencia]
```
