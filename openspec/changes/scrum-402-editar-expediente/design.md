## Context

- Jira issue key: SCRUM-402
- Jira summary: EDITAR-EXPEDIENTE
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-402

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

PROMPT-09-BE-EDITAR-EXPEDIENTE Ruta absoluta de este prompt: D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\Docs\Architecture\Expediente\PROMPT-09-BE-EDITAR-EXPEDIENTE.md Objetivo Implementar el modelo de edicion y el caso de uso backend para editar un expediente existente, preservando reglas legacy de permisos, estado, propiedad, auto-registro, clasificacion archivistica, retencion y logs. Rol Esperado Actua como arquitecto backend senior .NET del ecosistema DocuArchiCore, especialista en reglas de dominio, seguridad, transacciones, concurrencia, migracion de legacy y pruebas enterprise. Evidencia Legacy A Preservar Ruta raiz obligatoria del repo legacy viejo: D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\ Lectura obligatoria: D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\Gestion\WebFormGaEditarExpediente.aspx.vb
D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\Gestion\ClassGaExpediente.vb
D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\Gestion\ClassGaGestionInstrumento.vb
D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\Gestion\Class_series_documentales.vb Funciones legacy obligatorias: WebFormGaEditarExpediente.ButtonAceptar_Click
ClassGaExpediente.Actualiza_Expediente_Conservacion
ClassGaExpediente.Retorna_tiempos_de_retencion_tablas_retencion
ClassGaExpediente.Retorna_tiempos_de_retencion_tablas_de_valoracion Reglas legacy a revisar: permiso GA_EDITA_EXPEDIENTES o equivalente moderno
propiedad/responsable
estado del expediente
auto-registro
campos bloqueados segun estado
recalculo de retencion si cambia clasificacion o fechas
logs
transaccion Endpoints Propuestos GET /api/gestion-expedientes/{idExpediente}/edit-model
PUT /api/gestion-expedientes/{idExpediente} Wrappers obligatorios: AppResponses<ExpedienteEditModelDto>
AppResponses<EditarExpedienteResponseDto> DTOs Sugeridos public sealed class ExpedienteEditModelDto
{
    public ExpedienteDetalleDto Expediente { get; set; } = new();
    public ExpedienteEditCapabilitiesDto Capabilities { get; set; } = new();
    public List<TipoExpedienteDto> TiposExpediente { get; set; } = new();
    public List<TipoUnidadDocumentalDto> TiposUnidadDocumental { get; set; } = new();
    public List<UnidadConservacionDto> UnidadesConservacion { get; set; } = new();
    public List<FondoDto> Fondos { get; set; } = new();
    public List<InstrumentoArchivisticoDto> InstrumentosIniciales { get; set; } = new();
}

public sealed class ExpedienteEditCapabilitiesDto
{
    public bool PuedeEditar { get; set; }
    public bool PuedeCambiarClasificacion { get; set; }
    public bool PuedeCambiarResponsable { get; set; }
    public List<string> CamposSoloLectura { get; set; } = new();
    public List<string> RazonesBloqueo { get; set; } = new();
}

public sealed class EditarExpedienteRequestDto
{
    public string NombreExpediente { get; set; } = string.Empty;
    public string? AliasExpediente { get; set; }
    public int IdTipoExpediente { get; set; }
    public int IdTipoUnidadDocumental { get; set; }
    public int IdInstrumento { get; set; }
    public int IdCiclo { get; set; }
    public int? IdFondo { get; set; }
    public int IdOrganigrama { get; set; }
    public int IdArea { get; set; }
    public int IdSerie { get; set; }
    public int? IdSubSerie { get; set; }
    public DateTime FechaExtremaInicial { get; set; }
    public DateTime? FechaExtremaFinal { get; set; }
    public int? NumeroFolios { get; set; }
    public int? IdResponsable { get; set; }
    public int? IdUnidadConservacion { get; set; }
    public string? RowVersion { get; set; }
}

public sealed class EditarExpedienteResponseDto
{
    public int IdExpediente { get; set; }
    public string CodigoUnico { get; set; } = string.Empty;
    public bool Actualizado { get; set; }
} Servicios Esperados IExpedienteEditModelService
ExpedienteEditModelService
IEditarExpedienteUseCase
EditarExpedienteUseCase
IExpedienteUpdateValidator
ExpedienteUpdateValidator
IExpedientePermissionPolicy
ExpedientePermissionPolicy
IExpedienteEstadoPolicy
ExpedienteEstadoPolicy
IExpedienteOwnershipPolicy
ExpedienteOwnershipPolicy
IExpedienteAutoRegistroPolicy
ExpedienteAutoRegistroPolicy
IExpedienteRetencionService
ExpedienteRetencionService
IExpedienteWriteRepository
ExpedienteWriteRepository
IExpedienteLogService
ExpedienteLogService Rutas Canonicas Esperadas D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api\Controllers\GestionDocumental\Expedientes\GestionExpedientesController.cs
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services\Service\GestorDocumental\Expedientes\IExpedienteEditModelService.cs
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services\Service\GestorDocumental\Expedientes\ExpedienteEditModelService.cs
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services\Service\GestorDocumental\Expedientes\IEditarExpedienteUseCase.cs
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services\Service\GestorDocumental\Expedientes\EditarExpedienteUseCase.cs
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services\Service\GestorDocumental\Expedientes\Validation\IExpedienteUpdateValidator.cs
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services\Service\GestorDocumental\Expedientes\Validation\ExpedienteUpdateValidator.cs
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services\Service\GestorDocumental\Expedientes\Policies\IExpedienteEstadoPolicy.cs
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services\Service\GestorDocumental\Expedientes\Policies\ExpedienteEstadoPolicy.cs
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services\Service\GestorDocumental\Expedientes\Policies\IExpedienteOwnershipPolicy.cs
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services\Service\GestorDocumental\Expedientes\Policies\ExpedienteOwnershipPolicy.cs
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services\Service\GestorDocumental\Expedientes\Policies\IExpedienteAutoRegistroPolicy.cs
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services\Service\GestorDocumental\Expedientes\Policies\ExpedienteAutoRegistroPolicy.cs
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Repository\Repositorio\GestorDocumental\Expedientes\IExpedienteWriteRepository.cs
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Repository\Repositorio\GestorDocumental\Expedientes\ExpedienteWriteRepository.cs
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.DTOs\DTOs\GestionDocumental\Expedientes\ExpedienteEditDtos.cs Reglas Funcionales Para Edit Model Validar idExpediente > 0 . Validar existencia. Resolver si el usuario puede editar. Resolver campos solo lectura segun estado, propiedad y auto-registro. No hacer escritura. No devolver contenido documental ni XML completo. No devolver series/subseries masivas; deben resolverse por endpoints dependientes. Reglas Funcionales Para PUT Validar permiso gd.exp.editar o equivalente moderno. Validar existencia y estado editable. Validar propiedad/responsable si legacy lo exige. Validar auto-registro y campos bloqueados. Validar instrumento, serie, subserie, ciclo y area. Recalcular retencion si cambia clasificacion o fechas. No regenerar CodigoUnico salvo regla legacy explicita y documentada. Actualizar en transaccion. Registrar log funcional. Usar control de concurrencia si el proyecto ya tiene patron ( RowVersion , timestamp o equivalente). Pruebas Obligatorias edit-model con expediente inexistente. Usuario sin permiso obtiene bloqueo coherente o 403 segun patron. Auto-registro bloquea campos si legacy lo exige. Estado cerrado bloquea edicion si aplica. edit-model no hace escritura. PUT sin permiso no actualiza. PUT con estado no editable falla. Cambio de instrumento invalido falla. Cambio de serie/subserie recalcula retencion. Escritura transaccional. Log registrado. Concurrencia protegida si existe patron. Error tecnico sanitizado. RESTRICCIONES CRITICAS No permitir actualizar IdExpediente ni CodigoUnico desde body. No aceptar scope global desde frontend. No omitir recalculo de retencion. No ignorar estado, propiedad ni auto-registro. No consumir ASMX legacy. No usar Session legacy. No mezclar edit-model con update. Entregable Final ANEXO ENTERPRISE OBLIGATORIO CONTEXTO Editar expediente consume seleccion, instrumentos, series, ciclos, retencion y catalogos ya definidos. Debe ubicar documentacion existente y actualizar documentacion existente; si no se encuentra, solicitar ruta al usuario. Contrato Del Controller Ruta fisica canonica: DocuArchi.Api/Controllers/<Dominio>/<Componente>/
DocuArchi.Api/Controllers/GestionDocumental/Expedientes/ Exigir [ApiController] , [Authorize] , ActionResult<AppResponses<T>> , Swagger/OpenAPI con request, response, codigos HTTP y AppResponses<T> . No SQL, no acceso directo a repositories, delegar a service/use case. Contrato De Errores Usar ErrorCatalog, ErrorDescriptor, ErrorResponseFactory, Tests y Sanitizacion. Errores con requestId , Code , UserMessage , metaStatus . No exponer SQL, stack traces, rutas fisicas, tokens, passwords, connection strings ni SQL sensible. Repository Repository debe usar DapperCrudEngine , QueryOptions , parametros y DefaultAlias desde backend/claim. Prohibido concatenar SQL. CRITERIOS DE ACEPTACION Editar expediente retorna AppResponses<T> . Controller usa [ApiController] , [Authorize] y Swagger/OpenAPI. Controller no contiene SQL ni repository directo. Repository usa DapperCrudEngine y QueryOptions . Errores incluyen requestId , Code , UserMessage y sanitizacion. Prueba unit y prueba focal pasan. Build pasa. Documentacion tecnica queda actualizada. DOCUMENTACION TECNICA Ruta obligatoria: Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/
Docs/GestionDocumental/Expedientes/Core/SCRUM-000-editar-expediente/ Debe contener 01-Resumen.md , 02-Cambios-Tecnicos.md , 04-Funciones.md , 05-Pruebas.md , 05-Contratos-Api.md , 06-Documento-Tecnico-Frontend.md , Diagramas/01-Casos-De-Uso.md , Diagramas/02-Secuencia.md , Diagramas/03-Estados.md , Diagramas/04-Clases.md . Documentar funciones, parametros, retorno y errores. Observabilidad Registrar requestId , usuarioId , fase/stage , durationMs , errorCode , metaStatus . No registrar tokens, passwords, connection strings, contenido documental ni SQL sensible. El cierre debe incluir endpoints, DTOs, services, validators, policies, repositories, pruebas, build y paridad legacy documentada.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-402-editar-expediente.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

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

Final integration PR: DocuArchiCore

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.DTOs | implementation | repo_build | none | DTO contracts compile and remain backward-compatible |
| 2 | MiApp.Repository | implementation | repo_build | MiApp.DTOs | Repository uses DapperCrudEngine/QueryOptions, parameterized lookups and transaction/log |
| 3 | MiApp.Services | implementation | repo_build | MiApp.DTOs, MiApp.Repository | Use case validates permission/state/ownership/auto-registro/concurrency/retention |
| 4 | DocuArchi.Api | implementation | architecture_guard | MiApp.DTOs, MiApp.Services, MiApp.Repository | Controller boundary, AppResponses<T>, [ApiController], [Authorize] and modular DI |
| 5 | DocuArchiCore | final_integration | full_reconstruct | MiApp.DTOs, MiApp.Repository, MiApp.Services, DocuArchi.Api | OpenSpec, docs, focused E2E QA, architecture review and full reconstruct evidence |
