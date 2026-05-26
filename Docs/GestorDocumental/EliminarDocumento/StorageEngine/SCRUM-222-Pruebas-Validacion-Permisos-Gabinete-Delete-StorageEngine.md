# SCRUM-222 - Pruebas Validacion Permisos Gabinete Delete StorageEngine

## Suites

- `tests/TramiteDiasVencimiento.Tests/DeleteDocuarchiGabinetePermissionRuleTests.cs`
- `tests/TramiteDiasVencimiento.Tests/DeleteOwnershipRuleTests.cs`
- `tests/TramiteDiasVencimiento.Tests/DeleteDocumentoControllerTests.cs`
- `tests/TramiteDiasVencimiento.Tests/StorageDeleteRestrictionDataProviderPermissionTests.cs`

## Casos cubiertos

1. `DA_CONSULTA_LIBRE` no bloquea en `DeleteOwnershipRule`.
2. Claim `IdUsuarioDa` faltante => deny.
3. Permiso grupo con `MASTER_ELIMINAR_REGISTRO=1` => allow.
4. Permiso grupo deny => deny.
5. Sin grupo + permiso usuario allow => allow.
6. Sin grupo + sin usuario => deny.
7. Provider: resolucion de grupo por `RelacionUsuGrupR`.
8. Provider: fallback estricto `GROUP -> USER`.
9. Controller: `DA_CONSULTA_LIBRE` aceptado como módulo permitido.

## Ejecución focal

```powershell
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~DeleteDocuarchiGabinetePermissionRuleTests|FullyQualifiedName~DeleteOwnershipRuleTests|FullyQualifiedName~StorageDeleteRestrictionDataProviderPermissionTests|FullyQualifiedName~DeleteDocumentoControllerTests"
```

Resultado:
- Passed: 33
- Failed: 0
- Skipped: 0

## Riesgos residuales de prueba

- Warning `NU1900` por acceso a `nuget.org` para auditoría de vulnerabilidades.
- Warnings históricos de nulabilidad y CA1416 no relacionados a lógica SCRUM-222.
