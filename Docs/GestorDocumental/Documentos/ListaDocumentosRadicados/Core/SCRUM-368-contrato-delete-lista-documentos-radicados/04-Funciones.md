# Funciones

## `SolicitaListaDocumentosRadicadosTreeAsync`

- **Ruta:** `MiApp.Services/Service/GestorDocumental/Documentos/ListaDocumentosRadicados/ListaDocumentosRadicadoService.cs`.
- **Firma:** `Task<AppResponses<object>> SolicitaListaDocumentosRadicadosTreeAsync(ListaDocumentosRadicadosTreeQueryRequestDto, int, string)`.
- **Responsabilidad:** consultar documentos, normalizar `SourceModule` y entregar contrato Dynamic UI.
- **Parametros:** request, usuario y alias; `SourceModule` viene del request.
- **Retorno:** tabla o filas con metadata de visualización y eliminación.
- **Errores:** validación o excepción sanitizada, con código y `requestId`.
- **Dependencias:** repository e `DeleteSourceModuleCatalog`.
- **Observabilidad:** log estructurado con usuario, gabinete, origen normalizado y disponibilidad.
- **Pruebas:** `ListaDocumentosRadicadoServiceTests`.

## `MapRows`

- **Ruta:** misma clase de Service.
- **Firma:** `List<UiRowDto> MapRows(IEnumerable<ListaDocumentosRadicadosLegacyRowDto>, string, string?, string?)`.
- **Responsabilidad:** crear `DocumentId`, `IdAlmacen`, gabinete, origen y `CanDelete` por fila.
- **Parametros:** filas repository, modo, gabinete y origen ya normalizado.
- **Retorno:** filas `UiRowDto` compatibles.
- **Errores:** no lanza errores de transporte; valores faltantes dejan `CanDelete=false`.
- **Dependencias:** DTOs Dynamic UI.
- **Observabilidad:** se resume en el log final de query.
- **Pruebas:** casos de origen válido, ausente e inválido.

## `eliminar_item`

- **Ruta:** configuración Dynamic UI en el mismo Service y controller existente `POST .../action`.
- **Firma:** `UiActionDto BuildDeleteDocumentAction(string)` y dispatch `ActionId=eliminar_item`.
- **Responsabilidad:** declarar el DELETE de cliente o rechazar la acción legacy sin borrar.
- **Parametros:** `IdAlmacen`, `NombreGabinete`, `SourceModule` mapeados explícitamente desde la fila.
- **Retorno:** `client_event` para DELETE; la ruta action retorna validación controlada.
- **Errores:** nunca retorna `Operation=deleted` ficticio.
- **Dependencias:** endpoint `DeleteDocumentoController` ya existente.
- **Observabilidad:** logs del query y del DELETE existente.
- **Pruebas:** mapeo de acción y rechazo de acción legacy.
