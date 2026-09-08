# SCRUM-250 Documento Tecnico Frontend - Anexos de Respuesta desde Workflow

## 1. Objetivo

Este documento describe el flujo frontend para cargar un archivo y almacenarlo como documento anexo asociado a una respuesta de radicado desde modulo workflow, usando StorageEngineV2.

El flujo tiene dos fases obligatorias:

```text
1. Cargar archivo a temporal.
2. Consumir temporal para almacenar el anexo.
```

## 2. Seguridad

Todos los endpoints requieren JWT:

```http
Authorization: Bearer {jwt}
```

El mismo token debe usarse durante todo el flujo:

```text
init upload
chunk upload
status
complete
almacenamiento final
```

## 3. Flujo Oficial

```text
Frontend
  -> POST upload-temporal/init
  -> PUT upload-temporal/{rutaTemporalId}/{archivoTemporalId}/chunk/{chunkIndex}
  -> GET upload-temporal/{rutaTemporalId}/{archivoTemporalId}/status
  -> POST upload-temporal/{rutaTemporalId}/{archivoTemporalId}/complete
  -> POST /api/gestor-documental/almacenamiento
```

## 4. Inicializar Upload Temporal

Endpoint:

```http
POST /api/gestor-documental/almacenamiento/upload-temporal/init
Content-Type: application/json
```

Request:

```json
{
  "NombreOriginal": "soporte-respuesta.pdf",
  "TamanoBytes": 48216,
  "Extension": ".pdf",
  "HashSha256Esperado": null,
  "NumeroChunks": 1
}
```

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

```text
RutaTemporalId
ArchivoTemporalId
ChunkSizeBytes
```

## 5. Subir Chunks

Endpoint:

```http
PUT /api/gestor-documental/almacenamiento/upload-temporal/{rutaTemporalId}/{archivoTemporalId}/chunk/{chunkIndex}
Content-Type: application/octet-stream
X-Total-Chunks: {totalChunks}
```

Reglas:

- `chunkIndex` inicia en `0`.
- `X-Total-Chunks` es obligatorio.
- Cada request envia solo bytes del chunk.
- El ultimo chunk puede ser menor que `ChunkSizeBytes`.

## 6. Consultar Estado

Endpoint:

```http
GET /api/gestor-documental/almacenamiento/upload-temporal/{rutaTemporalId}/{archivoTemporalId}/status
```

Antes de continuar, validar:

```json
{
  "ChunksPendientes": []
}
```

## 7. Completar Upload Temporal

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

## 8. Almacenar Documento Anexo

Endpoint:

```http
POST /api/gestor-documental/almacenamiento
Content-Type: application/json
```

Request:

```json
{
  "NombreGabinete": "CORRESPO",
  "RutaTemporalId": "usr_141_9e9a4fcd8f7a4f0bb7f7f4df0e7a1234",
  "NombreDocumento": "Anexo workflow respuesta 2600466700021",
  "RequestId": "workflow-anexo-2600466700021-001",
  "Documentos": [
    {
      "IdDocumento": "wf-anexo-001",
      "ArchivoTemporalId": "af_89a11a7c81424d4e8f9bb5a821f6b901.pdf",
      "NombreOriginal": "soporte-respuesta.pdf",
      "Extension": ".pdf",
      "NumeroPaginas": 1
    }
  ],
  "Trd": {
    "IdTipoDocumento": 43,
    "NombreTipoDocumento": "Comprobante De Egreso"
  },
  "CabinetIndexSeed": {
    "SourceModule": "RADICACION",
    "ProviderKey": "RADICACION",
    "Version": "1.0.0",
    "Payload": {
      "ModoResolucion": "RespuestaRadicado"
    }
  },
  "AnexoRespuesta": {
    "IdRespuestaRadicado": 672,
    "NombreArchivo": "soporte-respuesta.pdf",
    "TipoAdjunto": "respuesta",
    "Observacion": "Anexo cargado desde workflow"
  },
  "NumeroPaginasDeclaradas": 1
}
```

## 9. Campos Clave

| Campo | Fuente | Observacion |
|---|---|---|
| `RutaTemporalId` | Response de `init` | Obligatorio en request final. |
| `ArchivoTemporalId` | Response de `init` | Va en `Documentos[0]`. |
| `NombreOriginal` | Archivo seleccionado | Solo nombre, sin ruta local. |
| `AnexoRespuesta.NombreArchivo` | Archivo seleccionado | Igual a `file.name`. |
| `AnexoRespuesta.IdRespuestaRadicado` | Contexto workflow/respuesta | Relaciona el anexo. |
| `Trd.IdTipoDocumento` | Configuracion TRD del flujo | Requerido por provider actual. |
| `Trd.NombreTipoDocumento` | Configuracion TRD del flujo | Requerido por provider actual. |
| `CabinetIndexSeed.ProviderKey` | Constante | `RADICACION`. |
| `CabinetIndexSeed.Payload.ModoResolucion` | Constante para este caso | `RespuestaRadicado`. |

## 10. Response Esperado

Contrato versionado por bloques:

```json
{
  "success": true,
  "message": "OK",
  "data": {
    "Documento": {
      "IdAlmacen": 9967,
      "IdRegistroProduccionDocumental": 23040,
      "NombreArchivoFinal": "DIG00009967.pdf"
    },
    "AnexoRespuesta": {
      "IdAnexoRespuesta": 150,
      "IdRespuestaRadicado": 672,
      "IdAlmacen": 9967,
      "NombreGabinete": "CORRESPO",
      "NombreArchivo": "soporte-respuesta.pdf",
      "Created": true
    },
    "Indice": {
      "ProviderKey": "RADICACION",
      "Resolved": true,
      "SourceTrace": "ra_respuesta_radicado"
    },
    "Workflow": {
      "LogInserted": true,
      "IdTareaWorkflow": 933,
      "IdRutaWorkflow": 9
    }
  },
  "meta": {
    "Status": "success",
    "RequestId": "workflow-anexo-2600466700021-001",
    "ResponseVersion": "1.1"
  },
  "errors": []
}
```

Reglas de consumo:

- `data.Documento` debe estar presente en respuesta exitosa.
- `data.AnexoRespuesta` aparece cuando el backend creo la relacion de anexo.
- `data.Indice` aparece cuando backend resolvio indice/provider.
- `data.Workflow` aparece cuando aplica workflow.
- `meta.ResponseVersion` identifica el contrato de salida.

## 11. Consideraciones Frontend

- No enviar rutas locales como `C:\archivo.pdf`.
- No reutilizar `RutaTemporalId` ni `ArchivoTemporalId` despues de almacenamiento exitoso.
- Generar `RequestId` unico por intento.
- Mostrar error funcional usando `errors[0].UserMessage` si existe.
- Si `success === false`, no asumir que el anexo fue creado.
- Si `data.AnexoRespuesta.Created === true`, la relacion fue creada correctamente.

## 12. Manejo Basico de Error

```ts
if (!response.success) {
  const error = response.errors?.[0];
  throw new Error(error?.UserMessage ?? response.message ?? "Error almacenando anexo");
}
```

## 13. Resultado Funcional

Cuando el flujo es exitoso:

- El archivo queda almacenado en gabinete `CORRESPO`.
- El backend genera el nombre fisico final.
- Se crea relacion en `ra_anexos_respuesta`.
- El frontend recibe datos del documento y del anexo creado.

