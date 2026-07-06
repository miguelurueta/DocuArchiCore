## Context

- Jira issue key: SCRUM-319
- Jira summary: API-ESTADO-RADICADO-ACTIVO-CONTEXTO
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-319

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

PROMPT ARQUITECTONICO - Backend Radicacion Core Fase BE-01B - Estado activo y contexto documental de radicacion ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ ROL ESPERADO ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Actua como Arquitecto Backend .NET senior especializado en: .NET API por capas Controller -> Service -> Repository; migracion legacy ASMX/WebForms hacia REST; restauracion de contexto transaccional; flujos de radicacion documental; consultas parametrizadas con DapperCrudEngine/QueryOptions; proyecciones read-only con alias explicitos; contratos AppResponses<T> ; seguridad por claims ( defaulalias , usuarioid ); observabilidad y errores funcionales; pruebas unitarias, de contrato y E2E cuando exista ambiente viable. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ OBJETIVO ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Crear la API: GET /api/radicacion/pendientes/estado-activo Esta API debe resolver si el usuario actual tiene un tramite documental activo en: ra_rad_estados_modulo_radicacion.estado = 0 Si existe, no debe devolver solo true . Debe devolver el contexto minimo para que el frontend restaure el tramite abandonado y entre directamente al panel Documentos . Regla funcional: Al iniciar src/modules/radicacion, si existe estado = 0, el modulo no inicia como formulario limpio.
Debe restaurar contexto y navegar a Documentos. Esta fase es solo consulta. No cambia estados, no toma pendientes, no envia pendientes y no crea workflow. Dependencias: Docs/Architecture/Radicacion/Core/PROMPT-01-BE-LISTADO-PENDIENTES-APPTABLE.md
Docs/Architecture/Radicacion/Core/PROMPT-04-BE-ENVIAR-ACTIVO-A-PENDIENTE.md
Docs/Architecture/Radicacion/Core/PROMPT-05-BE-TOMAR-PENDIENTE-CONTEXTO-WORKFLOW.md BE-01B complementa BE-01 y es prerrequisito funcional recomendado para API-04/API-05 porque define la regla de activo estado = 0 . ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ RESTRICCIONES CRITICAS ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Estas restricciones son obligatorias y bloqueantes: SQL concatenado: prohibido; no interpolar valores de usuario, claims, ids, alias ni filtros dentro de SQL; todo valor dinamico debe viajar por QueryOptions.Filters , parametros Dapper o mecanismo parametrizado equivalente; no consumir ASMX; no usar Session legacy; no aceptar usuarioid desde body/query; no cambiar estados; no crear workflow; no tomar pendientes; no enviar pendientes; no activar documentos por inferencia incompleta; Documentos solo queda habilitado si TieneTramiteDocumentalActivoEstado0 = true ; no retornar error cuando no exista activo; no exponer excepciones crudas al frontend; no registrar tokens, passwords, connection strings, contenido documental ni SQL sensible; no duplicar controllers por endpoint si ya existe controller moderno de pendientes. Controller boundary: controllers no deben ejecutar SQL; controllers no deben acceder directo a repositories; controllers deben validar claims y delegar a service/use case; endpoint nuevo debe declarar [ApiController] ; endpoint nuevo debe declarar [Authorize] ; endpoint nuevo debe documentarse para Swagger/OpenAPI con XML comments y ProducesResponseType ; contrato publico debe ser AppResponses<T> . Patron de errores obligatorio para API critica: usar ErrorCatalog cuando exista en el dominio; usar ErrorDescriptor cuando exista en el dominio; usar ErrorResponseFactory cuando exista en el dominio; exigir Sanitizacion de errores antes de retornar respuesta publica; si el modulo aun no tiene esos helpers, crear/adaptar patron equivalente sin romper contratos existentes; errores y metadata deben incluir requestId ; errores y metadata deben incluir Code ; errores y metadata deben incluir UserMessage ; errores tecnicos internos deben quedar en logs sanitizados, no en contrato publico. Observabilidad minima: registrar requestId ; registrar usuarioId ; registrar alias solo como valor no sensible; registrar idUsuarioRadicador ; registrar plantillaId ; registrar operation ; registrar durationMs ; registrar errorCode ; registrar metaStatus ; registrar conteo de activos cuando aplique; no registrar JWT, Authorization , passwords, connection strings, contenido documental ni SQL sensible. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ RUTAS CANONICAS ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Rutas fisicas canonicas esperadas: DocuArchi.Api/Controllers/<Dominio>/<Componente>/
MiApp.DTOs/DTOs/<Dominio>/<Componente>/
MiApp.Models/Models/<Dominio>/<Componente>/
MiApp.Services/Service/<Dominio>/<Componente>/
MiApp.Repository/Repositorio/<Dominio>/<Componente>/
DocuArchi.Api\Controllers\Radicacion\Tramite\RadicacionPendientesController.cs
MiApp.Services\Service\Radicacion\Tramite\RadicacionPendienteEstadoActivoService.cs
MiApp.Repository\Repositorio\Radicador\Tramite\RadicacionPendienteEstadoActivoRepository.cs
MiApp.DTOs\DTOs\Radicacion\Tramite\RadicacionPendienteEstadoActivoDto.cs
MiApp.Models\Models\Radicacion\Tramite\RadicacionPendienteEstadoActivoRow.cs Ruta API canonica: GET /api/radicacion/pendientes/estado-activo DI canonico: DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs
DocuArchi.Api\Infrastructure\DependencyInjection\ Regla DI: usar extension method modular, por ejemplo AddRadicacionPendientes(...) o extender modulo Radicacion existente; Program.cs debe quedar limitado a llamada de alto nivel del tipo builder.Services.Add<Modulo>(builder.Configuration) ; evitar registrar servicios individuales directamente en Program.cs salvo convencion existente documentada. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ DOCUMENTACION TECNICA OBLIGATORIA ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Crear o actualizar documentacion tecnica en: Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/
Docs/Architecture/Radicacion/Core/BE-01B-estado-activo-contexto-documental/ Archivos obligatorios: 01-Resumen.md
02-Cambios-Tecnicos.md
03-Funciones.md
05-Contratos-Api.md
05-Pruebas.md
06-Documento-Tecnico-Frontend.md
Diagramas/01-Casos-De-Uso.md
Diagramas/02-Secuencia.md
Diagramas/03-Estados.md
Diagramas/04-Clases.md La documentacion debe: ubicar documentacion existente de BE-01 y actualizar referencias si aplica; documentar funciones, parametros, retorno y errores; documentar contrato API completo; documentar contrato de reentrada documental; documentar fuentes de datos para ContextoDocumental ; documentar politica para multiples activos estado = 0 ; documentar impacto frontend para activar/inactivar Documentos ; documentar pruebas ejecutadas y evidencia; cada archivo en Diagramas/ debe contener Mermaid o representacion renderizable. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ CONTEXTO OBLIGATORIO ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Prompt funcional origen: docs/Architecture/RadicacionSimplificadaMigration/PROMPT-FE-04-Pendientes-Radicacion-Gestion-Documental.md Frontend consumidor: src/modules/radicacion Controllers modernos: D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api\Controllers\Radicacion\Tramite\RadicacionController.cs
D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api\Controllers\Radicacion\Tramite\TramiteController.cs Servicios/repositorios relacionados: D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services\Service\Radicacion\Tramite\ListaRadicadosPendientesService.cs
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Repository\Repositorio\Radicador\Tramite\ListaRadicadosPendientesRepository.cs
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Repository\Repositorio\Radicador\PlantillaRadicado\RaRadEstadosModuloRadicacionR.cs Claims obligatorios: defaulalias
usuarioid No usar defaulaliaswf en esta fase salvo que solo se lea metadata workflow no necesaria para el contrato minimo. Esta API no crea workflow. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ CONTEXTO LEGACY CONFIRMADO ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ El repo viejo tiene dos piezas separadas. 1. Detectar si hay activo WebMethod: webservice/WebService_radicacion_Simplificada.asmx.vb
Service_solicita_estado_radicado_asignado_usuario_gestion_documentos Clase: radicador/Class_ra_rad_estados_modulo_radicacion.vb
Solicita_estado_radicado_asignado_usuario_gestion_documentos SQL legacy funcional: SELECT id_estado_radicado
FROM ra_rad_estados_modulo_radicacion
WHERE estado = 0
  AND id_usuario_radicado = @idUsuarioRadicador
  AND system_plantilla_radicado_id_Plantilla = @idPlantilla El legacy retorna: estado_asignado = "YES" | "NO" 2. Armar estructura/contexto del radicado WebMethod: webservice/WebService_radicacion_Simplificada.asmx.vb
Service_solicita_estructura_estado_radicado_radicacion_simple Clase: radicador/Class_ra_rad_estados_modulo_radicacion.vb
Solicita_estructura_estado_radicado_radicacion_simple Esta funcion recibe: id_registro_estado
id_usuario_radicacion
id_plantilla_radicacion
id_tipo_plantilla_radicacion Y arma contexto operativo: numero de pendientes; datos del registro de estado; nombre de plantilla; opcion util_estado_pendiente_rad ; tipo de tramite; nombre/id de tramite; gabinete asociado; datos necesarios para gestion documental. Conclusion: El legacy si tiene la logica base, pero no tiene una API unica moderna.
La API moderna debe unir deteccion estado=0 + contexto minimo de reentrada. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ CONTRATO OBJETIVO ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Endpoint: GET /api/radicacion/pendientes/estado-activo Response .NET: public sealed class RadicacionPendienteEstadoActivoDto
{
    public bool TieneActivoEstado0 { get; set; }
    public long? IdEstadoRadicado { get; set; }
    public long? IdRadicado { get; set; }
    public string? ConsecutivoRadicado { get; set; }
    public long? IdTareaWorkflow { get; set; }
    public int? EstadoActual { get; set; }
    public string? Tramite { get; set; }
    public string? Remitente { get; set; }
    public int? PlantillaId { get; set; }
    public int? TipoPlantillaId { get; set; }
    public bool RequiereGestionDocumental { get; set; }
    public bool TieneTramiteDocumentalActivoEstado0 { get; set; }
    public string DestinoPostRegistro { get; set; } = "resumen";
    public RadicacionPendienteContextoDocumentalDto? ContextoDocumental { get; set; }
}

public sealed class RadicacionPendienteContextoDocumentalDto
{
    public long? IdGabinete { get; set; }
    public string? NombreGabinete { get; set; }
    public long? IdTipoTramite { get; set; }
    public string? NombreTramite { get; set; }
    public bool UtilEstadoPendienteRad { get; set; }
} Contrato API: AppResponses<RadicacionPendienteEstadoActivoDto> Cuando existe activo: {
  "tieneActivoEstado0": true,
  "idEstadoRadicado": 123,
  "idRadicado": 456,
  "consecutivoRadicado": "RAD-2026-0001",
  "idTareaWorkflow": 789,
  "estadoActual": 0,
  "tramite": "Licencia de construccion",
  "remitente": "Juan Perez",
  "plantillaId": 10,
  "tipoPlantillaId": 1,
  "requiereGestionDocumental": true,
  "tieneTramiteDocumentalActivoEstado0": true,
  "destinoPostRegistro": "documentos"
} Cuando no existe activo: {
  "tieneActivoEstado0": false,
  "estadoActual": null,
  "requiereGestionDocumental": false,
  "tieneTramiteDocumentalActivoEstado0": false,
  "destinoPostRegistro": "resumen"
} ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ REGLAS FUNCIONALES ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ estado = 0 significa tramite activo/asignado para gestion documental. Si existe estado = 0 , frontend debe restaurar contexto y entrar directo a Documentos . Si existe estado = 0 , frontend no debe permitir tomar otro pendiente. Si no existe estado = 0 , frontend puede iniciar normal y permitir tomar pendientes estado = 1 . Esta API no debe cambiar estados. Esta API no debe crear workflow. Esta API no debe activar documentos por inferencia incompleta. Documentos solo queda habilitado si TieneTramiteDocumentalActivoEstado0 = true . Si no hay activo, retornar success=true , no error. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ CONSULTA REPOSITORY ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ La consulta minima debe resolver el activo del usuario: SELECT
  rre.id_estado_radicado,
  rre.id_radicado,
  rre.consecutivo_radicado,
  rre.id_tarea_workflow,
  rre.estado,
  rre.remitente,
  rre.system_plantilla_radicado_id_Plantilla,
  rre.tipo_plantilla_radicado,
  rre.tipo_doc_entrante_id_Tipo_Doc_Entrante,
  COALESCE(tde.Descripcion_Doc, '') AS tramite
FROM ra_rad_estados_modulo_radicacion AS rre
LEFT JOIN tipo_doc_entrante AS tde
  ON tde.id_Tipo_Doc_Entrante = rre.tipo_doc_entrante_id_Tipo_Doc_Entrante
WHERE rre.estado = 0
  AND rre.id_usuario_radicado = @idUsuarioRadicador
  AND rre.system_plantilla_radicado_id_Plantilla = @idPlantilla
ORDER BY rre.id_estado_radicado DESC
LIMIT 1 Implementacion: usar QueryOptions ; si Columns no soporta alias/join de forma segura, usar RawSelect o mecanismo equivalente del repo; SQL con valores dinamicos: siempre parametrizado; seleccionar solo columnas necesarias; no usar SELECT * ; no paginar en memoria. Si hay mas de un activo estado = 0 : no ocultar el problema; retornar el mas reciente para no bloquear al usuario; retornar success=true ; incluir warning funcional o metadata con metaStatus = "multiple-active-warning" o equivalente; registrar inconsistencia con log sanitizado. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ SERVICE ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Responsabilidades: validar idUsuarioGestion > 0 ; validar defaultDbAlias ; resolver usuario radicador relacionado; resolver plantilla default; consultar activo estado = 0 ; si no hay activo, retornar success=true con TieneActivoEstado0=false ; si hay activo, mapear contexto minimo; resolver datos documentales si estan disponibles: tramite; gabinete; plantilla; tipo plantilla; util_estado_pendiente_rad ; construir DestinoPostRegistro = "documentos" solo cuando estado = 0 ; construir DestinoPostRegistro = "resumen" cuando no exista activo; no consumir ASMX; no usar HttpContext.Session . ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ CONTROLLER ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Endpoint: [HttpGet("pendientes/estado-activo")] Ruta base recomendada: api/radicacion Debe: validar claim defaulalias ; validar claim usuarioid ; retornar BadRequest si falta claim; retornar error controlado si usuarioid no es entero; delegar toda la logica al service; retornar Ok(result) si success=true ; retornar BadRequest(result) si success=false ; no contener SQL; no acceder directo a repositories. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ RELACION CON FRONTEND ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Al montar/iniciar src/modules/radicacion , frontend debe consumir esta API. Si TieneActivoEstado0 = true : 1. Guardar contexto post-radicacion.
2. Activar Documentos.
3. Navegar a /dashboard/radicacion/registro/{idEstadoRadicado}/documentos.
4. Bloquear tomar otro pendiente. Si TieneActivoEstado0 = false : 1. Iniciar modulo normal.
2. Mantener Documentos inactivo.
3. Permitir abrir modal de pendientes. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ PRUEBAS OBLIGATORIAS ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Crear/actualizar pruebas: tests\TramiteDiasVencimiento.Tests\RadicacionPendienteEstadoActivoServiceTests.cs
tests\TramiteDiasVencimiento.Tests\RadicacionPendienteEstadoActivoRepositoryTests.cs
tests\TramiteDiasVencimiento.Tests\RadicacionPendientesControllerTests.cs Estas pruebas son focales y deben cubrir el impacto directo del endpoint estado-activo sin depender de datos productivos. Casos minimos: activo encontrado retorna TieneActivoEstado0=true ; activo encontrado retorna DestinoPostRegistro=documentos ; activo encontrado retorna IdEstadoRadicado ; activo encontrado retorna ConsecutivoRadicado ; activo encontrado retorna IdTareaWorkflow ; activo encontrado retorna TieneTramiteDocumentalActivoEstado0=true ; activo encontrado retorna ContextoDocumental cuando existan fuentes; sin activo retorna success=true y TieneActivoEstado0=false ; sin activo retorna DestinoPostRegistro=resumen ; claim defaulalias faltante retorna BadRequest ; claim usuarioid faltante retorna BadRequest ; usuarioid no numerico retorna error controlado; usuario gestion sin usuario radicador relacionado retorna validacion controlada; repository error retorna success=false ; si existen multiples activos, se controla la inconsistencia; errores sanitizados incluyen requestId , Code y UserMessage ; logs no contienen tokens, passwords, connection strings, contenido documental ni SQL sensible. Comandos esperados: dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~RadicacionPendienteEstadoActivo|FullyQualifiedName~RadicacionPendientesController"
dotnet build DocuArchiCore.sln --configuration Debug --no-restore E2E: si existe flujo E2E disponible para Radicacion en Tools/e2e-agent/ , agregar o extender prueba real; si no existe E2E viable, documentar justificacion formal y dejar comando o fixture preparado. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ CRITERIOS DE ACEPTACION ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Existe GET /api/radicacion/pendientes/estado-activo . No usa ASMX. No usa Session legacy. Consulta ra_rad_estados_modulo_radicacion.estado = 0 . Resuelve usuario radicador desde usuario gestion. Resuelve plantilla default. Si hay activo, devuelve contexto suficiente para reentrada al modulo. Si no hay activo, devuelve respuesta exitosa con TieneActivoEstado0=false . La respuesta permite activar Documentos solo cuando estado = 0 . La respuesta permite bloquear toma de otro pendiente cuando ya hay activo. Si hay multiples activos, retorna el mas reciente y registra warning funcional. Tests cubren activo, sin activo, claims invalidos, multiples activos y error repository. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ FUERA DE ALCANCE ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ No implementar aqui: listado de pendientes; contador de pendientes; tomar pendiente; enviar a pendiente; carga documental; digitalizacion; visor; cambios frontend; creacion de workflow; actualizacion de estado. APIs relacionadas: GET  /api/tramite/tramites/apListaRadicadosPendientes
POST /api/tramite/tramites/apListaRadicadosPendientes
GET  /api/radicacion/pendientes/contador
POST /api/radicacion/pendientes/{idEstadoRadicado}/tomar
POST /api/radicacion/pendientes/{idEstadoRadicado}/enviar-pendiente ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ ENTREGABLE FINAL ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ El cierre debe entregar: resumen tecnico de archivos modificados; ruta API implementada; contrato AppResponses<RadicacionPendienteEstadoActivoDto> documentado; contrato de reentrada documental documentado; politica de multiples activos documentada; evidencia de tests unitarios/build; evidencia de Swagger/OpenAPI o XML comments; documentacion tecnica creada/actualizada; riesgos residuales; confirmacion de que no se cambio estado de radicados; confirmacion de que no se consume ASMX; confirmacion de que no se usa Session legacy; confirmacion de que SQL concatenado queda prohibido y no se introdujo; confirmacion de logs sanitizados.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-319-api-estado-radicado-activo-contexto.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Final integration PR: https://github.com/miguelurueta/DocuArchiCore/pull/417

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.DTOs | implementation | repo_build | none | build + tests focales |
| 2 | MiApp.Models | implementation | repo_build | none | build + tests focales |
| 3 | MiApp.Repository | implementation | repo_build | MiApp.Models | build + repository tests |
| 4 | MiApp.Services | implementation | repo_build | MiApp.DTOs, MiApp.Models, MiApp.Repository | build + service tests |
| 5 | DocuArchi.Api | implementation | repo_build | MiApp.DTOs, MiApp.Services, MiApp.Repository | build + controller/contract tests |
| 6 | DocuArchiCore | final_integration | full_reconstruct | all satellites | full reconstruct + E2E real |
