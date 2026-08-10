# SCRUM-368 — Contrato DELETE de ListaDocumentosRadicados

## Objetivo

Completar el contrato por fila de `POST /api/GestorDocumental/Documentos/ListaDocumentosRadicados/query` para que frontend pueda ejecutar el DELETE documental real.

## Decisión

Frontend envía `SourceModule` en la consulta. Backend lo normaliza con el catálogo del DELETE y lo devuelve únicamente si es válido. El dato no otorga autorización: el DELETE conserva todas sus validaciones.

## Repos impactados

- `MiApp.DTOs`: request `ListaDocumentosRadicadosTreeQueryRequestDto`.
- `MiApp.Services`: mapeo de filas, disponibilidad y acción Dynamic UI.
- `DocuArchi.Api`: sanitización de errores del endpoint existente.
- `DocuArchiCore`: OpenSpec, documentación y pruebas.

No se modifica repository ni modelo persistente: `ID` ya corresponde a `id_imagen_gabinete` y se expone como `IdAlmacen`.
