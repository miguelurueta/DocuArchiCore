# SCRUM-285 Cambios Tecnicos

## Archivos

- `MiApp.Services/Service/GestorDocumental/Documentos/PdfTools/IPdfPageReplacementService.cs`
- `DocuArchiCore/tests/TramiteDiasVencimiento.Tests/PdfPageReplacementServiceTests.cs`
- `Docs/GestorDocumental/Documentos/ReemplazoPdfPaginasAnotadas/SCRUM-249-Procesamiento-PDF.md`
- `Docs/GestorDocumental/Documentos/ReemplazoPdfPaginasAnotadas/SCRUM-249-Pruebas.md`
- `Docs/GestorDocumental/Documentos/ReemplazoPdfPaginasAnotadas/README.md`

## Decision

La solucion conserva el contenedor visual original de la pagina reemplazada:

- `MediaBox`: se crea la pagina destino con el `GetPageSize()` original y se copia `/MediaBox`.
- `CropBox`: se copia si existe en el diccionario de pagina original.
- `TrimBox`, `BleedBox`, `ArtBox`: se copian si existen.
- `/Rotate`: se conserva con `SetRotation(originalPage.GetRotation())`.
- Contenido anotado: se sigue copiando como Form XObject y se ajusta al tamaño fisico original.

## No Cambios

- No se modifica el controller.
- No se modifica la ruta HTTP.
- No se modifica `AppResponses<T>`.
- No se modifica el contrato JSON.
- No se modifica el flujo de upload temporal por chunks.
- No se agregan repositorios, DTOs ni modelos.

## Observabilidad

`PdfPageReplacementService` acepta `ILogger<PdfPageReplacementService>` opcional y registra en `Debug`:

- `pageNumber`
- dimensiones originales
- dimensiones originales con rotacion
- rotacion original
- dimensiones del PDF temporal anotado
- rotacion del temporal anotado
- dimensiones de salida
- dimensiones de salida con rotacion

No registra rutas completas ni contenido documental.
