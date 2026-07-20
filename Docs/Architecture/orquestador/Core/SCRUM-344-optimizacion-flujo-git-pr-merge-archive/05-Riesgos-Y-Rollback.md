# Riesgos y Rollback

## Riesgos

- `orchestrate:status` ahora consulta archive; si existen multiples archives para el mismo change, toma el mas reciente por nombre.
- El timing agrega salida nueva a `publish` y `archive`; scripts consumidores deben tolerar lineas adicionales.
- El timing de archive se emite antes del cleanup final para no recrear logs despues de removerlos.

## Rollback

Rollback directo:

```powershell
git revert <commit-scrum-344>
```

Validaciones post-rollback:

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\Tools\jira-open\test-opsxj-orchestrate-status.ps1
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\Tools\jira-open\test-opsxj-orchestrate-archive-flow.ps1
```

## Compatibilidad

No se modifica contrato publico de Jira, GitHub ni OpenSpec. Los cambios son internos al CLI PowerShell y a su salida operativa.
