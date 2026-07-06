## Context

- Jira issue key: SCRUM-317
- Jira summary: ACTUALIZACION-API-LISTA-DOCUMENTOS-ANEXOS
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-317

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

PROMPT ARQUITECTONICO - Backend Gestion Correspondencia / Radicacion API 02 - Modernizacion de documentos adjuntos de respuesta radicado ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ ROL ESPERADO ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Actua como Arquitecto Backend .NET senior especializado en: .NET API por capas Controller -> Service -> Repository; migracion controlada de APIs legacy-compatible hacia rutas canonicas REST; DapperCrudEngine y QueryOptions; contratos AppResponses<T> ; seguridad por claims ( defaulalias , usuarioid ); autorizacion funcional por tramite/respuesta/radicado; gestion documental y anexos de respuesta; consultas parametrizadas; paginacion server; observabilidad y errores funcionales; compatibilidad con frontend React; pruebas unitarias, contrato e integracion. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ OBJETIVO ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Modernizar la API existente que lista documentos adjuntos/anexos de una respuesta radicada. API actual legacy-compatible: GET /api/GestionCorrespondencia/solicita-documentos-adjuntos-respuesta-radicado?idRespuestaRadicado={id} Debe conservarse para compatibilidad. Nueva API canonica recomendada: GET /api/gestion-correspondencia/respuestas/{idRespuestaRadicado}/documentos-adjuntos Esta API debe listar exclusivamente anexos de respuesta guardados en: ra_anexos_respuesta No debe reemplazar ni mezclar responsabilidades con: POST /api/GestorDocumental/Documentos/ListaDocumentosRadicados/query Ese endpoint lista documentos relacionados del radicado. Este prompt cubre solo la API especializada para anexos de respuesta. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ RESTRICCIONES CRITICAS ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ No romper la ruta legacy-compatible existente. No eliminar ni renombrar contratos publicos existentes sin adapter de compatibilidad. No usar ASMX. No usar Session legacy. SQL concatenado queda prohibido. Entity Framework queda prohibido para este cambio. No exponer rutas fisicas, bytes, tokens, passwords, connection strings ni SQL sensible. No autorizar solo por existencia de token: debe existir validacion funcional sobre idRespuestaRadicado . No mezclar la lista especializada de anexos con ListaDocumentosRadicados/query . No mover logica de negocio al controller. No SQL en controller, no acceso directo a repositorios desde controller, delegar a service/use case. No implementar cambios frontend en este prompt. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ RUTAS CANONICAS ESPERADAS ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Estructura canonica obligatoria para componentes nuevos o movidos: DocuArchi.Api/Controllers/<Dominio>/<Componente>/
MiApp.Services/Service/<Dominio>/<Componente>/
MiApp.Repository/Repositorio/<Dominio>/<Componente>/
MiApp.DTOs/DTOs/<Dominio>/<Componente>/
MiApp.Models/Models/<Dominio>/<Componente>/
DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs Para este cambio: <Dominio> = GestionCorrespondencia
<Componente> = GestionRespuesta/Core
<Modulo> = GestionCorrespondenciaRespuesta Rutas esperadas: DocuArchi.Api/Controllers/GestionCorrespondencia/GestionRespuesta/
MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/Core/
MiApp.Repository/Repositorio/GestionCorrespondencia/GestionRespuesta/Core/
MiApp.DTOs/DTOs/GestionCorrespondencia/GestionRespuesta/Core/
MiApp.Models/Models/GestionCorrespondencia/Core/
DocuArchi.Api/Infrastructure/DependencyInjection/GestionCorrespondenciaRespuestaServiceCollectionExtensions.cs Registro DI: builder.Services.Add<Modulo>(builder.Configuration) Program.cs solo debe contener llamada de alto nivel. Los registros internos deben quedar en extension method modular. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ CONTEXTO ACTUAL CONFIRMADO ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Ya existe implementacion funcional: DocuArchi.Api\Controllers\GestionCorrespondencia\GestionRespuesta\SolicitaDocumentosAdjuntosRespuestaRadicadoController.cs
MiApp.Services\Service\GestionCorrespondencia\GestionRespuesta\Core\ServiceSolicitaDocumentosAdjuntosRespuestaRadicado.cs
MiApp.Repository\Repositorio\GestionCorrespondencia\GestionRespuesta\Core\SolicitaDocumentosAdjuntosRespuestaRadicadoRepository.cs
MiApp.DTOs\DTOs\GestionCorrespondencia\GestionRespuesta\Core\DocumentoAdjuntoRespuestaRadicadoDto.cs Ruta actual: [Route("api/GestionCorrespondencia")]
[HttpGet("solicita-documentos-adjuntos-respuesta-radicado")] Parametro actual: idRespuestaRadicado Contrato actual: AppResponses<List<DocumentoAdjuntoRespuestaRadicadoDto>> DTO actual: public sealed class DocumentoAdjuntoRespuestaRadicadoDto
{
    public int IdAnexoRespuesta { get; set; }
    public int IdRespuestaRadicado { get; set; }
    public string Radicado { get; set; } = string.Empty;
    public string Asunto { get; set; } = string.Empty;
    public string TipoAdjunto { get; set; } = string.Empty;
    public long IdImagen { get; set; }
    public string Gabinete { get; set; } = string.Empty;
    public string NombreArchivo { get; set; } = string.Empty;
} Consulta actual: TableName = "ra_anexos_respuesta"
Filtro = ra_respuesta_radicado_ID_RESPUESTA_RADICADO = idRespuestaRadicado
OrderBy = id_anexo_respuesta DESC Proyeccion actual: id_anexo_respuesta AS IdAnexoRespuesta,
ra_respuesta_radicado_ID_RESPUESTA_RADICADO AS IdRespuestaRadicado,
'' AS Radicado,
'' AS Asunto,
'AnexoRespuesta' AS TipoAdjunto,
id_imagen_gabinete AS IdImagen,
COALESCE(nombre_gabinete, '') AS Gabinete,
COALESCE(nombre_archivo, '') AS NombreArchivo ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ HALLAZGO QUIRURGICO ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ La API actual sirve como base, pero no cumple completamente con el estandar de APIs recientes. Cumple: usa [Authorize] ; usa AppResponses<List<T>> ; separa Controller -> Service -> Repository; usa defaulalias ; usa DapperCrudEngine/QueryOptions; consulta ra_anexos_respuesta ; tiene pruebas unitarias asociadas. Brechas: ruta con naming legacy y mayusculas: /api/GestionCorrespondencia/solicita-documentos-adjuntos-respuesta-radicado no expone ruta canonica REST; valida defaulalias , pero no valida usuarioid ; no valida autorizacion funcional del usuario sobre idRespuestaRadicado ; DTO retorna Radicado y Asunto vacios artificialmente; no soporta paginacion server formal; el service aplica .Take(100) en memoria; no retorna TotalRecords ; no retorna metadata suficiente para UI moderna; no esta preparada para eliminacion/visualizacion controlada con contexto claro; no documenta explicitamente relacion con ListaDocumentosRadicados/query . ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ CASO REAL DE REFERENCIA ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Al almacenar un anexo desde Gestion Respuesta: POST /api/gestor-documental/almacenamiento se crea una fila en ra_anexos_respuesta . Ejemplo validado: Radicado: 2500466700035
NombreGabinete: CORRESPO
IdAlmacen: 9964
IdRespuestaRadicado: 640
IdAnexoRespuesta: 156
NombreArchivo en ra_anexos_respuesta: DIG00009926.PDF Validacion SQL: SELECT
  id_anexo_respuesta,
  ra_respuesta_radicado_ID_RESPUESTA_RADICADO,
  id_imagen_gabinete,
  nombre_gabinete,
  nombre_archivo
FROM ra_anexos_respuesta
WHERE ra_respuesta_radicado_ID_RESPUESTA_RADICADO = 640; La API especializada debe permitir listar este anexo usando: idRespuestaRadicado = 640 No debe requerir Radicado + NombreGabinete para esta consulta, porque la relacion funcional source-of-truth de anexos de respuesta es: ra_anexos_respuesta.ra_respuesta_radicado_ID_RESPUESTA_RADICADO ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ DECISION ARQUITECTONICA ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Conservar API actual como compatibilidad: GET /api/GestionCorrespondencia/solicita-documentos-adjuntos-respuesta-radicado?idRespuestaRadicado={id} Agregar API canonica: GET /api/gestion-correspondencia/respuestas/{idRespuestaRadicado}/documentos-adjuntos Ambas pueden delegar al mismo service moderno. Regla: no duplicar logica de consulta; no crear un segundo repository con SQL equivalente si el actual puede evolucionarse; no romper consumidores existentes; no cambiar semantica de ra_anexos_respuesta ; no usar esta API para listar todos los documentos del radicado. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ CONTRATO OBJETIVO ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Endpoint canonico: GET /api/gestion-correspondencia/respuestas/{idRespuestaRadicado}/documentos-adjuntos Query params: page=1
pageSize=25
sortField=idAnexoRespuesta
sortDir=DESC
includeTotal=true Reglas de query params: page opcional, default 1 ; pageSize opcional, default 25 ; pageSize maximo recomendado 100 ; sortField debe normalizarse con allowlist; sortDir solo ASC o DESC ; includeTotal default true . Allowlist de ordenamiento: idAnexoRespuesta
idImagen
nombreArchivo
gabinete Response: AppResponses<DocumentoAdjuntoRespuestaRadicadoListDto> DTO recomendado: public sealed class DocumentoAdjuntoRespuestaRadicadoListDto
{
    public long IdRespuestaRadicado { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalRecords { get; set; }
    public IReadOnlyList<DocumentoAdjuntoRespuestaRadicadoItemDto> Items { get; set; } = [];
}

public sealed class DocumentoAdjuntoRespuestaRadicadoItemDto
{
    public long IdAnexoRespuesta { get; set; }
    public long IdRespuestaRadicado { get; set; }
    public long IdImagen { get; set; }
    public string Gabinete { get; set; } = string.Empty;
    public string NombreArchivo { get; set; } = string.Empty;
    public string TipoAdjunto { get; set; } = "AnexoRespuesta";
    public string? Radicado { get; set; }
    public string? Asunto { get; set; }
    public bool PermiteVisualizar { get; set; }
    public bool PermiteEliminar { get; set; }
} Compatibilidad: El DTO actual DocumentoAdjuntoRespuestaRadicadoDto puede conservarse para la ruta legacy. La ruta canonica debe usar DTO moderno si se requiere paginacion formal. Si se decide reutilizar el DTO actual para minimizar cambios, documentar deuda tecnica y al menos corregir: paginacion; autorizacion; usuarioid ; total real; ruta canonica. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ RESPUESTAS ESPERADAS ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Con datos: {
  "success": true,
  "message": "YES",
  "data": {
    "idRespuestaRadicado": 640,
    "page": 1,
    "pageSize": 25,
    "totalRecords": 1,
    "items": [
      {
        "idAnexoRespuesta": 156,
        "idRespuestaRadicado": 640,
        "idImagen": 9964,
        "gabinete": "CORRESPO",
        "nombreArchivo": "DIG00009926.PDF",
        "tipoAdjunto": "AnexoRespuesta",
        "radicado": "2500466700035",
        "asunto": null,
        "permiteVisualizar": true,
        "permiteEliminar": true
      }
    ]
  },
  "meta": {
    "status": "success"
  },
  "errors": []
} Sin datos: {
  "success": true,
  "message": "Sin resultados",
  "data": {
    "idRespuestaRadicado": 640,
    "page": 1,
    "pageSize": 25,
    "totalRecords": 0,
    "items": []
  },
  "meta": {
    "status": "empty"
  },
  "errors": []
} Validacion: {
  "success": false,
  "message": "IdRespuestaRadicado requerido",
  "data": null,
  "errors": [
    {
      "type": "Validation",
      "field": "idRespuestaRadicado",
      "message": "IdRespuestaRadicado requerido"
    }
  ]
} ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ AUTORIZACION FUNCIONAL ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ La API no debe limitarse a validar token y alias. Debe validar: claim defaulalias ; claim usuarioid ; idRespuestaRadicado > 0 ; existencia de la respuesta radicada; que el usuario tenga acceso funcional a esa respuesta/radicado/tarea, segun patron existente del modulo. Validar contra ra_respuesta_radicado y/o relacion workflow/radicado segun el modelo real. Si no existe una regla de autorizacion funcional ya implementada: crear metodo explicito de validacion en repository/service; no simular autorizacion en frontend; documentar cualquier brecha como deuda tecnica controlada. No retornar anexos si el usuario no esta autorizado. Respuesta recomendada: success=false
message=No autorizado para consultar anexos de esta respuesta
HTTP 403 o BadRequest segun patron del repo Respetar el patron HTTP predominante en APIs recientes del repo. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ CONSULTA REPOSITORY ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Consulta base: SELECT
  ar.id_anexo_respuesta AS IdAnexoRespuesta,
  ar.ra_respuesta_radicado_ID_RESPUESTA_RADICADO AS IdRespuestaRadicado,
  ar.id_imagen_gabinete AS IdImagen,
  COALESCE(ar.nombre_gabinete, '') AS Gabinete,
  COALESCE(ar.nombre_archivo, '') AS NombreArchivo,
  'AnexoRespuesta' AS TipoAdjunto
FROM ra_anexos_respuesta ar
WHERE ar.ra_respuesta_radicado_ID_RESPUESTA_RADICADO = @idRespuestaRadicado
ORDER BY ar.id_anexo_respuesta DESC Si se puede resolver radicado/asunto sin alto costo: LEFT JOIN ra_respuesta_radicado rr
  ON rr.ID_RESPUESTA_RADICADO = ar.ra_respuesta_radicado_ID_RESPUESTA_RADICADO Seleccionar solo columnas necesarias. No exponer: rutas fisicas; bytes; ubicacion interna del archivo; SQL; datos sensibles innecesarios. Paginacion: aplicar Limit/Offset solo en la API canonica; calcular COUNT(*) real si includeTotal=true ; no usar .Take(100) en service como control principal. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ CONTROLLER ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Crear o extender controller moderno: DocuArchi.Api\Controllers\GestionCorrespondencia\GestionRespuesta\DocumentosAdjuntosRespuestaController.cs Ruta: [ApiController]
[Authorize]
[Route("api/gestion-correspondencia/respuestas")]
public sealed class DocumentosAdjuntosRespuestaController : ControllerBase
{
    [HttpGet("{idRespuestaRadicado:long}/documentos-adjuntos")]
    public async Task<ActionResult<AppResponses<DocumentoAdjuntoRespuestaRadicadoListDto>>> Get(...)
} El controller debe: validar defaulalias ; validar usuarioid ; validar idRespuestaRadicado ; normalizar query params basicos o delegarlos al service segun patron; no contener SQL; no acceso directo a repositorios; delegar a service/use case; no construir queries; no resolver reglas de negocio complejas; documentar Swagger/OpenAPI con request, response, codigos HTTP, contrato AppResponses<T> y ejemplos sanitizados; retornar Ok(result) si success=true ; retornar error controlado si success=false . Ruta legacy: SolicitaDocumentosAdjuntosRespuestaRadicadoController Debe mantenerse. Puede delegar al mismo service o a un adapter de compatibilidad. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ SERVICE ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Responsabilidades: validar defaultDbAlias ; validar usuarioid ; validar idRespuestaRadicado ; normalizar paginacion; normalizar ordenamiento con allowlist; validar autorizacion funcional; consultar anexos en repository; construir AppResponses<T> ; retornar Sin resultados con success=true ; definir PermiteVisualizar y PermiteEliminar segun permisos reales disponibles; no consumir ASMX; no usar Session . Compatibilidad: mantener metodo actual si hay consumidores; agregar metodo moderno con request/query DTO; si la ruta legacy sigue devolviendo List<DocumentoAdjuntoRespuestaRadicadoDto> , mapear desde el resultado moderno sin duplicar consulta. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ REPOSITORY ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Responsabilidades: consultar ra_anexos_respuesta ; filtrar por idRespuestaRadicado ; ejecutar COUNT(*) si aplica; aplicar Limit/Offset ; validar existencia/autorizacion con consultas parametrizadas; usar QueryOptions o mecanismo parametrizado aprobado del repo; no concatenar valores. Ubicacion esperada: MiApp.Repository\Repositorio\GestionCorrespondencia\GestionRespuesta\Core\SolicitaDocumentosAdjuntosRespuestaRadicadoRepository.cs O crear repository moderno solo si el existente no puede evolucionarse sin romper compatibilidad: MiApp.Repository\Repositorio\GestionCorrespondencia\GestionRespuesta\Core\DocumentosAdjuntosRespuestaRepository.cs ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ RELACION CON LISTA DOCUMENTOS RADICADOS ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Este prompt no reemplaza: POST /api/GestorDocumental/Documentos/ListaDocumentosRadicados/query Relacion entre APIs: ListaDocumentosRadicados/query
  Lista documentos del radicado.
  Puede incluir/excluir anexos segun DocumentRelationScope.
  Usa Radicado + NombreGabinete + CampoRadicado.

documentos-adjuntos de respuesta
  Lista solo anexos de una respuesta.
  Usa idRespuestaRadicado.
  Fuente principal: ra_anexos_respuesta. No mezclar scopes. No hacer que la UI dependa de paginar documentos relacionados para encontrar anexos de respuesta. Para una vista especifica de anexos de respuesta, consumir la API canonica de este prompt. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ REGLAS TECNICAS ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ PROHIBIDO: eliminar la ruta actual legacy-compatible; cambiar la semantica de idRespuestaRadicado ; listar anexos por Radicado si la fuente funcional es idRespuestaRadicado ; SQL concatenado; usar Session legacy; consumir ASMX; retornar rutas fisicas; retornar bytes; hacer .Take(100) en service como paginacion principal; autorizar solo por existencia de token; duplicar logica en dos repositories equivalentes. OBLIGATORIO: conservar compatibilidad del endpoint actual; agregar ruta canonica REST; usar AppResponses<T> ; validar defaulalias ; validar usuarioid ; validar autorizacion funcional; usar consultas parametrizadas; paginar en repository/engine; retornar totalRecords en contrato moderno; retornar success=true cuando no existan anexos; agregar XML comments en metodos publicos nuevos; documentar funciones publicas con parametros, retorno y errores; registrar logs estructurados sin datos sensibles; actualizar DI si se crean nuevos servicios; agregar/actualizar tests. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ PATRON DE ERRORES ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Como API critica con claims, permisos y documentos, debe usar patron de errores funcionales alineado con APIs recientes: ErrorCatalog
ErrorDescriptor
ErrorResponseFactory
Sanitizacion Los errores deben incluir: requestId
Code
UserMessage
metaStatus Reglas: sanitizar mensajes tecnicos antes de exponerlos; no retornar excepciones crudas al frontend; diferenciar validacion, no autorizado, no encontrado, error repository y excepcion inesperada; registrar errorCode en logs; mantener AppResponses<T> como contrato de salida. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ OBSERVABILIDAD ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Agregar logs estructurados: Inicio: requestId
alias
usuarioId
idRespuestaRadicado
page
pageSize
sortField
sortDir Fin exitoso: requestId
idRespuestaRadicado
rows
totalRecords
durationMs
status
metaStatus Errores: requestId
idRespuestaRadicado
errorType
errorCode
message sanitizado No loguear: contenido documental; rutas fisicas; bytes; SQL con valores sensibles; token JWT. tokens; passwords; connection strings; SQL sensible. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ PRUEBAS OBLIGATORIAS ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Actualizar o crear: SolicitaDocumentosAdjuntosRespuestaRadicadoControllerTests.cs
ServiceSolicitaDocumentosAdjuntosRespuestaRadicadoTests.cs
SolicitaDocumentosAdjuntosRespuestaRadicadoRepositoryTests.cs
DocumentosAdjuntosRespuestaControllerTests.cs
DocumentosAdjuntosRespuestaServiceTests.cs Casos minimos: ruta legacy sigue respondiendo; ruta canonica responde con datos; idRespuestaRadicado <= 0 retorna validacion; claim defaulalias faltante retorna error; claim usuarioid faltante retorna error; usuarioid no numerico retorna error controlado; usuario no autorizado no recibe anexos; sin anexos retorna success=true , message=Sin resultados ; con anexos retorna totalRecords ; aplica page y pageSize ; aplica sortField permitido; rechaza o normaliza sortField no permitido; no usa .Take(100) como paginacion principal; repository filtra por ra_respuesta_radicado_ID_RESPUESTA_RADICADO ; repository no consulta filas de otros idRespuestaRadicado ; repository no expone rutas fisicas; compatibilidad DTO legacy conserva campos esperados. Comandos esperados: dotnet build
dotnet test
dotnet test --filter DocumentosAdjuntosRespuesta Cobertura requerida: build
unit
focal
contract
repository
DI Prueba con caso real simulado: idRespuestaRadicado = 640
idAnexoRespuesta = 156
idImagen = 9964
gabinete = CORRESPO
nombreArchivo = DIG00009926.PDF Si el equipo considera que no aplica E2E, documentar justificacion formal. Si aplica por flujo completo, usar Tools/e2e-agent . ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ DOCUMENTACION TECNICA ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Antes de implementar, ubicar documentacion existente relacionada y actualizarla. Si no se encuentra una ruta vigente, solicitar ruta al responsable tecnico. Ruta obligatoria sugerida: Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/
Docs/GestionCorrespondencia/DocumentosAdjuntosRespuestaRadicado/ Documentos esperados: 01-Resumen.md
02-Cambios-Tecnicos.md
05-Contratos-Api.md
05-Pruebas.md
06-Documento-Tecnico-Frontend.md Diagramas esperados: Diagramas/01-Casos-De-Uso.md
Diagramas/02-Secuencia.md
Diagramas/03-Estados.md
Diagramas/04-Clases.md La documentacion debe incluir objetivo funcional, alcance, rutas legacy/canonica, claims, contrato request/response, codigos HTTP, ejemplos, autorizacion funcional, pruebas, riesgos residuales y guia frontend. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ ENTREGABLE FINAL ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ El entregable debe incluir codigo actualizado, ruta legacy validada, ruta canonica validada, DI modular validado, Swagger/OpenAPI actualizado, tests build/unit/focal/contract/repository/DI, documentacion tecnica actualizada, evidencia de pruebas, resumen de compatibilidad y riesgos residuales. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ CRITERIOS DE ACEPTACION ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Existe ruta canonica: GET /api/gestion-correspondencia/respuestas/{idRespuestaRadicado}/documentos-adjuntos La ruta actual sigue funcionando: GET /api/GestionCorrespondencia/solicita-documentos-adjuntos-respuesta-radicado?idRespuestaRadicado={id} La API lista solo registros de ra_anexos_respuesta . La API filtra por idRespuestaRadicado . La API valida defaulalias . La API valida usuarioid . La API valida autorizacion funcional. La API retorna success=true sin anexos. La API canonica retorna paginacion y totalRecords . No se consume ASMX. No se usa Session legacy. No se concatena SQL. No se exponen rutas fisicas ni bytes. No se rompe ListaDocumentosRadicados/query . Tests cubren contrato legacy, contrato canonico, validaciones, autorizacion y consulta. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ FUERA DE ALCANCE ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ No implementar aqui: correccion de paginacion de ListaDocumentosRadicados/query ; DocumentRelationScope de lista general; upload/almacenamiento documental; eliminacion fisica o logica de documentos; visor PDF; generacion de URLs temporales; cambios frontend; indexacion OCR/IA; backfill de contexto historico. Prompt relacionado para lista general: Docs\Architecture\Radicacion\ListaDocumentosRadicadosAnexos\PROMPT-01-BE-LISTA-DOCUMENTOS-RADICADOS-PAGINACION-SCOPE-ANEXOS.md ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ NOTA FINAL ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Esta actualizacion debe separar claramente dos responsabilidades: ListaDocumentosRadicados/query sirve para la lista general de documentos del radicado. documentos-adjuntos sirve para la lista especializada de anexos de respuesta. La UI puede usar ambas segun el contexto, pero el backend no debe forzar que los anexos de respuesta aparezcan en la lista general para poder visualizarlos o eliminarlos desde una pantalla especializada.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-317-actualizacion-api-lista-documentos-anexo.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Final integration PR: DocuArchiCore PR https://github.com/miguelurueta/DocuArchiCore/pull/415

Full reconstruct policy: final_pr_only

Full reconstruct rationale: the final integration PR must run `full_reconstruct` because the change updates API contracts, service/repository behavior, DI, OpenSpec artifacts, tests, documentation and E2E evidence from the coordinator workspace.

Composition rationale:

- `MiApp.DTOs`, `MiApp.Repository`, `MiApp.Services` and `DocuArchi.Api` contain compatible implementation changes required by the canonical endpoint.
- `DocuArchiCore` contains coordinator OpenSpec artifacts, tests, documentation and final integration evidence.
- `MiApp.Models`, `DocuArchiCore.Abstractions` and `DocuArchiCore.Web` have no code change for this ticket.
- The final coordinator PR carries the full integration evidence after satellite PRs are available.

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.DTOs | implementation | repo_build | none | DTO project builds and contract compatibility reviewed. |
| 2 | MiApp.Repository | implementation | repo_build | MiApp.DTOs | Repository tests/focal build pass; DapperCrudEngine + QueryOptions usage reviewed. |
| 3 | MiApp.Services | implementation | repo_build | MiApp.DTOs, MiApp.Repository | Service tests/focal build pass; legacy adapter compatibility reviewed. |
| 4 | DocuArchi.Api | implementation | repo_build | MiApp.DTOs, MiApp.Services, MiApp.Repository | API build passes; Swagger route and DI reviewed. |
| 5 | DocuArchiCore | final_integration | full_reconstruct | MiApp.DTOs, MiApp.Repository, MiApp.Services, DocuArchi.Api | OpenSpec review confirmed, architecture review evidence present, build passed, focused tests passed, real E2E passed, documentation satisfies backend architecture skill, PR merged manually. |
