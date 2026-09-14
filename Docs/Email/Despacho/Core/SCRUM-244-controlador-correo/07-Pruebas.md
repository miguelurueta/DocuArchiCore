# Pruebas

## dotnet build
`dotnet build C:/imagenesda/GestorDocumental/DocuArchi.Api/DocuArchi.Api.csproj --no-restore` â€” Resultado: 0 errores, 18 advertencias existentes.

## dotnet test
`dotnet test tests/EmailRepository.Tests/EmailRepository.Tests.csproj --no-restore --filter "FullyQualifiedName~ControladorCorreoTests|FullyQualifiedName~DocumentationDiagramsContractTests|FullyQualifiedName~DespachoIntegrationContractTests"` â€” Resultado: 9 aprobadas, 0 fallidas, 0 omitidas.

## E2E
`npm.cmd --prefix Tools/e2e-agent run e2e:inventory -- --scope SCRUM-244 --format json` â€” Resultado: inventario local sin cobertura E2E especifica; no se afirma prueba HTTP real.

## Evidencia
La evidencia de comandos se conserva en los logs de la ejecucion y el inventario E2E. Las pruebas focales usan interfaces simuladas; no prueban broker ni entrega de correo.

Se levantó temporalmente DocuArchi.Api en http://localhost:5022 y se envió una solicitud sintética a POST /api/correo/enviar con X-Request-Id. Swagger expuso la ruta y el endpoint respondió 401 Unauthorized, confirmando en vivo el enrutamiento y el requisito de autenticación. No se validó el flujo autenticado hasta persistencia porque no hay credenciales ni dependencias autorizadas para un entorno E2E.

La prueba automatizada opt-in quedó integrada en EmailRepository.Tests como Scrum244ApiE2eTests. Para ejecutarla con un entorno real: $env:SCRUM_244_E2E_RUN=1, $env:SCRUM_244_E2E_BASE_URL=http://localhost:5022, $env:SCRUM_244_E2E_BEARER_TOKEN=<token> y dotnet test tests/EmailRepository.Tests/EmailRepository.Tests.csproj --filter FullyQualifiedName~Scrum244ApiE2eTests.
