# SCRUM-285 Observabilidad

## Logs

Se agrego log `Debug` focal en `PdfPageReplacementService` durante el reemplazo fisico de pagina anotada.

Campos:

- `PageNumber`
- `OriginalWidth`
- `OriginalHeight`
- `OriginalRotatedWidth`
- `OriginalRotatedHeight`
- `OriginalRotation`
- `AnnotatedWidth`
- `AnnotatedHeight`
- `AnnotatedRotatedWidth`
- `AnnotatedRotatedHeight`
- `AnnotatedRotation`
- `OutputWidth`
- `OutputHeight`
- `OutputRotatedWidth`
- `OutputRotatedHeight`

## Seguridad

No se registra:

- contenido del PDF
- rutas fisicas completas
- password del PDF
- datos documentales sensibles

## Uso

El log permite comparar la geometria antes/despues sin inspeccionar el documento. Para casos tipo CORRESPO:8871, debe correlacionarse con el `requestId` del flujo superior y con la metadata reportada por el visor.
