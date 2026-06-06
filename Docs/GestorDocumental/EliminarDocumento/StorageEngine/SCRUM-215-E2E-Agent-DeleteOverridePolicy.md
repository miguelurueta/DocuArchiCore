# SCRUM-215 - E2E Agent DeleteOverridePolicy

## Estado

No se agregaron fixtures E2E destructivos nuevos en este pase de implementacion. La validacion ejecutada fue unitaria, build de proyectos, build de solucion y test suite interna del E2E Agent.

Validacion disponible:

```powershell
npm.cmd --prefix Tools\e2e-agent test
```

Resultado: `79/79` pruebas superadas.

Dry-run autenticado intentado:

```powershell
npm.cmd --prefix Tools\e2e-agent run flow:dry -- --target eliminar-documento --input-file Tools/e2e-agent/fixtures/scrum-215-delete-override-workflow-never-override.inputs.json
```

Resultado: genero reportes, pero no pudo autenticar contra API local: `Login failed with HTTP 0`. No ejecuto mutaciones.

## Escenarios E2E recomendados

| Escenario | Dato requerido | Resultado esperado |
|---|---|---|
| Produccion inventario/radicado sin master | Documento con inventario y radicado activo | `409` con `DELETE_RADICADO_INVENTORY_BLOCKED`. |
| Produccion inventario/radicado con master por gabinete | Mismo documento + permiso master por gabinete | Delete permitido si no hay reglas previas. |
| Documento firmado sin permiso firma master | Documento firmado | `409` con `DELETE_SIGNED_DOCUMENT_BLOCKED`. |
| Documento firmado con permiso firma master | Documento firmado + permiso `gd.firma.master.elimina.documento` | Delete permitido si no hay reglas previas. |
| Workflow bloqueado con permisos master | Documento con relacion workflow funcional | Debe seguir bloqueado con `DELETE_WORKFLOW_BLOCKED`. |

## Criterio para crear fixtures

Los fixtures deben usar datos semilla controlados. No se deben ejecutar deletes destructivos contra documentos productivos o datos manuales no reproducibles. Por esa razon se documenta skip para E2E real hasta tener dataset seguro.

## Fixtures agregados

| Fixture | Escenario |
|---|---|
| `Tools/e2e-agent/fixtures/scrum-215-delete-override-radicado-inventory-produccion.inputs.json` | Inventario/radicado desde `PRODUCCION`. |
| `Tools/e2e-agent/fixtures/scrum-215-delete-override-signed-document.inputs.json` | Documento firmado. |
| `Tools/e2e-agent/fixtures/scrum-215-delete-override-signed-versions.inputs.json` | Versiones firmadas con alias `DA_CONSULTA_LIBRE`. |
| `Tools/e2e-agent/fixtures/scrum-215-delete-override-workflow-never-override.inputs.json` | Workflow bloqueado como `NeverOverride`. |
