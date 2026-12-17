# Funciones del adaptador implementado

Fuente: [SolicitudDocumentalConsultaAdapter.cs](../../../../../../../MiApp.Services/Service/GestionCorrespondencia/GestionSolicitud/AgentContext/SolicitudDocumentalConsultaAdapter.cs). Commit/hash y revisión por miembro en [evidencia](Evidencias/Adaptador/resultado.json).

| Repo | Tipo | Ruta relativa | Clase/interfaz | Nombre exacto | Parámetros/tipos | Retorno | Descripción | Dependencias |
|---|---|---|---|---|---|---|---|---|
| MiApp.Services | Constructor primario | Service/GestionCorrespondencia/GestionSolicitud/AgentContext/SolicitudDocumentalConsultaAdapter.cs | ResultadoConsultaDocumentosSolicitud | ResultadoConsultaDocumentosSolicitud | bool Exitoso; string Etapa; ContextoDocumentalServiceResult? Contexto=null; AppResponses<ListaDocumentosRadicadosQueryResultDto>? Listado=null; Exception? Causa=null | No aplica | Conserva controles y valores internos; Contexto/Listado/Causa llevan JsonIgnore. | DTOs y resultado de contexto existentes. |
| MiApp.Services | Interfaz/método | Misma ruta | ISolicitudDocumentalConsultaAdapter | ConsultarDocumentosRelacionadosSolicitudAsync | ContextoDocumentalRequest? contexto; int pagina; int tamanoPagina; CancellationToken cancelacion=default | Task<ResultadoConsultaDocumentosSolicitud> | Contrato interno del listado adaptado. | Contexto interno existente. |
| MiApp.Services | Constructor primario | Misma ruta | SolicitudDocumentalConsultaAdapter | SolicitudDocumentalConsultaAdapter | IContextoDocumentalRadicadoService contextos; IListaDocumentosRadicadosRepository documentos | No aplica | Conserva los dos colaboradores existentes. | Resolutor canónico y listado legacy. |
| MiApp.Services | Método | Misma ruta | SolicitudDocumentalConsultaAdapter | ConsultarDocumentosRelacionadosSolicitudAsync | ContextoDocumentalRequest? contexto; int pagina; int tamanoPagina; CancellationToken cancelacion=default | Task<ResultadoConsultaDocumentosSolicitud> | Valida, resuelve, construye consulta canónica y preserva resultados/causas. | ResolveAsync(contexto,cancelacion); SolicitaDocumentosRelacionadosAsync(consulta,alias). |

Propiedades del resultado: Exitoso:boolean y Etapa:string son controles; Contexto, Listado y Causa son datos internos anulables y no se serializan. Interfaz y adaptador no declaran propiedades/campos públicos adicionales. El adaptador recibe colaboradores por constructor primario; no se inventan campos declarados para representarlos.

Etapas controladas: validate, context y read-rows. OperationCanceledException se propaga; las demás excepciones se conservan sin copiar mensajes al objeto público. Los cuatro miembros tienen XML específico y revisión semántica vigente; esto no sustituye ERR de la frontera pendiente.
