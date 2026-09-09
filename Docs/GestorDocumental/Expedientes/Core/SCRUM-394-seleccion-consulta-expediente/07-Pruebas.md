# Pruebas

- `dotnet build DocuArchiCore.sln --no-restore`: PASS, 0 errores.
- Focales `ExpedientesApiTests`: PASS 6/6.
- E2E live `scrum394ExpedientesSeleccion.live.e2e.test.js`: PASS 1/1 con texto `9097`, JWT, API y MySQL reales.
- Se validó búsqueda, detalle, selección RADICACION, módulo inválido, capabilities, acceso sin token y endpoint legacy sin 500.
- Suite global E2E conserva un fallo ajeno preexistente en SCRUM-308.

## Comando dotnet test
`dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --no-restore --filter "FullyQualifiedName~ExpedientesApiTests"`.

Resultado: PASS 6/6. Evidencia E2E: `Tools/e2e-agent/reports/scrum-394-expedientes-seleccion-live/summary.json`.
