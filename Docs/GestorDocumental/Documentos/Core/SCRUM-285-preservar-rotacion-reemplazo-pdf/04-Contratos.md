# SCRUM-285 Contratos

## Endpoint

Metodo HTTP: `POST`
Ruta: `/api/gestor-documental/documentos/reemplazopdf/paginas-anotadas`
Controller: `DocuArchi.Api/Controllers/GestorDocumental/Documentos/ReemplazoPdfController.cs`
Accion: `PostPaginasAnotadas`
Autenticacion/autorizacion: `[Authorize]`
Controller API: `[ApiController]`

## Request

No cambia. Se conserva `ReemplazarPaginasPdfAnotadasRequest` existente.

Campos relevantes:

- `nombreGabinete`
- `idDocumento`
- `originalPdfPassword`
- `paginas[].pageNumber`
- `paginas[].rutaTemporalId`
- `paginas[].archivoTemporalId`
- `paginas[].contentType`
- `motivo`
- `descOp`

## Response

No cambia. Se conserva `AppResponses<ReemplazarPaginasPdfAnotadasResponse?>`.

## Codigos HTTP

No se modifican los codigos existentes:

- `200 OK` para reemplazo exitoso.
- `400 BadRequest` para validaciones de claim, usuario, request o procesamiento funcional.
- `500 InternalServerError` para error inesperado.

## Compatibilidad

- No se agrego endpoint.
- No se cambiaron nombres de campos request/response.
- No se cambio `AppResponses<T>`.
- No se modifico Swagger/OpenAPI.
- No se modifico el flujo de upload temporal frontend.
- El controller sigue delegando en service/use case y no contiene logica PDF.
