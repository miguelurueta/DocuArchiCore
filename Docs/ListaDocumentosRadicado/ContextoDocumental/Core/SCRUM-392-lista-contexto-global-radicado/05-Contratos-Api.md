# Contratos API

## Resolver contexto

- Método: `GET`.
- Ruta: `/api/gestor-documental/radicados/{radicado}/contexto-documental`.
- Autenticación: Bearer; claims `usuarioid`, `defaulalias` y `defaulaliaswf` cuando la fuente es Workflow.
- Query: `sourceModule=CONSULTA`, `resolutionSource=RADICACION|WORKFLOW`, `tipo`, `idRutaWorkflow`, `idTareaWorkflow` según fuente.

Respuesta 200: `success`, `message`, `data` con radicado, tipo, gabinete, campo, sourceModule, codigoImpl y scope; `meta.status`, requestId y responseVersion; `errors=[]`.

Errores: 400 fuente/request inválido; 401 sin token; 403 claims/acceso; 404 no encontrado; 409 ambiguo o mismatch; 500 configuración inválida.

## Consultar documentos

- Método: `POST`.
- Ruta: `/api/GestorDocumental/Documentos/ListaDocumentosRadicados/query`.
- Body relevante: `NombreGabinete`, `CampoRadicado`, `Radicado`, `DocumentRelationScope=documentsOnly`, `SourceModule=CONSULTA`, paginación y modo de vista.
- Respuesta: `AppResponses<object>` con `Data.Rows` y `Data.Pagination.Total`.

Ejemplo encadenado exitoso: el contexto del radicado `2600466700062` produjo gabinete/campo válidos y el listado retornó tres filas. Los contratos existentes se amplían aditivamente; no se elimina compatibilidad previa.

## Request y Response

Request: route/query para contexto y JSON para listado. Response: envelope `AppResponses<T>`.

## Codigos HTTP y Codigos Funcionales

Los códigos HTTP son 200, 400, 401, 403, 404, 409 y 500. Los códigos funcionales incluyen `GD_DOCUMENT_CONTEXT_NOT_FOUND`, `GD_DOCUMENT_CONTEXT_WORKFLOW_MISMATCH`, `GD_DOCUMENT_CONTEXT_SOURCE_INVALID` y `GD_DOCUMENT_CONTEXT_CONFIGURATION_INVALID`.

## Compatibilidad y Sanitizacion

Compatibilidad aditiva con consumidores existentes. Sanitizacion: ninguna respuesta expone SQL, cadena de conexión, token, contraseña o excepción interna.
