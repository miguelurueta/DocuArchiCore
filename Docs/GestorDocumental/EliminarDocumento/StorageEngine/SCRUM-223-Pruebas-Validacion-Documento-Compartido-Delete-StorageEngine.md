# SCRUM-223 - Pruebas Validación Documento Compartido (Delete StorageEngine)

## Suites impactadas

- `tests/TramiteDiasVencimiento.Tests/DeleteSharedDocumentRuleTests.cs`
- `tests/TramiteDiasVencimiento.Tests/StorageDeleteLookupRepositorySharedDocumentTests.cs`
- `tests/TramiteDiasVencimiento.Tests/StorageDeleteRestrictionDataProviderPermissionTests.cs`
- `tests/TramiteDiasVencimiento.Tests/StorageDeleteRestrictionPipelineTests.cs` (coexistencia)

## Escenarios cubiertos

1. `Snapshot` nulo => `allow`.
2. Sin relación en compartidos => `allow`, flags en `false`.
3. Con relación + principal existente => `allow`, `IsSharedDocumentRecordActive=true`.
4. Con relación + principal inexistente (huérfana) => `allow`, `IsSharedDocumentRecordActive=false`.
5. Error técnico en provider => bloqueo controlado `DELETE_SHARED_ACTIVE`.
6. Repository:
- query a `ra_cd_doumentos_gabinete_compartidos` correcta.
- query a `ra_cd_documentos_compartidos` correcta.

## Ejecución focal

```powershell
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~DeleteSharedDocumentRuleTests|FullyQualifiedName~StorageDeleteLookupRepositorySharedDocumentTests|FullyQualifiedName~StorageDeleteRestrictionDataProviderPermissionTests|FullyQualifiedName~StorageDeleteRestrictionPipelineTests"
```

## Resultado observado

- Total: 24
- Pasan: 24
- Fallan: 0
- Omitidas: 0

## Notas de entorno

- Warnings de nulabilidad y `NU1900` preexistentes del repositorio, sin impacto funcional en SCRUM-223.
