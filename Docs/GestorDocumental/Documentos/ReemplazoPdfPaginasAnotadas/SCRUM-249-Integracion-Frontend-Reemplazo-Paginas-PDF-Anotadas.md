# SCRUM-249 Integración Frontend Reemplazo Páginas PDF Anotadas

## 1. Objetivo Frontend
Permitir que el frontend suba uno o varios PDFs anotados de una sola página por chunks y luego ejecute el reemplazo físico de páginas específicas del PDF almacenado en gabinete.

Este flujo no reemplaza el documento completo enviado por el frontend. El backend abre el PDF original, reemplaza solo las páginas indicadas y genera un PDF final usando iText/iText7.

## 2. Seguridad
- Header obligatorio en todas las APIs: `Authorization: Bearer {jwt}`
- Claims mínimos en JWT:
- `defaulalias`
- `usuarioid`
- Si el PDF original requiere contrasena, el frontend puede enviar `OriginalPdfPassword` solo en el request final de reemplazo. No debe guardar esta clave en `localStorage`, `sessionStorage`, logs del navegador ni telemetria.

## 3. APIs del módulo Reemplazo Páginas PDF Anotadas
- `POST /api/gestor-documental/documentos/reemplazopdf/upload-temporal/init`
- `PUT /api/gestor-documental/documentos/reemplazopdf/upload-temporal/{rutaTemporalId}/{archivoTemporalId}/chunk/{chunkIndex}`
- `GET /api/gestor-documental/documentos/reemplazopdf/upload-temporal/{rutaTemporalId}/{archivoTemporalId}/status`
- `POST /api/gestor-documental/documentos/reemplazopdf/upload-temporal/{rutaTemporalId}/{archivoTemporalId}/complete`
- `DELETE /api/gestor-documental/documentos/reemplazopdf/upload-temporal/{rutaTemporalId}/{archivoTemporalId}`
- `POST /api/gestor-documental/documentos/reemplazopdf/paginas-anotadas`

## 4. Contratos por API
### 4.1 Init upload temporal
`POST /api/gestor-documental/documentos/reemplazopdf/upload-temporal/init`

Request por cada PDF anotado de una sola página:
```json
{
  "NombreOriginal": "DIG00015416-PAGINA-2-ANOTADA.PDF",
  "TamanoBytes": 251004,
  "Extension": ".PDF",
  "HashSha256Esperado": "opcionalesha256",
  "NumeroChunks": 1
}
```

Response OK:
```json
{
  "success": true,
  "message": "OK",
  "data": {
    "RutaTemporalId": "usr_141_18be1f9f81524358bdf6a78e7f25f2dc",
    "ArchivoTemporalId": "af_0d22cb08fb6b4f16b3916f6759089f49.pdf",
    "ChunkSizeBytes": 1048576,
    "Estado": "IN_PROGRESS"
  },
  "errors": []
}
```

Usar `DELETE` solo cuando el usuario abandona el flujo antes del reemplazo final. Si `paginas-anotadas` responde exitosamente, el backend ya consumio y elimino los temporales usados por el request.

Nota frontend: el upload temporal genera un `RutaTemporalId` nuevo por cada `init`. Por eso, para reemplazar varias páginas en una sola llamada, cada item de `Paginas` debe enviar el `RutaTemporalId` que recibió al subir su PDF anotado.

### 4.2 Upload chunk
`PUT /api/gestor-documental/documentos/reemplazopdf/upload-temporal/{rutaTemporalId}/{archivoTemporalId}/chunk/{chunkIndex}`

Headers obligatorios:
- `Content-Type: application/octet-stream`
- `Content-Length: {bytesChunk}`
- `X-Total-Chunks: {totalChunks}`

Body:
- Binario puro del chunk del PDF anotado (no JSON, no Base64).

Response OK:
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

### 4.3 Status upload temporal
`GET /api/gestor-documental/documentos/reemplazopdf/upload-temporal/{rutaTemporalId}/{archivoTemporalId}/status`

Response OK:
```json
{
  "success": true,
  "message": "OK",
  "data": {
    "Estado": "IN_PROGRESS",
    "ChunksRecibidos": 1,
    "ChunksPendientes": 0,
    "TamanoRecibidoBytes": 251004
  },
  "errors": []
}
```

### 4.4 Complete upload temporal
`POST /api/gestor-documental/documentos/reemplazopdf/upload-temporal/{rutaTemporalId}/{archivoTemporalId}/complete`

Response OK:
```json
{
  "success": true,
  "message": "OK",
  "data": {
    "Estado": "COMPLETED"
  },
  "errors": []
}
```

### 4.5 Cancel upload temporal
`DELETE /api/gestor-documental/documentos/reemplazopdf/upload-temporal/{rutaTemporalId}/{archivoTemporalId}`

Response OK:
```json
{
  "success": true,
  "message": "OK",
  "data": {
    "Estado": "CANCELLED"
  },
  "errors": []
}
```

### 4.6 Reemplazo final de páginas PDF anotadas
`POST /api/gestor-documental/documentos/reemplazopdf/paginas-anotadas`

Request:
```json
{
  "NombreGabinete": "contabil",
  "IdDocumento": 15416,
  "RutaTemporalId": "usr_141_18be1f9f81524358bdf6a78e7f25f2dc",
  "OriginalPdfPassword": "solo-si-el-pdf-original-esta-protegido",
  "Paginas": [
    {
      "PageNumber": 2,
      "RutaTemporalId": "usr_141_page2",
      "ArchivoTemporalId": "af_0d22cb08fb6b4f16b3916f6759089f49.pdf",
      "ContentType": "application/pdf",
      "HashSha256Esperado": "opcionalesha256"
    },
    {
      "PageNumber": 5,
      "RutaTemporalId": "usr_141_page5",
      "ArchivoTemporalId": "af_91bbcb08fb6b4f16b3916f6759089a1.pdf",
      "ContentType": "application/pdf",
      "HashSha256Esperado": "opcionalesha256"
    }
  ],
  "Motivo": "Actualizacion de grafo PDF en paginas anotadas",
  "DescOp": "AGREGA GRAFO PDF",
  "ModuloRegistro": "DOCUARCHI",
  "Radicado": "2600466700019",
  "IdTareaWorkflow": 12873,
  "IdRutaWorkflow": 45,
  "TipologiaDocumental": "FACTURA"
}
```

`OriginalPdfPassword` es opcional. Debe enviarse unicamente cuando el usuario ya ingreso la contrasena para visualizar/anotar un PDF original protegido. El backend la usa para abrir el PDF original con iText durante esta operacion y no la persiste.

Si se envia `OriginalPdfPassword` y es valida, el PDF final queda nuevamente protegido con esa clave. El frontend no debe asumir que se conservan permisos internos exactos del cifrado original; la garantia funcional es que el documento final requiere password.

El PDF anotado de una pagina puede tener un tamaño u orientacion diferente al original. La API conserva el tamaño/orientacion de la pagina original y ajusta el contenido anotado dentro de esa caja, por lo que el frontend no necesita calcular el `page size` final.

### 4.7 Validacion anti-desfase

Existe riesgo de desfase si el usuario anota una pagina renderizada por el frontend y, antes del reemplazo final, el PDF fisico del backend cambia. Para cubrir ese caso, el endpoint acepta metadata opcional de la version renderizada:

- El backend que entrega el PDF al visor debe exponer o permitir calcular `sourceDocumentHashSha256`.
- Por cada pagina renderizada, el frontend debe conservar en memoria `sourcePageWidth`, `sourcePageHeight`, `sourcePageRotation` y opcionalmente `sourcePageFingerprintSha256`.
- El request final de `paginas-anotadas` debe enviar esos valores junto a cada pagina anotada.
- El backend compara esos valores contra el PDF fisico actual antes de generar el PDF preparado.
- Si no coinciden, el usuario debe recargar el documento y repetir la anotacion sobre la version actual.

Ejemplo de item de pagina con metadata anti-desfase:

```json
{
  "PageNumber": 2,
  "RutaTemporalId": "usr_141_page2",
  "ArchivoTemporalId": "af_0d22cb08fb6b4f16b3916f6759089f49.pdf",
  "ContentType": "application/pdf",
  "HashSha256Esperado": "hash-del-temporal-anotado",
  "SourcePageWidth": 612,
  "SourcePageHeight": 792,
  "SourcePageRotation": 0,
  "SourcePageFingerprintSha256": "opcional-huella-de-la-pagina-original-renderizada"
}
```

No se recomienda que el frontend envie capturas o imagenes base para comparacion pixel a pixel como validacion principal. Ese metodo es sensible a escala, DPI y antialiasing. La validacion por hash/version del PDF y geometria/fingerprint de pagina es mas estable para este flujo.

Response OK:
```json
{
  "success": true,
  "message": "OK",
  "data": {
    "IdDocumento": 15416,
    "NombreGabinete": "contabil",
    "PaginasReemplazadas": [2, 5],
    "RutaArchivoFinal": "D:/imagenes/discos/CONTABIL7/00093/DIG00015416.PDF",
    "RutaRespaldo": "D:/temp/storage-temp/replacement-versions/contabil/15416/20260603101530123/f5db29fb18b94b27878db78f6743aa52/DIG00015416.PDF",
    "TamanoAnteriorBytes": 248112,
    "TamanoNuevoBytes": 251004,
    "HashAnteriorSha256": "...",
    "HashNuevoSha256": "...",
    "RequestId": "f5db29fb18b94b27878db78f6743aa52"
  },
  "meta": {
    "Status": "success"
  },
  "errors": []
}
```

## 5. Paso a paso de consumo frontend
1. Identificar el documento de gabinete y las paginas anotadas que se van a reemplazar.
2. Conservar en memoria la huella de la version renderizada: hash del PDF y metadata de pagina cuando se use validacion anti-desfase.
3. Generar o recibir un PDF anotado independiente de una sola pagina por cada pagina modificada.
4. Para cada PDF anotado, calcular `TamanoBytes`, `NumeroChunks` y opcionalmente `HashSha256Esperado`.
5. Para cada PDF anotado, llamar `init` y guardar su `RutaTemporalId` + `ArchivoTemporalId`.
6. Dividir cada PDF anotado en chunks binarios cuando supere el tamaño de chunk; si no, enviar un solo chunk.
7. Enviar cada chunk con `PUT .../chunk/{chunkIndex}` y header `X-Total-Chunks`.
8. Al terminar los chunks de cada archivo, llamar `complete`.
9. Validar que cada temporal quede en `COMPLETED`.
10. Si el visor requirio contrasena para abrir el PDF original, mantenerla solo en memoria y enviarla como `OriginalPdfPassword` en el request final.
11. Llamar `POST /reemplazopdf/paginas-anotadas` enviando la lista `Paginas`, cada una con su propio `RutaTemporalId` y, cuando aplique, su metadata anti-desfase.
12. Mostrar al usuario `PaginasReemplazadas`, `RutaArchivoFinal` y `RequestId`.
13. Si el usuario cancela antes de terminar, invocar `DELETE` para cada temporal creado. Si el reemplazo final fue exitoso, no invocar `DELETE`: el backend limpia los temporales consumidos.

## 6. Campos de auditoría `logdocuarchi`
Campos recomendados cuando aplica flujo/radicación:
- `DescOp`
- `ModuloRegistro`
- `Radicado`
- `IdTareaWorkflow`
- `IdRutaWorkflow`
- `TipologiaDocumental`
- `Motivo`

Defaults backend si no se envían:
- `DescOp`: `AGREGA GRAFO PDF`
- `ModuloRegistro`: `DOCUARCHI`
- `IdTareaWorkflow`: `0`
- `IdRutaWorkflow`: `0`
- `TipologiaDocumental`: se toma de `TIPODOCUMENTO` del gabinete cuando aplica

El backend registra además en `logdocuarchi.CAMPOS`:
- páginas reemplazadas
- ids temporales
- ruta preparada
- ruta de respaldo
- hashes
- tamaños
- modo `REEMPLAZO_PAGINAS_PDF_ANOTADAS`
- total de páginas del PDF original
- `RequestId`
- `passwordOriginalSuministrado`: booleano. Nunca se registra el valor de `OriginalPdfPassword`.
- `pdfFinalReencriptado`: booleano. Nunca se registra el valor de `OriginalPdfPassword`.

## 7. Errores esperados
- `400 Validation`: falta `defaulalias`, usuario inválido, request incompleto, páginas duplicadas, página menor o igual a cero.
- `400 Validation`: archivo temporal no existe, estado no `COMPLETED`, extensión no PDF, hash SHA-256 no coincide.
- `400 Validation`: PDF temporal no contiene exactamente una página.
- `400 Validation`: página fuera del rango del PDF original.
- `400 Validation`: documento de gabinete no existe o está firmado.
- `400 Validation`: PDF original protegido sin `OriginalPdfPassword` o con contrasena invalida. El error llega en `Field = originalPdfPassword`.
- `400 Validation`: anti-desfase cuando el hash o metadata de pagina enviada por el frontend no coincide con el PDF fisico actual.
- `500 Error`: fallo no controlado en preparación PDF, reemplazo físico o auditoría.

## 8. Checklist de depuración frontend
- JWT vigente con claims `defaulalias` y `usuarioid`.
- Cada `ArchivoTemporalId` pertenece al `RutaTemporalId` enviado en el item de `Paginas`.
- Chunks enviados con `application/octet-stream` y `X-Total-Chunks`.
- `complete` ejecutado para cada PDF anotado antes del `POST /paginas-anotadas`.
- Cada PDF anotado contiene exactamente una página.
- `PageNumber` usa numeración 1-based, no 0-based.
- No enviar páginas duplicadas.
- No enviar imágenes como reemplazo: el temporal debe ser PDF.
- No guardar `OriginalPdfPassword`; reenviarlo solo desde memoria cuando el PDF original protegido lo requiera.
- Si la validacion anti-desfase esta activa, reenviar la metadata exacta recibida/calculada al renderizar; ante rechazo, recargar el documento antes de reintentar.
- Guardar `RequestId` de error o éxito para soporte.

## 9. Ejemplo real de integración frontend

### 9.1 Escenario real multipagina

El usuario abre el documento `IdDocumento = 15416` del gabinete `contabil`, anota las paginas 2 y 5 en el visor PDF y el frontend genera dos PDFs independientes:

| Página original | Archivo generado por frontend | Regla |
|---|---|---|
| 2 | `DIG00015416-page-2-annotated.pdf` | Debe contener exactamente una página. |
| 5 | `DIG00015416-page-5-annotated.pdf` | Debe contener exactamente una página. |

El frontend sube cada archivo por upload temporal y luego llama `paginas-anotadas` en una sola transaccion logica.

### 9.2 Tipos sugeridos TypeScript

```ts
type AppResponses<T> = {
  success: boolean;
  message: string;
  data: T | null;
  meta?: { Status?: string };
  errors?: Array<{
    Type?: string;
    Field?: string;
    Message?: string;
  }>;
};

type StorageUploadInitResponseDto = {
  RutaTemporalId: string;
  ArchivoTemporalId: string;
  ChunkSizeBytes: number;
  Estado: "IN_PROGRESS" | "COMPLETED" | "CANCELLED";
};

type ReemplazarPaginasPdfAnotadasResponse = {
  IdDocumento: number;
  NombreGabinete: string;
  PaginasReemplazadas: number[];
  RutaArchivoFinal: string;
  RutaRespaldo: string;
  TamanoAnteriorBytes: number;
  TamanoNuevoBytes: number;
  HashAnteriorSha256: string;
  HashNuevoSha256: string;
  RequestId: string;
};

type ReemplazarPaginasPdfAnotadasRequest = {
  NombreGabinete: string;
  IdDocumento: number;
  RutaTemporalId?: string;
  OriginalPdfPassword?: string;
  SourceDocumentHashSha256?: string;
  SourceDocumentVersion?: string;
  Paginas: Array<{
    PageNumber: number;
    RutaTemporalId: string;
    ArchivoTemporalId: string;
    ContentType?: "application/pdf";
    HashSha256Esperado?: string | null;
    SourcePageWidth?: number;
    SourcePageHeight?: number;
    SourcePageRotation?: number;
    SourcePageFingerprintSha256?: string;
  }>;
  Motivo?: string;
  DescOp?: string;
  ModuloRegistro?: "DOCUARCHI" | "PRODUCCION" | "WORKFLOW";
};
```

### 9.3 Cliente HTTP base

```ts
const API_BASE = "https://api.midominio.com";

async function apiJson<T>(
  path: string,
  jwt: string,
  init: RequestInit
): Promise<AppResponses<T>> {
  const response = await fetch(`${API_BASE}${path}`, {
    ...init,
    headers: {
      "Authorization": `Bearer ${jwt}`,
      "Content-Type": "application/json",
      ...(init.headers ?? {})
    }
  });

  const body = await response.json() as AppResponses<T>;
  if (!response.ok || !body.success) {
    const firstError = body.errors?.[0];
    throw new Error(`${body.message}: ${firstError?.Field ?? ""} ${firstError?.Message ?? ""}`.trim());
  }

  return body;
}
```

### 9.4 Upload de un PDF anotado de una página

```ts
async function uploadAnnotatedSinglePagePdf(jwt: string, file: File) {
  const initResponse = await apiJson<StorageUploadInitResponseDto>(
    "/api/gestor-documental/documentos/reemplazopdf/upload-temporal/init",
    jwt,
    {
      method: "POST",
      body: JSON.stringify({
        NombreOriginal: file.name,
        TamanoBytes: file.size,
        Extension: ".PDF",
        HashSha256Esperado: null,
        NumeroChunks: 1
      })
    }
  );

  const upload = initResponse.data!;
  const chunkResponse = await fetch(
    `${API_BASE}/api/gestor-documental/documentos/reemplazopdf/upload-temporal/${upload.RutaTemporalId}/${upload.ArchivoTemporalId}/chunk/0`,
    {
      method: "PUT",
      headers: {
        "Authorization": `Bearer ${jwt}`,
        "Content-Type": "application/octet-stream",
        "Content-Length": String(file.size),
        "X-Total-Chunks": "1"
      },
      body: file
    }
  );

  if (!chunkResponse.ok) {
    throw new Error(`Error subiendo chunk de ${file.name}`);
  }

  await apiJson<object>(
    `/api/gestor-documental/documentos/reemplazopdf/upload-temporal/${upload.RutaTemporalId}/${upload.ArchivoTemporalId}/complete`,
    jwt,
    { method: "POST", body: JSON.stringify({}) }
  );

  return upload;
}
```

Nota: para archivos grandes, el frontend debe dividir `file.slice(start, end)` y enviar `chunkIndex` incremental con `X-Total-Chunks`. Para PDFs anotados de una sola página normalmente `NumeroChunks = 1` es suficiente, pero el contrato soporta más.

### 9.5 Reemplazo final de dos páginas

```ts
async function replaceAnnotatedPagesExample(
  jwt: string,
  page2Pdf: File,
  page5Pdf: File
) {
  const page2Upload = await uploadAnnotatedSinglePagePdf(jwt, page2Pdf);
  const page5Upload = await uploadAnnotatedSinglePagePdf(jwt, page5Pdf);

  const result = await apiJson<ReemplazarPaginasPdfAnotadasResponse>(
    "/api/gestor-documental/documentos/reemplazopdf/paginas-anotadas",
    jwt,
    {
      method: "POST",
      body: JSON.stringify({
        NombreGabinete: "contabil",
        IdDocumento: 15416,
        RutaTemporalId: page2Upload.RutaTemporalId, // fallback compatible; cada pagina lleva su propia ruta
        OriginalPdfPassword: undefined, // enviar solo si el PDF original protegido lo requiere
        Paginas: [
          {
            PageNumber: 2,
            RutaTemporalId: page2Upload.RutaTemporalId,
            ArchivoTemporalId: page2Upload.ArchivoTemporalId,
            ContentType: "application/pdf",
            HashSha256Esperado: null
          },
          {
            PageNumber: 5,
            RutaTemporalId: page5Upload.RutaTemporalId,
            ArchivoTemporalId: page5Upload.ArchivoTemporalId,
            ContentType: "application/pdf",
            HashSha256Esperado: null
          }
        ],
        Motivo: "Actualizacion de grafo PDF desde visor",
        DescOp: "AGREGA GRAFO PDF",
        ModuloRegistro: "DOCUARCHI",
        Radicado: "2600466700019",
        IdTareaWorkflow: 12873,
        IdRutaWorkflow: 45,
        TipologiaDocumental: "FACTURA"
      })
    }
  );

  return {
    paginas: result.data!.PaginasReemplazadas,
    requestId: result.data!.RequestId,
    rutaFinal: result.data!.RutaArchivoFinal
  };
}
```

### 9.6 Respuesta esperada para mostrar en UI

```json
{
  "paginas": [2, 5],
  "requestId": "f5db29fb18b94b27878db78f6743aa52",
  "rutaFinal": "D:/imagenes/discos/CONTABIL7/00093/DIG00015416.PDF"
}
```

Recomendacion UI:

- Mostrar mensaje funcional: `Paginas 2 y 5 actualizadas correctamente`.
- Guardar `RequestId` en el historial visible para soporte.
- No mostrar rutas fisicas a usuarios finales si la politica de seguridad del producto no lo permite.

### 9.7 Compatibilidad

Para clientes antiguos o pruebas de una sola pagina, el backend acepta `RutaTemporalId` a nivel raiz como fallback. Para clientes nuevos y reemplazo multipagina, enviar siempre `RutaTemporalId` dentro de cada item de `Paginas`.
