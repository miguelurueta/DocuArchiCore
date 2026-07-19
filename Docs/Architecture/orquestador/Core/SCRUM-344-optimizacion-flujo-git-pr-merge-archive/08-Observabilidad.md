# Observabilidad

## requestId

No aplica request HTTP. El identificador operativo es `IssueKey`, por ejemplo `SCRUM-344`.

## fase

El timing summary registra fases:

- `preflightMs`
- `impactDetectionMs`
- `publicPrivateOpenMs`
- `publishMs`
- `publicPrivateCloseMs`
- `mergeMs`
- `cleanupPreMs`
- `archiveMs`
- `finalizeMs`
- `totalMs`

## error

Los errores siguen el patron existente de excepciones PowerShell y logs `Write-OpsxjLog`.

## log

El step estructurado es:

```text
timing_summary
```

En archive, el timing se emite antes del cleanup final para no recrear logs despues de removerlos.
