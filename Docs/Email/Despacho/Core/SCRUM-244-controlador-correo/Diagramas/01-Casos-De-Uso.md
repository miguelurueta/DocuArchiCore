# Casos de uso implementados

Los cinco casos son variantes del único endpoint POST /api/correo/enviar; no son APIs adicionales. Detalle de actores, precondiciones, alternativas y resultados en [02-Modelo-De-Requerimientos](../02-Modelo-De-Requerimientos.md).

Convención y alcance: [01-Resumen](../01-Resumen.md). Firmas y propiedades: [inventario](../07-Inventario-Tecnico.md).

```mermaid
flowchart TD
  external_Client["Cliente HTTP autenticado [external]"]
  code_Controller["ControladorCorreo [code]"]
  code_Service["IServiceDespachoCorreo [code]"]
  concept_Dispatch["UC-01 Solicitar despacho [concept]"]
  concept_Replay["UC-02 Repetir solicitud equivalente [concept]"]
  concept_Reject["UC-03 Rechazar solicitud [concept]"]
  concept_Failure["UC-04 Informar fallo persistido o técnico [concept]"]
  concept_Cancel["UC-05 Propagar cancelación [concept]"]
external_Client --> code_Controller
code_Controller --> code_Service
code_Controller --> concept_Dispatch
code_Controller --> concept_Replay
code_Controller --> concept_Reject
code_Controller --> concept_Failure
code_Controller --> concept_Cancel
```

## Trazabilidad

| Símbolo del diagrama | Repositorio | Archivo relativo | Clase o interfaz |
|---|---|---|---|
| external_Client | No aplica | No aplica | external: Cliente HTTP autenticado [external] |
| code_Controller | DocuArchi.Api | `Controllers/Email/Despacho/ControladorCorreo.cs` | `DocuArchi.Api.Controllers.Email.Despacho.ControladorCorreo` |
| code_Service | MiApp.Services | `Service/Email/IServiceDespachoCorreo.cs` | `MiApp.Services.Service.Email.IServiceDespachoCorreo` |
| concept_Dispatch | No aplica | No aplica | concept: UC-01 Solicitar despacho [concept] |
| concept_Replay | No aplica | No aplica | concept: UC-02 Repetir solicitud equivalente [concept] |
| concept_Reject | No aplica | No aplica | concept: UC-03 Rechazar solicitud [concept] |
| concept_Failure | No aplica | No aplica | concept: UC-04 Informar fallo persistido o técnico [concept] |
| concept_Cancel | No aplica | No aplica | concept: UC-05 Propagar cancelación [concept] |
