# Secuencia

```mermaid
sequenceDiagram
  participant F as Frontend
  participant A as API Almacenamiento
  participant U as AlmacenarDocumentoUseCase
  participant P as CabinetIndexProvider
  participant V as ValidationPipeline

  F->>A: POST almacenamiento sin Expediente
  A->>U: Command con Trd y CabinetIndexSeed
  U->>P: ResolveAsync
  P-->>U: ResolvedExpediente con IdExpediente
  U->>U: Completar IdClaseDocumento desde Trd si falta
  U->>V: Validar command efectivo
  V-->>U: OK sin EXP_CLASE_REQUIRED
```
