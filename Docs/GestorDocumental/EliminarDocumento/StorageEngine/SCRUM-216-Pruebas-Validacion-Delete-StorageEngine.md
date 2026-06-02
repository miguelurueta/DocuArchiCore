# SCRUM-216 - Pruebas Validación Delete StorageEngine

## Suites actualizadas/creadas
- `tests/TramiteDiasVencimiento.Tests/EliminarDocumentoUseCaseTests.cs`
- `tests/TramiteDiasVencimiento.Tests/StorageDeleteRestrictionPipelineTests.cs`
- `tests/TramiteDiasVencimiento.Tests/DeleteSignedRulesTests.cs`
- `tests/TramiteDiasVencimiento.Tests/DeleteOwnershipRuleTests.cs`
- `tests/TramiteDiasVencimiento.Tests/DeleteExpedienteStateRuleTests.cs`
- `tests/TramiteDiasVencimiento.Tests/StorageDeleteRestrictionDataProviderPermissionTests.cs`
- `tests/TramiteDiasVencimiento.Tests/DeleteDocumentoControllerTests.cs` (sin cambios de contrato)

## Cobertura focal
- Runtime validation del pipeline (`DELETE_RUNTIME_INVALID`).
- Orden de reglas y agregación de errores.
- Manejo de excepción de regla -> `DELETE_RULE_EXECUTION_FAILED`.
- Bloqueo/allow por firma con y sin privilegio master.
- Mapeo en use case:
  - `DELETE_NOT_FOUND` -> `meta.status=not_found`
  - `DELETE_FORBIDDEN_OWNER` -> `meta.status=forbidden`
- Regla de expediente:
  - no bloquea por vínculo simple.
  - bloquea solo por expediente cerrado/inactivo.
- Reglas de firma:
  - bypass master solo con `gd.firma.master.elimina.documento`.

## Ejecución (histórico de evidencia)

Comando focal ejecutado:

```powershell
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "EliminarDocumentoUseCaseTests|DeleteDocumentoControllerTests|StorageDeleteRestrictionPipelineTests|DeleteSignedRulesTests"
```

Resultado:
- Total: 17
- Pasan: 17
- Fallan: 0

Comandos recientes de verificación (mismo scope + reglas nuevas):

```powershell
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~DeleteExpedienteStateRuleTests|FullyQualifiedName~DeleteSignedRulesTests|FullyQualifiedName~DeleteOwnershipRuleTests|FullyQualifiedName~StorageDeleteRestrictionPipelineTests|FullyQualifiedName~StorageDeleteRestrictionDataProviderPermissionTests"
```

Resultado reciente:
- Fallo técnico de entorno por lock de compilación: `CS2012` sobre `MiApp.Models\obj\Debug\net10.0\MiApp.Models.dll` (Access denied).
- No se observaron fallos funcionales de aserciones del dominio en esa corrida; la interrupción fue previa por bloqueo de archivo.

## Extensión SCRUM-221 (ownership WORKFLOW)

Suites impactadas:

- `tests/TramiteDiasVencimiento.Tests/DeleteOwnershipRuleTests.cs`
- `tests/TramiteDiasVencimiento.Tests/StorageDeleteRestrictionDataProviderPermissionTests.cs`

Cobertura SCRUM-221:

1. WORKFLOW + master delete = allow.
2. WORKFLOW + owner==login = allow.
3. WORKFLOW + owner!=login = `DELETE_FORBIDDEN_OWNER`.
4. WORKFLOW + relacion workflow funcional = allow en ownership si owner/master aplica; bloqueo de relacion/reemplazo delegado a regla workflow.
5. Delegación provider de `GetGabineteOwnerByIdAsync`.
6. Resolución de login claim por `GetCurrentLogin()`.

## Validación OpenSpec

Comando:

```powershell
openspec.cmd status --change "scrum-216-implementacion-validacion-elimina-docume" --json
```

Resultado:
- `isComplete: true`
- Artefactos `proposal`, `design`, `specs`, `tasks` en estado `done`.

## Extensión SCRUM-222 (DA_CONSULTA_LIBRE)

Suites impactadas:

- `tests/TramiteDiasVencimiento.Tests/DeleteDocuarchiGabinetePermissionRuleTests.cs`
- `tests/TramiteDiasVencimiento.Tests/DeleteOwnershipRuleTests.cs`
- `tests/TramiteDiasVencimiento.Tests/DeleteDocumentoControllerTests.cs`
- `tests/TramiteDiasVencimiento.Tests/StorageDeleteRestrictionDataProviderPermissionTests.cs`

Cobertura agregada:

1. `DA_CONSULTA_LIBRE` no aplica ownership clásico (allow en `DeleteOwnershipRule`).
2. Claim `IdUsuarioDa` faltante => bloqueo.
3. Permiso grupo master => allow.
4. Permiso grupo deny => deny sin fallback a usuario.
5. Sin fila grupo + usuario allow => allow.
6. Sin fila grupo + sin fila usuario => deny.
7. Controller acepta `DA_CONSULTA_LIBRE` como `sourceModule` válido.
8. Provider resuelve grupo por `RelacionUsuGrupR` y aplica fallback estricto.

Evidencia de ejecución focal:

```powershell
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~DeleteDocuarchiGabinetePermissionRuleTests|FullyQualifiedName~DeleteOwnershipRuleTests|FullyQualifiedName~StorageDeleteRestrictionDataProviderPermissionTests|FullyQualifiedName~DeleteDocumentoControllerTests"
```

Resultado:
- Total: 33
- Pasan: 33
- Fallan: 0
- Omitidas: 0

Nota de entorno:
- Persisten warnings históricos del repositorio (`NU1900`, nulabilidad/CA1416), sin fallos funcionales en el scope SCRUM-222.

## Extensión SCRUM-223 (documento compartido en validación)

Suite agregada:

- `tests/TramiteDiasVencimiento.Tests/DeleteSharedDocumentRuleTests.cs`

Cobertura agregada:

1. `Snapshot` nulo => allow (no ejecuta lookup compartido).
2. Sin relación en `ra_cd_doumentos_gabinete_compartidos` => allow + flags en false.
3. Con relación + principal existente en `ra_cd_documentos_compartidos` => allow + `IsSharedDocumentRecordActive=true`.
4. Con relación + principal inexistente (huérfana) => allow + `IsSharedDocumentRecordActive=false`.
5. Error técnico en provider/repository => bloqueo controlado con `DELETE_SHARED_ACTIVE`.

Evidencia de ejecución focal recomendada:

```powershell
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~DeleteSharedDocumentRuleTests|FullyQualifiedName~StorageDeleteRestrictionPipelineTests|FullyQualifiedName~DeleteOwnershipRuleTests|FullyQualifiedName~DeleteDocuarchiGabinetePermissionRuleTests"
```

Resultado esperado:

- `DeleteSharedDocumentRule` no introduce side effects.
- No rompe reglas existentes por módulo.
- Orden efectivo en pipeline conserva precedencia (`10, 20, 25, 30, 35, 40, ...`).

## Extensión SCRUM-224 (producción/radicado en validación)

Suites agregadas/actualizadas:

- `tests/TramiteDiasVencimiento.Tests/DeleteProductionRadicadoRuleTests.cs`
- `tests/TramiteDiasVencimiento.Tests/StorageDeleteLookupRepositoryProductionRadicadoTests.cs`
- `tests/TramiteDiasVencimiento.Tests/StorageDeleteRestrictionDataProviderPermissionTests.cs` (casos nuevos de `ResolveProductionRadicadoStateAsync`)

Cobertura agregada:

1. Regla permite cuando no hay snapshot.
2. Regla permite y deja flags en default cuando no existe registro de producción.
3. Regla permite y marca producción sin radicado.
4. Regla permite y marca producción con radicado relacionado.
5. Error técnico en provider/repository -> bloqueo controlado `DELETE_PRODUCCION_RADICADO_RELATED`.
6. Repository consulta tabla `registro_producion_documental` con filtros por documento+gabinete.
7. Repository consulta tabla `ra_pro_relacion_rad_interno` por id de producción.
8. Provider normaliza `RadicadoRelacionado` (`trim`) y no ejecuta side effects.

Evidencia de ejecución focal:

```powershell
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~DeleteProductionRadicadoRuleTests|FullyQualifiedName~StorageDeleteLookupRepositoryProductionRadicadoTests|FullyQualifiedName~StorageDeleteRestrictionDataProviderPermissionTests|FullyQualifiedName~StorageDeleteRestrictionPipelineTests"
```

Resultado:

- Total: 27
- Pasan: 27
- Fallan: 0
- Omitidas: 0

Notas:

- Persisten warnings históricos (`NU1900`, nulabilidad, `CA1416`) no introducidos por SCRUM-224.
