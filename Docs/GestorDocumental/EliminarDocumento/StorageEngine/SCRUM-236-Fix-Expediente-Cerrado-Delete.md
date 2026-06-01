# SCRUM-236 - Fix validacion expediente cerrado en delete

## Resumen

Se corrigio la validacion de expediente cerrado/inactivo en `DELETE /api/gestor-documental/eliminar-documento/{idAlmacen}`.

La causa raiz era que el pipeline de restricciones consultaba `ra_cert_indice_expediente` usando `idAlmacen` directamente, pero esa tabla referencia `registro_producion_documental.ID_REGISTRO_PRODUCION_DOCUMENTAL`, no el id del documento en gabinete.

## Caso QT

- `idAlmacen`: `15638`
- `nombreGabinete`: `contabil`
- `sourceModule`: `WORKFLOW`
- Expediente funcional reportado: `575`
- Estado funcional reportado: cerrado/inactivo
- Resultado anterior: `HTTP 200`, documento eliminado
- Resultado esperado con la correccion: `HTTP 409`, codigo `DELETE_EXPEDIENTE_BLOCKED`

## Source-of-truth anterior

Flujo incorrecto:

```text
idAlmacen
  -> ra_cert_indice_expediente.registro_producion_documental_ID_REGISTRO_PRODUCION_DOCUMENTAL
  -> expediente_archivo
```

Problema:

```text
idAlmacen = <gabinete>.ID
idAlmacen != registro_producion_documental.ID_REGISTRO_PRODUCION_DOCUMENTAL
```

Eso generaba falsos negativos cuando el id del documento en gabinete no coincidia con el id del registro de produccion documental.

## Source-of-truth corregido

Flujo correcto:

```text
idAlmacen + nombreGabinete
  -> registro_producion_documental
     where ID_DOCUMENTO_DOCUARCHI_ALMACEN = idAlmacen
       and NOMBRE_GABINETE = nombreGabinete
  -> ID_REGISTRO_PRODUCION_DOCUMENTAL
  -> ra_cert_indice_expediente.registro_producion_documental_ID_REGISTRO_PRODUCION_DOCUMENTAL
  -> expediente_archivo.ID_EXPEDIENTE
  -> expediente_archivo.ESTADO_EXPEDIENTE
```

## Regla funcional

`DeleteExpedienteStateRule` sigue siendo la unica regla que emite:

- Codigo: `DELETE_EXPEDIENTE_BLOCKED`
- Mensaje: `Documento asociado a expediente cerrado o inactivo. Eliminación bloqueada.`
- Estado esperado: `business`
- HTTP esperado: `409`

Bloquea cuando:

- existe vinculo expediente
- y cualquier expediente vinculado tiene `ESTADO_EXPEDIENTE != 1`
- o `ESTADO_EXPEDIENTE = NULL`

Permite continuar cuando:

- no existe registro en `registro_producion_documental`
- existe registro de produccion pero no existe vinculo en `ra_cert_indice_expediente`
- el vinculo apunta a un expediente inexistente; se registra inconsistencia/warning, pero no se bloquea solo por esa ausencia
- todos los expedientes vinculados tienen `ESTADO_EXPEDIENTE = 1`

## Archivos modificados

- `MiApp.Repository/Repositorio/GestorDocumental/EliminarDocumento/IStorageDeleteLookupRepository.cs`
- `MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/IStorageDeleteRestrictionDataProvider.cs`
- `tests/TramiteDiasVencimiento.Tests/StorageDeleteLookupRepositoryExpedienteTests.cs`
- `tests/TramiteDiasVencimiento.Tests/StorageDeleteRestrictionDataProviderPermissionTests.cs`
- `tests/TramiteDiasVencimiento.Tests/DeleteWorkflowStateRuleTests.cs`

## Compatibilidad

No se modifico:

- endpoint
- contrato HTTP
- `AppResponses`
- orden del pipeline
- codigo `DELETE_EXPEDIENTE_BLOCKED`
- reglas de workflow
- reglas de firma
- reglas de radicado/inventario

## Pruebas

Comando ejecutado:

```powershell
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "DeleteExpedienteStateRuleTests|StorageDeleteLookupRepositoryExpedienteTests|StorageDeleteRestrictionDataProviderPermissionTests|StorageDeleteLookupRepositoryProductionRadicadoTests|DeleteRadicadoInventarioRuleTests|DeleteWorkflowStateRuleTests|DeleteSignedRulesTests|StorageDeleteRestrictionPipelineTests"
```

Resultado:

```text
Passed: 42
Failed: 0
Skipped: 0
```

Warnings relevantes:

- `NU1900`: no fue posible consultar vulnerabilidades de NuGet por restriccion de red hacia `https://api.nuget.org/v3/index.json`.
- Warnings de nulabilidad preexistentes en proyectos y tests no relacionados.

## Riesgos residuales

- Si un documento historico no tiene fila en `registro_producion_documental`, la regla de expediente no bloquea. Esto es intencional para no convertir ausencia de metadata productiva en bloqueo.
- Si `ra_cert_indice_expediente` apunta a un expediente inexistente, se registra inconsistencia pero no se bloquea solo por esa ausencia.
- Si existen multiples expedientes vinculados, basta uno cerrado/inactivo/null para bloquear.
