# SCRUM-224 - Pruebas Validación Eliminar Documento Radicado (StorageEngine)

## Suites impactadas

- `tests/TramiteDiasVencimiento.Tests/DeleteProductionRadicadoRuleTests.cs`
- `tests/TramiteDiasVencimiento.Tests/StorageDeleteLookupRepositoryProductionRadicadoTests.cs`
- `tests/TramiteDiasVencimiento.Tests/StorageDeleteRestrictionDataProviderPermissionTests.cs`

## Casos cubiertos

1. Regla permite cuando `Snapshot` es `null`.
2. Regla permite y deja flags en default si no existe registro de producción.
3. Regla permite y marca producción sin radicado.
4. Regla permite y marca producción con radicado.
5. Regla bloquea controladamente en error técnico (`DELETE_PRODUCCION_RADICADO_RELATED`).
6. Repository consulta `registro_producion_documental` con filtros por documento+gabinete.
7. Repository consulta `ra_pro_relacion_rad_interno` por id de producción.
8. Provider normaliza `RadicadoRelacionado` y devuelve estado consistente.

## Ejecución focal

```powershell
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~DeleteProductionRadicadoRuleTests|FullyQualifiedName~StorageDeleteLookupRepositoryProductionRadicadoTests|FullyQualifiedName~StorageDeleteRestrictionDataProviderPermissionTests|FullyQualifiedName~StorageDeleteRestrictionPipelineTests"
```

## Resultado

- Total: 27
- Pasan: 27
- Fallan: 0
- Omitidas: 0

## Evidencia de no ambigüedad

- La regla SCRUM-224 no modifica decisiones de reglas existentes.
- `Order = 27` mantiene precedencia:
  - antes de reglas por módulo/permisos (`>= 30`)
  - después de validaciones base/globales (`10, 20, 25`).

## Evidencia de no side effects

- No hay pruebas ni código con `UPDATE/INSERT/DELETE` asociados a `DeleteProductionRadicadoRule`.
- Toda evaluación de la regla es read-only y de enriquecimiento de snapshot.
