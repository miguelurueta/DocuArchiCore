# SCRUM-250 Observabilidad Anexos de Respuesta

## Logs esperados

El flujo de anexo de respuesta registra eventos en `StorageTransactionCoordinator`.

Eventos informativos:

- metadata de anexo detectada;
- validacion correcta;
- inicio de insert;
- insert completado;
- commit con relacion creada.

Eventos warning:

- nombre de archivo truncado;
- respuesta padre no encontrada;
- respuesta padre no elegible;
- duplicado detectado;
- limpieza temporal fallida despues de almacenamiento exitoso.

Eventos error:

- fallo de insert;
- FK invalida;
- rollback por anexo;
- fallo transaccional inesperado.

## Campos minimos de correlacion

- `requestId`
- `idAlmacen`
- `nombreGabinete`
- `idRespuestaRadicado`
- `nombreArchivo`
- `usuarioId`
- `rowsAffected`
- `mutationStep`
- `rollbackExecuted`
- `anexoRelationCreated`
- `anexoRelationDuplicated`
- `durationMs`

## Mutation report

`StorageAnexoRespuestaMutationReport` es la fuente operacional para pruebas y logs.

Ejemplo:

```json
{
  "RequestId": "SCRUM-250-E2E-20260603-001",
  "IdRespuestaRadicado": 777,
  "IdAlmacen": 16170,
  "NombreGabinete": "Contabil",
  "NombreArchivo": "respuesta-firmada.pdf",
  "RowsAffected": 1,
  "AnexoRespuestaCreated": true,
  "RollbackExecuted": false,
  "DuplicateDetected": false,
  "MutationStep": "insert_completed",
  "DurationMs": 14
}
```

## Diagnostico por codigo

| Codigo | Donde buscar |
|---|---|
| `STORAGE_ANEXO_RESPUESTA_INVALID` | Payload front, nombre de archivo, source-of-truth. |
| `STORAGE_ANEXO_RESPUESTA_NOT_FOUND` | Existencia de `ra_respuesta_radicado`. |
| `STORAGE_ANEXO_RESPUESTA_INACTIVE` | Estado de respuesta padre. |
| `STORAGE_ANEXO_RESPUESTA_DUPLICATED` | Tabla `ra_anexos_respuesta` por respuesta + almacen + gabinete. |
| `STORAGE_ANEXO_RESPUESTA_FK_INVALID` | FK y consistencia de padre. |
| `STORAGE_ANEXO_RESPUESTA_INSERT_FAILED` | DapperCrudEngine, auditoria y permisos de tabla. |
| `STORAGE_ANEXO_RESPUESTA_TRANSACTION_FAILED` | Rollback/commit del coordinador. |
| `STORAGE_ANEXO_RESPUESTA_UNEXPECTED` | Dependencias no registradas o excepciones no clasificadas. |

## Temporales

Despues de `CompleteAsync`:

- el archivo temporal final y `metadata.json` quedan disponibles;
- la carpeta `chunks` se elimina si es seguro.

Despues del almacenamiento exitoso:

- `StoragePhysicalPhaseExecutor` limpia la sesion completada con `DeleteCompletedAsync`;
- si falla la limpieza, se registra warning y la respuesta exitosa se conserva.
