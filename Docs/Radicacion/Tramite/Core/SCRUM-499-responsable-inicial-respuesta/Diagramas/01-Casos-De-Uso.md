# Caso de uso del alta

```mermaid
flowchart LR
  external_alta["Servicio de Radicacion existente [external]"]
  code_builder["RegistroSolicitudRespuestaBuilder [code]"]
  concept_resultado["Responsable B y propietario B [concept]"]
  external_alta --> code_builder
  code_builder --> concept_resultado
```
