# SCRUM-249 Procesamiento PDF

## Libreria

La implementacion usa iText/iText7 en `MiApp.Services`.

Paquetes agregados:

- `itext` version `9.6.0`
- `itext.bouncy-castle-adapter` version `9.6.0`

El proyecto de pruebas focales tambien referencia ambos paquetes para crear y validar PDFs reales.

## Decision

El reemplazo completo existente no procesa internamente paginas PDF; valida el archivo `.pdf` temporal y reemplaza el archivo completo en disco. SCRUM-249 agrega procesamiento real de paginas y por eso usa iText para abrir, contar y copiar paginas de PDFs existentes.

Cuando el PDF original esta protegido, el servicio recibe opcionalmente `OriginalPdfPassword` y lo pasa a iText mediante `ReaderProperties.SetPassword`. La clave se usa solo en memoria para abrir el PDF original durante la operacion.

Si `OriginalPdfPassword` llega en el request, el PDF preparado se escribe con `WriterProperties.SetStandardEncryption` usando esa misma clave. Esto conserva la proteccion funcional por password en el archivo final. No se garantiza preservar byte a byte el diccionario de cifrado original, el owner password ni los flags exactos de permisos del PDF de entrada.

Cuando una pagina anotada tiene tamaño u orientacion diferente a la pagina original que reemplaza, el servicio no adopta el tamaño del temporal. Crea la pagina de salida con la caja original y encaja el contenido anotado dentro de ese rectangulo, para conservar el formato fisico del documento.

## Restricciones

- No usar QuestPDF para importar/copiar paginas existentes.
- No rasterizar paginas.
- No manipular bytes PDF con strings, regex o concatenacion manual.
- Cada PDF anotado temporal debe contener exactamente una pagina.
- Cada PDF anotado se resuelve desde el `RutaTemporalId` del item de pagina, permitiendo reemplazo multipagina sin agrupar varios archivos en la misma sesion temporal.
- `OriginalPdfPassword` no se usa para PDFs temporales anotados, no se guarda, no se retorna y no se registra en auditoria.
- Si el PDF final se re-cifra, `logdocuarchi.CAMPOS` registra solo booleanos derivados como `passwordOriginalSuministrado` y `pdfFinalReencriptado`; nunca registra la clave.

## Nota de licencia

iText 9.6.0 requiere que el proyecto confirme el esquema de licencia aplicable antes de distribuir cambios si no existe aprobacion comercial o cumplimiento AGPL vigente.
