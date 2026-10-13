# Pruebas y evidencia

## Resultado focal

| Comando/validación | Resultado |
|---|---|
| `dotnet build MiApp.Models.csproj --configuration Debug --no-restore` | 0 errores |
| `dotnet build MiApp.Repository.csproj --configuration Debug --no-restore` | 0 errores; NU1900 por índice NuGet inaccesible |
| `dotnet build MiApp.Services.csproj --configuration Debug --no-restore` | 0 errores; advertencias preexistentes |
| `dotnet build DocuArchi.Api.csproj --configuration Debug --no-restore` | 0 errores; advertencias preexistentes |
| `dotnet test` mediante arnés focal enlazado a worktrees SCRUM-417 | 23 aprobadas, 0 fallidas, 0 omitidas |
| regresión integrada en el mismo arnés: `RadicationCompletionPolicy|WorkflowPreview|WorkflowRadicacionPreparation|WorkflowTermination` | 94 aprobadas, 0 fallidas, 8 omitidas |
| `openspec validate scrum-417-terminar-tarea-activa-enviar-gestion --strict` | PASS |
| manifiesto inmutable, 7 SHA verificados remotamente | PASS; digest `sha256:2c7d856bfe9b874358deb588c1ff20d1dac0b241a23246f0c3e2d567d92a7239` |
| GitHub Actions Core `38432318053` | reconstrucción multi-repo y gate inmutable PASS |
| Swagger Kestrel real | HTTP 200, OpenAPI 3.0.4 y GET de política presente |

La evidencia focal cubre DTO público inalterado, contexto interno, DI MySQL/SQL Server, request
inválido, autorización, cero/múltiples tareas, propietario, relación Radicación ausente/ambigua o
distinta, URI canónica, modo gestionado, cancelación y ausencia de puertos de escritura.

## E2E real SCRUM-417

La E2E específica se ejecutó contra Kestrel y MySQL reales después de desactivar el segundo factor:

```powershell
$env:RUN_SCRUM417_LIVE_E2E='1'
$env:E2E_BASE_URL='http://localhost:5417'
$env:SCRUM417_API_REPO='D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\.tmp\opsxj\scrum-417\DocuArchi.Api'
npm.cmd --prefix Tools/e2e-agent run e2e:scrum417
```

Resultado: `1 passed, 0 failed`. El escenario comprobó `401` sin JWT y `200` autenticado, modo
`WorkflowConnectorSelection`, tarea real y URI canónica. No existía una fila natural compatible;
se clonaron filas técnicas nuevas con identificadores propios, se verificaron snapshots antes y
después y el `finally` eliminó exactamente esas filas. No se actualizó ni eliminó un registro
preexistente. El reporte sanitizado está en `Evidencias/e2e-live-summary.json`.

La primera corrida autenticada devolvió `WORKFLOW_TASK_NOT_ACTIVE` y permitió descubrir una brecha
real de materialización Dapper/MySQL en `WorkflowRadicacionPreparationRow`; tras la corrección
focal en Repository, la misma prueba pasó.

También se conserva evidencia reutilizada de capacidades subyacentes:

- SCRUM-390: JWT/Kestrel/MySQL reales, autorización, propietario, preview Ruta/Flujo, 100 lecturas
  concurrentes, invariantes sin escritura y cleanup. Evidencia versionada en
  `Docs/Workflow/Terminar/Core/SCRUM-390-preview-transiciones-workflow/Evidencias/e2e-live-summary.json`.
- SCRUM-379: terminación Final real, replay idempotente y cleanup. SCRUM-417 no modifica ni invoca
  ese comando. Resultado documentado en la carpeta canónica SCRUM-379 y reporte local histórico.

## Omitidas y cierre

Las ocho omitidas corresponden a seis integraciones MySQL, una integración SQL Server y un smoke
SQL Server condicionados a contenedores/conectividad. SCRUM-379 aporta evidencia live MySQL del
motor de terminación sin sustituir ni ocultar esas omisiones. Tras fusionar satélites, el PR final
de Core repitió la reconstrucción estándar sobre la topología integrada y aprobó el run
`38432318053`.
