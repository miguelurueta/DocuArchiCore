# Funciones

## DocumentosAdjuntosRespuestaController.Get

Nombre: `Get`  
Ruta: `DocuArchi.Api/Controllers/GestionCorrespondencia/GestionRespuesta/DocumentosAdjuntosRespuestaController.cs`  
Repo: `DocuArchi.Api`  
Namespace: `DocuArchi.Api.Controllers.GestionCorrespondencia.GestionRespuesta`  
Clase: `DocumentosAdjuntosRespuestaController`  
Firma: `Task<ActionResult<AppResponses<DocumentoAdjuntoRespuestaRadicadoListDto>>> Get(long idRespuestaRadicado, int page, int pageSize, string? sortField, string? sortDir, bool includeTotal)`  
Responsabilidad: exponer la API canonica paginada de anexos de respuesta radicada.  
Parametros: route `idRespuestaRadicado`; query `page`, `pageSize`, `sortField`, `sortDir`, `includeTotal`.  
Retorno: `AppResponses<DocumentoAdjuntoRespuestaRadicadoListDto>`.  
Errores/excepciones: validacion controlada para claims o parametro invalido; forbidden si la respuesta no es accesible; error de repositorio si falla persistencia.  
Validaciones: `defaulalias` requerido, `usuarioid` requerido y numerico, `idRespuestaRadicado > 0`.  
Dependencias: service de anexos, validacion de claims, logger.  
Observabilidad: log con id respuesta, usuario, alias y paginacion.  
Pruebas que la cubren: `DocumentosAdjuntosRespuestaControllerTests`.  
Notas de compatibilidad: no reemplaza el endpoint legacy; lo complementa.

## SolicitaDocumentosAdjuntosRespuestaRadicadoController.Get

Nombre: `Get`  
Ruta: `DocuArchi.Api/Controllers/GestionCorrespondencia/GestionRespuesta/SolicitaDocumentosAdjuntosRespuestaRadicadoController.cs`  
Repo: `DocuArchi.Api`  
Clase: `SolicitaDocumentosAdjuntosRespuestaRadicadoController`  
Firma: `Task<ActionResult<AppResponses<List<DocumentoAdjuntoRespuestaRadicadoDto>>>> Get(long idRespuestaRadicado)`  
Responsabilidad: conservar API legacy y agregar validacion de `usuarioid`.  
Parametros: query `idRespuestaRadicado`.  
Retorno: lista legacy de `DocumentoAdjuntoRespuestaRadicadoDto`.  
Validaciones: claims `defaulalias`, `usuarioid`, id positivo.  
Pruebas que la cubren: `SolicitaDocumentosAdjuntosRespuestaRadicadoControllerTests`.

## ServiceSolicitaDocumentosAdjuntosRespuestaRadicado.SolicitaDocumentosAdjuntosRespuestaRadicadoAsync

Nombre: `SolicitaDocumentosAdjuntosRespuestaRadicadoAsync`  
Ruta: `MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/Core/ServiceSolicitaDocumentosAdjuntosRespuestaRadicado.cs`  
Repo: `MiApp.Services`  
Clase: `ServiceSolicitaDocumentosAdjuntosRespuestaRadicado`  
Firma canonica: `Task<AppResponses<DocumentoAdjuntoRespuestaRadicadoListDto>> SolicitaDocumentosAdjuntosRespuestaRadicadoAsync(long idRespuestaRadicado, int usuarioId, string defaultDbAlias, DocumentoAdjuntoRespuestaRadicadoQueryDto? query)`  
Firma legacy: `Task<AppResponses<List<DocumentoAdjuntoRespuestaRadicadoDto>>> SolicitaDocumentosAdjuntosRespuestaRadicadoAsync(long idRespuestaRadicado, string defaultDbAlias)`  
Responsabilidad: validar entrada, normalizar query, validar acceso base y delegar consulta.  
Parametros: id respuesta, usuario, alias de base y opciones de paginacion.  
Retorno: respuesta canonica paginada o respuesta legacy.  
Validaciones: id positivo, usuario positivo, alias requerido.  
Dependencias: repository de anexos.  
Pruebas que la cubren: `ServiceSolicitaDocumentosAdjuntosRespuestaRadicadoTests`.

## SolicitaDocumentosAdjuntosRespuestaRadicadoRepository

Nombre: `SolicitaDocumentosAdjuntosRespuestaRadicadoAsync`  
Ruta: `MiApp.Repository/Repositorio/GestionCorrespondencia/GestionRespuesta/Core/SolicitaDocumentosAdjuntosRespuestaRadicadoRepository.cs`  
Repo: `MiApp.Repository`  
Clase: `SolicitaDocumentosAdjuntosRespuestaRadicadoRepository`  
Responsabilidad: leer anexos desde `ra_anexos_respuesta` filtrando por `ra_respuesta_radicado_ID_RESPUESTA_RADICADO`.  
Parametros: id respuesta, alias, query normalizado.  
Retorno: lista canonica de anexos y total opcional.  
Errores/excepciones: error de consulta o validacion de existencia en `ra_respuesta_radicado`.  
Validaciones: existencia base de la respuesta radicada.  
Dependencias: `IDapperCrudEngine`.  
Observabilidad: logs de consulta, filas y duracion.  
Pruebas que la cubren: `SolicitaDocumentosAdjuntosRespuestaRadicadoRepositoryTests`.  
Notas de compatibilidad: mantiene metodo legacy que mapea la consulta canonica al DTO historico.
