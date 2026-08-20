# Uso y contratos

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:ci:validate -- `
  -ManifestPath openspec/changes/<cambio>/build-manifest.json `
  -ValidationPlanPath openspec/changes/<cambio>/validation-plan.json `
  -WorkspaceRoot <directorio-integracion-dedicado> -Output json
```

Se validan `build-manifest.schemaVersion=1` y `validation-plan.schemaVersion=1`. La identidad `validationUnitId`, los SHA de repositorios y el digest del manifiesto se conservan en el informe; no se emiten tokens, credenciales, rutas personales ni trazas crudas.
