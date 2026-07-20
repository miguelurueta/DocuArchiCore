# Riesgos Y Compatibilidad

## Compatibilidad

Los comandos existentes conservan sus parametros. Se agregan campos a JSON de `status`:

- `lifecycle`
- `archivePath`

La salida textual agrega `Lifecycle` y `Timing summary`.

## Riesgos

- Consumidores que parseen salida textual exacta pueden requerir ajuste.
- Si existen multiples archives del mismo change, se usa el mas reciente por nombre.
- Si un repo `traceability_only` recibe diff real antes de publish, ahora se promueve a PR; esto es deseado, pero cambia la interpretacion historica de `traceability_only`.

## Rollback

```powershell
git revert <commit-scrum-344>
```

Luego ejecutar:

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\Tools\jira-open\test-opsxj-orchestrate-status.ps1
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\Tools\jira-open\test-opsxj-orchestrate-archive-flow.ps1
```
