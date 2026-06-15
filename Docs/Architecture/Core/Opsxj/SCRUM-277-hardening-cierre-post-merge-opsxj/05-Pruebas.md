# Pruebas

## Pruebas focales obligatorias

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:test-pr-composition
npm.cmd --prefix Tools/jira-open run opsxj:test-orchestrate-archive
npm.cmd --prefix Tools/jira-open run opsxj:test-tooling-governance
```

## Suite OPSXJ

```powershell
npm.cmd --prefix Tools/jira-open test
```

## OpenSpec

```powershell
openspec.cmd validate scrum-277-opsxj-merger --strict
```

## E2E

No aplica para SCRUM-277 porque el cambio modifica tooling OPSXJ y gobernanza del flujo, no runtime funcional de API ni comportamiento de negocio.

## Cobertura esperada

- Publish bloquea PR Composition Strategy incompleta.
- Archive conserva validacion de estrategia.
- Archive valida merge antes de limpiar artefactos.
- Archive acepta PR mergeado por GitHub aunque el commit no sea ancestro por squash.
- Tooling guard acepta `tooling-governance.json`.
