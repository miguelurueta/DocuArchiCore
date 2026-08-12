# Pruebas

| Tipo | Comando | Resultado | Evidencia |
|---|---|---|---|
| Build | `dotnet build --no-restore DocuArchiCore.sln` | PASS, 0 errores | Compilación de los seis proyectos enlazados. |
| Unit | `dotnet test --no-restore tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter FullyQualifiedName~AdministracionMenuRbacTests` | PASS, 3/3 | Menú sin permiso, ancestro autorizado y fail closed. |
| Claims y DI | `dotnet test --no-restore tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~RbacPermissionServiceTests|FullyQualifiedName~AdministracionClaimsProviderTests"` | PASS, 7/7 | Claims administrativos y registros DI. |
| E2E | `node --test Tools/e2e-agent/test/scrum362RbacClaims.live.e2e.test.js` | SKIPPED | Requiere API, DB y credenciales de prueba reales. |

La matriz ampliada, prerrequisitos y evidencia externa pendiente están en
[05-Pruebas.md](05-Pruebas.md).
