# Pruebas y evidencia

Regresión focal ejecutada el 2026-09-30: 195 aprobadas, 0 fallos y 8 omitidas por ausencia/inaccesibilidad de Docker, total 203.

```text
dotnet test ... --filter FullyQualifiedName~TramiteDiasVencimiento.Tests.Workflow.Terminar
Resultado: 195 aprobadas, 0 fallos, 8 omitidas, total 203
```

Builds ejecutados: `dotnet build` para Models, DTOs, Repository, Services, API y `DocuArchiCore.sln`; resultado cero errores en los seis gates.

Las ocho omisiones del gate ordinario corresponden a las seis pruebas MySQL, la prueba de integración SQL Server y el smoke SQL Server condicionados al entorno. El detector registra skip incluso cuando el pipe de Docker existe pero no es accesible.

La suite MySQL también se ejecutó físicamente, separada del gate ordinario, mediante una conexión administrativa configurada y dos esquemas desechables por fixture:

```text
dotnet test ... --filter FullyQualifiedName~WorkflowTerminationMySqlIntegrationTests
Resultado: 6 aprobadas, 0 fallos, 0 omitidas, total 6
```

Esa ejecución cubrió commit, replay, rollback y competencia con claves distintas para Normal y Final. Ante deadlock/timeout de lock, la unidad de trabajo revierte y traduce el error del proveedor a conflicto de concurrencia sanitizado; la matriz de servicio que incluye esa traducción pasó 26/26.

E2E real aprobado contra API local y MySQL configurado:

- HTTP 200 y replay 200.
- `tipo=Final`, `idTareaSucesora=null`, `idEstadoCreado=2596`.
- una cabecera antes/después; estados 1→2 bajo la misma tarea.
- idempotencia `COMPLETED`; cero intents porque no había eventos posteriores configurados.
- cleanup verificado: 0 cabeceras, estados, idempotencias y auditorías del fixture en la base usada.

Evidencia local: `Tools/e2e-agent/reports/scrum-379-conectores-finales-live/summary.json` (directorio ignorado por Git).
