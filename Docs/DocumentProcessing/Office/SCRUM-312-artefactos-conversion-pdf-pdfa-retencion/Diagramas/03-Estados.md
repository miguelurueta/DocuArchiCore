# Estados

```mermaid
stateDiagram-v2
  [*] --> conversion_started
  conversion_started --> conversion_completed: PDF generado
  conversion_started --> pdfa_validated: PDF/A generado y validado
  conversion_started --> converter_unavailable: LibreOffice ausente
  conversion_started --> pdfa_unavailable: PDF/A sin validador
  conversion_started --> pdfa_validation_failed: PDF/A invalido
  conversion_started --> conversion_failed: error/timeout
  conversion_completed --> retention_applied
  pdfa_validated --> retention_applied
  converter_unavailable --> retention_applied
  pdfa_unavailable --> retention_applied
  pdfa_validation_failed --> retention_applied
  conversion_failed --> retention_applied
```
