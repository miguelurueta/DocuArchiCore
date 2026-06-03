# SCRUM-249 Seguridad

## Controles

- Validacion de `defaulalias`.
- Resolucion centralizada del usuario actual.
- Bloqueo de documentos firmados.
- Verificacion de cada ruta temporal de pagina dentro del root permitido.
- Validacion de ownership por usuario para cada `RutaTemporalId` + `ArchivoTemporalId`.
- Extension `.pdf` obligatoria.
- Hash SHA-256 opcional para temporales.
- Rechazo de paginas duplicadas o fuera de rango.
- `OriginalPdfPassword` solo se acepta como valor transitorio para abrir PDFs originales protegidos.
- La contrasena del PDF original no se guarda, no se retorna, no se registra en logs y no se escribe en `logdocuarchi.CAMPOS`.

## PDF original protegido

Si el visor frontend solicita una contrasena para visualizar/anotar el PDF original, esa misma clave puede enviarse en `OriginalPdfPassword` durante el request final.

El backend la usa exclusivamente con iText `ReaderProperties.SetPassword`. Si falta o es incorrecta, la API retorna validacion en `originalPdfPassword` y no reporta reemplazo final exitoso.

Cuando la clave es valida, el PDF preparado/final se vuelve a cifrar con iText `WriterProperties.SetStandardEncryption` usando esa clave transitoria. La proteccion por password se conserva funcionalmente, pero no se promete conservar el diccionario de cifrado original byte a byte ni permisos exactos heredados.

`logdocuarchi.CAMPOS` solo registra indicadores derivados: `passwordOriginalSuministrado` y `pdfFinalReencriptado`.

## Control anti-desfase

Para evitar que el frontend envie una pagina anotada sobre una version antigua del PDF, el endpoint acepta una validacion opcional basada en:

- hash del PDF original renderizado por el frontend;
- tamaño, alto y rotacion de la pagina original renderizada;
- huella opcional de pagina (`SourcePageFingerprintSha256`).

El backend compara esos valores contra el PDF fisico actual antes de preparar el reemplazo. Si no coinciden, rechaza con validacion y no crea respaldo ni reemplazo fisico.

No se recomienda guardar imagenes renderizadas ni hacer comparacion pixel a pixel como control base. Puede producir falsos positivos por DPI, escala o antialiasing, y aumenta el riesgo de almacenar contenido visual innecesario.

## Casos QT pendientes

Los E2E o integracion deben cubrir traversal, extension no PDF, contenido no PDF, paginas duplicadas, documento firmado, rutas temporales cruzadas entre usuarios y ausencia de bypass SQL.
