# Funciones

## ListaDocumentosRadicadosTreeQueryRequestDto

- Repo: MiApp.DTOs
- Ruta: `DTOs/GestorDocumental/Documentos/ListaDocumentosRadicados/ListaDocumentosRadicadosDtos.cs`
- Cambio: agrega `DocumentRelationScope`.
- Valores: `documentsOnly`, `includeResponseAttachments`, `responseAttachmentsOnly`.
- Default: `documentsOnly`.

## ListaDocumentosRadicadosQueryResultDto

- Repo: MiApp.DTOs
- Responsabilidad: resultado interno del repositorio.
- Campos: `Rows`, `TotalRecords`.
- Uso: evita que service calcule total desde la pagina retornada.

## SolicitaListaDocumentosRadicadosTreeAsync

- Repo: MiApp.Services
- Clase: `ListaDocumentosRadicadoService`
- Firma: `Task<AppResponses<object>> SolicitaListaDocumentosRadicadosTreeAsync(ListaDocumentosRadicadosTreeQueryRequestDto req, int idUsuarioGestion, string defaultDbAlias)`
- Responsabilidad: validar request, llamar repository, mapear filas a tabla dinamica y propagar total real.
- Errores: retorna `validation` para campos invalidos y `error` para excepciones controladas.
- Observabilidad: registra `DocumentRelationScope`, `EnablePagination`, `rowCount` y `totalRecords`.

## SolicitaDocumentosRelacionadosAsync

- Repo: MiApp.Repository
- Clase: `ListaDocumentosRadicadosRepository`
- Firma: `Task<AppResponses<ListaDocumentosRadicadosQueryResultDto>> SolicitaDocumentosRelacionadosAsync(ListaDocumentosRadicadosTreeQueryRequestDto request, string defaultDbAlias)`
- Responsabilidad: construir `QueryOptions`, aplicar scope documental y resolver total real.
- Tablas: gabinete dinamico validado y `ra_anexos_respuesta`.
- Retorno: filas legacy y total real filtrado.

## DapperCrudEngine.GetAllAsync

- Repo: MiApp.Repository
- Cambio: agrega lectura de `QueryOptions.RawParameters`.
- Responsabilidad: permitir parametros para condiciones raw sin concatenar valores.
- Compatibilidad: consumidores existentes no cambian porque `RawParameters` inicia vacio.
