# SCRUM-285 Resumen

SCRUM: SCRUM-285
Modulo: GestorDocumental / Documentos / ReemplazoPdfPaginasAnotadas
Objetivo: corregir la perdida de orientacion visual efectiva al reemplazar paginas PDF anotadas.

## Contexto

El endpoint existente `POST /api/gestor-documental/documentos/reemplazopdf/paginas-anotadas` recibia un PDF temporal anotado de una sola pagina y reemplazaba fisicamente la pagina correspondiente del documento original.

La causa raiz confirmada esta en `PdfPageReplacementService.CopyReplacementPageFittedToOriginalSize`: el servicio creaba una pagina nueva usando solo `GetPageSize()` y pintaba el temporal como XObject. Ese flujo conservaba el tamaño basico, pero descartaba metadata efectiva de pagina como `/Rotate`, `CropBox`, `TrimBox`, `BleedBox` y `ArtBox`.

## Alcance

- Repo con implementacion funcional: `MiApp.Services`.
- Repo con pruebas y documentacion: `DocuArchiCore`.
- Controller revisado: `DocuArchi.Api/Controllers/GestorDocumental/Documentos/ReemplazoPdfController.cs`.
- No cambia contrato publico.
- No cambia frontend ni upload temporal.
- No se agregan dependencias.

## Resultado

El reemplazo ahora crea la pagina destino con la geometria original, copia las cajas PDF relevantes, preserva `/Rotate` y mantiene pruebas unitarias sobre rotaciones 90/270, `CropBox`, `MediaBox`, `GetPageSizeWithRotation()` y reemplazo multipagina con orientaciones distintas.

## Limitacion

Las pruebas unitarias validan metadata y geometria con iText. La reproduccion exacta de PDFium para casos donde `rotationRaw=0` pero el visor muestra orientacion efectiva distinta depende de metadata/matriz/cajas del PDF real y queda como validacion funcional con fixture real o documento CORRESPO:8871.
