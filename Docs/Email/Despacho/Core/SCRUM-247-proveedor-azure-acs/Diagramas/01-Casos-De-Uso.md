# Casos De Uso

```mermaid
flowchart TD
external_worker["Worker existente [external]"]
code_provider["AzureCommunicationServicesEmailProvider [code]"]
code_health["AzureCommunicationHealthCheck [code]"]
concept_prepared["Preparar mensaje normal [concept]"]
concept_passive["Evaluar opciones locales [concept]"]
external_worker --> code_provider
code_provider --> concept_prepared
external_worker --> code_health
code_health --> concept_passive
```

Trazabilidad: nodos y firmas en `../diagram-contract.json`; rutas en el inventario.
