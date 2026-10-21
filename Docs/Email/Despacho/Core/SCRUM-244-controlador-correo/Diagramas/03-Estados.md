# Estados observables del despacho

Estados conceptuales del flujo, no un enum de C#. Fuente: ServicioDespachoCorreo.SolicitarEnvioAsync y ControladorCorreo.EnviarAsync (ver secuencia e inventario). El servicio conserva EN_COLA incluso después de publicar. Un replay puede devolver un estado distinto del inicial. Cancelar después del commit no revierte por sí mismo la persistencia.

Convención y alcance: [01-Resumen](../01-Resumen.md). Firmas y propiedades: [inventario](../07-Inventario-Tecnico.md).

```mermaid
flowchart TD
  code_Controller["ControladorCorreo [code]"]
  code_Service["ServicioDespachoCorreo [code]"]
  concept_Request["Solicitud recibida [concept]"]
  concept_Invalid["Rechazo 400 o 401 [concept]"]
  concept_Delegating["Servicio invocado [concept]"]
  concept_Persisted["Outbox EN_COLA persistido [concept]"]
  concept_Sending["Publicación aceptada; outbox EN_COLA [concept]"]
  concept_Recovery["503; persistido; requiere recuperación [concept]"]
  concept_Replay["Replay; conserva estado previo [concept]"]
  concept_Error["Error mapeado 400/409/500/503 [concept]"]
  concept_Cancelled["Cancelación propagada [concept]"]
code_Controller --> concept_Request
code_Controller --> code_Service
code_Service --> concept_Delegating
concept_Request -->|null, CRLF, claims| concept_Invalid
concept_Request -->|válida| concept_Delegating
concept_Delegating -->|idempotencia equivalente| concept_Replay
concept_Delegating -->|validación, catálogo, remitente o persistencia fallida| concept_Error
concept_Delegating -->|commit correcto| concept_Persisted
concept_Persisted -->|PublicarAsync sin excepción| concept_Sending
concept_Persisted -->|publicación falla| concept_Recovery
concept_Delegating -->|OperationCanceledException| concept_Cancelled
concept_Persisted -->|OperationCanceledException| concept_Cancelled
```

## Trazabilidad

| Símbolo del diagrama | Repositorio | Archivo relativo | Clase o interfaz |
|---|---|---|---|
| code_Controller | DocuArchi.Api | `Controllers/Email/Despacho/ControladorCorreo.cs` | `DocuArchi.Api.Controllers.Email.Despacho.ControladorCorreo` |
| code_Service | MiApp.Services | `Service/Email/ServicioDespachoCorreo.cs` | `MiApp.Services.Service.Email.ServicioDespachoCorreo` |
| concept_Request | No aplica | No aplica | concept: Solicitud recibida [concept] |
| concept_Invalid | No aplica | No aplica | concept: Rechazo 400 o 401 [concept] |
| concept_Delegating | No aplica | No aplica | concept: Servicio invocado [concept] |
| concept_Persisted | No aplica | No aplica | concept: Outbox EN_COLA persistido [concept] |
| concept_Sending | No aplica | No aplica | concept: Publicación aceptada; outbox EN_COLA [concept] |
| concept_Recovery | No aplica | No aplica | concept: 503; persistido; requiere recuperación [concept] |
| concept_Replay | No aplica | No aplica | concept: Replay; conserva estado previo [concept] |
| concept_Error | No aplica | No aplica | concept: Error mapeado 400/409/500/503 [concept] |
| concept_Cancelled | No aplica | No aplica | concept: Cancelación propagada [concept] |
