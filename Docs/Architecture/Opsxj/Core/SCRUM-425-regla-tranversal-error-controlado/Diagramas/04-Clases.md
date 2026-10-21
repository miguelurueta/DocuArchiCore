# Estructuras del revisor
Se representan funciones PowerShell y datos, no clases runtime nuevas.
```mermaid
flowchart TD
  Texto --> Normalizar[ConvertTo-ErrorReviewText]
  Normalizar --> Clasificar[Get-ApiErrorPromptScope]
  Clasificar --> Scope[PSCustomObject Scope]
  Scope --> Evaluar[Test-ApiErrorPromptRequirements]
  Evaluar --> Hallazgos[Lista de findings]
  Hallazgos --> Reporte[Write-PromptReviewReport]
```
