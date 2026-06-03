# SCRUM-218 - Pendientes Orquestador Eliminar BD (StorageEngine)

## Objetivo del documento

Dejar evidencia técnica de los pendientes para completar la paridad entre:

- flujo de **almacenamiento transaccional DB** (`AlmacenamientoDocumental/Transaction`)
- flujo de **eliminación transaccional DB** (`EliminarDocumento/Transaction`)

## Estado actual

### Alta (StorageTransactionCoordinator) persiste en DB

1. `system1`:
- reserva identidad (`proxid`, `numcarp`, `NUMPAG_CARP`)

2. `disco_detalle`:
- `UPDATE NUMERO_IMAGENES`
- `UPDATE NUMPAG_CARP`

3. tabla dinámica `<NombreGabinete>`:
- `INSERT` fila documental base (`ID`, `DISC`, `PAG`, `DBT`, `IDEX`, `USER`, `DATE1`, `TIME1`)

4. tabla dinámica `<NombreGabinete>`:
- `UPDATE` metadata ampliada (TRD, expediente, unidad, `ID_INVENTARIO_DOCUMENTAL`, etc.)

5. `registro_producion_documental`:
- `INSERT` inventario documental

6. `expediente_archivo` / `unidad_conservacion` (legacy):
- `UPDATE` contadores de folios

7. `expediente_archivo` (índice):
- `UPDATE ORDEN_INDICE`, `ULTIMA_PAGINA_INDICE`, `NUMERO_FOLIOS_CONTENIDOS`

8. `ra_cert_indice_expediente`:
- `INSERT` índice electrónico por documento

9. `logdocuarchi`:
- `INSERT` de log workflow cuando aplica

### Delete BD actual (StorageDeleteTransactionCoordinator) ejecuta

1. lock documento en `<NombreGabinete>`
2. lock `disco_detalle`
3. `DELETE` documento en `<NombreGabinete>` por `ID`
4. `UPDATE disco_detalle.NUMERO_IMAGENES`
5. `UPDATE disco_detalle.NUMPAG_CARP`
6. `DELETE registro_producion_documental` por `ID_REGISTRO_PRODUCION_DOCUMENTAL` cuando existe vinculo productivo
7. `DELETE ra_cert_indice_expediente` por `ID_REGISTRO_PRODUCION_DOCUMENTAL`
8. `UPDATE expediente_archivo` (índice y folios electrónicos) cuando aplica
9. `UPDATE unidad_conservacion` (folios digitales/electrónicos) cuando aplica
10. `INSERT logdocuarchi` de eliminación

## Gap técnico pendiente (estado post SCRUM-227)

1. `disco_detalle.NUMPAG_CARP`
- **CERRADO**: se ajusta junto con `NUMERO_IMAGENES` en la misma transacción.

2. `registro_producion_documental`
- **CERRADO (fase DB)**: politica vigente de **eliminacion fisica** del registro productivo. No se actualiza `ESTADO_ELIMINA_PRODUCION_DOCUMENTAL=1`.

3. `ra_cert_indice_expediente`
- **CERRADO**: se eliminan filas ligadas al `ID_REGISTRO_PRODUCION_DOCUMENTAL`.

4. `expediente_archivo` (índice)
- **CERRADO**: se revierte `ORDEN_INDICE`, `ULTIMA_PAGINA_INDICE`, `NUMERO_FOLIOS_CONTENIDOS` con lock y control de concurrencia.

5. `expediente_archivo` / `unidad_conservacion` (legacy folios)
- **CERRADO**: se restan/revierten folios electronicos/digitalizados. Para expediente, si el calculo queda negativo, se normaliza a `0`; para unidad se conserva validacion estricta de no-negatividad.

6. `logdocuarchi` histórico workflow
- falta definir política explícita para coexistencia entre log de alta, log de workflow y log de eliminación

7. `system1`
- **PARCIALMENTE CERRADO**: confirmado que `proxid` no se revierte; `NUMPAG_CARP` se controla en `disco_detalle` durante delete.

## Alcance recomendado de siguiente implementación

### Nuevos contratos sugeridos en write-repository delete

1. `AnnulOrDeleteInventarioAsync(...)`
2. `DeleteIndiceElectronicoByRegistroProduccionAsync(...)`
3. `LockExpedienteForDeleteAsync(...)`
4. `UpdateExpedienteIndiceAfterDeleteAsync(...)`
5. `RevertExpedienteLegacyFoliosAsync(...)`
6. `RevertUnidadConservacionFoliosAsync(...)`
7. `UpdateDiskFolderPagesAsync(...)`
8. `ResolveDeleteMutationPlanAsync(...)`

### Reglas de arquitectura para el siguiente ticket

- mantener `RestrictionPipeline` como gatekeeper previo
- no duplicar restricciones de negocio dentro del coordinator DB
- mantener `DapperCrudEngine + QueryOptions`
- conservar orden determinístico de locks
- no mezclar fase DB con fase física en el mismo coordinador

## Referencias de código

- `MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/Transaction/StorageTransactionCoordinator.cs`
- `MiApp.Services/Service/GestorDocumental/EliminarDocumento/Transaction/StorageDeleteTransactionCoordinator.cs`
- `MiApp.Repository/Repositorio/GestorDocumental/EliminarDocumento/IStorageDeleteWriteRepository.cs`
- `MiApp.Repository/Repositorio/GestorDocumental/AlmacenamientoDocumental/Compensation/IStorageDbCompensationRepository.cs`
