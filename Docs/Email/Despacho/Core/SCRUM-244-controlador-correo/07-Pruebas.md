# Pruebas

## dotnet build
`dotnet build C:/imagenesda/GestorDocumental/DocuArchi.Api/DocuArchi.Api.csproj --no-restore` — Resultado: 0 errores, 18 advertencias existentes.

## dotnet test
`dotnet test tests/EmailRepository.Tests/EmailRepository.Tests.csproj --no-restore --filter "FullyQualifiedName~ControladorCorreoTests|FullyQualifiedName~DocumentationDiagramsContractTests|FullyQualifiedName~DespachoIntegrationContractTests"` — Resultado: 9 aprobadas, 0 fallidas, 0 omitidas.

## E2E
`npm.cmd --prefix Tools/e2e-agent run e2e:inventory -- --scope SCRUM-244 --format json` — Resultado: inventario local sin cobertura E2E especifica; no se afirma prueba HTTP real.

## Evidencia
La evidencia de comandos se conserva en los logs de la ejecucion y el inventario E2E. Las pruebas focales usan interfaces simuladas; no prueban broker ni entrega de correo.
