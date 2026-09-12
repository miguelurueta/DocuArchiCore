# Pruebas y limitaciones

Suite focal: `dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter InstrumentoArchivisticoCiclo`.

E2E real: `powershell -ExecutionPolicy Bypass -File Tools/e2e-agent/run-scrum397-real.ps1`. Descubre instrumentos TRD/TVD reales, compara el cuerpo completo contra MySQL, valida colección vacía mediante fixture reversible y cubre 400/401/404. La evidencia queda en `Tools/e2e-agent/reports/scrum-397-ciclos-live/summary.json`.

Prueba documental: `InstrumentosArchivisticosDocumentationContractTests` usa metadatos CLR, distingue sobrecargas y valida el inventario explícito de diagramas. Esta comprobación acredita existencia y correspondencia estructural; no demuestra por sí sola la fidelidad completa del comportamiento ni que todos los casos de uso posibles estén cubiertos.

Pendiente ajeno a SCRUM-397: `Microsoft.OpenApi 2.3.0` reporta `NU1903`; no se modificó por estar fuera del alcance funcional.
