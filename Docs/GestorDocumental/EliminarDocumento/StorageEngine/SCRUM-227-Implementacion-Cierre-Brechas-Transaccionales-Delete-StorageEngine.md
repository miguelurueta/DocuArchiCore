# SCRUM-227 - Implementación Cierre Brechas Transaccionales Delete (StorageEngine)

## Objetivo

Cerrar brechas de paridad DB entre alta y eliminación en la fase transaccional de delete, manteniendo:

- misma transacción DB para mutaciones críticas
- no ambigüedad con `RestrictionPipeline`
- sin cambios de endpoint ni contrato `AppResponses`

## Componentes actualizados

- `MiApp.Repository/Repositorio/GestorDocumental/EliminarDocumento/IStorageDeleteWriteRepository.cs`
- `MiApp.Services/Service/GestorDocumental/EliminarDocumento/Transaction/StorageDeleteTransactionCoordinator.cs`
- `MiApp.Models/Models/GestorDocumental/EliminarDocumento/StorageDeleteMutationReport.cs`

## Brechas cerradas

1. Ajuste de `disco_detalle.NUMPAG_CARP` en la misma transacción del delete.
2. Política default de inventario: anulación controlada en `registro_producion_documental`.
3. Limpieza de índice electrónico en `ra_cert_indice_expediente` por `ID_REGISTRO_PRODUCION_DOCUMENTAL`.
4. Reversión de índice y folios en `expediente_archivo` cuando aplica.
5. Reversión de folios en `unidad_conservacion` cuando aplica.
6. Extensión de `StorageDeleteMutationReport` para handoff DB más completo.

## Secuencia transaccional implementada

1. Lock documento (gabinete).
2. Lock `disco_detalle`.
3. Delete documento en gabinete.
4. Update `NUMERO_IMAGENES`.
5. Update `NUMPAG_CARP`.
6. Resolver vínculo de inventario (si existe).
7. Anular inventario.
8. Eliminar índice electrónico.
9. Ajustar expediente o unidad (según relación).
10. Insert log de eliminación.
11. Commit / rollback total ante fallo.

## Reglas de consistencia aplicadas

- No-negatividad:
  - `NUMERO_IMAGENES >= 0`
  - `NUMPAG_CARP >= 0`
  - folios de expediente/unidad >= 0
- Concurrencia:
  - validación de `rowsAffected == 1` en pasos críticos de update/delete
- Frontera:
  - no delete físico en este ticket
  - no reevaluación de reglas funcionales del pipeline

## Compatibilidad

- `RestrictionPipeline` mantiene prioridad (primero reglas, luego mutación DB).
- Sin cambios de ruta API ni shape de respuesta.
- Sin reversión de `system1.proxid`.
