## Context

- Jira issue key: SCRUM-394
- Jira summary: CONSULTA-EXPEDIENTE-SELECCION
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-394

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

PROMPT-01-BE-SELECCION-CONSULTA-EXPEDIENTE Ruta absoluta de este prompt: D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\Docs\Architecture\Expediente\PROMPT-01-BE-SELECCION-CONSULTA-EXPEDIENTE.md Objetivo Implementar en backend una capacidad reutilizable para buscar, consultar y validar la seleccion de expedientes desde cualquier modulo consumidor, inicialmente Radicacion. Esta fase no crea ni edita expedientes. Solo permite seleccionar un expediente existente y devolver un contrato normalizado con IdExpediente y CodigoUnico . Rol Esperado Actua como arquitecto backend senior .NET del ecosistema DocuArchiCore, especialista en: Core Web API. Arquitectura Controller -> Service -> Repository -> DTO . DapperCrudEngine, QueryOptions y repositories existentes. Seguridad por claims/permisos. Migracion quirurgica de legacy. Contratos compatibles con frontend React. Pruebas unitarias, contrato y E2E reales. Debe aplicar el estandar enterprise del backend: AppResponses<T> , [ApiController] , [Authorize] , Swagger/OpenAPI, ErrorCatalog, ErrorDescriptor, ErrorResponseFactory, sanitizacion, DapperCrudEngine , QueryOptions , extension method modular de DI y documentacion tecnica completa. Contexto Tecnico Actual Archivos modernos existentes a revisar antes de implementar: D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api\Controllers\Radicacion\PlantillaRadicado\PlantillaRadicacionController.cs
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services\Service\Radicacion\PlantillaRadicado\SolicitaAutoCompleteTokenExpedienteRadicadoService.cs
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Repository\Repositorio\Radicador\PlantillaRadicado\SolicitaAutoCompleteTokenExpedienteRadicadoRepository.cs
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.DTOs\DTOs\Radicacion\Tramite\RegistrarRadicacionEntranteDtos.cs
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Repository\Repositorio\Radicador\Tramite\RegistroPlantillaBuilder.cs Endpoint existente que no se debe romper: POST /api/PlantillaRadicado/solicitaAutoCompleteTokenExpedienteRadicado Este endpoint ya consulta expediente_archivo y busca por: CODIGO_UNICO
ALEAS_EXPEDIENTE
NOMBRE_PERSONA_EXPEDIENTE
IDENTIFICACION_PERSONA_EXPEDIENTE
NOMBRE_RESPONSABLE_EXPEDIENTE
IDENFICACION_RESPONSABLE_EXPEDIENTE Evidencia Legacy A Preservar Ruta raiz obligatoria del repo legacy viejo: D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\ Referencias legacy de lectura obligatoria: D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\radicador\WebFormRadicacionEntrante.aspx
D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\radicador\WebFormRadicacionEntrante.aspx.vb
D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\radicador\ClassRadicador.vb
D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\Gestion\WebFormGaGestionExpediente.aspx
D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\Gestion\WebFormGaGestionExpediente.js
D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\Gestion\ClassGaExpediente.vb Funciones y controles legacy: WebFormRadicacionEntrante.aspx
- Hiddenid_expediente
- Textbox_expediente_val_radicacion
- Hiddennameasigna = RADICACION_ENTRANTE

WebFormRadicacionEntrante.aspx.vb
- Button_Edit_Expediente_Click
- Button_Asignar_relacionado_expediente_Click

WebFormGaGestionExpediente.js
- importa_dato_expediente
- asigna_expdiente_radicacion_entrante

ClassRadicador.vb
- Asigna_datos_expediente_radicado Endpoints Propuestos POST /api/gestion-expedientes/search
GET  /api/gestion-expedientes/{idExpediente}
POST /api/gestion-expedientes/{idExpediente}/validar-seleccion
GET  /api/gestion-expedientes/capabilities Wrappers obligatorios: AppResponses<PagedResultDto<ExpedienteSearchResultDto>>
AppResponses<ExpedienteDetalleDto>
AppResponses<ValidarSeleccionExpedienteResponseDto>
AppResponses<ExpedienteCapabilitiesDto> Contrato Del Controller Ruta fisica canonica obligatoria: DocuArchi.Api/Controllers/<Dominio>/<Componente>/
El componente API se agrupa de forma independiente en DocuArchi.Api/Controllers/GestorDocumental/Expedientes/. Para evitar un controlador monolitico y permitir crecimiento por capacidad, se implementan BusquedaExpedientesController.cs, DetalleExpedientesController.cs, SeleccionExpedientesController.cs y CapacidadesExpedientesController.cs. Los cuatro conservan la ruta HTTP base /api/gestion-expedientes y deben exigir: [ApiController] . [Authorize] . ActionResult<AppResponses<T>> o ActionResult<AppResponses<DtoConcreto>> . Swagger/OpenAPI con request, response, codigos HTTP y AppResponses<T> . claim/usuario actual resuelto desde servicios de seguridad existentes. requestId desde HttpContext.TraceIdentifier . validacion de permisos antes de ejecutar casos de uso. Ningun controller contiene SQL ni acceso directo a repositories; todos delegan al service/use case. Los controllers tienen prohibido usar DapperCrudEngine , construir consultas o conocer tablas legacy. Contrato De Errores Toda API critica debe usar el patron: ErrorCatalog
ErrorDescriptor
ErrorResponseFactory
Tests
Sanitizacion El contrato de error debe incluir: requestId en errores/metadata. Code funcional estable en errores/metadata. UserMessage sanitizado. metaStatus o meta.Status . HTTP 400 para validaciones funcionales. HTTP 401/403 para seguridad/permisos. HTTP 404 para expediente inexistente cuando aplique. HTTP 500 solo para inesperados controlados y sanitizados. Prohibido exponer SQL crudo, stack traces, rutas fisicas internas, tokens, passwords, connection strings, contenido documental o SQL sensible en logs o respuestas. Inyeccion De Dependencias Registrar servicios solo mediante extension method modular: DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs
DocuArchi.Api/Infrastructure/DependencyInjection/GestionExpedientesServiceCollectionExtensions.cs Program.cs debe limitarse a llamada de alto nivel: builder.Services.Add<Modulo>(builder.Configuration)
builder.Services.AddGestionExpedientes(builder.Configuration) No agregar registros directos AddScoped , AddTransient , AddSingleton o AddHostedService en Program.cs . Request De Busqueda {
  "texto": "EXP-2026",
  "limit": 20,
  "offset": 0,
  "soloActivos": true,
  "incluirCerrados": false
} DTO sugerido: public sealed class ExpedienteSearchRequestDto
{
    public string Texto { get; set; } = string.Empty;
    public int Limit { get; set; } = 20;
    public int Offset { get; set; } = 0;
    public bool SoloActivos { get; set; } = true;
    public bool IncluirCerrados { get; set; } = false;
} Response De Busqueda {
  "success": true,
  "message": "OK",
  "data": {
    "items": [
      {
        "idExpediente": 123,
        "codigoUnico": "EXP-2026-000123",
        "aliasExpediente": "Contrato Juan Perez",
        "estadoExpediente": 1,
        "nombreResponsable": "Juan Perez",
        "identificacionResponsable": "123456789",
        "seleccionable": true
      }
    ],
    "total": 1,
    "limit": 20,
    "offset": 0
  },
  "errors": []
} DTOs Sugeridos public sealed class ExpedienteSearchResultDto
{
    public int IdExpediente { get; set; }
    public string CodigoUnico { get; set; } = string.Empty;
    public string? AliasExpediente { get; set; }
    public int EstadoExpediente { get; set; }
    public string? NombreResponsable { get; set; }
    public string? IdentificacionResponsable { get; set; }
    public bool Seleccionable { get; set; }
}

public sealed class ExpedienteDetalleDto
{
    public int IdExpediente { get; set; }
    public string CodigoUnico { get; set; } = string.Empty;
    public string? NombreExpediente { get; set; }
    public string? AliasExpediente { get; set; }
    public int EstadoExpediente { get; set; }
    public int? IdTipoExpediente { get; set; }
    public int? IdInstrumento { get; set; }
    public int? IdArea { get; set; }
    public int? IdSerie { get; set; }
    public int? IdSubSerie { get; set; }
    public int? IdResponsable { get; set; }
    public string? NombreResponsable { get; set; }
}

public sealed class ValidarSeleccionExpedienteRequestDto
{
    public string ModuloOrigen { get; set; } = string.Empty;
    public string Operacion { get; set; } = "RELACIONAR_EXPEDIENTE";
    public int? IdTipoTramite { get; set; }
    public int? IdPlantilla { get; set; }
}

public sealed class ValidarSeleccionExpedienteResponseDto
{
    public int IdExpediente { get; set; }
    public bool Seleccionable { get; set; }
    public List<string> Warnings { get; set; } = new();
    public List<string> Errors { get; set; } = new();
}

public sealed class ExpedienteCapabilitiesDto
{
    public bool PuedeConsultar { get; set; }
    public bool PuedeRelacionar { get; set; }
    public bool PuedeCrear { get; set; }
    public bool PuedeEditar { get; set; }
    public bool PuedeVerInstrumentosGlobales { get; set; }
    public string ScopeInstrumentos { get; set; } = "ORGANIGRAMA";
} Rutas Canonicas Esperadas Rutas canonicas por repo: DocuArchi.Api/Controllers/<Dominio>/<Componente>/
MiApp.DTOs/DTOs/<Dominio>/<Componente>/
MiApp.Models/Models/<Dominio>/<Componente>/
MiApp.Services/Service/<Dominio>/<Componente>/
MiApp.Repository/Repositorio/<Dominio>/<Componente>/ D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api\Controllers\GestorDocumental\Expedientes\BusquedaExpedientesController.cs
D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api\Controllers\GestorDocumental\Expedientes\DetalleExpedientesController.cs
D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api\Controllers\GestorDocumental\Expedientes\SeleccionExpedientesController.cs
D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api\Controllers\GestorDocumental\Expedientes\CapacidadesExpedientesController.cs
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services\Service\GestorDocumental\Expedientes\IExpedienteSearchService.cs
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services\Service\GestorDocumental\Expedientes\ExpedienteSearchService.cs
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services\Service\GestorDocumental\Expedientes\IExpedienteDetalleService.cs
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services\Service\GestorDocumental\Expedientes\ExpedienteDetalleService.cs
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services\Service\GestorDocumental\Expedientes\IExpedienteSeleccionService.cs
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services\Service\GestorDocumental\Expedientes\ExpedienteSeleccionService.cs
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services\Service\GestorDocumental\Expedientes\IExpedienteCapabilitiesService.cs
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services\Service\GestorDocumental\Expedientes\ExpedienteCapabilitiesService.cs
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Repository\Repositorio\GestorDocumental\Expedientes\IExpedienteSearchRepository.cs
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Repository\Repositorio\GestorDocumental\Expedientes\ExpedienteSearchRepository.cs
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Repository\Repositorio\GestorDocumental\Expedientes\IExpedienteReadRepository.cs
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Repository\Repositorio\GestorDocumental\Expedientes\ExpedienteReadRepository.cs
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.DTOs\DTOs\GestorDocumental\Expedientes\ExpedienteSearchDtos.cs
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.DTOs\DTOs\GestorDocumental\Expedientes\ExpedienteDetalleDto.cs
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.DTOs\DTOs\GestorDocumental\Expedientes\ExpedienteSeleccionDtos.cs
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.DTOs\DTOs\GestorDocumental\Expedientes\ExpedienteCapabilitiesDto.cs Reglas Funcionales Validar autenticacion y permisos gd.consulta.expediente o equivalente. POST /search debe normalizar Texto , limitar Limit con maximo defensivo recomendado 50 y paginar. GET /{idExpediente} debe validar idExpediente > 0 y no retornar XML de indice ni contenido documental. validar-seleccion debe validar modulo contra whitelist: RADICACION , PRODUCCION , WORKFLOW , ALMACENAMIENTO , MIGRACION . capabilities debe resolver permisos desde backend; nunca aceptar permisos desde frontend. Mantener funcionando el endpoint legacy moderno de PlantillaRadicado durante la transicion. Reglas De Acceso A Datos Usar DapperCrudEngine . Usar QueryOptions . Usar parametros; queda prohibido concatenar SQL con input del usuario. Aplicar DefaultAlias desde claim/backend, nunca desde frontend. Aplicar whitelist de columnas consultables. Limitar busquedas generales con Limit defensivo. No retornar XML de indice ni contenido documental. Normalizacion Obligatoria Mapear columnas legacy/BD a nombres publicos correctos: ID_EXPEDIENTE -> IdExpediente
CODIGO_UNICO -> CodigoUnico
ALEAS_EXPEDIENTE -> AliasExpediente
NOMBRE_RESPONSABLE_EXPEDIENTE -> NombreResponsable
IDENFICACION_RESPONSABLE_EXPEDIENTE -> IdentificacionResponsable Pruebas Obligatorias Busqueda con texto vacio no ejecuta consulta costosa. Limit mayor al maximo se normaliza. Usuario sin permiso recibe 403 o error funcional consistente. Resultado mapea ID_EXPEDIENTE a IdExpediente . Resultado mapea CODIGO_UNICO a CodigoUnico . Detalle inexistente retorna no encontrado. Validacion rechaza modulo no permitido. Capabilities no se pueden forzar desde frontend. Endpoint legacy de PlantillaRadicado sigue funcionando. Error repository no expone SQL ni stack trace. Ejecutar pruebas focales segun impacto: dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore --filter "Expediente|GestionExpediente" Ejecutar build: dotnet build DocuArchiCore.sln Exigir pruebas de controller, service, repository, contrato, DI y errores cuando aplique. E2E Real La implementacion debe incluir E2E real en: Tools/e2e-agent/ El E2E debe consumir API local, JWT real o token generado por el mecanismo aceptado del proyecto y DB real. Debe validar al menos: busqueda por CODIGO_UNICO real. busqueda por texto asociado a alias/responsable cuando exista dato. detalle por idExpediente real. validacion de seleccion para RADICACION . rechazo de modulo no permitido. respuesta sin permiso o sin token. endpoint legacy moderno de PlantillaRadicado no roto si sigue en alcance. Debe guardar evidencia JSON con request, response resumido, conteos, assertions y fecha de ejecucion. Observabilidad Logs estructurados obligatorios por fase/stage: requestId . usuarioId . fase/stage . durationMs . errorCode . metaStatus . No registrar tokens, passwords, connection strings, contenido documental ni SQL sensible. RESTRICCIONES CRITICAS No implementar crear/editar expediente en este prompt. No ubicar estas APIs bajo Radicacion. No exponer nombres defectuosos de columnas en DTOs publicos. No aceptar alias de base de datos desde frontend. Prohibido concatenar SQL. No acceder a repositories desde controller. No consumir ASMX legacy ni usar Session. CRITERIOS DE ACEPTACION La API de busqueda retorna AppResponses<PagedResultDto<ExpedienteSearchResultDto>> . La API de detalle retorna AppResponses<ExpedienteDetalleDto> . La API de validar seleccion retorna AppResponses<ValidarSeleccionExpedienteResponseDto> . La API de capabilities retorna AppResponses<ExpedienteCapabilitiesDto> . Todos los endpoints usan [ApiController] , [Authorize] y Swagger/OpenAPI. El controller no contiene SQL ni acceso directo a repositories. Repository usa DapperCrudEngine , QueryOptions y parametros. El DTO publico expone IdExpediente y CodigoUnico , no nombres defectuosos de columnas legacy. Busqueda con texto vacio no ejecuta consulta costosa. Limit queda limitado a maximo defensivo. Usuario sin permiso recibe error controlado con Code , UserMessage y requestId . Errores no exponen SQL, stack trace ni datos sensibles. Pruebas focales pasan. E2E real pasa y deja evidencia. Documentacion tecnica queda actualizada. DOCUMENTACION TECNICA Ruta obligatoria de documentacion tecnica: Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/
Docs/GestorDocumental/Expedientes/Core/SCRUM-394-seleccion-consulta-expediente/ Debe contener: 01-Resumen.md . 02-Modelo-De-Requerimientos.md . 03-Cambios-Tecnicos.md . 04-Funciones.md . 05-Contratos-Api.md . 06-Documento-Tecnico-Frontend.md . 07-Pruebas.md . 08-Observabilidad.md . 09-Riesgos-Y-Compatibilidad.md . Diagramas/01-Casos-De-Uso.md . Diagramas/02-Secuencia.md . Diagramas/03-Estados.md . Diagramas/04-Clases.md . Los diagramas deben ser Mermaid o representacion renderizable. La documentacion de funciones, parametros, retorno y errores debe incluir: controller/action. service/use case. repository. parametros de entrada. DTO de retorno. codigos de error. dependencias. pruebas asociadas. Si existe documentacion tecnica previa de expedientes, ubicar documentacion existente y actualizar documentacion existente. Si no se encuentra, solicitar ruta al usuario. Entregable Final El cierre debe incluir archivos modificados, endpoints finales, DTOs, services, repositories, permisos, pruebas focales, E2E real, build, Swagger/OpenAPI, documentacion tecnica y riesgos residuales.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-394-consulta-expediente-seleccion.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

## Extension De Compatibilidad Frontend

La ampliacion posterior al E2E conserva el contrato de dominio y agrega una proyeccion aditiva comun a los controles UI: `id`, `value`, `label` y `disabled`. `value` usa el `idExpediente` serializado como string para evitar colisiones de `codigoUnico`; `label` es la representacion humana; `disabled` refleja `!seleccionable`.

`AppInputTags` mantiene sus props existentes y agrega `allowCustomValue` (default `true`) y `onSelectOption`. Las opciones completas no se descartan y los tags resuelven el label asociado al value. El consumidor de expedientes usa `mode=single` y `allowCustomValue=false`, llama la busqueda con debounce y valida la seleccion en backend.

Repos incrementales: `MiApp.DTOs` para el contrato; `DocuArchiCore.react` para el control reusable y pruebas; `DocuArchiCore` para pruebas contractuales, documentacion, OpenSpec y E2E. No se requiere cambio en Models, Repository, Services ni Controllers.

Topology template: dto-service-api-core

Allowed topology templates:
- none
- dto-service-api-core

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Final integration PR: https://github.com/miguelurueta/DocuArchiCore/pull/576

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.DTOs | implementation | repo_build | none | contratos publicos normalizados y compatibles |
| 2 | MiApp.Repository | implementation | repo_build | MiApp.DTOs | consultas parametrizadas con DapperCrudEngine y QueryOptions |
| 3 | MiApp.Services | implementation | repo_build | MiApp.DTOs, MiApp.Repository | reglas de busqueda, seleccion, permisos y sanitizacion |
| 4 | DocuArchi.Api | implementation | repo_build | MiApp.DTOs, MiApp.Services | endpoints, DI modular, Swagger y compatibilidad legacy |
| 5 | DocuArchiCore | final_integration | full_reconstruct | MiApp.DTOs, MiApp.Repository, MiApp.Services, DocuArchi.Api | build, pruebas focales, E2E real, documentacion y revision arquitectonica |

## Incremento De Compatibilidad Frontend

La proyeccion UI se agrega al DTO de busqueda sin reemplazar campos existentes. `value` usa `idExpediente` y no `codigoUnico`, porque la evidencia real demuestra codigos repetidos. `label` es la representacion humana y `disabled` deriva de `seleccionable`.

`AppInputTags` conserva sus callbacks actuales y agrega `onSelectOption` y `allowCustomValue`. El componente mantiene internamente el valor estable, muestra el label resuelto desde options y bloquea texto libre solo cuando el consumidor lo solicita. Los controles normales consumen la misma proyeccion sin logica de dominio.

La documentacion se mantiene centralizada en `Docs/GestorDocumental/Expedientes/Core/SCRUM-394-seleccion-consulta-expediente/` y debe actualizarse antes del publish incremental.
