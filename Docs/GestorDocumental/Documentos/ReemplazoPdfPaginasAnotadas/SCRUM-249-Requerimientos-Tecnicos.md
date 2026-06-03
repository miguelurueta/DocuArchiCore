# SCRUM-249 Requerimientos Tecnicos

## 1. Alcance

Implementar una API para reemplazar paginas especificas de un PDF ya almacenado en gabinete, usando como entrada PDFs temporales anotados de una sola pagina.

El alcance incluye:

- contrato HTTP para reemplazo parcial;
- carga temporal previa de PDFs anotados;
- validacion de documento, usuario, firma y temporales;
- procesamiento real de paginas PDF con iText/iText7;
- respaldo del PDF original antes del reemplazo fisico;
- auditoria en `logdocuarchi`;
- pruebas unitarias focales;
- documentacion tecnica y de integracion frontend.

El alcance no incluye:

- reemplazo directo por imagen;
- rasterizacion del PDF;
- edicion del contenido interno de una pagina existente;
- endpoint multipart directo sin upload temporal;
- ejecucion E2E real sin URL, credenciales y fixtures disponibles.

## 2. Requerimientos Funcionales

| ID | Requerimiento | Criterio de aceptacion |
|---|---|---|
| RF-01 | Exponer endpoint de reemplazo parcial. | Existe `POST /api/gestor-documental/documentos/reemplazopdf/paginas-anotadas`. |
| RF-02 | Reemplazar solo paginas indicadas. | El PDF final conserva el total de paginas del original. |
| RF-03 | Permitir una o varias paginas en un request. | `Paginas` acepta lista sin duplicados. |
| RF-04 | Validar numeracion 1-based. | `PageNumber <= 0` se rechaza. |
| RF-05 | Rechazar paginas fuera de rango. | Si `PageNumber > totalPages`, responde validacion. |
| RF-06 | Usar temporales completados. | Cada `ArchivoTemporalId` debe estar en `COMPLETED`. |
| RF-07 | Exigir PDF temporal de una pagina. | PDFs temporales con 0 o mas de 1 pagina se rechazan. |
| RF-08 | Bloquear documentos firmados. | Si el documento tiene firma electronica, no se reemplaza. |
| RF-09 | Crear respaldo antes de reemplazar. | Se registra `RutaRespaldo` en response y auditoria. |
| RF-10 | Registrar auditoria. | `logdocuarchi` incluye paginas, temporales, hashes, tamanos, modo y `requestId`. |
| RF-11 | Procesar PDF original protegido cuando el usuario suministra clave. | `OriginalPdfPassword` permite abrir el PDF original con iText solo durante el request. |
| RF-12 | Conservar tamaño/orientacion original de paginas reemplazadas. | La pagina anotada se encaja dentro de la caja original de la pagina reemplazada. |
| RF-13 | Conservar proteccion por password del PDF final. | Si se suministro `OriginalPdfPassword`, el PDF preparado/final se escribe cifrado con esa clave transitoria. |
| RF-14 | Validar que la anotacion proviene de la misma version renderizada. | Implementado: si el frontend envia hash del PDF original y metadata/fingerprint de pagina, el backend rechaza cuando no coinciden con el PDF fisico actual. |
| RF-15 | Limpiar temporales consumidos. | Despues de reemplazo exitoso, se eliminan los `usr_*` usados y el PDF preparado del request. |

## 3. Requerimientos No Funcionales

| ID | Requerimiento | Decision |
|---|---|---|
| RNF-01 | Seguridad de rutas. | Validar contencion del path temporal dentro del root permitido. |
| RNF-02 | Integridad de archivo. | Validar hash SHA-256 opcional de temporales y hash final generado. |
| RNF-03 | Concurrencia. | Bloqueo logico por `{NombreGabinete}:{IdDocumento}`. |
| RNF-04 | Observabilidad. | Logs con `requestId`, fase, documento, gabinete, usuario, paginas y duracion. |
| RNF-05 | No filtrar contenido sensible. | No loguear bytes PDF, tokens, credenciales ni contenido de archivos. |
| RNF-06 | Procesamiento PDF confiable. | Usar iText/iText7; no usar QuestPDF para importar/copiar paginas. |
| RNF-07 | Compatibilidad. | No cambiar contrato ni comportamiento del endpoint de reemplazo completo. |
| RNF-08 | Seguridad de contrasena PDF. | `OriginalPdfPassword` no se persiste, no se retorna, no se loguea y no se escribe en `logdocuarchi.CAMPOS`. |
| RNF-09 | Trazabilidad de re-cifrado. | Auditoria registra `passwordOriginalSuministrado` y `pdfFinalReencriptado` como booleanos, nunca la clave. |
| RNF-10 | Control anti-desfase. | Usar hash del documento y metadata/fingerprint de pagina; evitar comparacion pixel a pixel como validacion base por sensibilidad a DPI/render. |
| RNF-11 | Versionado de respaldo sin colisiones. | Implementado: el path de respaldo incluye milisegundos y `requestId` para soportar reemplazos del mismo documento en el mismo segundo. |
| RNF-12 | Limpieza por TTL segura. | El job periodico elimina `usr_*` y `replacement-prepared` expirados, pero no elimina `replacement-versions`. |

## 4. Reglas de Negocio

- `NombreGabinete` es obligatorio.
- `IdDocumento` debe ser mayor a cero.
- Cada pagina debe tener `RutaTemporalId`, o el request debe traer `RutaTemporalId` raiz como fallback compatible.
- `Paginas` debe tener al menos un elemento.
- No se permiten `PageNumber` duplicados.
- Cada `ArchivoTemporalId` es obligatorio.
- `ContentType`, si llega, debe ser compatible con PDF.
- `HashSha256Esperado`, si llega, debe coincidir con el temporal.
- `DescOp` por defecto es `AGREGA GRAFO PDF`.
- `ModuloRegistro` por defecto es `DOCUARCHI`.
- `OriginalPdfPassword` es opcional; si el PDF original esta protegido y falta o es invalido, se rechaza con validacion.
- Si `OriginalPdfPassword` es valido, la salida final queda protegida por password usando esa misma clave. No se garantiza copiar el diccionario de cifrado original ni permisos exactos.
- El tamaño y orientacion de cada pagina reemplazada vienen del PDF original, no del temporal anotado.
- Anti-desfase: cuando llegan `SourceDocumentHashSha256`, `SourcePageWidth`, `SourcePageHeight`, `SourcePageRotation` y/o `SourcePageFingerprintSha256`, una diferencia contra el PDF fisico actual rechaza el request antes de generar PDF preparado.
- Concurrencia corregida: la prueba E2E inicial mostro que dos reemplazos del mismo documento en el mismo segundo podian colisionar en `replacement-versions`; el respaldo ahora usa `replacement-versions/{gabinete}/{idDocumento}/{yyyyMMddHHmmssfff}/{requestId}/{archivo}`.
- Temporales consumidos: despues de auditoria exitosa se borran los uploads temporales usados; las cargas abandonadas quedan cubiertas por `StorageUpload:TtlMinutes`.

## 5. Matriz de Casos de Uso

| Caso | Actor | Precondicion | Resultado |
|---|---|---|---|
| CU-01 Reemplazar una pagina | Frontend autenticado | PDF original existe, temporal completado | PDF final reemplaza una pagina y audita. |
| CU-02 Reemplazar varias paginas | Frontend autenticado | Temporales completados por pagina | PDF final reemplaza todas las paginas solicitadas. |
| CU-03 Cancelar temporales | Frontend autenticado | Upload iniciado | Temporal queda `CANCELLED`. |
| CU-04 Documento firmado | Frontend autenticado | Documento tiene firma | API rechaza sin reemplazo fisico. |
| CU-05 Pagina fuera de rango | Frontend autenticado | `PageNumber` mayor al total | API rechaza sin reemplazo fisico. |
| CU-06 Temporal invalido | Frontend autenticado | Temporal no PDF o multipagina | API rechaza sin reemplazo fisico. |
| CU-07 PDF original protegido | Frontend autenticado | Usuario conoce la contrasena desde el visor | API procesa si `OriginalPdfPassword` es valido; rechaza si falta o es incorrecto. |
| CU-08 Temporal con tamaño distinto | Frontend autenticado | Temporal anotado tiene otra orientacion o tamaño | API reemplaza contenido conservando tamaño/orientacion original. |
| CU-09 Render frontend desfasado | Frontend autenticado | El PDF cambio despues de que el usuario anoto | API rechaza por fingerprint/hash no coincidente y solicita recargar. |

## 6. Dependencias

- `IClaimValidationService`
- `ICurrentUserService`
- `IStorageLargeUploadService`
- `IStorageUploadPathResolver`
- `IStorageRouteRepository`
- `IStorageFolderLegacyPolicy`
- `IStoragePathResolver`
- `IReemplazoPdfDocumentLocationRepository`
- `IFirmaElectronicaDocumentoService`
- `IPdfPageReplacementService`
- `logdocuarchi`

## 7. Estado E2E

La prueba real de API debe ejecutarse con `Tools/e2e-agent`, pero esta documentada como bloqueada hasta tener:

- URL de API activa con Swagger actualizado;
- JWT/credenciales E2E;
- documento real no firmado;
- storage y BD disponibles;
- PDFs anotados de una pagina como fixtures.
