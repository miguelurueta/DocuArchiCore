# Secuencia
```mermaid
sequenceDiagram
  participant CLI
  participant Scope as Get-ApiErrorPromptScope
  participant Reglas as Test-ApiErrorPromptRequirements
  participant Reporte
  CLI->>Scope: Texto local
  Scope-->>CLI: Alcance y normalización
  CLI->>Reglas: Scope
  Reglas-->>CLI: Hallazgos
  CLI->>Reporte: Históricos y nuevos
  Reporte-->>CLI: JSON, consola, exit 0/1/2
```
