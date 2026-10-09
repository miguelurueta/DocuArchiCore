# Estados

Convención: `[CODE]` identifica respuestas/códigos implementados; `[EXTERNAL]` actores; `[CONCEPT]` decisiones.

```mermaid
stateDiagram-v2
  [*] --> NoAutenticado
  NoAutenticado --> Rechazado401: [EXTERNAL] middleware rechaza
  NoAutenticado --> ResolviendoContexto: JWT válido
  ResolviendoContexto --> Error400: [CODE] EXPEDIENTE_CAPABILITIES_CONTEXT_INVALID
  ResolviendoContexto --> ResolviendoScope: usuario y alias válidos
  ResolviendoScope --> Error403: [CODE] EXPEDIENTE_CAPABILITIES_SCOPE_UNRESOLVED
  ResolviendoScope --> Exito200: [CONCEPT] Capability projection
  ResolviendoScope --> Error500: [CODE] EXPEDIENTE_CAPABILITIES_UNEXPECTED_ERROR
  Exito200 --> [*]
  Rechazado401 --> [*]
  Error400 --> [*]
  Error403 --> [*]
  Error500 --> [*]
```

- CODE-TYPE: MiApp.Services.Service.GestorDocumental.Expedientes.ExpedienteCapabilitiesErrorResponseFactory

