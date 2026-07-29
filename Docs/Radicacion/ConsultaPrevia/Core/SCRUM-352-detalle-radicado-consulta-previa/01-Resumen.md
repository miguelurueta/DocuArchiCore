# Resumen

SCRUM-352 agrega la API de detalle vertical de radicado para Consulta Previa.

Objetivo: entregar a frontend un contrato tipado vertical para mostrar el detalle de un radicado seleccionado sin depender de grillas legacy.

Endpoint: `GET /api/radicacion/consulta-previa/{radicado}/detalle?idPlantilla={idPlantilla}&tipo=entrante|saliente`.

El frontend puede abrir un detalle sin depender de scroll horizontal, GridView ni payloads WebForms. El backend entrega campos ordenados, visibles, destacados y acciones informativas.

Repos impactados:
- `DocuArchi.Api`
- `MiApp.DTOs`
- `MiApp.Models`
- `MiApp.Services`
- `MiApp.Repository`
- `DocuArchiCore`

Resultado esperado: `AppResponses<ConsultaPreviaRadicadoDetalleDto>` con `campos[]`, `accionesDisponibles`, `requestId` y errores catalogados.
