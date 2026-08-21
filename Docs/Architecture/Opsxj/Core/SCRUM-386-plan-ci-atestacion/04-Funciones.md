# Funciones relevantes

## `ci-validation-plan.ps1`

- Ruta: `Tools/jira-open/ci-validation-plan.ps1`.
- Firma: `-ManifestPath -BaseSha -HeadSha -EventName -FullChangedFilesPath [-AttestationPath]`.
- Responsabilidad: normalizar rutas, validar manifiesto, seleccionar perfiles,
  calcular `validationUnitId` y resolver `ready` o `blocked`.
- Parametros: SHA de base/head, evento, manifest, archivos del diff y evidencia
  opcional; no acepta tokens ni comandos arbitrarios.
- Retorno: JSON con status, decisión, razones, checks, perfiles e identidad.
- Errores: `OPSXJ_PLAN_SHA_UNVERIFIABLE`, `OPSXJ_PLAN_MANIFEST_INVALID`,
  `OPSXJ_PLAN_RANGE_UNAVAILABLE` y `OPSXJ_PLAN_ATTESTATION_REQUIRED`.
- Dependencias: `multirepo-contracts.ps1`, `repo-catalog.json` y manifiesto
  versionado.
- Observabilidad: resumen de workflow, `runId`, razón y unidad de validación;
  no usa `requestId` porque no es una solicitud HTTP.
- Pruebas: `test-ci-pr-validation.ps1` con fixtures sin red.
