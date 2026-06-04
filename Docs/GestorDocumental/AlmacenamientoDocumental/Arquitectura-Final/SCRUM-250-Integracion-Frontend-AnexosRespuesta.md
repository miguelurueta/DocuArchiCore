# SCRUM-250 Integracion Frontend End-to-End - Anexos de Respuesta

## 1. Objetivo

Este documento describe el flujo completo que debe ejecutar el frontend para almacenar un archivo y asociarlo opcionalmente como anexo de una respuesta de radicado mediante `AnexoRespuesta`.

El flujo no inicia en `POST /api/gestor-documental/almacenamiento`. Antes de esa llamada, el frontend debe crear y completar un upload temporal:

```text
login/token
  -> init upload temporal
  -> subir chunk(s)
  -> consultar status
  -> complete upload temporal
  -> almacenamiento final con AnexoRespuesta
```

## 2. Seguridad

Todos los endpoints requieren JWT:

```http
Authorization: Bearer {jwt}
```

Claims esperados por la API:

| Claim | Uso |
|---|---|
| `usuarioid` | Dueño del upload temporal y usuario de almacenamiento. |
| `defaulalias` | Alias de base de datos para resolver gabinete, metadata y transaccion. |

El mismo usuario/token que inicia el upload temporal debe usar `chunk`, `status`, `complete` y el almacenamiento final.

## 3. Flujo Completo

| Paso | Endpoint | Resultado que alimenta el siguiente paso |
|---:|---|---|
| 1 | `POST /api/gestor-documental/almacenamiento/upload-temporal/init` | Devuelve `RutaTemporalId`, `ArchivoTemporalId`, `ChunkSizeBytes`. |
| 2 | `PUT /api/gestor-documental/almacenamiento/upload-temporal/{rutaTemporalId}/{archivoTemporalId}/chunk/{chunkIndex}` | Sube bytes del archivo. |
| 3 | `GET /api/gestor-documental/almacenamiento/upload-temporal/{rutaTemporalId}/{archivoTemporalId}/status` | Confirma chunks recibidos/pendientes. |
| 4 | `POST /api/gestor-documental/almacenamiento/upload-temporal/{rutaTemporalId}/{archivoTemporalId}/complete` | Ensambla y deja el archivo temporal en estado `Completed`. |
| 5 | `POST /api/gestor-documental/almacenamiento` | Consume el temporal y, si viene `AnexoRespuesta`, inserta `ra_anexos_respuesta`. |

## 4. Paso 1 - Inicializar Upload Temporal

Endpoint:

```http
POST /api/gestor-documental/almacenamiento/upload-temporal/init
Content-Type: application/json
```

Request:

```json
{
  "NombreOriginal": "respuesta-firmada-usuario-final-version-larga.pdf",
  "TamanoBytes": 48216,
  "Extension": ".pdf",
  "HashSha256Esperado": null,
  "NumeroChunks": 1
}
```

Campos:

| Campo | Requerido | Regla |
|---|---:|---|
| `NombreOriginal` | Si | Nombre del archivo seleccionado por el usuario, sin ruta local. |
| `TamanoBytes` | Si | Tamano real del archivo en bytes. |
| `Extension` | Si | Extension real, por ejemplo `.pdf`. |
| `HashSha256Esperado` | No | Si se envia, `complete` valida el hash final. |
| `NumeroChunks` | Si | Total de chunks que el frontend enviara. |

Response esperado:

```json
{
  "success": true,
  "message": "OK",
  "data": {
    "RutaTemporalId": "usr_141_9e9a4fcd8f7a4f0bb7f7f4df0e7a1234",
    "ArchivoTemporalId": "af_89a11a7c81424d4e8f9bb5a821f6b901.pdf",
    "ChunkSizeBytes": 10485760,
    "Estado": "Initialized"
  },
  "errors": []
}
```

El frontend debe conservar:

- `RutaTemporalId`
- `ArchivoTemporalId`
- `ChunkSizeBytes`
- `NombreOriginal`

`NombreOriginal` se reutiliza en:

- `Documentos[0].NombreOriginal`
- `AnexoRespuesta.NombreArchivo`

## 5. Paso 2 - Subir Chunks

Endpoint:

```http
PUT /api/gestor-documental/almacenamiento/upload-temporal/{rutaTemporalId}/{archivoTemporalId}/chunk/{chunkIndex}
Content-Type: application/octet-stream
X-Total-Chunks: {numeroChunks}
```

Reglas:

- `chunkIndex` inicia en `0`.
- Cada request envia solo los bytes del chunk.
- `X-Total-Chunks` debe coincidir con `NumeroChunks` enviado en `init`.
- El tamano de cada chunk debe respetar `ChunkSizeBytes`, salvo el ultimo chunk, que puede ser menor.

Ejemplo para archivo de un solo chunk:

```http
PUT /api/gestor-documental/almacenamiento/upload-temporal/usr_141_9e9a4fcd8f7a4f0bb7f7f4df0e7a1234/af_89a11a7c81424d4e8f9bb5a821f6b901.pdf/chunk/0
Authorization: Bearer {jwt}
Content-Type: application/octet-stream
X-Total-Chunks: 1
```

Response esperado:

```json
{
  "success": true,
  "message": "OK",
  "data": {
    "chunkIndex": 0
  },
  "errors": []
}
```

## 6. Paso 3 - Consultar Status

Endpoint:

```http
GET /api/gestor-documental/almacenamiento/upload-temporal/{rutaTemporalId}/{archivoTemporalId}/status
```

Response esperado:

```json
{
  "success": true,
  "message": "OK",
  "data": {
    "Estado": "Uploading",
    "ChunksRecibidos": [0],
    "ChunksPendientes": [],
    "TamanoRecibidoBytes": 48216
  },
  "errors": []
}
```

El frontend debe validar:

- `ChunksPendientes` vacio antes de llamar `complete`.
- `TamanoRecibidoBytes` igual al tamano del archivo.

## 7. Paso 4 - Completar Upload Temporal

Endpoint:

```http
POST /api/gestor-documental/almacenamiento/upload-temporal/{rutaTemporalId}/{archivoTemporalId}/complete
```

Response esperado:

```json
{
  "success": true,
  "message": "OK",
  "data": {
    "Estado": "Completed"
  },
  "errors": []
}
```

Despues de `Completed`, el frontend ya puede llamar el almacenamiento final usando el mismo `RutaTemporalId` y `ArchivoTemporalId`.

## 8. Paso 5 - Almacenamiento Final con Anexo

Endpoint:

```http
POST /api/gestor-documental/almacenamiento
Content-Type: application/json
```

Request completo:

```json
{
  "NombreGabinete": "Correspo",
  "RutaTemporalId": "usr_141_9e9a4fcd8f7a4f0bb7f7f4df0e7a1234",
  "NombreDocumento": "Respuesta radicado con soporte",
  "RequestId": "SCRUM-250-E2E-20260603-001",
  "Documentos": [
    {
      "IdDocumento": "doc-scrum-250-001",
      "ArchivoTemporalId": "af_89a11a7c81424d4e8f9bb5a821f6b901.pdf",
      "NombreOriginal": "respuesta-firmada-usuario-final-version-larga.pdf",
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
    },
    {
      "NombreCampo": "DESTINATARIO",
      "Valor": "Carolina Cruz Villareal Nunes",
      "EsObligatorio": false
    },
    {
      "NombreCampo": "NUMERORADICA",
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
    "IdExpediente": 143,
    "IdTipoExpediente": null,
    "NombreExpediente": "1800000176",
    "IdUnidadConservacion": 27,
    "IdTipoUnidadConservacion": null,
    "NombreUnidadConservacion": "161200000019",
    "IdTipoUnidadDocumental": null,
    "IdClaseDocumento": 10,
    "ClaseDocumento": "DOCUMENTO DIGITALIZADO"
  },
  "Workflow": {
    "IdTareaWorkflow": 933,
    "IdRuta": 9
  },
  "AnexoRespuesta": {
    "IdRespuestaRadicado": 640,
    "NombreArchivo": "respuesta-firmada-usuario-final-version-larga.pdf",
    "TipoAdjunto": "respuesta",
    "Observacion": "Archivo cargado desde el front para anexar a respuesta"
  },
  "FullText": "Documento asociado como anexo de respuesta",
  "NumeroPaginasDeclaradas": 1
}
```

Relacion entre pasos:

| Valor | De donde sale | Donde se usa |
|---|---|---|
| `RutaTemporalId` | Response de `init` | Raiz del request final. |
| `ArchivoTemporalId` | Response de `init` | `Documentos[].ArchivoTemporalId`. |
| `NombreOriginal` | Archivo seleccionado por usuario | `Documentos[].NombreOriginal` y `AnexoRespuesta.NombreArchivo`. |
| `NumeroPaginas` | Analisis del front o metadato conocido | `Documentos[].NumeroPaginas`. |
| `IdRespuestaRadicado` | Contexto de respuesta de radicado | `AnexoRespuesta.IdRespuestaRadicado`. |

El ejemplo anterior corresponde a una corrida E2E real de SCRUM-250 con `NombreGabinete=Correspo`, `IdRespuestaRadicado=640`, `IdTareaWorkflow=933`, `IdRuta=9`, `IdExpediente=143`, `IdUnidadConservacion=27` y `NombreUnidadConservacion=161200000019`.

## 9. `AnexoRespuesta.NombreArchivo`

`AnexoRespuesta.NombreArchivo` debe venir del frontend y representa el nombre original del archivo seleccionado por el usuario.

Reglas:

- Enviar solo el nombre, no la ruta local.
- No enviar `C:\...`, `/...` ni subdirectorios.
- Puede superar 120 caracteres; backend lo trunca a 120 antes de persistir.
- No enviar vacio o solo espacios.
- No enviar caracteres invalidos de nombre de archivo.

El backend no usa como fallback `DIG00000000.pdf`, porque ese nombre es fisico interno de gabinete y no representa el nombre visto por el usuario.

## 10. Metadata Opcional de Gabinete

`Trd` y `Expediente` son metadata opcional del gabinete. Que el gabinete tenga columnas como `ID_AREA`, `ID_SERIE`, `ID_EXPEDIENTE`, `EXPEDIENTE`, `ID_UNIDAD_CONSERVACION` o `UNIDADCONSERVA` no significa que el frontend este obligado a enviar valores.

### 10.1 `Trd`

| Campo | Destino legacy | Requerido |
|---|---|---|
| `IdArea` | `ID_AREA` | No |
| `IdSerie` | `ID_SERIE` | No |
| `IdSubSerie` | `ID_SUB_SERIE` | No |
| `IdTipoDocumento` | `ID_TIPODOCUMENTO` | No |
| `NombreSerie` | `NOMBRESERIE` | No |
| `NombreSubSerie` | `NOMBRESUBSERIE` | No |
| `NombreTipoDocumento` | `TIPODOCUMENTO` | No |

Si el usuario no selecciona TRD, el frontend puede enviar `Trd: null`.

### 10.2 `Expediente`

| Campo | Destino legacy | Requerido |
|---|---|---|
| `IdExpediente` | `ID_EXPEDIENTE` | No |
| `NombreExpediente` | `EXPEDIENTE` | No |
| `IdTipoExpediente` | `ID_TIPO_EXPEDIENTE` | No |
| `IdUnidadConservacion` | `ID_UNIDAD_CONSERVACION` | No |
| `NombreUnidadConservacion` | `UNIDADCONSERVA` | No |
| `IdTipoUnidadConservacion` | `ID_TIPO_UNIDAD_CONSERVACION` | No |
| `IdTipoUnidadDocumental` | `ID_TIPO_UNIDAD_DOCUMENTAL` | No |
| `IdClaseDocumento` | `ID_CLASE_DOCUMENTO` | Solo si se envia expediente o unidad |
| `ClaseDocumento` | `CLASEDOCUMENTO` | No |

Reglas:

- `Expediente` puede ser `null`.
- Todos los campos internos pueden ser `null`.
- `IdExpediente` e `IdUnidadConservacion` pueden venir juntos.
- Si viene `IdExpediente`, enviar tambien `NombreExpediente` cuando el front lo tenga.
- Si viene `IdUnidadConservacion`, enviar tambien `NombreUnidadConservacion` cuando el front lo tenga.
- Si viene `IdExpediente` o `IdUnidadConservacion`, `IdClaseDocumento` debe venir mayor a cero.

## 11. Respuesta Esperada del Almacenamiento Final

```json
{
  "success": true,
  "message": "Documento almacenado correctamente",
  "data": {
    "IdAlmacen": 9931,
    "IdRegistroProduccionDocumental": 5001,
    "NombreArchivoFinal": "DIG00009931.pdf",
    "RequestId": "SCRUM-250-E2E-20260603-001",
    "Estado": "Completed"
  },
  "meta": {
    "Status": "success",
    "RequestId": "SCRUM-250-E2E-20260603-001"
  },
  "errors": []
}
```

Cuando `AnexoRespuesta` viene informado y la transaccion confirma, debe existir una fila en `ra_anexos_respuesta` con:

| Columna | Valor |
|---|---|
| `ra_respuesta_radicado_ID_RESPUESTA_RADICADO` | `AnexoRespuesta.IdRespuestaRadicado` |
| `id_imagen_gabinete` | `data.IdAlmacen` |
| `nombre_gabinete` | `NombreGabinete` |
| `nombre_archivo` | `AnexoRespuesta.NombreArchivo` normalizado/truncado |

## 12. Limpieza Temporal

Despues de almacenamiento exitoso:

- El backend consume el archivo temporal.
- La fase fisica ejecuta limpieza del upload temporal completado.
- El frontend no debe reutilizar el mismo `RutaTemporalId`/`ArchivoTemporalId` para otro almacenamiento.
- Si el almacenamiento final falla antes de consumir el archivo, el temporal puede quedar disponible para diagnostico/reintento segun la politica del backend.

## 13. Errores Esperados

| Codigo | HTTP | `meta.status` | Causa comun |
|---|---:|---|---|
| `STORAGE_ANEXO_RESPUESTA_INVALID` | 400 | `validation` | ID respuesta invalido, gabinete invalido, nombre archivo vacio o ruta. |
| `STORAGE_ANEXO_RESPUESTA_NOT_FOUND` | 404 | `business` | No existe `ra_respuesta_radicado`. |
| `STORAGE_ANEXO_RESPUESTA_INACTIVE` | 409 | `business` | Respuesta padre no elegible. |
| `STORAGE_ANEXO_RESPUESTA_DUPLICATED` | 409 | `business` | Ya existe relacion para respuesta + documento + gabinete. |
| `STORAGE_ANEXO_RESPUESTA_FK_INVALID` | 409 | `business` | Fallo de llave foranea. |
| `STORAGE_ANEXO_RESPUESTA_INSERT_FAILED` | 500 | `error` | Fallo al insertar relacion. |
| `TemporaryUploadFailed` | 400 | `validation/error` | Init, chunk, status o complete fallo. |

## 14. Checklist Frontend

- Obtener JWT vigente antes de iniciar.
- Calcular `TamanoBytes`, `NumeroChunks` y, si aplica, `HashSha256Esperado`.
- Ejecutar `init` y conservar `RutaTemporalId`/`ArchivoTemporalId`.
- Enviar chunks con `Content-Type: application/octet-stream`.
- Enviar `X-Total-Chunks` en cada chunk.
- Consultar `status` hasta que no haya pendientes.
- Ejecutar `complete`.
- Usar `RutaTemporalId` y `ArchivoTemporalId` devueltos por `init` en el almacenamiento final.
- Enviar `AnexoRespuesta` solo si se quiere crear relacion con respuesta.
- Enviar `AnexoRespuesta.NombreArchivo` desde el archivo seleccionado por el usuario.
- No enviar rutas locales completas.
- Guardar `RequestId` para soporte.
