# Pruebas

- `dotnet build DocuArchiCore.sln --no-restore`: PASS, 0 errores.
- Focales `ExpedientesApiTests`: PASS 7/7.
- E2E live `scrum394ExpedientesSeleccion.live.e2e.test.js`: PASS 1/1 con texto `9097`, JWT, API y MySQL reales.
- Se validó búsqueda, detalle, selección RADICACION, módulo inválido, capabilities, acceso sin token y endpoint legacy sin 500.
- Suite global E2E conserva un fallo ajeno preexistente en SCRUM-308.

## Comando dotnet test
`dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --no-restore --filter "FullyQualifiedName~ExpedientesApiTests"`.

Resultado: PASS 7/7. Evidencia E2E: `Tools/e2e-agent/reports/scrum-394-expedientes-seleccion-live/summary.json`.
# Pruebas de compatibilidad UI

Se verificaron serialización de `id/value/label/disabled`, unicidad de `value` ante códigos duplicados, rechazo de texto libre en modo estricto, entrega de opción completa y representación de la etiqueta visible. El E2E real con búsqueda `9097` comprobó estos campos y registró `uiControlContract=true`.

- Frontend focal `AppInputTags.test.tsx`: PASS 25/25.
- Build de producción React: PASS.
- Build DTO: PASS, 0 errores.
