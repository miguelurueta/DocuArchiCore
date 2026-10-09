# Casos de uso

Convención: `[CODE]` es un símbolo resoluble en código; `[EXTERNAL]` es un actor o sistema externo; `[CONCEPT]` es una regla conceptual y no se resuelve contra assemblies.

```mermaid
flowchart LR
  FE["[EXTERNAL] Frontend"]
  JWT["[EXTERNAL] JWT bearer middleware"]
  CU["[CONCEPT] Capability projection"]
  CTRL["[CODE] CapacidadesExpedientesController"]
  SVC["[CODE] IExpedienteService"]
  SCOPE["[CODE] IInstrumentoArchivisticoScopePolicy"]

  FE -->|"GET /api/gestion-expedientes/capabilities"| JWT
  JWT -->|"autenticado"| CTRL
  JWT -->|"sin autenticación: 401"| FE
  CTRL --> SVC
  SVC --> CU
  SVC --> SCOPE
  CU -->|"AppResponses de capacidades"| FE
```

- CODE-TYPE: DocuArchi.Api.Controllers.GestorDocumental.Expedientes.CapacidadesExpedientesController
- CODE-TYPE: MiApp.Services.Service.GestorDocumental.Expedientes.IExpedienteService
- CODE-TYPE: MiApp.Services.Service.GestorDocumental.InstrumentosArchivisticos.IInstrumentoArchivisticoScopePolicy

