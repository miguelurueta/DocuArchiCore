# Secuencia

Convención: `[CODE]` representa clases/métodos reales; `[EXTERNAL]` representa actores externos; `[CONCEPT]` representa condiciones del dominio.

```mermaid
sequenceDiagram
  actor FE as [EXTERNAL] Frontend
  participant MW as [EXTERNAL] JWT bearer middleware
  participant C as [CODE] CapacidadesExpedientesController
  participant S as [CODE] ExpedienteService
  participant U as [CODE] ICurrentUserService
  participant P as [CODE] IInstrumentoArchivisticoScopePolicy

  FE->>MW: GET /api/gestion-expedientes/capabilities
  alt token ausente o inválido
    MW-->>FE: HTTP 401
  else token válido
    MW->>C: Get(CancellationToken)
    C->>S: CapabilitiesAsync(string requestId, CancellationToken)
    S->>U: ResolveUsuarioIdOrThrow()
    U-->>S: int
    S->>U: ResolveAliasOrThrow()
    U-->>S: string
    alt contexto inválido
      S-->>C: error CONTEXT_INVALID
      C-->>FE: HTTP 400
    else contexto válido
      S->>U: HasPermission(string permission)
      U-->>S: bool
      S->>P: ResolveAsync(string alias)
      alt scope no resoluble
        P-->>S: SecurityException o UnauthorizedAccessException
        S-->>C: error SCOPE_UNRESOLVED
        C-->>FE: HTTP 403
      else scope resuelto
        P-->>S: Task de InstrumentoArchivisticoScope
        S-->>C: AppResponses de ExpedienteCapabilitiesDto
        C-->>FE: HTTP 200
      end
    end
  end
```

- CODE-REF: DocuArchi.Api.Controllers.GestorDocumental.Expedientes.CapacidadesExpedientesController.Get(System.Threading.CancellationToken) : System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.GestorDocumental.Expedientes.ExpedienteCapabilitiesDto>>>
- CODE-REF: MiApp.Services.Service.GestorDocumental.Expedientes.IExpedienteService.CapabilitiesAsync(System.String,System.Threading.CancellationToken) : System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.GestorDocumental.Expedientes.ExpedienteCapabilitiesDto>>
- CODE-REF: MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim.ICurrentUserService.ResolveUsuarioIdOrThrow() : System.Int32
- CODE-REF: MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim.ICurrentUserService.ResolveAliasOrThrow() : System.String
- CODE-REF: MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim.ICurrentUserService.HasPermission(System.String) : System.Boolean
- CODE-REF: MiApp.Services.Service.GestorDocumental.InstrumentosArchivisticos.IInstrumentoArchivisticoScopePolicy.ResolveAsync(System.String) : System.Threading.Tasks.Task<MiApp.Services.Service.GestorDocumental.InstrumentosArchivisticos.InstrumentoArchivisticoScope>
