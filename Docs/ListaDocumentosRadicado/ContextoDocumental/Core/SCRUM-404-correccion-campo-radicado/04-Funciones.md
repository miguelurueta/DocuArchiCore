# Inventario de funciones

## Detalle enterprise

### `IsDocumentRelationField`

- Ruta: `MiApp.Models/Models/GestorDocumental/ContextoDocumental/ContextoDocumentalModels.cs`.
- Firma: `bool IsDocumentRelationField(string? field)`.
- Responsabilidad: reconocer únicamente `ENLASE` sin distinguir mayúsculas.
- Parametros: nombre de campo nullable.
- Retorno: verdadero solo para ENLASE.
- Errores: no lanza; valores nulos o distintos retornan falso.
- Dependencias: `DocumentRelationField`.
- Observabilidad: no registra datos.
- Pruebas: aceptación/rechazo de campos canónicos e índices.

### `HasDocumentRelationFieldAsync`

- Ruta: `MiApp.Repository/Repositorio/GestorDocumental/ContextoDocumental/IContextoDocumentalRepository.cs`.
- Firma: operación asíncrona por servidor y gabinete.
- Responsabilidad: comprobar metadata física `CAMPO=ENLASE`.
- Parametros: servidor, gabinete y cancelación.
- Retorno: booleano de existencia.
- Errores: infraestructura se propaga al servicio para sanitización.
- Dependencias: conexión y consulta parametrizada de metadata.
- Observabilidad: no expone SQL ni credenciales.
- Pruebas: ENLASE presente, ausente y duplicado.

### `RadicacionContextResolver.ResolveAsync`

- Ruta: `MiApp.Services/Service/GestorDocumental/ContextoDocumental/ContextoDocumentalService.cs`.
- Firma: resolución asíncrona de contexto por request.
- Responsabilidad: localizar por índice funcional, deduplicar, validar ENLASE y construir contexto.
- Parametros: radicado, tipo, fuente y cancelación.
- Retorno: contexto con `CampoRadicado=ENLASE`.
- Errores: not-found, conflict y configuration-invalid.
- Dependencias: repositorio, catálogo de política y logger.
- Observabilidad: requestId, fase, resolver, candidatos y duración.
- Pruebas: 200, 404, 409, metadata inválida y deduplicación.

### `ListaDocumentosRadicadoService.RevalidateContextAsync`

- Ruta: `MiApp.Services/Service/GestorDocumental/ListaDocumentosRadicados/ListaDocumentosRadicadoService.cs`.
- Firma: revalidación asíncrona previa al listado.
- Responsabilidad: reconstruir el contexto desde el radicado y comparar gabinete/campo.
- Parametros: solicitud normalizada y cancelación.
- Retorno: finaliza sin valor cuando el contexto coincide.
- Errores: request inválido o configuración inconsistente.
- Dependencias: repositorio de contexto y política ENLASE.
- Observabilidad: rechazo correlacionado sin datos sensibles.
- Pruebas: gabinete manipulado, campo inválido y flujo válido.

## Agregadas

- `ContextoDocumentalPolicyCatalog.DocumentRelationField`.
- `ContextoDocumentalPolicyCatalog.IsDocumentRelationField`.
- `IContextoDocumentalRepository.HasDocumentRelationFieldAsync`.
- `ListaDocumentosRadicadoService.RevalidateContextAsync`.

## Modificadas

- `RadicacionContextResolver.ResolveAsync`: deduplica y asigna `ENLASE`.
- `ContextoDocumentalRepository.ResolveWorkflowAsync`: valida `ENLASE` antes de retornar contexto.
- `ListaDocumentosRadicadoService.ValidateAndNormalizeQueryRequest`: normaliza CONSULTA y sólo permite `documentsOnly`/`ENLASE`.
- `ListaDocumentosRadicadoService.MapRows`: mantiene `CanDelete=false`.

## Eliminadas o reemplazadas

- `ResolveCampoRadicadoAsync` fue reemplazada por una operación semántica de validación.
- `IsAllowedRadicadoField` fue reemplazada; ya no existe allowlist ambigua.
