# Casos de uso WF/RA

Los seis casos se detallan con firmas y límites de evidencia en [28](../28-Casos-De-Uso-Y-Revision-HTTP.md). Las ramas son posibilidades del contrato, no resultados reales implícitos.

```mermaid
flowchart TD
    external_actor["Usuario autenticado WF o RA [external]"]
    code_http["ActualizarTipologiaWorkflowRadicacionController [code]"]
    concept_seleccion["UC-01 Selección positiva [concept]"]
    concept_retirada["UC-02 Retirada y misma asignación [concept]"]
    concept_rechazo["UC-03 Rechazo acreditado [concept]"]
    concept_coordinacion["UC-04 Consistencia SQL y XML [concept]"]
    concept_reinicio["UC-05 Recuperación [concept]"]
    concept_sesion["UC-06 Permisos de sesión [concept]"]
    external_actor --> code_http
    code_http --> concept_seleccion
    code_http --> concept_retirada
    code_http --> concept_rechazo
    concept_seleccion --> concept_coordinacion
    concept_coordinacion --> concept_reinicio
    concept_sesion --> external_actor
```
