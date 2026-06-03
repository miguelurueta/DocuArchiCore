# SCRUM-249 Evidencia E2E Real

## Ejecucion

Fecha: 2026-06-03

Runner usado:

```powershell
node .tmp/scrum249-reemplazo-paginas.js --config config.local.json --nombreGabinete Contabil --idDocumento 16170 --pages 2-14 --allow-mutations
```

API objetivo:

```text
https://localhost:7101
```

Datos:

| Campo | Valor |
| --- | --- |
| NombreGabinete | Contabil |
| IdDocumento | 16170 |
| Paginas reemplazadas | 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14 |
| Endpoint final | POST /api/gestor-documental/documentos/reemplazopdf/paginas-anotadas |

## Resultado API

Estado: `passed`

Respuesta funcional:

```json
{
  "success": true,
  "message": "OK",
  "requestId": "d894f21f64954fc5b47dafbdfb977f3f",
  "idDocumento": 16170,
  "nombreGabinete": "Contabil",
  "paginasReemplazadas": [2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14]
}
```

Evidencia generada por el agente:

```text
Tools/e2e-agent/reports/api-e2e-scrum-249-20260603T142557Z-reemplazopdf/api-e2e-scrum-249.summary.json
Tools/e2e-agent/reports/api-e2e-scrum-249-20260603T142557Z-reemplazopdf/api-e2e-scrum-249.report.html
```

Copia persistida en la documentacion SCRUM-249:

```text
Docs/GestorDocumental/Documentos/ReemplazoPdfPaginasAnotadas/evidencias/api-e2e-scrum-249-20260603T142557Z.summary.json
Docs/GestorDocumental/Documentos/ReemplazoPdfPaginasAnotadas/evidencias/api-e2e-scrum-249-20260603T142557Z.report.html
```

## Pasos Ejecutados

El runner ejecutó el flujo real controlado, sin usar el `flow:auto` genérico:

1. Login con `Tools/e2e-agent`.
2. Para cada pagina 2 a 14:
   - `POST /upload-temporal/init`
   - `PUT /upload-temporal/{rutaTemporalId}/{archivoTemporalId}/chunk/0`
   - `GET /upload-temporal/{rutaTemporalId}/{archivoTemporalId}/status`
   - `POST /upload-temporal/{rutaTemporalId}/{archivoTemporalId}/complete`
3. `POST /paginas-anotadas` con una entrada `Paginas[]` por pagina y `RutaTemporalId` por item.

## Verificacion LogDocuArchi

Consulta real ejecutada contra el alias `DA`, filtrando por:

- `GABINETE = Contabil`
- `id_tran = 16170`
- `CAMPOS LIKE %d894f21f64954fc5b47dafbdfb977f3f%`

Resultado:

| Campo | Valor |
| --- | --- |
| Id_log_docuarchi | 53421 |
| id_tran | 16170 |
| desc_op | AGREGA GRAFO PDF |
| USER_OPER | LUZ.AGUILERA |
| RUT_DOCU | D:/imagenes/discos/Contabil7/00097/DIG00016170.PDF |
| GABINETE | Contabil |
| MODULO_REGISTRO | DOCUARCHI |
| CAMPOS contiene requestId | true |

La consulta confirma que la operacion llego a auditoria y que `logdocuarchi.CAMPOS` contiene el `requestId` devuelto por la API.

## Caso Negativo: PDF Original Con Contrasena

Fecha: 2026-06-03

Runner usado:

```powershell
node .tmp/scrum249-reemplazo-paginas.js --config config.local.json --nombreGabinete Contabil --idDocumento 16171 --pages 1 --allow-mutations
```

Datos:

| Campo | Valor |
| --- | --- |
| NombreGabinete | Contabil |
| IdDocumento | 16171 |
| Paginas solicitadas | 1 |
| Condicion del documento original | PDF protegido con contrasena |

Resultado:

- Login: `200`.
- Upload temporal init/chunk/status/complete: `200`.
- Endpoint final `POST /paginas-anotadas`: `400`.
- `success`: `false`.
- `message`: `Error de validacion`.
- `meta.Status`: `validation`.
- `errors[0].Field`: `storage`.
- `errors[0].Message`: `ReplacePagesWithPdfPagesAsync error: Bad user password. Password is not provided or wrong password provided. Correct password should be passed to PdfReader constructor with properties. See ReaderProperties#setPassword() method.`

Interpretacion:

La API no reemplaza el PDF final cuando el documento original requiere contrasena y el password no esta disponible. La falla ocurre al intentar abrir/procesar el PDF original con iText antes de completar el reemplazo fisico final.

Evidencia persistida:

```text
Docs/GestorDocumental/Documentos/ReemplazoPdfPaginasAnotadas/evidencias/api-e2e-scrum-249-20260603T145744Z-password.summary.json
Docs/GestorDocumental/Documentos/ReemplazoPdfPaginasAnotadas/evidencias/api-e2e-scrum-249-20260603T145744Z-password.report.html
```

## Caso Positivo: PDF Original Con Contrasena

Fecha: 2026-06-03

Runner usado:

```powershell
node .tmp/scrum249-reemplazo-paginas.js --config config.local.json --nombreGabinete Contabil --idDocumento 16171 --pages 1 --allow-mutations --originalPdfPassword <clave-suministrada-por-usuario>
```

El valor real de la clave no se documenta.

Datos:

| Campo | Valor |
| --- | --- |
| NombreGabinete | Contabil |
| IdDocumento | 16171 |
| Paginas reemplazadas | 1 |
| Condicion del documento original | PDF protegido con contrasena |

Resultado:

- Endpoint final `POST /paginas-anotadas`: `200`.
- `success`: `true`.
- `message`: `OK`.
- `requestId`: `404ef66fb4de42ae9141e782532dc224`.
- `paginasReemplazadas`: `[1]`.
- Evidencia del agente: registra `originalPdfPasswordProvided=true`, sin incluir el valor de la clave.

Verificacion `logdocuarchi`:

| Campo | Valor |
| --- | --- |
| Id_log_docuarchi | 53427 |
| id_tran | 16171 |
| desc_op | AGREGA GRAFO PDF |
| USER_OPER | LUZ.AGUILERA |
| RUT_DOCU | D:/imagenes/discos/Contabil7/00097/DIG00016171.PDF |
| GABINETE | Contabil |
| MODULO_REGISTRO | DOCUARCHI |
| CAMPOS contiene requestId | true |

Evidencia persistida:

```text
Docs/GestorDocumental/Documentos/ReemplazoPdfPaginasAnotadas/evidencias/api-e2e-scrum-249-20260603T153235Z-password-success.summary.json
Docs/GestorDocumental/Documentos/ReemplazoPdfPaginasAnotadas/evidencias/api-e2e-scrum-249-20260603T153235Z-password-success.report.html
```

## Caso Negativo: Documento 16172 Requiere Contrasena

Fecha: 2026-06-03

Runner usado:

```powershell
node .tmp/scrum249-reemplazo-paginas.js --config config.local.json --nombreGabinete Contabil --idDocumento 16172 --pages 1 --allow-mutations
```

Datos:

| Campo | Valor |
| --- | --- |
| NombreGabinete | Contabil |
| IdDocumento | 16172 |
| Paginas solicitadas | 1 |
| Password original suministrado | false |

Resultado:

- Login: `200`.
- Upload temporal init/chunk/status/complete: `200`.
- Endpoint final `POST /paginas-anotadas`: `400`.
- `success`: `false`.
- `message`: `Error de validacion`.
- `meta.Status`: `validation`.
- `errors[0].Field`: `originalPdfPassword`.
- `errors[0].Message`: `El PDF original requiere contrasena o la contrasena suministrada es invalida`.

Interpretacion:

El documento `Contabil / 16172` tambien requiere contrasena para que iText pueda abrir el PDF original. La API valida correctamente el caso y no reporta reemplazo fisico exitoso cuando el request no incluye `OriginalPdfPassword`.

Evidencia persistida:

```text
Docs/GestorDocumental/Documentos/ReemplazoPdfPaginasAnotadas/evidencias/api-e2e-scrum-249-20260603T155849Z-16172-password-required.summary.json
Docs/GestorDocumental/Documentos/ReemplazoPdfPaginasAnotadas/evidencias/api-e2e-scrum-249-20260603T155849Z-16172-password-required.report.html
```

## Caso Positivo: Documento 16172 Con Contrasena

Fecha: 2026-06-03

Runner usado:

```powershell
node .tmp/scrum249-reemplazo-paginas.js --config config.local.json --nombreGabinete Contabil --idDocumento 16172 --pages 1 --allow-mutations --originalPdfPassword <clave-suministrada-por-usuario>
```

El valor real de la clave no se documenta.

Datos:

| Campo | Valor |
| --- | --- |
| NombreGabinete | Contabil |
| IdDocumento | 16172 |
| Paginas reemplazadas | 1 |
| Password original suministrado | true |

Resultado:

- Login: `200`.
- Upload temporal init/chunk/status/complete: `200`.
- Endpoint final `POST /paginas-anotadas`: `200`.
- `success`: `true`.
- `message`: `OK`.
- `requestId`: `e0da6719797848a082df4c4600f740b8`.
- `paginasReemplazadas`: `[1]`.
- `TamanoAnteriorBytes`: `182335`.
- `TamanoNuevoBytes`: `1656`.
- Evidencia del agente: registra `originalPdfPasswordProvided=true`, sin incluir el valor de la clave.

Verificacion `logdocuarchi`:

| Campo | Valor |
| --- | --- |
| Id_log_docuarchi | 53465 |
| id_tran | 16172 |
| desc_op | AGREGA GRAFO PDF |
| USER_OPER | LUZ.AGUILERA |
| RUT_DOCU | D:/imagenes/discos/Contabil7/00097/DIG00016172.PDF |
| GABINETE | Contabil |
| MODULO_REGISTRO | DOCUARCHI |
| CAMPOS contiene requestId | true |

Evidencia persistida:

```text
Docs/GestorDocumental/Documentos/ReemplazoPdfPaginasAnotadas/evidencias/api-e2e-scrum-249-20260603T160230Z-16172-password-success.summary.json
Docs/GestorDocumental/Documentos/ReemplazoPdfPaginasAnotadas/evidencias/api-e2e-scrum-249-20260603T160230Z-16172-password-success.report.html
```

## Caso Positivo: Documento 16172 Con Contrasena - Reejecucion

Fecha: 2026-06-03

Runner usado:

```powershell
node .tmp/scrum249-reemplazo-paginas.js --config config.local.json --nombreGabinete Contabil --idDocumento 16172 --pages 1 --allow-mutations --originalPdfPassword <clave-suministrada-por-usuario>
```

El valor real de la clave no se documenta.

Resultado:

- Endpoint final `POST /paginas-anotadas`: `200`.
- `success`: `true`.
- `message`: `OK`.
- `requestId`: `d7e1d154c38b4c50826739cf577ef8c9`.
- `paginasReemplazadas`: `[1]`.
- Evidencia del agente: registra `originalPdfPasswordProvided=true`, sin incluir el valor de la clave.

Verificacion `logdocuarchi`:

| Campo | Valor |
| --- | --- |
| Id_log_docuarchi | 53470 |
| id_tran | 16172 |
| desc_op | AGREGA GRAFO PDF |
| USER_OPER | LUZ.AGUILERA |
| RUT_DOCU | D:/imagenes/discos/Contabil7/00097/DIG00016172.PDF |
| GABINETE | Contabil |
| MODULO_REGISTRO | DOCUARCHI |
| CAMPOS contiene requestId | true |

Evidencia persistida:

```text
Docs/GestorDocumental/Documentos/ReemplazoPdfPaginasAnotadas/evidencias/api-e2e-scrum-249-20260603T162848Z-16172-password-success.summary.json
Docs/GestorDocumental/Documentos/ReemplazoPdfPaginasAnotadas/evidencias/api-e2e-scrum-249-20260603T162848Z-16172-password-success.report.html
```

## Caso Positivo: Documento 16173 Con Contrasena

Fecha: 2026-06-03

Runner usado:

```powershell
node .tmp/scrum249-reemplazo-paginas.js --config config.local.json --nombreGabinete Contabil --idDocumento 16173 --pages 1 --allow-mutations --originalPdfPassword <clave-suministrada-por-usuario>
```

El valor real de la clave no se documenta.

Resultado:

- Endpoint final `POST /paginas-anotadas`: `200`.
- `success`: `true`.
- `message`: `OK`.
- `requestId`: `02c125cae76d44e7ac999de1636f4b0f`.
- `paginasReemplazadas`: `[1]`.
- Evidencia del agente: registra `originalPdfPasswordProvided=true`, sin incluir el valor de la clave.

Verificacion `logdocuarchi`:

| Campo | Valor |
| --- | --- |
| Id_log_docuarchi | 53474 |
| id_tran | 16173 |
| desc_op | AGREGA GRAFO PDF |
| USER_OPER | LUZ.AGUILERA |
| RUT_DOCU | D:/imagenes/discos/Contabil7/00097/DIG00016173.PDF |
| GABINETE | Contabil |
| MODULO_REGISTRO | DOCUARCHI |
| CAMPOS contiene requestId | true |

Evidencia persistida:

```text
Docs/GestorDocumental/Documentos/ReemplazoPdfPaginasAnotadas/evidencias/api-e2e-scrum-249-20260603T163342Z-16173-password-success.summary.json
Docs/GestorDocumental/Documentos/ReemplazoPdfPaginasAnotadas/evidencias/api-e2e-scrum-249-20260603T163342Z-16173-password-success.report.html
```

## Caso Concurrencia: Mismo Documento y Documentos Distintos

Fecha: 2026-06-03

Runner usado:

```powershell
node .tmp/scrum249-concurrency.js
```

La clave del PDF original se suministro por variable de entorno transitoria. El valor real de la clave no se documenta y no aparece en la evidencia.

Escenario 1: dos requests simultaneos sobre `Contabil / 16173`, pagina `1`.

| Worker | Resultado | RequestId | Observacion |
| --- | --- | --- | --- |
| same-doc-a | failed | n/a | Fallo por ruta de respaldo ya existente. |
| same-doc-b | passed | 3bb35e04b91d436b829b1634d2eb4dfc | Registro `logdocuarchi` confirmado. |

Error observado en el worker fallido:

```text
The file 'C:\AppData\DocuArchiApi\temp\replacement-versions\Contabil\16173\20260603164006\DIG00016173.PDF' already exists.
```

Interpretacion tecnica:

El bloqueo por documento evita mezcla de escritura concurrente, pero el path de respaldo usa timestamp con precision de segundos. Dos reemplazos del mismo documento en el mismo segundo pueden intentar crear el mismo path de respaldo. Se requiere hacer el path de version/respaldo resistente a colisiones, por ejemplo agregando milisegundos, `requestId` o sufijo unico.

Correccion aplicada:

La ruta de respaldo fue cambiada a `replacement-versions/{gabinete}/{idDocumento}/{yyyyMMddHHmmssfff}/{requestId}/{archivo}` en reemplazo completo y reemplazo de paginas anotadas.

Escenario 2: dos requests simultaneos sobre documentos distintos.

| Worker | Documento | Resultado | RequestId | LogDocuArchi |
| --- | --- | --- | --- | --- |
| diff-doc-16172 | 16172 | passed | 83cca862ea504b21b8119ad5e535bf2d | `Id_log_docuarchi=53492` |
| diff-doc-16173 | 16173 | passed | 138c9223e027420293215218cce88eb2 | `Id_log_docuarchi=53493` |

Verificacion adicional:

- Request exitoso del escenario mismo documento: `Id_log_docuarchi=53491`.
- La evidencia de concurrencia no contiene el valor de la clave.

Evidencia persistida:

```text
Docs/GestorDocumental/Documentos/ReemplazoPdfPaginasAnotadas/evidencias/api-e2e-scrum-249-20260603T164007Z-concurrency.summary.json
```

## Caso Concurrencia Post-Correccion

Fecha: 2026-06-03

Runner usado:

```powershell
node .tmp/scrum249-concurrency.js
```

Escenario 1: dos requests simultaneos sobre `Contabil / 16173`, pagina `1`.

| Worker | Resultado | RequestId | LogDocuArchi | Respaldo |
| --- | --- | --- | --- | --- |
| same-doc-a | passed | cace67d03036439798687ac2b4017a75 | `Id_log_docuarchi=53502` | Contiene `requestId` |
| same-doc-b | passed | 388058ad80354bb981a96a824b8f2fcf | `Id_log_docuarchi=53503` | Contiene `requestId` |

Escenario 2: dos requests simultaneos sobre documentos distintos.

| Worker | Documento | Resultado | RequestId | LogDocuArchi | Respaldo |
| --- | --- | --- | --- | --- | --- |
| diff-doc-16172 | 16172 | passed | bc5743a776a443cf96c81033851b55e7 | `Id_log_docuarchi=53504` | Contiene `requestId` |
| diff-doc-16173 | 16173 | passed | 3d916d57b6734e50b620ced36c4d3190 | `Id_log_docuarchi=53505` | Contiene `requestId` |

Evidencia persistida:

```text
Docs/GestorDocumental/Documentos/ReemplazoPdfPaginasAnotadas/evidencias/api-e2e-scrum-249-20260603T165900Z-concurrency-fixed.summary.json
Docs/GestorDocumental/Documentos/ReemplazoPdfPaginasAnotadas/evidencias/api-e2e-scrum-249-20260603T165900Z-concurrency-fixed-logdocuarchi.json
```

## Caso Limpieza Temporal Post-Reemplazo

Fecha: 2026-06-03

Runner usado:

```powershell
node .tmp\scrum249-reemplazo-paginas.js --config config.local.json --nombreGabinete Contabil --idDocumento 16170 --pages 1 --allow-mutations
```

Resultado funcional:

| Campo | Valor |
| --- | --- |
| Documento | `Contabil / 16170` |
| Paginas | `1` |
| Resultado API | `passed` |
| RequestId | `b500e1a000214955acd4105e197abd85` |

Verificacion filesystem:

| Recurso | Path | Resultado |
| --- | --- | --- |
| Sesion temporal consumida | `C:/AppData/DocuArchiApi/temp/usr_141_3f195908303149549e22387727737c9c` | No existe despues del reemplazo |
| PDF preparado | `C:/AppData/DocuArchiApi/temp/replacement-prepared/Contabil/16170/b500e1a000214955acd4105e197abd85` | No existe despues del reemplazo |
| Respaldo | `C:/AppData/DocuArchiApi/temp/replacement-versions/Contabil/16170/20260603172647682/b500e1a000214955acd4105e197abd85/DIG00016170.PDF` | Existe despues del reemplazo |

Observacion de arranque:

`StorageUploadCleanupHostedService` ejecuto limpieza TTL inicial al arrancar la API y removio 781 directorios temporales expirados.

Evidencia persistida:

```text
Docs/GestorDocumental/Documentos/ReemplazoPdfPaginasAnotadas/evidencias/api-e2e-scrum-249-20260603T172646Z-cleanup.summary.json
Docs/GestorDocumental/Documentos/ReemplazoPdfPaginasAnotadas/evidencias/api-e2e-scrum-249-20260603T172646Z-cleanup.report.html
Docs/GestorDocumental/Documentos/ReemplazoPdfPaginasAnotadas/evidencias/api-e2e-scrum-249-20260603T172646Z-cleanup-verification.json
```

## Caso Positivo de Cierre

Fecha: 2026-06-03

Runner usado:

```powershell
node .tmp\scrum249-reemplazo-paginas.js --config config.local.json --nombreGabinete Contabil --idDocumento 16170 --pages 1 --allow-mutations --motivo "SCRUM-249 E2E positivo cierre"
```

Resultado funcional:

| Campo | Valor |
| --- | --- |
| Documento | `Contabil / 16170` |
| Paginas | `1` |
| Resultado API | `passed` |
| HTTP final | `200` |
| RequestId | `7298ae8676d74a0995747cb9a4f0f8f6` |
| Ruta final | `D:/imagenes/discos/Contabil7/00097/DIG00016170.PDF` |
| Ruta respaldo | `C:/AppData/DocuArchiApi/temp/replacement-versions/Contabil/16170/20260603184412859/7298ae8676d74a0995747cb9a4f0f8f6/DIG00016170.PDF` |

Pasos confirmados:

- login;
- upload temporal init;
- upload chunk;
- upload status;
- upload complete;
- reemplazo `paginas-anotadas`.

Verificacion `logdocuarchi`:

| Campo | Valor |
| --- | --- |
| Id_log_docuarchi | `53507` |
| MODULO_REGISTRO | `DOCUARCHI` |
| desc_op | `AGREGA GRAFO PDF` |
| CAMPOS | Contiene `requestId` |

Evidencia persistida:

```text
Docs/GestorDocumental/Documentos/ReemplazoPdfPaginasAnotadas/evidencias/api-e2e-scrum-249-20260603T184411Z-positive-close.summary.json
Docs/GestorDocumental/Documentos/ReemplazoPdfPaginasAnotadas/evidencias/api-e2e-scrum-249-20260603T184411Z-positive-close.report.html
Docs/GestorDocumental/Documentos/ReemplazoPdfPaginasAnotadas/evidencias/api-e2e-scrum-249-20260603T184411Z-positive-close-logdocuarchi.json
```
