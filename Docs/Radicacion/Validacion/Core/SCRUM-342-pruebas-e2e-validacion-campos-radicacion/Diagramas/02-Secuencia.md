# Secuencia

```mermaid
sequenceDiagram
  participant E2E as Tools/e2e-agent
  participant DB as MySQL
  participant API as DocuArchi.Api
  participant S as AsignacionCamposService
  participant R as Repositories

  E2E->>DB: Descubrir script activo y registro fuente
  DB-->>E2E: IdScript, plantilla, campo fuente, campo destino
  E2E->>API: Login
  API-->>E2E: JWT
  E2E->>API: GET /api/PlantillaRadicado/listaPlantilla
  API-->>E2E: Metadata con destino dinamico
  E2E->>API: POST /validacion-dinamica/asignar-campos
  API->>S: AsignarCamposAsync(request, alias, requestId)
  S->>R: Resolver script, relaciones, fuente y detalle destino
  R-->>S: Datos reales
  S-->>API: AppResponses con campos destino
  API-->>E2E: HTTP 200 success=true
  E2E->>API: POST con IdScript invalido
  API-->>E2E: HTTP 400 funcional
```
