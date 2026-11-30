# Caso de uso — PUT /api/document-processing/storage/policy

Actor: Administrador con permiso vigente. Capacidad: Guardar política con CAS y auditoría atómica. Guardar política conserva la pausa anterior. La revisión se comprueba antes de validar y otra vez en SaveAsync. Conflicto no genera una auditoría ganadora. El modo base nunca inherit.

[Contrato de integración](../../02-PUT-Politica.md) · [Índice local](README.md).

```mermaid
flowchart LR
  external_Actor["Administrador con permiso vigente [external]"]
  concept_Capacidad["Guardar política con CAS y auditoría atómica [concept]"]
  code_Api["StorageProcessingController [code]"]
  concept_Resultado["200 politica confirmada y nueva revision [concept]"]
  concept_Limite["Permiso admin no concede texto [concept]"]
  external_Actor --> concept_Capacidad
  concept_Capacidad --> code_Api
  code_Api --> concept_Resultado
  concept_Capacidad --> concept_Limite
```

Precondiciones, alternativas, errores y postcondiciones se desarrollan en el contrato individual y UC-01. Este gráfico describe capacidad/actores; no sustituye autorización en código. Caso histórico asociado: E2E-02.
