# SCRUM-218 - Pruebas Orquestador Eliminar BD (StorageEngine)

## Suites impactadas

- `tests/TramiteDiasVencimiento.Tests/EliminarDocumentoUseCaseTests.cs`
- `tests/TramiteDiasVencimiento.Tests/StorageDeleteTransactionCoordinatorTests.cs`
- `tests/TramiteDiasVencimiento.Tests/StorageDeleteWriteRepositoryTests.cs`
- `tests/TramiteDiasVencimiento.Tests/StorageDeleteDbIntegrationTests.cs`

## Casos cubiertos

### UseCase

1. request nulo -> `validation`
2. request inválido por runtime pipeline -> `validation`
3. restricciones ok + DB phase ok -> `success`
4. DB phase con `DELETE_ALREADY_REMOVED` -> `business` (409 en controller)
5. DB phase con `DELETE_DB_MUTATION_FAILED` -> `error` (500 en controller)

### TransactionCoordinator

1. commit exitoso cuando lock/delete/update/log retornan OK
2. `DELETE_ALREADY_REMOVED` cuando lock de documento retorna null
3. `DELETE_DB_INCONSISTENT_STATE` cuando el update de disco quedaría negativo
4. update de `NUMPAG_CARP` en la misma transacción de delete DB

### WriteRepository

1. lock documento usa tabla gabinete + `LockMode.ForUpdate`
2. delete documento usa `DELETE` por `ID`
3. update disco usa `disco_detalle.NUMERO_IMAGENES`
4. update carpeta usa `disco_detalle.NUMPAG_CARP`
5. eliminacion productiva usa `DELETE registro_producion_documental` por `ID_REGISTRO_PRODUCION_DOCUMENTAL`
6. auditoría se delega a `ILogDocuarchiRepository`

Nota SCRUM-243: la prueba vigente ya no debe esperar `UPDATE ESTADO_ELIMINA_PRODUCION_DOCUMENTAL=1`; debe esperar `DeleteBeginTransAsync<object>` contra `registro_producion_documental`.

### DbIntegration

1. concurrencia: múltiples requests confirman `Commit` 1:1 por transacción
2. solicitudes mixtas: una falla de concurrencia hace rollback solo de su transacción

## Ejecución focal realizada

```powershell
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~EliminarDocumentoUseCaseTests|FullyQualifiedName~StorageDeleteTransactionCoordinatorTests|FullyQualifiedName~StorageDeleteWriteRepositoryTests|FullyQualifiedName~StorageDeleteDbIntegrationTests"
```

## Resultado

- Total: 20
- Pasan: 20
- Fallan: 0
- Omitidas: 0

## Notas de build/restore

- Se observan warnings preexistentes de nulabilidad/plataforma en otros módulos.
- También se observa warning `NU1900` por conectividad a `nuget.org` en feed de vulnerabilidades.
- No hubo errores funcionales en las pruebas nuevas de SCRUM-218.
