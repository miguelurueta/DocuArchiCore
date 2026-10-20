# Verificación de SCRUM-421

**Criterio vigente posterior:** el usuario exige E2E real con resultados de todos los casos del alcance. La justificación de omisión conservada abajo es histórica y ya no satisface aceptación. 6.13 y 7.3 están reabiertas. Ver `11-Infraestructura-E2E-Reutilizable.md` y `12-Criterio-De-Resultados-E2E.md`.

Fecha: 2026-10-19. Evidencia local de implementación; publicación y revisión final se registran separadamente.

## Ejecuciones

| Verificación | Resultado observado | Evidencia local |
|---|---|---|
| Línea base antes de política canónica | 150 aprobadas, 0 fallidas, 0 omitidas | `02-Continuacion-Linea-Base.md` |
| Regresión completa Workflow después de integración | 433 aprobadas, 0 fallidas, 8 omitidas; total 441 | `.tmp/scrum421-canonical-results/scrum421-workflow.trx`, `.tmp/scrum421-workflow.log` |
| Paridad con resolvedor y consumidores reales | 15 aprobadas, 0 fallidas, 0 omitidas; incluidas también en la regresión | `.tmp/scrum421-canonical-results/scrum421-parity.trx` |
| Tres familias focales finales | 113 aprobadas, 0 fallidas, 0 omitidas | `.tmp/scrum421-canonical-results/scrum421-focal-final.trx` |
| Documentación actualizada | 8 aprobadas; contrato SCRUM-390 ampliado y revalidado: 4 aprobadas | `.tmp/scrum421-docs-tests.log`, `.tmp/scrum421-docs-contract-final.log` |
| Reconstrucción workspace | Build PASS, API PASS, errores 0; resultado global WARN por avisos de hygiene/guard/doctor | Run `6b13bcda6ca643f784b32c4cd9a3b7f9`; `.tmp/scrum421-reconstruct-final.log` |
| OpenSpec estricto | Válido | `openspec validate` |
| Inventario E2E | Exit 0; sin cobertura específica SCRUM-421 | `.tmp/scrum421-e2e-inventory.json` |

Comandos ejecutados desde DocuArchiCore:

```powershell
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --no-restore --filter "FullyQualifiedName~Workflow.Terminar" --logger "trx;LogFileName=scrum421-workflow.trx" --results-directory .tmp/scrum421-canonical-results
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --no-restore --filter "FullyQualifiedName~WorkflowCanonicalParityTests" --logger "trx;LogFileName=scrum421-parity.trx" --results-directory .tmp/scrum421-canonical-results
openspec.cmd validate scrum-421-terminar-tarea-unificar-resolucion-ruta --strict
npm.cmd --prefix Tools/e2e-agent run e2e:inventory -- --scope SCRUM-421 --format json
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --no-build --no-restore --filter "FullyQualifiedName~WorkflowPreview|FullyQualifiedName~TransitionConnector|FullyQualifiedName~WorkflowTerminationPreparation" --logger "trx;LogFileName=scrum421-focal-final.trx" --results-directory .tmp/scrum421-canonical-results
powershell -NoProfile -ExecutionPolicy Bypass -File Tools/jira-open/workspace-reconstruct.ps1 -WorkspaceRoot D:/imagenesda/GestorDocumental/DocuArchiCore -SyncMode none -NonInteractive
```

La regresión compila referencias de Models, Repository, Services, API y proyecto de pruebas en su orden de dependencias. La reconstrucción confirmó compilación sin errores y validación API PASS. Conserva advertencias preexistentes de paquetes (NU1510/NU1902/NU1903) y workspace; no se declara compilación sin advertencias. No se actualizaron paquetes fuera del alcance.

## Cobertura y límites

- `TransitionConnectorCanonicalValidationTests`: estado/dinámica NULL o negativo, evidencia ausente/múltiple/contradictoria, pertenencia exacta de actividad de flujo, Flujo vacío sin fallback; materialización real Dapper de DBNull a nullable; duplicados incompatibles, NULL/0 global frente a usuario específico, flags binarios, orden ordinal y más de dos conectores.
- `WorkflowCanonicalParityTests`: GET y preparación usan el mismo resolvedor real para Ruta y Flujo con usuarios NULL/0/efectivo. Dobles solo para persistencia, identidad y dependencias posteriores. Comprueba destino, fuente, ID y requisitos; eliminación/recreación, grupo administrativo, cambios permitidos, pérdida de acceso, cambio de estado e inconsistencias.
- `TransitionConnectorRepositoryTests`, `WorkflowPreviewRepositoryTests`, `WorkflowSelectedTaskParityTests`: parámetros, joins, pertenencia y lectura común seleccionada. Se inspecciona QueryOptions; no se afirma ejecución SQL contra una base real.
- Tests de servicio y controlador: los fallos de preparación se propagan sin cierre, sucesora, auditoría ni outbox; los catálogos HTTP conservan código, mensaje seguro y requestId. La composición modular existente resuelve las dependencias.
- Familias de regresión incluidas por el filtro completo: autorización, transiciones normal/final, destinos ordinarios/virtuales/gestionados, requisitos, concurrencia, idempotencia/replay, UoW/atomicidad, auditoría, eventos/outbox y notificaciones con dobles; no hubo envío real de correo.

Las ocho omisiones son seis integraciones MySQL, una integración SQL Server y un smoke SQL Server. Sus atributos detectan que Docker Desktop Linux no está disponible; no se modificaron para omitirlas. La atomicidad contra bases reales queda **sin verificar en esta corrida**, aunque las pruebas unitarias correspondientes pasaron. No contar omisiones como PASS.

## Decisión E2E

Actualización de resultados reales, 2026-10-20: **78/83 casos acreditados**, con HTTP Kestrel/MySQL y limpieza comprobada. [Matriz completa por caso](38-Matriz-Resultados-Por-Caso.md). Los cinco pendientes corresponden a cuatro condiciones que el esquema no permite representar y al outbox deshabilitado; su clasificación sigue pendiente de decisión explícita. La atomicidad real tras un INSERT sí quedó comprobada en la corrida 22 mediante fallo controlado en un host de pruebas separado; la limitación indicada en la regresión unitaria anterior es histórica. No se modificó esa evidencia anterior ni se cuentan sus omisiones como aprobaciones.

Ruta oficial: `Tools/e2e-agent/`. El usuario autorizó el ambiente y perfil existentes de SCRUM-419 y los datos desechables para SCRUM-421. Las corridas usan HTTP real sobre Kestrel y MySQL real; los resultados están preservados en `evidencias/`. No se activó el gate legacy ni se modificó el esquema.

La aceptación posterior exige resultados E2E por caso: las tareas 6.13 y 7.3 permanecen abiertas. El índice `evidencias/coverage-status.json` registra únicamente casos observados y con limpieza verificada; los pendientes no se consideran aprobados. Los fallos de preparación y limpieza de corridas anteriores también se conservan. Resúmenes legibles: `13-Resultados-E2E-Reales.md`, `14-Resultados-E2E-Corrida-06.md` y `15-Resultados-E2E-Corrida-07.md`.

Las pruebas crean y eliminan filas desechables identificadas por sus IDs, sin alterar tareas ni conectores operativos. El usuario autorizó después modificar temporalmente las relaciones del usuario Workflow 137 y el grupo 44 y restaurarlas. El bloque de identidad conserva valores originales y huellas de filas completas; restaura después de cada caso y verifica la eliminación del usuario auxiliar. La garantía administrativa sigue basada en eliminar y recrear conectores con un ID nuevo.

Actualización de aceptación 2026-10-20: el usuario instruyó cerrar SCRUM-421 con los cinco límites presentados. Quedan aceptados documentalmente y no se cuentan como E2E aprobados. La decisión vigente es evidencias/acceptance-decision.json; sustituye la condición anterior de clasificación pendiente. Cobertura real: 78/83. Publicación, CI y archivo siguen sus gates.
