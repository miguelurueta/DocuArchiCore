# SCRUM-250 Documento Tecnico Publicable - Anexos de Respuesta

## 1. Resumen

SCRUM-250 extiende StorageEngineV2 para que un documento almacenado pueda quedar asociado, de forma opcional, a una respuesta de radicado mediante la tabla `ra_anexos_respuesta`.

El cambio no crea un endpoint nuevo. El frontend usa el flujo actual de upload temporal y almacenamiento, y agrega la seccion `AnexoRespuesta` solo cuando el documento debe quedar como anexo de una respuesta.

La relacion se crea dentro de la misma transaccion del almacenamiento. Si falla la validacion de la respuesta padre, la validacion de duplicado, la llave foranea o el insert del anexo, se revierte todo el almacenamiento transaccional.

## 2. Alcance

Incluido:

- Contrato opcional `AnexoRespuesta` en `AlmacenarDocumentoRequest`.
- Validacion de `ra_respuesta_radicado`.
- Insercion transaccional en `ra_anexos_respuesta`.
- Deteccion de duplicados.
- Catalogo de errores controlados.
- Reporte operacional de mutacion.
- Limpieza de upload temporal consumido.
- Ajuste de metadata opcional para TRD, expediente y unidad de conservacion.
- Pruebas unitarias, integracion documentada y evidencia E2E.

No incluido:

- Crear columnas nuevas en `ra_anexos_respuesta`.
- Persistir `TipoAdjunto` u `Observacion`.
- Crear endpoint exclusivo para anexos.
- Hacer obligatorio el registro de anexo en todos los almacenamientos.

## 3. Endpoint

El endpoint publico se mantiene:

```http
POST /api/gestor-documental/almacenamiento
```

Flujo previo de upload temporal:

```http
POST /api/gestor-documental/almacenamiento/upload-temporal/init
PUT  /api/gestor-documental/almacenamiento/upload-temporal/{rutaTemporalId}/{archivoTemporalId}/chunk/{chunkIndex}
GET  /api/gestor-documental/almacenamiento/upload-temporal/{rutaTemporalId}/{archivoTemporalId}/status
POST /api/gestor-documental/almacenamiento/upload-temporal/{rutaTemporalId}/{archivoTemporalId}/complete
```

## 4. Contrato Frontend

### 4.1 Payload completo de referencia

```json
{
  "NombreGabinete": "Correspo",
  "RutaTemporalId": "usr_141_5ed1739ccf7d4e8c8d9873af6bb5293f",
  "NombreDocumento": "Anexo respuesta radicado",
  "RequestId": "SCRUM-250-E2E-20260603-001",
  "Documentos": [
    {
      "IdDocumento": "doc-scrum-250-001",
      "ArchivoTemporalId": "af_8ba432e44d2049e99a074140d06db6fd.pdf",
      "NombreOriginal": "small.pdf",
      "Extension": ".pdf",
      "NumeroPaginas": 1
    }
  ],
  "CamposIndexacion": [
    {
      "NombreCampo": "REMITENTE",
      "Valor": "KARINA URUETA MIRANDA",
      "EsObligatorio": true
    },
    {
      "NombreCampo": "ENLASE",
      "Valor": "2500466700035",
      "EsObligatorio": false
    }
  ],
  "Inventario": {
    "IdUsuarioGestion": 169,
    "IdEmpresa": 1,
    "Radicado": "2600466700019",
    "FechaElaboracion": "2026-04-20"
  },
  "Trd": {
    "IdArea": 49,
    "IdSerie": 5,
    "IdSubSerie": 9,
    "IdTipoDocumento": 43,
    "NombreSerie": "COMPROBANTES",
    "NombreSubSerie": "Comprobantes De Egresos",
    "NombreTipoDocumento": "Comprobante De Egreso"
  },
  "Expediente": {
    "IdExpediente": 123,
    "IdTipoExpediente": 2,
    "NombreExpediente": "EXP-2026-001",
    "IdUnidadConservacion": 55,
    "IdTipoUnidadConservacion": 1,
    "NombreUnidadConservacion": "CAJA 12",
    "IdTipoUnidadDocumental": 2,
    "IdClaseDocumento": 10,
    "ClaseDocumento": "DIGITALIZADO"
  },
  "Workflow": {
    "IdTareaWorkflow": 933,
    "IdRuta": 9
  },
  "AnexoRespuesta": {
    "IdRespuestaRadicado": 640,
    "NombreArchivo": "small.pdf",
    "TipoAdjunto": "respuesta",
    "Observacion": "Archivo anexado desde almacenamiento documental"
  },
  "FullText": "Documento asociado como anexo de respuesta",
  "NumeroPaginasDeclaradas": 1
}
```

### 4.2 `AnexoRespuesta`

| Campo | Requerido | Regla |
|---|---:|---|
| `IdRespuestaRadicado` | Si | Debe ser mayor a cero y existir en `ra_respuesta_radicado`. |
| `NombreArchivo` | Si | Nombre original seleccionado por el usuario. No debe ser ruta local. |
| `TipoAdjunto` | No | Metadata funcional. No se persiste. |
| `Observacion` | No | Metadata funcional. No se persiste. |

`NombreArchivo` se normaliza asi:

1. `Trim()`.
2. Rechazo si queda vacio.
3. Rechazo si contiene ruta, separadores o caracteres invalidos.
4. Truncamiento a 120 caracteres antes de persistir.

### 4.3 TRD opcional

`APLICA_TRD=1` significa que el gabinete soporta TRD, no que el frontend este obligado a enviarlo.

| Campo | Columna destino | Requerido |
|---|---|---|
| `IdArea` | `ID_AREA` | No |
| `IdSerie` | `ID_SERIE` | No |
| `IdSubSerie` | `ID_SUB_SERIE` | No |
| `IdTipoDocumento` | `ID_TIPODOCUMENTO` | No |
| `NombreSerie` | `NOMBRESERIE` | No |
| `NombreSubSerie` | `NOMBRESUBSERIE` | No |
| `NombreTipoDocumento` | `TIPODOCUMENTO` | No |

El frontend puede enviar `Trd: null`.

### 4.4 Expediente y unidad opcionales

`ASIGNA_UNIDAD=1` significa que el gabinete soporta expediente/unidad, no que el frontend este obligado a enviarlos.

| Campo | Columna destino | Requerido |
|---|---|---|
| `IdExpediente` | `ID_EXPEDIENTE` | No |
| `NombreExpediente` | `EXPEDIENTE` | No |
| `IdTipoExpediente` | `ID_TIPO_EXPEDIENTE` | No |
| `IdUnidadConservacion` | `ID_UNIDAD_CONSERVACION` | No |
| `NombreUnidadConservacion` | `UNIDADCONSERVA` | No |
| `IdTipoUnidadConservacion` | `ID_TIPO_UNIDAD_CONSERVACION` | No |
| `IdTipoUnidadDocumental` | `ID_TIPO_UNIDAD_DOCUMENTAL` | No |
| `IdClaseDocumento` | `ID_CLASE_DOCUMENTO` | Solo si se informa expediente o unidad |
| `ClaseDocumento` | `CLASEDOCUMENTO` | No |

Reglas:

- `Expediente` puede ser `null`.
- Todos los campos de `Expediente` pueden ser `null`.
- `IdExpediente` e `IdUnidadConservacion` pueden venir juntos.
- Si viene `IdExpediente > 0`, debe venir `IdClaseDocumento > 0`.
- Si viene `IdUnidadConservacion > 0`, debe venir `IdClaseDocumento > 0`.

## 5. Tabla `ra_anexos_respuesta`

Fuente de verdad:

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

Columnas persistidas:

| Columna | Fuente |
|---|---|
| `ra_respuesta_radicado_ID_RESPUESTA_RADICADO` | `AnexoRespuesta.IdRespuestaRadicado` |
| `id_imagen_gabinete` | `IdAlmacen` reservado por StorageEngineV2 |
| `nombre_gabinete` | Gabinete efectivo del almacenamiento |
| `nombre_archivo` | `AnexoRespuesta.NombreArchivo` normalizado |

## 6. Flujo End-to-End

```text
Frontend
  |
  | init/chunk/status/complete
  v
Upload temporal
  |
  | POST /api/gestor-documental/almacenamiento
  v
AlmacenamientoDocumentalController
  |
  v
AlmacenarDocumentoUseCase
  |
  v
DocumentStorageOrchestrator
  |
  v
StorageTransactionCoordinator
  |
  |-- reserva identidad
  |-- inserta gabinete
  |-- inserta inventario si aplica
  |-- actualiza expediente/unidad si vienen informados
  |-- actualiza metadata de gabinete
  |-- inserta indice/workflow si aplica
  |-- valida e inserta ra_anexos_respuesta si AnexoRespuesta existe
  |-- commit
  v
Fase fisica
  |
  |-- copia archivo final
  |-- limpia upload temporal consumido
```

## 7. Componentes Implementados

| Capa | Componente | Responsabilidad |
|---|---|---|
| API | `AlmacenamientoDocumentalController` | Mantiene la ruta publica de almacenamiento. |
| DTO | `AlmacenarDocumentoRequest` | Expone `AnexoRespuesta` opcional. |
| DTO | `AnexoRespuestaStorageDto` | Transporta metadata de anexo. |
| DTO | `ExpedienteStorageDto` | Expone expediente, unidad y tipo unidad documental opcionales. |
| Service | `StorageTransactionCoordinator` | Inserta anexo antes del commit y actualiza metadata de gabinete. |
| Service | `StorageAnexoRespuestaValidator` | Valida payload, padre, duplicado y source-of-truth. |
| Service | `TrdRulesValidator` | Valida TRD opcional sin forzar campos. |
| Service | `ExpedienteUnidadRulesValidator` | Valida expediente/unidad opcionales y clase cuando aplica. |
| Service | `ExpedienteUnidadLegacyService` | Actualiza expediente y unidad si ambos vienen informados. |
| Repository | `RespuestaRadicadoAnexoWriteRepository` | Inserta `ra_anexos_respuesta` usando `DapperCrudEngine` y `QueryOptions`. |
| Model | `RaAnexoRespuesta` | Representa la tabla real. |
| Model | `StorageAnexoRespuestaMutationReport` | Evidencia operacional de insercion o rollback. |

## 8. Reglas de Validacion

### Anexo

| Caso | Resultado |
|---|---|
| `AnexoRespuesta == null` | Flujo normal sin anexo. |
| `IdRespuestaRadicado <= 0` | Error `STORAGE_ANEXO_RESPUESTA_INVALID`. |
| Respuesta padre no existe | Error `STORAGE_ANEXO_RESPUESTA_NOT_FOUND`. |
| Respuesta padre no elegible | Error `STORAGE_ANEXO_RESPUESTA_INACTIVE`. |
| Duplicado respuesta + documento + gabinete | Error `STORAGE_ANEXO_RESPUESTA_DUPLICATED`. |
| FK invalida | Error `STORAGE_ANEXO_RESPUESTA_FK_INVALID`. |

### Metadata base

| Caso | Resultado |
|---|---|
| `Trd == null` | Valido. |
| TRD con ID negativo | Error de TRD invalido. |
| `Expediente == null` | Valido. |
| Expediente con todos sus IDs null | Valido. |
| Expediente y unidad juntos | Valido. |
| Expediente sin clase | Error `EXP_CLASE_REQUIRED`. |
| Unidad sin clase | Error `UNI_CLASE_REQUIRED`. |

## 9. Transaccion y Rollback

La insercion de `ra_anexos_respuesta` participa en la misma conexion y transaccion del almacenamiento.

| Fallo | Resultado |
|---|---|
| Payload invalido | Rollback completo. |
| Schema diferente al source-of-truth | Rollback antes de mutar. |
| Respuesta padre inexistente | Rollback completo. |
| Respuesta padre inactiva/no elegible | Rollback completo. |
| Duplicado | Rollback completo y HTTP 409. |
| FK invalida | Rollback completo. |
| Insert fallido | Rollback completo. |
| Limpieza temporal fallida post-exito | Warning; no revierte almacenamiento exitoso. |

## 10. Errores API

| Codigo | HTTP | `meta.status` |
|---|---:|---|
| `STORAGE_ANEXO_RESPUESTA_INVALID` | 400 | `validation` |
| `STORAGE_ANEXO_RESPUESTA_NOT_FOUND` | 404 | `business` |
| `STORAGE_ANEXO_RESPUESTA_INACTIVE` | 409 | `business` |
| `STORAGE_ANEXO_RESPUESTA_DUPLICATED` | 409 | `business` |
| `STORAGE_ANEXO_RESPUESTA_FK_INVALID` | 409 | `business` |
| `STORAGE_ANEXO_RESPUESTA_INSERT_FAILED` | 500 | `error` |
| `STORAGE_ANEXO_RESPUESTA_TRANSACTION_FAILED` | 500 | `error` |
| `STORAGE_ANEXO_RESPUESTA_UNEXPECTED` | 500 | `error` |

## 11. Observabilidad

Se registran logs estructurados para:

- metadata de anexo detectada;
- validacion de anexo;
- validacion de padre;
- deteccion de duplicado;
- inicio y fin de insert;
- rollback;
- commit;
- limpieza temporal post-consumo.

El reporte `StorageAnexoRespuestaMutationReport` conserva:

- `RequestId`;
- `IdRespuestaRadicado`;
- `IdAlmacen`;
- `NombreGabinete`;
- `NombreArchivo`;
- `RowsAffected`;
- `AnexoRespuestaCreated`;
- `RollbackExecuted`;
- `DuplicateDetected`;
- `MutationStep`;
- `DurationMs`.

## 12. Contrato de salida versionado SCRUM-302

SCRUM-302 no cambia el request de almacenamiento ni las reglas de `AnexoRespuesta`; solo organiza la respuesta exitosa en bloques versionables. Para integraciones frontend nuevas, el identificador resultante debe leerse desde `data.Documento.IdAlmacen`, no desde `data.IdAlmacen`.

Shape vigente:

```json
{
  "success": true,
  "message": "OK",
  "data": {
    "Documento": {
      "IdAlmacen": 9985,
      "IdRegistroProduccionDocumental": 23063,
      "NombreArchivoFinal": "DIG00009985.pdf"
    },
    "AnexoRespuesta": {
      "IdAnexoRespuesta": 150,
      "IdRespuestaRadicado": 672,
      "IdAlmacen": 9985,
      "NombreGabinete": "CORRESPO",
      "NombreArchivo": "small.pdf",
      "Created": true
    },
    "Indice": {
      "ProviderKey": "RADICACION",
      "Resolved": true,
      "SourceTrace": "expediente_archivo"
    },
    "Workflow": {
      "LogInserted": true,
      "IdTareaWorkflow": 933,
      "IdRutaWorkflow": 9
    }
  },
  "meta": {
    "Status": "success",
    "RequestId": "scrum-282-radicacion-provider-usr_141_ce9e1e2d31d44bbe95308d3d391c0b6c",
    "ResponseVersion": "1.1"
  },
  "errors": []
}
```

Reglas:

- `data.Documento` siempre existe en exito.
- `data.AnexoRespuesta` solo aparece si se creo o reporto relacion de anexo.
- `data.Indice` solo aparece si el backend ya resolvio provider/indice.
- `data.Workflow` solo aparece si el flujo reporta evidencia workflow.
- `meta.ResponseVersion` es obligatorio y vale `1.1`.
- `meta.RequestId` reemplaza cualquier lectura legacy de `data.RequestId`.

## 13. Evidencia de Pruebas

Pruebas unitarias enfocadas ejecutadas:

```text
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~StorageValidationPipelineTests|FullyQualifiedName~ExpedienteUnidadLegacyBuilderTests|FullyQualifiedName~ExpedienteUnidadLegacyServiceTests" --no-restore
```

Resultado:

```text
Correctas - Con error: 0, Superado: 26, Omitido: 0, Total: 26
```

E2E real ejecutado con `Tools/e2e-agent`:

- Gabinete: `Correspo`.
- `IdRespuestaRadicado`: `640`.
- Flujo completo con TRD + expediente + unidad + anexo: reporte `api-e2e-auto-20260604T000621Z`, `idAlmacen=9933`, `idRegistroProduccion=22995`, `idIndice=4821`, `anexoRelationCreated=True`.
- Flujo con anexo y sin TRD/expediente/unidad: reporte `api-e2e-auto-20260604T000836Z`, `idAlmacen=9934`, `idRegistroProduccion=22996`, `anexoRelationCreated=True`.
- Flujo sin anexo y sin TRD/expediente/unidad: reporte `api-e2e-auto-20260604T000852Z`, `idAlmacen=9935`, `idRegistroProduccion=22997`, `anexoRelationCreated=False`.
- Corridas de confirmación:
  - `api-e2e-auto-20260604T003042Z` (TRD+expediente+unidad+anexo) -> 200 en `/almacenamiento`, `anexoRelationCreated=True`.
  - `api-e2e-auto-20260604T003056Z` (anexo sin TRD/expediente/unidad) -> 200 en `/almacenamiento`, `anexoRelationCreated=True`.
  - `api-e2e-auto-20260604T003058Z` (sin anexo) -> 200 en `/almacenamiento`, `anexoRelationCreated=False`.
  - `api-e2e-auto-20260604T004250Z` (TRD+expediente+unidad+anexo) -> 200 en `/almacenamiento`, `anexoRelationCreated=True`, `status=passed` con `--allow-destructive`.
  - `api-e2e-auto-20260604T004301Z` (anexo sin TRD/expediente/unidad) -> 200 en `/almacenamiento`, `anexoRelationCreated=True`, `status=passed` con `--allow-destructive`.
  - `api-e2e-auto-20260604T004256Z` (sin anexo y sin TRD/expediente/unidad) -> 200 en `/almacenamiento`, `anexoRelationCreated=False`, `status=passed` con `--allow-destructive`.
- Unidad confirmada en la prueba completa: `IdUnidadConservacion=27`, `NombreUnidadConservacion=161200000019`.
- `nombre_archivo`: `small.pdf`.
- Limpieza temporal consumida verificada en disco: las rutas `usr_141_30cf2a32e0b34bab8029d755610f0fd2`, `usr_141_7452e3e3c8e04dd19e866d02f2573420` y `usr_141_f8439f0d5cea4042a8ed1d5145987846` no existen despues del almacenamiento exitoso.
- Cuando se ejecuta `flow:auto` sin `--allow-destructive`, el reporte final queda en `needs_input` por política del agente al bloquear `DELETE`. Al habilitar `--allow-destructive`, el flujo completa con `status=passed`.

Concurrencia (`flow:load`):

- Corrida: `api-e2e-load-20260604T004308Z-almacenamiento`.
- `users=3`, `iterations=2`, `durationMs=2510`.
- `passed=30`, `businessOrValidation=6`, `unexpected500=0`, `errorRate=0`.
- `throughputPerSecond=14.34`.
- `/DELETE /upload-temporal/...` clasificado como `businessOrValidation` en 6 solicitudes por estado de idempotencia de temporal consumido.

## 14. Documentos de Soporte No Final

Los siguientes documentos quedan fuera de `Arquitectura-Final` como respaldo especializado de trabajo. No son la fuente publicable principal:

- `../StorageEngine/SCRUM-250-Arquitectura-AnexosRespuesta.md`
- `../StorageEngine/SCRUM-250-Implementacion-Detallada-AnexosRespuesta.md`
- `../StorageEngine/SCRUM-250-Pruebas-AnexosRespuesta.md`
- `../StorageEngine/SCRUM-250-Observabilidad-AnexosRespuesta.md`
- `../StorageEngine/SCRUM-250-ADR-AnexosRespuesta.md`
- `../StorageEngine/SCRUM-250-Metadata.md`

## 15. Estado

Estado tecnico:

- Implementacion aplicada.
- OpenSpec sincronizado.
- Documentacion consolidada.
- Pruebas enfocadas exitosas.
- E2E positivo documentado.

Validacion OpenSpec:

```text
openspec.cmd validate scrum-250-implementacion-anexo-respuesta-almacenam
Change 'scrum-250-implementacion-anexo-respuesta-almacenam' is valid
```
