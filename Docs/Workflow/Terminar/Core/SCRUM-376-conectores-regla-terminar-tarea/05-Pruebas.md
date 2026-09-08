# Pruebas

- `dotnet build MiApp.Repository/MiApp.Repository.csproj --no-restore`: correcto, 0 errores.
- `dotnet build MiApp.Services/MiApp.Services.csproj --no-restore`: correcto, 0 errores.
- `dotnet build DocuArchi.Api/DocuArchi.Api.csproj --no-restore`: correcto, 0 errores.
- `dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --no-restore --filter FullyQualifiedName~TransitionConnectorResolutionServiceTests`: 2/2 correctas.

Las advertencias corresponden a deuda preexistente. La integración MySQL y E2E de Workflow
quedan pendientes hasta disponer de datos de ambiente y endpoint de preview.

Inventario E2E ejecutado: `npm.cmd --prefix Tools/e2e-agent/ run e2e:inventory -- --scope scrum-376 --format json`.
Resultado: 4 hallazgos documentales, sin cobertura específica ni runner aplicable; se justifica
no ejecutar E2E porque SCRUM-376 todavía no expone endpoint HTTP y el cambio es un subsistema
interno de solo lectura. Se requiere escenario E2E cuando el preview se integre.
