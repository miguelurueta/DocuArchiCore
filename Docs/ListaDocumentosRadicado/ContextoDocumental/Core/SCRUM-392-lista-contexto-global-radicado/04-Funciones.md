# Funciones

## Controller.Get

- Ruta: `DocuArchi.Api/Controllers/GestorDocumental/ContextoDocumental/ContextoDocumentalRadicadoController.cs`.
- Firma: `Get(string radicado, ContextoDocumentalRadicadoQueryDto query, CancellationToken)`.
- Responsabilidad: validar claims confiables, construir request y mapear resultado a HTTP.
- Retorno: `AppResponses<ContextoDocumentalRadicadoDto?>`.
- Errores: 400, 401, 403, 404, 409 y 500 mediante catálogo sanitizado.

## ContextoDocumentalRadicadoService.ResolveAsync

- Repo: MiApp.Services.
- Parámetros: request canónico y cancellation token.
- Responsabilidad: validar fuente/módulo, seleccionar un único resolver y producir DTO.
- Dependencias: `IContextoDocumentalResolver`, logger.
- Retorno: `ContextoDocumentalServiceResult`.

## Resolvers ResolveAsync

- Radicación: consulta candidato por radicado y tipo.
- Workflow: exige ruta/tarea, valida radicado y resuelve gabinete.
- Ambos resuelven un único campo documental permitido; cero, duplicados o configuración no permitida producen estado controlado.

## ContextoDocumentalRepository

- `FindByRadicacionAsync`: tablas `ra_rad_estados_modulo_radicacion` y `tipo_doc_entrante`; filtros parametrizados.
- `ResolveDocumentFieldAsync`: tabla `detalle_gabienete`; obtiene el campo marcado como radicado.
- `FindByWorkflowAsync`: `rutas_workflow`, tabla dinámica validada `DAT_ADIC_TAR*` y `configuracion_gabinete`.
- Retorno: `ContextoDocumentalQueryResult`; no retorna contratos HTTP.

## ListaDocumentosRadicadoService / Repository

Reciben el contexto canónico, validan el campo mediante `ContextoDocumentalPolicyCatalog`, consultan con QueryOptions y retornan filas UI y total. Pruebas: focales 34/34 y E2E live 1/1.

## Matriz transversal

- Parametros: radicado, fuente, tipo, ruta/tarea, usuario, aliases y cancellation token según la función.
- Dependencias: servicio, resolvers, repository, DapperCrudEngine, QueryOptions y logger.
- Observabilidad: requestId, fase, duración, estado y código sanitizado.
- Pruebas: contrato, DI, servicio, repository y E2E local real.
