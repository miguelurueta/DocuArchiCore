# SCRUM-250 Arquitectura Anexos de Respuesta

## Continuidad del contrato — SCRUM-498

La corrección de [SCRUM-498](Core/SCRUM-498-anexos-respuesta-estado-inicial/01-Resumen.md) permite anexos con padre existente, ID positivo y estado de respuesta inicial `0`, sin exigir formalización ni documento definitivo. Los estados negativos y la aprobación negativa conservan su rechazo independiente; un estado nulo conserva la compatibilidad previa. Esta precisión sustituye la equivalencia entre estado inicial e inactividad en el contrato vigente.

Los resultados y evidencias originales de este documento se conservan como historial de SCRUM-250; no representan una reejecución de SCRUM-498. Las pruebas, contratos, diagramas y resultados de la corrección tienen su propia carpeta técnica enlazada. La discrepancia H-01 de catálogo/status se caracteriza allí y no se repara implícitamente.


## Objetivo

SCRUM-250 agrega a StorageEngineV2 la capacidad opcional de relacionar el documento almacenado con una respuesta de radicado mediante la tabla `ra_anexos_respuesta`.

La relacion se crea dentro de la misma transaccion de almacenamiento. Si falla la validacion, la busqueda de la respuesta padre, la validacion de duplicado, la llave foranea o el insert, se revierte todo el almacenamiento transaccional.

## Ruta API

No se crea un endpoint nuevo. El contrato se extiende en la ruta existente:

```http
POST /api/gestor-documental/almacenamiento
```

La carga temporal previa mantiene el flujo actual:

```http
POST   /api/gestor-documental/almacenamiento/upload-temporal/init
PUT    /api/gestor-documental/almacenamiento/upload-temporal/{rutaTemporalId}/{archivoTemporalId}/chunk/{chunkIndex}
GET    /api/gestor-documental/almacenamiento/upload-temporal/{rutaTemporalId}/{archivoTemporalId}/status
POST   /api/gestor-documental/almacenamiento/upload-temporal/{rutaTemporalId}/{archivoTemporalId}/complete
DELETE /api/gestor-documental/almacenamiento/upload-temporal/{rutaTemporalId}/{archivoTemporalId}
```

## Componentes

| Capa | Componente | Responsabilidad |
|---|---|---|
| API | `AlmacenamientoDocumentalController` | Recibe el request existente de almacenamiento. |
| DTO | `AlmacenarDocumentoRequest` | Expone `AnexoRespuesta` como seccion opcional. |
| DTO | `AnexoRespuestaStorageDto` | Transporta `IdRespuestaRadicado`, `NombreArchivo`, `TipoAdjunto`, `Observacion`. |
| Service | `AlmacenarDocumentoUseCase` | Construye `StorageContext` y traduce errores SCRUM-250 a `AppResponses`. |
| Service | `StorageTransactionCoordinator` | Ejecuta la transaccion y crea la relacion antes del commit. |
| Service | `StorageAnexoRespuestaValidator` | Valida payload, padre y source-of-truth. |
| Service | `StorageAnexoRespuestaErrorFactory` | Construye errores seguros para API. |
| Service | `StorageAnexoRespuestaMutationReportBuilder` | Genera reporte operacional de la mutacion. |
| Repository | `RespuestaRadicadoAnexoWriteRepository` | Valida padre, duplicado, schema e inserta con `DapperCrudEngine`. |
| Model | `RaAnexoRespuesta` | Modelo de tabla real `ra_anexos_respuesta`. |
| Model | `StorageAnexoRespuestaMutationReport` | Evidencia operacional de insercion/rollback. |

## Tabla fuente de verdad

```sql
CREATE TABLE ra_anexos_respuesta (
  id_anexo_respuesta int(10) NOT NULL AUTO_INCREMENT,
  ra_respuesta_radicado_ID_RESPUESTA_RADICADO int(10) unsigned NOT NULL,
  id_imagen_gabinete int(10) NOT NULL,
  nombre_gabinete varchar(10) NOT NULL,
  nombre_archivo varchar(120) NOT NULL,
  PRIMARY KEY (id_anexo_respuesta),
  KEY ra_anexos_respuesta_FKIndex1 (ra_respuesta_radicado_ID_RESPUESTA_RADICADO),
  CONSTRAINT ra_anexos_respuesta_ibfk_1
    FOREIGN KEY (ra_respuesta_radicado_ID_RESPUESTA_RADICADO)
    REFERENCES ra_respuesta_radicado (ID_RESPUESTA_RADICADO)
    ON DELETE CASCADE
    ON UPDATE CASCADE
);
```

Solo se persisten estas columnas:

- `ra_respuesta_radicado_ID_RESPUESTA_RADICADO`
- `id_imagen_gabinete`
- `nombre_gabinete`
- `nombre_archivo`

`TipoAdjunto` y `Observacion` son metadata funcional del front. No se persisten porque la tabla real no tiene columnas para esos datos.

## Decision de nombre de archivo

`AnexoRespuesta.NombreArchivo` representa el nombre original que el usuario selecciono/subio en el frontend. El backend no usa como fallback el nombre fisico de gabinete `DIG...`.

La normalizacion aplicada es:

1. `Trim()`.
2. Validar que no quede vacio.
3. Rechazar rutas o caracteres invalidos.
4. Truncar a 120 caracteres antes de persistir.

## Diagramas

- [Secuencia](SCRUM-250-Diagramas-AnexosRespuesta/SCRUM-250-Secuencia-AnexosRespuesta.mmd)
- [Clases](SCRUM-250-Diagramas-AnexosRespuesta/SCRUM-250-Clases-AnexosRespuesta.mmd)
- [Estados](SCRUM-250-Diagramas-AnexosRespuesta/SCRUM-250-Estados-AnexosRespuesta.mmd)
