# Flujo técnico completo dentro del alcance

El controlador no usa SQL ni publica mensajes. El servicio coordina validación, catálogos, remitente institucional, idempotencia y persistencia antes de publicar. El detalle de firmas y alternativas está en 02-Secuencia; no hay validación remota de existencia de buzón en main. No incluye almacenamiento de adjuntos, entrega al proveedor, webhooks ni DLQ.

Convención y alcance: [01-Resumen](../01-Resumen.md). Firmas y propiedades: [inventario](../07-Inventario-Tecnico.md).

```mermaid
flowchart TD
  external_Http["ASP.NET autenticación y límite 512000 bytes [external]"]
  code_Controller["ControladorCorreo [code]"]
  code_Service["ServicioDespachoCorreo [code]"]
  code_Repository["RepositorioCorreo [code]"]
  code_Queue["ServicioColaCorreo [code]"]
  code_Bus["IMessageBus [code]"]
  concept_Claims["Validar defaulalias y emp [concept]"]
  concept_Input["Límites; contenido; destinatarios normalizados y deduplicados [concept]"]
  concept_Existence["Validación de formato y deduplicación; parcial según opciones [concept]"]
  concept_Catalogs["Proceso activo; radicado y entidad; proveedor y tipo activos [concept]"]
  concept_Sender["Remitente único activo de emp; FromEmail selector; FromName desde configuración [concept]"]
  concept_Idempotency["Clave suministrada o generada; replay o conflicto [concept]"]
  concept_Persist["Transacción outbox + reserva + estado EN_COLA [concept]"]
  concept_Publish["Publicar sin cambiar EN_COLA; no entrega final [concept]"]
  concept_Result["HTTP según MapStatus; RequestId; xRequestId [concept]"]
  concept_Errors["Errores tempranos; dependencia; cancelación; excepción [concept]"]
external_Http --> code_Controller
code_Controller -->|request presente y sin CRLF| concept_Claims
concept_Claims -->|claims válidos| code_Service
code_Service --> concept_Input
concept_Input --> concept_Existence
concept_Existence --> concept_Catalogs
concept_Catalogs --> concept_Sender
concept_Sender --> concept_Idempotency
concept_Idempotency -->|nuevo| concept_Persist
concept_Idempotency -->|equivalente o conflicto| concept_Result
concept_Catalogs --> code_Repository
concept_Sender --> code_Repository
concept_Persist --> code_Repository
concept_Persist -->|confirmado| code_Queue
code_Queue --> code_Bus
code_Bus --> concept_Publish
concept_Publish --> concept_Result
code_Controller -->|rechazo o excepción| concept_Errors
code_Service -->|rechazo o excepción| concept_Errors
concept_Errors --> concept_Result
```

## Trazabilidad

| Símbolo del diagrama | Repositorio | Archivo relativo | Clase o interfaz |
|---|---|---|---|
| external_Http | No aplica | No aplica | external: ASP.NET autenticación y límite 512000 bytes [external] |
| code_Controller | DocuArchi.Api | `Controllers/Email/Despacho/ControladorCorreo.cs` | `DocuArchi.Api.Controllers.Email.Despacho.ControladorCorreo` |
| code_Service | MiApp.Services | `Service/Email/ServicioDespachoCorreo.cs` | `MiApp.Services.Service.Email.ServicioDespachoCorreo` |
| code_Repository | MiApp.Repository | `Repositorio/Email/RepositorioCorreo.cs` | `MiApp.Repository.Repositorio.Email.RepositorioCorreo` |
| code_Queue | MiApp.Services | `Service/Email/Queue/ServicioColaCorreo.cs` | `MiApp.Services.Service.Email.Queue.ServicioColaCorreo` |
| code_Bus | MiApp.Services | `Service/Email/Queue/IMessageBus.cs` | `MiApp.Services.Service.Email.Queue.IMessageBus` |
| concept_Claims | No aplica | No aplica | concept: Validar defaulalias y emp [concept] |
| concept_Input | No aplica | No aplica | concept: Límites; contenido; destinatarios normalizados y deduplicados [concept] |
| concept_Existence | No aplica | No aplica | concept: Validación de formato y deduplicación; parcial según opciones [concept] |
| concept_Catalogs | No aplica | No aplica | concept: Proceso activo; radicado y entidad; proveedor y tipo activos [concept] |
| concept_Sender | No aplica | No aplica | concept: Remitente único activo de emp; FromEmail selector; FromName desde configuración [concept] |
| concept_Idempotency | No aplica | No aplica | concept: Clave suministrada o generada; replay o conflicto [concept] |
| concept_Persist | No aplica | No aplica | concept: Transacción outbox + reserva + estado EN_COLA [concept] |
| concept_Publish | No aplica | No aplica | concept: Publicar sin cambiar EN_COLA; no entrega final [concept] |
| concept_Result | No aplica | No aplica | concept: HTTP según MapStatus; RequestId; xRequestId [concept] |
| concept_Errors | No aplica | No aplica | concept: Errores tempranos; dependencia; cancelación; excepción [concept] |
