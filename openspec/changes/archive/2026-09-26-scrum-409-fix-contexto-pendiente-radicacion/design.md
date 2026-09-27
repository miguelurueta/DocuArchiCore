## Context

- Jira issue key: SCRUM-409
- Jira summary: FIX-CONTEXTO-PENDIENTE-RADICACION
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-409

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

PROMPT-10-BE-ESTADO-ACTIVO-TIPO-PLANTILLA-TRAMITE Rol esperado Actua como arquitecto backend .NET senior del dominio de Radicacion y Gestor Documental. Aplica arquitectura por capas Controller -> Service -> Repository , consultas parametrizadas con DapperCrudEngine y QueryOptions , contratos AppResponses<T> , seguridad por claims, errores sanitizados, pruebas focales y evidencia E2E cuando exista ambiente autorizado. Antecedentes Este prompt corrige y continua la implementacion de: Docs/Architecture/Radicacion/Core/PROMPT-02-BE-ESTADO-ACTIVO-CONTEXTO-DOCUMENTAL.md . Docs/Architecture/Radicacion/Core/PROMPT-07-BE-CORRECCION-ESTADO-ACTIVO-RUTA-WORKFLOW.md . openspec/changes/archive/2026-07-06-scrum-319-api-estado-radicado-activo-contexto/ . openspec/changes/scrum-365-correcion-estado-id-ruta/ . El endpoint existente es: GET /api/radicacion/pendientes/estado-activo El contrato actual expone ContextoDocumental.IdTipoTramite , pero no expone TipoPlantillaTramite . Tipologias Documentales V2 exige tipoPlantillaTramite para contexto RADICACION con VersionContrato = 2 ; si el frontend no recibe la direccion canonica de la radicacion activa, bloquea preventivamente la operacion y no alcanza a consumir Tipologias V2. Objetivo Extender de forma aditiva el contrato de GET /api/radicacion/pendientes/estado-activo para retornar la direccion canonica persistida de la radicacion activa: {
  "ContextoDocumental": {
    "IdTipoTramite": 1,
    "TipoPlantillaTramite": "RADICACION ENTRANTE"
  }
} o, segun corresponda: {
  "ContextoDocumental": {
    "IdTipoTramite": 1,
    "TipoPlantillaTramite": "RADICACION SALIENTE"
  }
} El frontend no debe deducir este valor usando la plantilla default actual. El backend debe entregarlo desde la radicacion activa. Evidencia previa certificada Consulta real de solo lectura sobre BD documental confirmo para el activo actual: id_estado_radicado: 224
id_radicado: 957
consecutivo_radicado: 2600466700065
estado.tipo_doc_entrante: 1
tipo_doc_entrante.id: 1
tipo_doc_entrante.tipo_tramite: 1
tipo_doc_entrante.descripcion: DERECHOS DE PETECION
estado.tipo_plantilla_radicado: 1
TipoPlantillaTramite derivado: RADICACION ENTRANTE
plantilla.Tipo_Plantilla: RADICACION ENTRANTE Validacion agregada: activos_estado_0:              1
sin_tipo_doc_en_estado:        0
sin_match_tipo_doc_entrante:   0
sin_tipo_tramite_resuelto:     0
direccion_no_canonica:         0 Fuente canonica obligatoria IdTipoTramite IdTipoTramite ya se resuelve correctamente desde tipo_doc_entrante.tipo_tramite : ra_rad_estados_modulo_radicacion.tipo_doc_entrante_id_Tipo_Doc_Entrante
  -> tipo_doc_entrante.id_Tipo_Doc_Entrante
  -> tipo_doc_entrante.tipo_tramite
  -> ContextoDocumental.IdTipoTramite No cambiar esta fuente salvo que una validacion de datos demuestre una inconsistencia. TipoPlantillaTramite TipoPlantillaTramite debe salir de la direccion persistida en el estado activo: ra_rad_estados_modulo_radicacion.tipo_plantilla_radicado Mapeo canonico: 1 -> RADICACION ENTRANTE
2 -> RADICACION SALIENTE No usar como fuente primaria: system_plantilla_radicado.Tipo_Plantilla Motivo: system_plantilla_radicado.Tipo_Plantilla describe la plantilla asociada o default; la operacion requiere la direccion persistida de la radicacion activa. La plantilla puede coincidir en datos sanos, pero no debe gobernar el contrato. Restricciones criticas Cambio aditivo: no romper consumidores actuales. No crear endpoint nuevo. No crear controller nuevo. No cambiar estados. No tomar pendientes. No enviar pendientes. No crear Workflow. No consumir ASMX. No usar Session legacy. No aceptar usuarioid , alias, id de estado, tipo tramite ni direccion desde query/body. No mover logica al controller. No introducir SQL concatenado. No interpolar claims, ids, alias ni filtros en SQL. No usar plantilla default para deducir TipoPlantillaTramite . No exponer excepciones crudas. No registrar JWT, Authorization, passwords, connection strings, contenido documental ni SQL sensible. Rutas canonicas impactadas DocuArchi.Api/Controllers/Radicacion/Tramite/RadicacionPendientesController.cs
MiApp.DTOs/DTOs/Radicacion/Tramite/RadicacionPendienteEstadoActivoDto.cs
MiApp.Models/Models/Radicacion/Tramite/RadicacionPendienteEstadoActivoRow.cs
MiApp.Repository/Repositorio/Radicador/Tramite/RadicacionPendienteEstadoActivoRepository.cs
MiApp.Services/Service/Radicacion/Tramite/RadicacionPendienteEstadoActivoService.cs Pruebas: tests/TramiteDiasVencimiento.Tests/RadicacionPendienteEstadoActivoContractTests.cs
tests/TramiteDiasVencimiento.Tests/RadicacionPendienteEstadoActivoServiceTests.cs
tests/TramiteDiasVencimiento.Tests/RadicacionPendienteEstadoActivoRepositoryTests.cs
tests/TramiteDiasVencimiento.Tests/RadicacionPendientesControllerTests.cs
Tools/e2e-agent/test/scrum319EstadoActivoRadicacion.live.e2e.test.js Contrato objetivo Agregar TipoPlantillaTramite dentro de RadicacionPendienteContextoDocumentalDto . Contrato .NET esperado: public sealed class RadicacionPendienteContextoDocumentalDto
{
    public long? IdGabinete { get; set; }
    public string? NombreGabinete { get; set; }
    public long? IdTipoTramite { get; set; }
    public string? TipoPlantillaTramite { get; set; }
    public string? NombreTramite { get; set; }
    public bool UtilEstadoPendienteRad { get; set; }
    public int? IdRutaWorkflow { get; set; }
    public int? IdRutaWorkflowConfigurada { get; set; }
} Respuesta esperada cuando hay activo: {
  "success": true,
  "data": {
    "TieneActivoEstado0": true,
    "TipoPlantillaId": 1,
    "ContextoDocumental": {
      "IdTipoTramite": 1,
      "TipoPlantillaTramite": "RADICACION ENTRANTE"
    }
  }
} Cuando no hay activo: {
  "success": true,
  "data": {
    "TieneActivoEstado0": false,
    "ContextoDocumental": null
  }
} Repository El repository ya selecciona: ra_rad_estados_modulo_radicacion.tipo_plantilla_radicado AS tipo_plantilla_radicado Validar si basta con mapear desde esa columna existente. Si se agrega una columna textual derivada, debe hacerse como proyeccion read-only y sin convertir system_plantilla_radicado.Tipo_Plantilla en fuente primaria. La consulta debe conservar: tde.tipo_tramite AS id_tipo_tramite Y debe seguir usando: LEFT JOIN tipo_doc_entrante AS tde
  ON tde.id_Tipo_Doc_Entrante =
     ra_rad_estados_modulo_radicacion.tipo_doc_entrante_id_Tipo_Doc_Entrante Service Agregar una funcion pura y testeable para mapear direccion: private static string? MapTipoPlantillaTramite(int? tipoPlantillaRadicado) Reglas: 1 -> "RADICACION ENTRANTE"
2 -> "RADICACION SALIENTE"
null/0/otro -> null Si el valor no es canonico: No fallar el endpoint por defecto. Retornar TipoPlantillaTramite = null . Mantener success=true si el resto del estado activo es valido. Registrar/propagar meta.Status solo si existe patron local claro para warning funcional, sin romper estados existentes como multiple-active-warning , workflow-route-unresolved o workflow-alias-unavailable . El mapper debe asignar: ContextoDocumental.TipoPlantillaTramite = MapTipoPlantillaTramite(row.tipo_plantilla_radicado); Controller No se espera cambio funcional en el controller salvo XML comments o Swagger si el contrato se documenta alli. Debe conservar: [Authorize] . [ApiController] . GET /api/radicacion/pendientes/estado-activo . Validacion de claims defaulalias , usuarioid y lectura controlada de defaulaliaswf . Delegacion total al service. Relacion con Tipologias V2 Tipologias V2 valida TipoPlantillaTramite para contexto RADICACION con VersionContrato = 2 . El contrato de estado-activo debe permitir que el frontend construya una solicitud como: {
  "contexto": "RADICACION",
  "idTipoTramite": 1,
  "tipoPlantillaTramite": "RADICACION ENTRANTE",
  "versionContrato": 2
} No resolver ni consultar Tipologias V2 dentro de estado-activo . Este cambio solo entrega el dato canonico necesario. Pruebas obligatorias DTO/contrato Actualizar RadicacionPendienteEstadoActivoContractTests para validar que el JSON serializado incluye: data.ContextoDocumental.TipoPlantillaTramite Service Agregar casos: tipo_plantilla_radicado = 1 retorna RADICACION ENTRANTE . tipo_plantilla_radicado = 2 retorna RADICACION SALIENTE . tipo_plantilla_radicado = null , 0 u otro valor retorna null sin fallar. El IdTipoTramite sigue saliendo desde row.id_tipo_tramite . Repository Actualizar pruebas para asegurar que la proyeccion conserva: ra_rad_estados_modulo_radicacion.tipo_plantilla_radicado AS tipo_plantilla_radicado
tde.tipo_tramite AS id_tipo_tramite Controller Solo agregar prueba si la serializacion o Swagger/ProducesResponseType cambia de forma observable. No duplicar pruebas de service. E2E live Extender o crear E2E read-only sobre: GET /api/radicacion/pendientes/estado-activo Debe verificar, cuando exista activo: ContextoDocumental.IdTipoTramite > 0
ContextoDocumental.TipoPlantillaTramite in ["RADICACION ENTRANTE", "RADICACION SALIENTE"]
TipoPlantillaTramite corresponde a ra_rad_estados_modulo_radicacion.tipo_plantilla_radicado La prueba debe consultar BD solo en modo lectura para certificar: r.tipo_plantilla_radicado = 1 -> RADICACION ENTRANTE
r.tipo_plantilla_radicado = 2 -> RADICACION SALIENTE Comandos esperados dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~RadicacionPendienteEstadoActivo|FullyQualifiedName~RadicacionPendientesController" dotnet build DocuArchiCore.sln --configuration Debug --no-restore Si existe ambiente E2E autorizado: npm.cmd --prefix Tools/e2e-agent test -- test/scrum319EstadoActivoRadicacion.live.e2e.test.js Documentacion tecnica Actualizar la documentacion tecnica existente de SCRUM-319/SCRUM-365 o crear seccion correctiva donde corresponda. Debe quedar explicito: IdTipoTramite sale de tipo_doc_entrante.tipo_tramite . TipoPlantillaTramite sale de ra_rad_estados_modulo_radicacion.tipo_plantilla_radicado . system_plantilla_radicado.Tipo_Plantilla no es la fuente canonica para esta operacion. El endpoint no consulta Tipologias V2; solo entrega datos para que el frontend pueda hacerlo. Criterios de aceptacion GET /api/radicacion/pendientes/estado-activo mantiene compatibilidad actual. La respuesta con activo incluye ContextoDocumental.TipoPlantillaTramite . Para tipo_plantilla_radicado = 1 , retorna RADICACION ENTRANTE . Para tipo_plantilla_radicado = 2 , retorna RADICACION SALIENTE . Para valores no canonicos, no inventa direccion desde plantilla default. ContextoDocumental.IdTipoTramite sigue saliendo de tipo_doc_entrante.tipo_tramite . No se agregan mutaciones. No se agregan endpoints. No se introduce SQL concatenado. Tests focales cubren contrato, service y repository. E2E read-only documenta evidencia cuando ambiente real este disponible. Fuera de alcance Cambios frontend. Consumo de Tipologias V2 desde estado-activo . Cambios de esquema de BD. Limpieza de datos historicos. Correccion de registros con tipo_plantilla_radicado no canonico. Cambios a flujo de tomar/enviar pendientes. Cambios a creacion de radicacion. Cambios a Workflow. Entregable final esperado El cierre debe entregar: resumen tecnico de archivos modificados; contrato actualizado; fuente canonica documentada; evidencia de pruebas unitarias; evidencia de build; evidencia E2E read-only si el ambiente esta disponible; riesgos residuales; confirmacion de que no se cambio estado de radicados; confirmacion de que no se uso plantilla default para deducir direccion; confirmacion de que no se introdujo SQL concatenado.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-409-fix-contexto-pendiente-radicacion.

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
| 1 | MiApp.DTOs | implementation | repo_build | none | DTO contract remains additive and compiles |
| 2 | MiApp.Services | implementation | repo_build | MiApp.DTOs | Service maps canonical direction and preserves IdTipoTramite source |
| 3 | DocuArchiCore | final_integration | full_reconstruct | MiApp.DTOs, MiApp.Services | OpenSpec review, architecture review, focused tests, build, docs and E2E runner validation |
