# SCRUM-285 Funciones

## PdfPageReplacementService.ReplacePagesWithPdfPagesAsync

Ruta: `MiApp.Services/Service/GestorDocumental/Documentos/PdfTools/IPdfPageReplacementService.cs`
Repo: `MiApp.Services`
Clase: `PdfPageReplacementService`
Firma: `Task<PdfPageReplacementResult> ReplacePagesWithPdfPagesAsync(PdfPageReplacementCommand command, CancellationToken cancellationToken = default)`

Responsabilidad:
Reemplazar una o varias paginas del PDF original con PDFs temporales anotados de una sola pagina.

Parametros:

- `SourcePdfPath`: ruta del PDF original.
- `OutputPdfPath`: ruta del PDF preparado.
- `OriginalPdfPassword`: password opcional del PDF original.
- `Pages`: paginas a reemplazar y rutas de temporales anotados.

Retorno:
`PdfPageReplacementResult` con total de paginas, paginas reemplazadas y tamaño de salida.

Errores/excepciones:
Lanza `InvalidOperationException` para comando invalido, pagina fuera de rango, duplicados, PDF temporal invalido o error de procesamiento.

Pruebas que la cubren:
`PdfPageReplacementServiceTests`.

## PdfPageReplacementService.CopyReplacementPageFittedToOriginalSize

Ruta: `MiApp.Services/Service/GestorDocumental/Documentos/PdfTools/IPdfPageReplacementService.cs`
Repo: `MiApp.Services`
Clase: `PdfPageReplacementService`
Firma: metodo privado.

Responsabilidad:
Crear la pagina reemplazada preservando metadata de la pagina original y dibujar el PDF temporal anotado ajustado al contenedor original.

Cambios relevantes:

- Captura pagina original completa, no solo `GetPageSize()`.
- Copia `/MediaBox`, `/CropBox`, `/TrimBox`, `/BleedBox`, `/ArtBox`.
- Conserva `/Rotate`.
- Registra dimensiones de entrada/salida en debug.

Notas de compatibilidad:
No cambia contratos publicos ni estructura de comando/resultado.
