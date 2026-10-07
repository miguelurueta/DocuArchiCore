# Pruebas y evidencia

| Evidencia | Comando | Resultado |
|---|---|---|
| Build | dotnet build DocuArchi.Api.csproj --no-restore | 0 errores |
| Unitarias | dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --no-restore --filter InstrumentoArchivistico | exitoso |
| E2E inventario | npm.cmd --prefix Tools/e2e-agent run e2e:inventory -- --scope SCRUM-412 --format json | cobertura específica encontrada |
| E2E live | npm.cmd --prefix Tools/e2e-agent run e2e:scrum412 | runner válido; omitido sin credenciales/DB reales |

La prueba E2E real no se falsea: requiere RUN_SCRUM412_LIVE_E2E=1 y conexión/credenciales configuradas.
