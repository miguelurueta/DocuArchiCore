## Context

- Jira issue key: SCRUM-345
- Jira summary: ACTUALIZACION-API-LISTA-PLANTILLA
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-345

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

PROMPT BE - Exponer plantilla default de radicacion Objetivo Implementar un endpoint backend liviano para consultar la plantilla default de radicacion, retornando solo id, nombre y tipo de plantilla, sin depender del menu del dashboard y sin modificar el contrato actual de GET /api/PlantillaRadicado/listaPlantilla . El endpoint debe permitir que frontend obtenga idPlantillaRadicacion para consumir correctamente: POST /api/PlantillaRadicado/validacion-dinamica/asignar-campos Rol Esperado Actua como arquitecto backend enterprise del ecosistema DocuArchiCore, especialista en: Arquitectura multi-repo .NET. Controllers Core con [ApiController] , [Authorize] y AppResponses<T> . Servicios/use cases en MiApp.Services . Repositorios existentes con DapperCrudEngine y QueryOptions . Patrones de error enterprise con catalogo/factory/sanitizacion. Pruebas unitarias, contract tests y E2E reales en Tools/e2e-agent . Tu responsabilidad es implementar sin regresion, respetando boundaries por repo y sin aumentar deuda legacy del controller. Contexto Tecnico Confirmado Frontend hoy puede quedar sin idPlantillaRadicacion porque el menu retorna IdPlantilla: 0 para /dashboard/radicacion , y listaPlantilla retorna campos, no cabecera de plantilla. En backend ya existe la fuente correcta: ISystemPlantillaRadicadoR.SolicitaEstructuraPlantillaRadicacionDefault(defaultDbAlias) Implementacion: MiApp.Repository/Repositorio/Radicador/PlantillaRadicado/SystemPlantillaRadicadoR.cs Tabla: system_plantilla_radicado Filtro existente: util_default_radicado = 1 Modelo: MiApp.Models/Models/Radicacion/PlantillaRadicado/SystemPlantillaRadicado.cs Campos requeridos del modelo: id_Plantilla Nombre_Plantilla_Radicado Tipo_Plantilla Implementacion Requerida Agregar endpoint: GET /api/PlantillaRadicado/plantilla-default Controller: DocuArchi.Api/Controllers/Radicacion/PlantillaRadicado/PlantillaRadicacionController.cs Contrato obligatorio del controller: Debe mantener [ApiController] . Debe mantener [Authorize] . Debe retornar AppResponses<PlantillaRadicacionDefaultDto> . Debe validar claim defaulalias . Debe delegar a service/use case. No debe contener SQL. No debe acceder directamente a repositories. No debe exponer SystemPlantillaRadicado completo. Debe documentarse en Swagger/OpenAPI con request/response/codigos HTTP. Regla arquitectonica obligatoria: Controller -> IPlantillaRadicacionDefaultService -> ISystemPlantillaRadicadoR No inyectar ISystemPlantillaRadicadoR directamente al controller. Aunque el controller contiene deuda legacy con repositorios, este cambio nuevo no debe aumentar esa deuda. Rutas Canonicas Esperadas El prompt crea componentes nuevos y por eso debe respetar estas rutas canonicas esperadas por repo. Patron canonico obligatorio por capa: DocuArchi.Api/Controllers/<Dominio>/<Componente>/
MiApp.DTOs/DTOs/<Dominio>/<Componente>/
MiApp.Models/Models/<Dominio>/<Componente>/
MiApp.Services/Service/<Dominio>/<Componente>/
MiApp.Repository/Repositorio/<Dominio>/<Componente>/ DTO: MiApp.DTOs/DTOs/Radicacion/PlatillaRadicado/PlantillaRadicacionDefaultDto.cs Nota: PlatillaRadicado conserva typo historico existente del repo. No crear carpeta paralela PlantillaRadicado en DTOs para este cambio. Service: MiApp.Services/Service/Radicacion/PlantillaRadicado/PlantillaRadicacionDefaultService.cs Controller: DocuArchi.Api/Controllers/Radicacion/PlantillaRadicado/PlantillaRadicacionController.cs Ruta fisica canonica obligatoria del controller: DocuArchi.Api/Controllers/Radicacion/PlantillaRadicado/PlantillaRadicacionController.cs DI: DocuArchi.Api/Infrastructure/DependencyInjection/RadicacionServiceCollectionExtensions.cs No registrar DI nuevo directamente en Program.cs . DI debe exigir extension method modular: DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs
DocuArchi.Api/Infrastructure/DependencyInjection/RadicacionServiceCollectionExtensions.cs DI debe limitar Program.cs a llamada de alto nivel solamente. Program.cs no debe recibir AddScoped , AddTransient ni AddSingleton nuevos para este caso de uso. La unica forma permitida en Program.cs , si aplica, es una llamada de alto nivel equivalente a: builder.Services.Add<Modulo>(builder.Configuration); DTO Nuevo namespace MiApp.DTOs.DTOs.Radicacion.PlatillaRadicado;

public sealed class PlantillaRadicacionDefaultDto
{
    public int IdPlantillaRadicado { get; set; }
    public string NombrePlantilla { get; set; } = string.Empty;
    public string TipoPlantilla { get; set; } = string.Empty;
} Contrato Esperado Success {
  "success": true,
  "message": "YES",
  "data": {
    "idPlantillaRadicado": 67,
    "nombrePlantilla": "Plantilla Radicacion",
    "tipoPlantilla": "EXTERNA"
  },
  "errors": []
} Sin Plantilla Default {
  "success": false,
  "message": "No se pudo encontrar la plantilla de radicacion por defecto.",
  "data": null,
  "errors": [
    {
      "field": "PLANTILLA_RADICACION_DEFAULT_NOT_FOUND",
      "message": "No se pudo encontrar la plantilla de radicacion por defecto.",
      "type": "NotFound"
    }
  ]
} Reglas De Implementacion No modificar GET /api/PlantillaRadicado/listaPlantilla . No depender del menu. Usar claim defaulalias , igual que listaPlantilla . Reutilizar ISystemPlantillaRadicadoR.SolicitaEstructuraPlantillaRadicacionDefault . Mantener wrapper estandar AppResponses<PlantillaRadicacionDefaultDto> . Mantener try/catch en controller. Sanitizar errores: no retornar ex.Message crudo al frontend. No crear SQL nuevo. No duplicar logica de consulta de plantilla default. No exponer campos sensibles de SystemPlantillaRadicado ; solo id, nombre y tipo. No agregar repositorio directo al controller. No cambiar constructor de controller sin actualizar tests existentes. Si se toca repository existente, debe seguir usando DapperCrudEngine . Si se toca consulta existente, debe seguir usando QueryOptions . Swagger/OpenAPI debe exponer el nuevo endpoint, response success, response error y codigos HTTP. Patron De Errores Requerido Para esta API critica se debe usar o crear un patron equivalente a: ErrorCatalog ErrorDescriptor ErrorResponseFactory Sanitizacion de errores tecnicos El error publico debe incluir: Code o errorCode en errores/metadata. UserMessage en errores o metadata. metaStatus consistente con el resultado. requestId cuando este disponible. No se debe exponer: Stack traces. SQL sensible. Tokens. Passwords. Connection strings. Rutas fisicas. Contenido documental. Datos personales completos. Codigos funcionales esperados: PLANTILLA_RADICACION_DEFAULT_NOT_FOUND
PLANTILLA_RADICACION_DEFAULT_CLAIM_REQUIRED
PLANTILLA_RADICACION_DEFAULT_UNEXPECTED Observabilidad Requerida La implementacion debe permitir correlacionar: requestId . usuarioId si esta disponible. durationMs . errorCode . metaStatus . stage o fase: claims , service , repository , mapping . Los logs no deben registrar: Tokens. Passwords. Connection strings. Contenido documental. SQL sensible. Service Esperado Crear interfaz: public interface IPlantillaRadicacionDefaultService
{
    Task<AppResponses<PlantillaRadicacionDefaultDto>> SolicitarPlantillaDefaultAsync(
        string defaultDbAlias,
        string requestId);
} Responsabilidad del service: Validar defaultDbAlias . Llamar ISystemPlantillaRadicadoR.SolicitaEstructuraPlantillaRadicacionDefault . Mapear SystemPlantillaRadicado a PlantillaRadicacionDefaultDto . Retornar error funcional si no existe plantilla default. Sanitizar errores inesperados. Controller Esperado El action debe: Validar claim defaulalias . Delegar al service. Retornar Ok(result) si success=true . Retornar BadRequest(result) si success=false . Retornar 500 sanitizado en catch. No debe: Consultar repositorios directamente. Construir SQL. Exponer SystemPlantillaRadicado completo. Exponer stack trace, connection string, token o ex.Message crudo. Criterios De Aceptacion GET /api/PlantillaRadicado/plantilla-default retorna idPlantillaRadicado > 0 . nombrePlantilla se mapea desde Nombre_Plantilla_Radicado . tipoPlantilla se mapea desde Tipo_Plantilla . Si no existe plantilla default, retorna error funcional controlado. Si falta claim defaulalias , retorna error controlado. GET /api/PlantillaRadicado/listaPlantilla sigue funcionando sin cambios. No hay regresion en registro de radicacion, pendientes, autocompletes ni validacion dinamica. Pruebas Minimas Agregar pruebas unitarias/focales para: Exito con plantilla default encontrada. Sin plantilla default. Claim defaulalias invalido o ausente. Excepcion controlada del repository/service. Controller delega al service y no al repository. listaPlantilla sigue respondiendo con el contrato actual. Pruebas Obligatorias Antes de cerrar, ejecutar y documentar salida: dotnet build D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api\DocuArchi.Api.csproj --no-restore dotnet test D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore --filter "FullyQualifiedName~PlantillaRadicacionDefault|FullyQualifiedName~PlantillaRadicacionController" Contract tests requeridos: Response success contiene solo idPlantillaRadicado , nombrePlantilla , tipoPlantilla . Error sin default contiene codigo funcional y UserMessage . Error inesperado no expone ex.Message crudo. listaPlantilla no cambia su shape. DI tests requeridos: IPlantillaRadicacionDefaultService queda registrado desde extension method modular. No hay registro directo nuevo en Program.cs . Comandos esperados: dotnet build D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api\DocuArchi.Api.csproj --no-restore
dotnet test D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore --filter "FullyQualifiedName~PlantillaRadicacionDefault|FullyQualifiedName~PlantillaRadicacionController" E2E Recomendado Agregar o reutilizar E2E real en: Tools/e2e-agent/ Escenario: Levantar DocuArchi.Api . Autenticar con JWT real. Llamar GET /api/PlantillaRadicado/plantilla-default . Validar idPlantillaRadicado > 0 . Usar ese id para llamar POST /api/PlantillaRadicado/validacion-dinamica/asignar-campos con un script vivo, por ejemplo el escenario validado: IdScript: 794
IdPlantillaRadicacion: 67
CampoRadicacion: REMITENTE_COR
CampoDestino: IDENTIFICACION_REMITENTE La evidencia E2E debe sanitizar valores personales. No guardar identificaciones reales; guardar longitudes, nombres de campo, requestId , success , HTTP status y origen. Documentacion Tecnica Crear documentacion enterprise en: Docs/Radicacion/Validacion/Core/SCRUM-000-plantilla-default-radicacion/ Ruta obligatoria de documentacion tecnica: Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/
Docs/Radicacion/Validacion/Core/SCRUM-000-plantilla-default-radicacion/ La ruta obligatoria de documentacion tecnica final es exactamente: Docs/Radicacion/Validacion/Core/SCRUM-000-plantilla-default-radicacion/ Debe incluir: 01-Resumen.md 02-Modelo-De-Requerimientos.md 03-Cambios-Tecnicos.md 04-Funciones.md 05-Contratos-Api.md 06-Documento-Tecnico-Frontend.md 07-Pruebas.md 08-Observabilidad.md 09-Riesgos-Y-Compatibilidad.md Diagramas/01-Casos-De-Uso.md Diagramas/02-Secuencia.md Diagramas/03-Estados.md Diagramas/04-Clases.md Compatibilidad con validador docs legacy: Incluir alias o contenido equivalente a 02-Cambios-Tecnicos.md si el flujo lo exige. Incluir alias o contenido equivalente a 05-Pruebas.md si el flujo lo exige. La documentacion debe cubrir funciones, parametros, retorno, errores, rutas, observabilidad, pruebas y riesgos. Riesgos A Evitar Regresion por modificar listaPlantilla . Regresion por aumentar constructor del controller sin actualizar tests. Deuda arquitectonica por inyectar repository directo en controller. Duplicacion de consulta SQL. Exposicion de SystemPlantillaRadicado completo. Exposicion de errores tecnicos crudos. Restricciones Criticas No modificar GET /api/PlantillaRadicado/listaPlantilla . No cambiar contratos de registro de radicacion. No cambiar pendientes de radicacion. No cambiar autocompletes. No cambiar validacion dinamica existente. No inyectar repositories nuevos en controller. No crear SQL nuevo. No duplicar consultas ya existentes. No exponer datos sensibles. No omitir Swagger/OpenAPI. No omitir pruebas unitarias/focales. No omitir documentacion tecnica enterprise. No cerrar sin evidencia E2E real o justificacion formal de bloqueo. Entregable Final El cierre debe incluir: Archivos modificados por repo. Comandos exactos ejecutados. Resultado de build. Resultado de pruebas unitarias/focales. Resultado de contract tests. Resultado de DI tests. Resultado de E2E real o bloqueo formal. URL backend usada para E2E. Request/response sanitizado. requestId , errorCode , metaStatus cuando existan. Documentacion tecnica creada. Riesgos residuales.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-345-actualizacion-api-lista-plantilla.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Final integration PR: yes

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.DTOs | implementation | repo_build | none | DTO publico compila y queda disponible para API/Services |
| 2 | MiApp.Services | implementation | repo_build | MiApp.DTOs | Service compila y mantiene dependencia hacia repository existente |
| 3 | DocuArchi.Api | implementation | repo_build | MiApp.DTOs, MiApp.Services | Endpoint y DI compilan sin tocar Program.cs |
| 4 | DocuArchiCore | final_integration | full_reconstruct | MiApp.DTOs, MiApp.Services, DocuArchi.Api | OpenSpec, docs, tests focales, Swagger y E2E live pasan |
