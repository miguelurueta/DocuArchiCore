# Verificación de SCRUM-421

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

Ruta oficial: `Tools/e2e-agent/`. El inventario no contiene escenario SCRUM-421. No hay ambiente/cuentas explícitamente autorizados para E2E autenticado, requisito de `D:/imagenesda/GestorDocumental/AGENTS.md`; no se ejecutaron escrituras reales ni se activaron gates.

Escenario pendiente de infraestructura: autenticar un usuario propietario, consultar Ruta y Flujo, eliminar A y recrear B mediante administración, confirmar A con el mismo StateId y observar 409 sin transición; confirmar una opción vigente y verificar una única transición/replay. Datos requeridos: tareas desechables y conectores de un ambiente autorizado, nunca producción implícita. Resultado real: no ejecutado. Cobertura alternativa: las 15 pruebas de paridad descritas y regresión del motor. Esta justificación cumple la alternativa prevista por la tarea 6.13, sin acreditar un E2E PASS.

No cambian tablas, columnas ni datos. Se mantiene la limitación acordada: cambios por SQL directo que reutilicen el mismo ID sin eliminar el conector no están cubiertos por la garantía administrativa de identidad.
