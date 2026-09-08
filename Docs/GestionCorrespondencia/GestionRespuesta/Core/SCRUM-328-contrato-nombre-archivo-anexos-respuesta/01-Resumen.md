# SCRUM-328 - Contrato nombre archivo anexos respuesta

## Objetivo

Actualizar y blindar el contrato de la API que lista documentos adjuntos de respuesta radicada para que cada item retorne el nombre real del archivo.

## API impactada

`GET /api/GestionCorrespondencia/solicita-documentos-adjuntos-respuesta-radicado?idRespuestaRadicado={idRespuestaRadicado}`

## Problema

El frontend necesita mostrar el nombre del archivo asociado al adjunto. La fuente real ya existe en base de datos: `ra_anexos_respuesta.nombre_archivo`.

El contrato debe exponer ese valor en cada item como `NombreArchivo`.

## Alcance

- Validar contrato legacy `AppResponses<List<DocumentoAdjuntoRespuestaRadicadoDto>>`.
- Mantener compatibilidad con PascalCase del API actual.
- Documentar fuente de datos y mapeo.
- Actualizar documentacion existente de SCRUM-162.
- Agregar pruebas focales de repository, service y controllers.

## No alcance

- No crear columna nueva en base de datos.
- No cambiar nombres globales JSON.
- No cambiar descarga o visualizacion binaria de documentos.
- No exponer rutas fisicas de almacenamiento.

## Repos impactados

- `DocuArchiCore`: pruebas, OpenSpec y documentacion.
- `DocuArchi.Api`: validacion por pruebas de controller existente.
- `MiApp.DTOs`: validacion por contrato DTO existente.
- `MiApp.Services`: validacion por pruebas de preservacion de dato.
- `MiApp.Repository`: validacion por prueba de proyeccion `nombre_archivo AS NombreArchivo`.

