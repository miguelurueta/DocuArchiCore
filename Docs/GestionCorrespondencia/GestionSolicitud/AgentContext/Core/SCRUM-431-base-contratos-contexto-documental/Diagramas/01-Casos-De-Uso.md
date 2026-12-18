# Casos de uso

Detalles, precondiciones y errores en 02-Modelo-De-Requerimientos.md.

```mermaid
flowchart TD
external_Consumidor["Cliente autenticado [external]"]
code_SolicitudDocumentalContextController["SolicitudDocumentalContextController [code]"]
concept_RA["UC-01 Radicación [concept]"]
concept_WF["UC-02 Workflow [concept]"]
concept_Resp["UC-03 Respuesta opcional [concept]"]
concept_ACL["UC-04 Cobertura autorizada [concept]"]
concept_Err["UC-05 Error seguro [concept]"]
external_Consumidor --> code_SolicitudDocumentalContextController
code_SolicitudDocumentalContextController --> concept_RA
code_SolicitudDocumentalContextController --> concept_WF
code_SolicitudDocumentalContextController --> concept_Resp
concept_RA --> concept_ACL
concept_WF --> concept_ACL
concept_Resp --> concept_ACL
code_SolicitudDocumentalContextController --> concept_Err
```
