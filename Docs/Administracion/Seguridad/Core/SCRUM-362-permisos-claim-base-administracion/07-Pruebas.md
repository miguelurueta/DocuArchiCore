# Pruebas

| Tipo | Comando o evidencia | Resultado |
|---|---|---|
| Build multi-repo | `dotnet build DocuArchiCore.sln --configuration Debug --no-restore` | Correcto: 0 errores; advertencias heredadas registradas. |
| Unitarias focales | `dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --no-restore --filter "FullyQualifiedName~AdministracionClaimsProviderTests|FullyQualifiedName~RbacPermissionServiceTests|FullyQualifiedName~CurrentUserServiceTests"` | Correctas: 18/18. |
| DI | `RbacPermissionServiceTests.AddDocuArchiSecurity_registers_administracion_claims_provider` | Cubre registro modular del provider. |
| Claim/compatibilidad | `AdministracionClaimsProviderTests` y `CurrentUserServiceTests` | Cubre union ADM, deduplicacion ordinal, fail closed y `HasPermission` generico. |
| E2E JWT real | `RUN_SCRUM362_RBAC_CLAIMS_LIVE_E2E=1`, `SCRUM362_EXPECT_NO_ADM_PERMISSIONS=1`, `node --test test/scrum362RbacClaims.live.e2e.test.js` | Correcta: 1/1 contra instancia local aislada y DB configurada; JWT real con cero `ADM_*` para la cuenta sin perfil. |

La suite completa no compila por seis errores heredados en `TercerosPlantillaValidacionServiceTests` asociados al parametro `requestId` faltante. Para ejecutar las focales se excluyo ese archivo solo durante la compilacion de prueba y se revirtio inmediatamente; no forma parte de este cambio.

La E2E valida token real sin imprimirlo. Puede exigir los codigos esperados con `SCRUM362_EXPECTED_ADM_PERMISSIONS` o validar un usuario sin perfil mediante `SCRUM362_EXPECT_NO_ADM_PERMISSIONS=1`. La verificacion positiva de `ADM_MENU_VER` requiere una cuenta de prueba asignada por DBA/seguridad en el ambiente objetivo; no se creo ni asigno ningun usuario desde la aplicacion ni durante esta prueba.
