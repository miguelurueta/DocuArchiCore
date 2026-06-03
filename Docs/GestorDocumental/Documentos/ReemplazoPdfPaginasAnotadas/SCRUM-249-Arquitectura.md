# SCRUM-249 Arquitectura

## Objetivo

Agregar reemplazo parcial de paginas PDF anotadas sin cambiar el comportamiento del reemplazo completo existente.

## Componentes

- `DocuArchi.Api`: expone `POST /api/gestor-documental/documentos/reemplazopdf/paginas-anotadas`.
- `MiApp.DTOs`: define request/response para paginas anotadas.
- `MiApp.Services`: valida negocio, resuelve almacenamiento, prepara el PDF final con iText y ejecuta reemplazo fisico con auditoria.
- `ReemplazoPdfStorageReplacementExecutor`: nucleo compartido para respaldo, copia fisica, verificacion hash final y `logdocuarchi` usado por reemplazo completo y paginas anotadas.
- `Tools/e2e-agent`: debe validar el flujo real contra la API cuando existan URL, credenciales y fixtures.

## Flujo

1. El cliente completa un upload temporal por cada PDF anotado de una sola pagina.
2. Cada upload devuelve su propio `RutaTemporalId` y `ArchivoTemporalId`.
3. El cliente envia documento, gabinete y lista de paginas a reemplazar; cada item de `Paginas` lleva su propio `RutaTemporalId`.
4. El servicio valida alias, usuario, documento, firma y ruta final PDF.
5. Si llegan campos anti-desfase, calcula hash del PDF fisico actual y lee geometria/rotacion de pagina con iText; si no coinciden con lo renderizado por frontend, rechaza antes de preparar PDF o crear respaldo.
6. El servicio valida temporal completado por ruta, hash opcional del temporal, contencion bajo root y PDF de una sola pagina.
7. El servicio agrupa temporales por `RutaTemporalId` para reutilizar `IStorageLargeUploadService.EnsureCompletedAsync`.
8. `PdfPageReplacementService` genera un PDF preparado copiando paginas con iText y conservando la caja original de cada pagina reemplazada.
9. `ReemplazoPdfStorageReplacementExecutor` crea respaldo, reemplaza el archivo final, verifica hash final y registra `logdocuarchi`.
10. El servicio elimina los temporales consumidos y el PDF preparado del request despues de auditoria exitosa.

Si el PDF original esta protegido y el request trae `OriginalPdfPassword`, el servicio abre el original con esa clave y escribe el PDF preparado cifrado con la misma clave transitoria. La clave no se persiste; solo se auditan indicadores booleanos.

## Decision Sobre Upload Temporal

El upload temporal existente crea una ruta por archivo. SCRUM-249 no refactoriza ese subsistema; en su lugar, el contrato de pagina incluye `RutaTemporalId` por item. Esto permite reemplazo multipagina en una sola llamada final usando los `init` existentes.

El campo `RutaTemporalId` a nivel raiz se conserva solo como fallback compatible para clientes de una pagina o pruebas antiguas.

Las rutas temporales `usr_*` son archivos de trabajo. El backend las elimina al terminar un reemplazo exitoso y mantiene una limpieza periodica por TTL para uploads abandonados. La limpieza no elimina `replacement-versions`, porque esos respaldos son evidencia operativa y soporte para recuperacion.
