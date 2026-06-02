# SCRUM-227 - Pruebas Cierre Brechas Transaccionales Delete (StorageEngine)

## Suites impactadas

- `tests/TramiteDiasVencimiento.Tests/StorageDeleteTransactionCoordinatorTests.cs`
- `tests/TramiteDiasVencimiento.Tests/StorageDeleteWriteRepositoryTests.cs`
- `tests/TramiteDiasVencimiento.Tests/StorageDeleteDbIntegrationTests.cs`
- `tests/TramiteDiasVencimiento.Tests/EliminarDocumentoUseCaseTests.cs`

## Cobertura agregada/ajustada

### TransactionCoordinator

- update de `NUMPAG_CARP` dentro de la transacción DB
- validación de no-negatividad de `NUMPAG_CARP`
- continuidad de rollback total ante conflicto/inconsistencia

### WriteRepository

- update de `disco_detalle.NUMPAG_CARP`
- eliminacion fisica del registro en `registro_producion_documental`
- continuidad de contratos previos (lock/delete/update/log)

Nota SCRUM-243: la expectativa vigente es `DELETE registro_producion_documental`, no `UPDATE ESTADO_ELIMINA_PRODUCION_DOCUMENTAL=1`.

### DbIntegration

- concurrencia con commit por request
- rollback selectivo por transacción fallida
- compatibilidad con nuevos pasos de update carpeta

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
