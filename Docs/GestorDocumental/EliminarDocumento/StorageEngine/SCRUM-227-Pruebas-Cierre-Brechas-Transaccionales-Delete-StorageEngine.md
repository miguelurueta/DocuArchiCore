# SCRUM-227 - Pruebas Cierre Brechas Transaccionales Delete (StorageEngine)

## Suites impactadas

- `tests/TramiteDiasVencimiento.Tests/StorageDeleteTransactionCoordinatorTests.cs`
- `tests/TramiteDiasVencimiento.Tests/StorageDeleteWriteRepositoryTests.cs`
- `tests/TramiteDiasVencimiento.Tests/StorageDeleteDbIntegrationTests.cs`
- `tests/TramiteDiasVencimiento.Tests/EliminarDocumentoUseCaseTests.cs`

## Cobertura agregada/ajustada

### TransactionCoordinator

- no invocacion de `UpdateDiskFolderPagesAsync` dentro de delete
- warning no bloqueante cuando `NUMPAG_CARP` no alcanza las paginas liberadas
- regla legacy de `NUMERO_IMAGENES`: solo restar si el contador actual es mayor a las paginas liberadas
- continuidad de rollback total ante conflicto/inconsistencia

### WriteRepository

- `UpdateDiskFolderPagesAsync` se conserva como metodo aislado para otros flujos; delete ya no lo llama desde SCRUM-330
- eliminacion fisica del registro en `registro_producion_documental`
- continuidad de contratos previos (lock/delete/update/log)

Nota SCRUM-243: la expectativa vigente es `DELETE registro_producion_documental`, no `UPDATE ESTADO_ELIMINA_PRODUCION_DOCUMENTAL=1`.

### DbIntegration

- concurrencia con commit por request
- rollback selectivo por transacción fallida
- compatibilidad con delete sin update de `NUMPAG_CARP`

## Actualizacion SCRUM-330

Las pruebas focales agregan los casos `NUMPAG_CARP = 0` con `Paginas = 861` y `NUMERO_IMAGENES <= paginasLiberadas`. En ambos, delete debe terminar con `DELETE_DB_OK` y verificar que `UpdateDiskFolderPagesAsync` no fue invocado.

## Ejecución focal

```powershell
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~StorageDeleteTransactionCoordinatorTests|FullyQualifiedName~StorageDeleteWriteRepositoryTests|FullyQualifiedName~StorageDeleteDbIntegrationTests|FullyQualifiedName~EliminarDocumentoUseCaseTests"
```

## Resultado

- Total: 20
- Pasan: 20
- Fallan: 0
- Omitidas: 0

## Notas

- Warnings de nulabilidad/plataforma son preexistentes en módulos no objetivo.
- Warning `NU1900` observado por acceso a feed de vulnerabilidades NuGet en entorno restringido.
