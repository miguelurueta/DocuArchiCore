# Pruebas y evidencia

## Resultado focal

| Comando/validación | Resultado |
|---|---|
| `dotnet build MiApp.Models.csproj --configuration Debug --no-restore` | 0 errores |
| `dotnet build MiApp.Services.csproj --configuration Debug --no-restore` | 0 errores; advertencias preexistentes |
| `dotnet build DocuArchi.Api.csproj --configuration Debug --no-restore` | 0 errores; advertencias preexistentes |
| `dotnet test` mediante arnés focal enlazado a worktrees SCRUM-417 | 23 aprobadas, 0 fallidas, 0 omitidas |
| `openspec validate scrum-417-terminar-tarea-activa-enviar-gestion --strict` | PASS |

La evidencia focal cubre DTO público inalterado, contexto interno, DI MySQL/SQL Server, request
inválido, autorización, cero/múltiples tareas, propietario, relación Radicación ausente/ambigua o
distinta, URI canónica, modo gestionado, cancelación y ausencia de puertos de escritura.

## E2E reutilizado

No se creó otro fixture de terminación. Se reutiliza esta evidencia real:

- SCRUM-390: JWT/Kestrel/MySQL reales, autorización, propietario, preview Ruta/Flujo, 100 lecturas
  concurrentes, invariantes sin escritura y cleanup. Evidencia versionada en
  `Docs/Workflow/Terminar/Core/SCRUM-390-preview-transiciones-workflow/Evidencias/e2e-live-summary.json`.
- SCRUM-379: terminación Final real, replay idempotente y cleanup. SCRUM-417 no modifica ni invoca
  ese comando. Resultado documentado en la carpeta canónica SCRUM-379 y reporte local histórico.

La evidencia reutilizada valida los componentes propietarios, pero no se etiqueta como una nueva
corrida live del GET compuesto. El intento directo de SCRUM-417 no obtuvo JWT por segundo factor,
no alcanzó el endpoint y no modificó Radicación/Workflow. El escenario duplicado se retiró para no
mantener otra implementación de autenticación, SQL de descubrimiento y fixture.

## Pruebas pendientes de cierre

Tras integrar los satélites se ejecutarán los filtros estándar de política, preview, preparación y
terminación manual desde la topología reconstruida. Las integraciones condicionadas a Docker o
infraestructura se reportarán con su conteo real, sin presentarlas como aprobadas si se omiten.
