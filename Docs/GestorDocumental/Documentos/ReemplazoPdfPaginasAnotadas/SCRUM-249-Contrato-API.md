# SCRUM-249 Contrato API

## Endpoint

`POST /api/gestor-documental/documentos/reemplazopdf/paginas-anotadas`

## Request

```json
{
  "nombreGabinete": "contabil",
  "idDocumento": 10,
  "rutaTemporalId": "usr_10_abc",
  "originalPdfPassword": "solo-si-el-pdf-original-esta-protegido",
  "paginas": [
    {
      "pageNumber": 2,
      "rutaTemporalId": "usr_10_page2",
      "archivoTemporalId": "page-2.pdf",
      "contentType": "application/pdf",
      "hashSha256Esperado": null
    },
    {
      "pageNumber": 5,
      "rutaTemporalId": "usr_10_page5",
      "archivoTemporalId": "page-5.pdf",
      "contentType": "application/pdf",
      "hashSha256Esperado": null
    }
  ],
  "motivo": "ajuste grafo PDF",
  "descOp": "AGREGA GRAFO PDF"
}
```

## Response

Retorna `AppResponses<ReemplazarPaginasPdfAnotadasResponse?>` con metadata del documento, paginas reemplazadas, hashes, ruta final, respaldo y `requestId`.

`rutaTemporalId` a nivel raiz se mantiene como fallback compatible para clientes de una sola ruta. Para reemplazo multipagina real desde frontend, cada item de `paginas` debe enviar su propio `rutaTemporalId`.

`originalPdfPassword` es opcional y solo aplica cuando el PDF original almacenado requiere contrasena. El backend lo usa en memoria para abrir el PDF original con iText y no lo registra en logs, respuesta ni `logdocuarchi.CAMPOS`.

Cuando `originalPdfPassword` es valido, el PDF final se escribe cifrado con esa misma clave transitoria. La respuesta no devuelve indicadores de cifrado; la auditoria tecnica registra solo booleanos derivados (`passwordOriginalSuministrado`, `pdfFinalReencriptado`).

Las paginas reemplazadas conservan el tamaño y orientacion de la pagina original del documento. Si el temporal anotado viene en otro tamaño, la API ajusta su contenido dentro de la caja original.

Actualizacion SCRUM-285: esta garantia incluye preservacion de `/Rotate`, `MediaBox`, `CropBox`, `TrimBox`, `BleedBox`, `ArtBox` y tamaño efectivo con rotacion. No se modifica el request, response, ruta, metodo HTTP ni wrapper `AppResponses<T>`.

## Validacion Anti-Desfase

Ademas de validar el PDF temporal, el documento fisico actual y el rango de pagina, el backend soporta validacion anti-desfase opcional. Si el frontend envia la metadata capturada al renderizar, la API compara esos valores contra el PDF fisico actual antes de generar el PDF preparado.

```json
{
  "nombreGabinete": "contabil",
  "idDocumento": 10,
  "sourceDocumentHashSha256": "hash-del-pdf-original-que-renderizo-el-front",
  "paginas": [
    {
      "pageNumber": 2,
      "rutaTemporalId": "usr_10_page2",
      "archivoTemporalId": "page-2.pdf",
      "sourcePageWidth": 612,
      "sourcePageHeight": 792,
      "sourcePageRotation": 0,
      "sourcePageFingerprintSha256": "opcional-huella-de-pagina"
    }
  ]
}
```

El backend debera recalcular el hash del PDF fisico actual y leer tamaño/rotacion de la pagina con iText antes de reemplazar. Si el hash o la geometria no coinciden con lo renderizado por el frontend, debe retornar validacion y pedir recargar el documento.

`sourceDocumentVersion` existe como campo opcional para clientes que manejen ETag/version logica, pero la validacion backend implementada usa `sourceDocumentHashSha256`, geometria de pagina y `sourcePageFingerprintSha256`.

La comparacion pixel a pixel no queda como contrato base porque depende de motor de render, DPI, antialiasing y tolerancias. Puede agregarse como control avanzado, pero el contrato recomendado es hash/version del documento y metadata/fingerprint de pagina.

## Validaciones relevantes

- `defaulalias` obligatorio.
- Usuario actual obligatorio.
- Documento existente y no firmado.
- Paginas sin duplicados y mayores a cero.
- Cada temporal debe estar completado en su propia `rutaTemporalId`, pertenecer al usuario, estar dentro del root temporal, tener extension `.pdf` y contener exactamente una pagina.
- Si el PDF original esta protegido, `originalPdfPassword` debe llegar y ser valido; si falta o es incorrecto se retorna validacion sobre `originalPdfPassword`.
- Anti-desfase: si el cliente envia hash del PDF renderizado y metadata/fingerprint de pagina, el backend los compara contra el PDF fisico actual y rechaza desalineaciones antes del reemplazo.
