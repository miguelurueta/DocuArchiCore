# Funciones relevantes

## `validation-gate.ps1`

- **Ruta**: `Tools/jira-open/validation-gate.ps1`.
- **Firma**: `validation-gate.ps1 -PlanPath <ruta> -AttestationPath <ruta> -RemoteRunStatus <estado> -RemoteRunConclusion <resultado> -Output json`.
- **Responsabilidad**: autorizar sólo una atestación schema 2 compatible.
- **Parametros**: plan serializado, atestación remota y estado/conclusión del run.
- **Retorno**: JSON con `status`, `failureCode`, `nextAction` y la unidad validada.
- **Errores**: no lanza una aprobación implícita; devuelve códigos `OPSXJ_GATE_*` bloqueantes.
- **Dependencias**: `multirepo-contracts.ps1`, PowerShell y los artefactos del workflow.
- **Observabilidad**: el workflow publica código y acción en el resumen de GitHub Actions.
- **Pruebas**: `test-validation-gate.ps1` cubre coincidencia, ausencia, incompatibilidades y ejecución con `pwsh` cuando está disponible.

## Detector de manifest

- **Ruta**: `.github/workflows/multirepo-backend-build.yml`.
- **Firma**: job `detect-plan` de GitHub Actions.
- **Responsabilidad**: distinguir el manifest de un cambio activo del manifest que forma parte de un archive real.
- **Parametros**: SHAs del evento y la lista completa de archivos cambiados.
- **Retorno**: plan normalizado y decisión de validación.
- **Errores**: una atestación de archive ausente o incompatible bloquea el gate.
- **Dependencias**: GitHub Actions, `ci-validation-plan.ps1` y `build-manifest.json`.
- **Observabilidad**: el job imprime el plan normalizado y el resumen CI expone la decisión.
- **Pruebas**: `test-ci-pr-validation.ps1` valida contrato, allowlist y presencia de la clasificación de archive.
