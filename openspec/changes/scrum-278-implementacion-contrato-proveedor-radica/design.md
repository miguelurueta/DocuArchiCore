## Context

- Jira issue key: SCRUM-278
- Jira summary: IMPLEMENTACION-CONTRATO-PROVEEDOR-RADICACION
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-278

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

PROMPT ARQUITECTONICO - TICKET BE SCRUMCORE-[ID] - CONTRATO RADICACION SEED TRD ENTERPRISE FINAL - Request Seed + TRD Ownership + StorageContext Transport + No Regression ROL ESPERADO Actua como Arquitecto de Software Senior Backend .NET especialista en: StorageEngineV2 CabinetIndexResolutionPoint Dynamic Cabinets Dynamic Indexes Cabinet Index Providers Clean Architecture DTO contracts Runtime Validation Dependency Injection Testing Enterprise Documentacion Tecnica CONTEXTO Se esta preparando el primer provider real para RADICACION. El frontend puede enviar campos de indexacion como seed y tambien puede enviar un bloque TRD: {
  "Trd": {
    "IdArea": 0,
    "IdSerie": 0,
    "IdSubSerie": 0,
    "IdTipoDocumento": 0,
    "NombreArea": "string",
    "NombreSerie": "string",
    "NombreSubSerie": "string",
    "NombreTipoDocumento": "string"
  }
} Regla aprobada: IdTipoDocumento y NombreTipoDocumento son propiedad del frontend.
El provider RADICACION no debe sobrescribirlos.
Area, serie y subserie pueden ser completadas por provider desde expediente o documento origen. OBJETIVO Crear o ajustar el contrato interno para transportar seed de RADICACION hacia Cabinet Index Providers sin romper el flujo actual basado en Command.CamposIndexacion . El resultado debe permitir que prompts posteriores implementen: Request -> RequestIndexSeed -> RadicacionCabinetIndexProvider -> StorageCabinetIndexResolution -> EffectiveCamposIndexacion RESTRICCIONES CRITICAS PROHIBIDO: modificar controllers si el contrato actual ya puede transportar la informacion; modificar endpoints; modificar upload temporal; abrir transacciones; consultar base de datos; crear repositories; resolver provider; ejecutar BuildAsync ; persistir indices; cambiar semantica del flujo sin provider. OBLIGATORIO: mantener compatibilidad con Command.CamposIndexacion ; modelar seed de TRD de forma explicita; distinguir campos frontend-owned y provider-owned; dejar runtime validation para seed null/incompleto; dejar tests del contrato/mapping; documentar el ticket. ESTRUCTURA AFECTADA Models/DTOs candidatos: MiApp.DTOs/DTOs/GestorDocumental/AlmacenamientoDocumental/
MiApp.Models/Models/GestorDocumental/AlmacenamientoDocumental/
MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/ Modificar solo si existe: StorageContext.cs
AlmacenarDocumentoRequest/Command equivalente
RequestIndexSeed.cs
StorageCabinetIndexResolution.cs Rutas canonicas permitidas si el codigo real exige crear o ajustar archivos: DocuArchi.Api/Controllers/<Dominio>/<Componente>/ = NO APLICA salvo evidencia de contrato HTTP existente que obligue ajuste.
MiApp.DTOs/DTOs/<Dominio>/<Componente>/ = contratos externos si el request publico ya expone o debe transportar TRD.
MiApp.Models/Models/<Dominio>/<Componente>/ = modelos internos de seed/TRD si no deben depender de DTOs.
MiApp.Services/Service/<Dominio>/<Componente>/ = mapping, validacion runtime y transporte hacia CabinetIndexProviders.
MiApp.Repository/Repositorio/<Dominio>/<Componente>/ = NO APLICA; este ticket no crea persistencia. Docs: Docs/Architecture/Almacenamiento/CabinetIndexProviders/Tickets/SCRUMCORE-[ID]/
Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/ Ruta esperada para este caso: Docs/Architecture/Almacenamiento/CabinetIndexProviders/Tickets/SCRUMCORE-[ID]/ Si el flujo de documentacion estandar del repo exige carpeta Core , usar adicionalmente: Docs/GestorDocumental/AlmacenamientoDocumental/Core/SCRUMCORE-[ID]-contrato-radicacion-seed-trd/ No crear documentos en raiz del repo ni documentos sueltos directamente en Docs . FLUJO OFICIAL Flujo esperado: AlmacenarDocumentoRequest
-> AlmacenarDocumentoCommand
-> StorageContext / RequestIndexSeed
-> CabinetIndexResolutionPoint
-> RadicacionCabinetIndexProvider futuro
-> StorageCabinetIndexResolution
-> EffectiveCamposIndexacion Reglas: el request publico no debe cambiar su shape JSON salvo que ya exista campo TRD documentado o el contrato actual lo requiera; el mapping debe quedar en MiApp.Services/Service/Mapping/GestorDocumental/AlmacenamientoDocumental/ si aplica; MiApp.Models no debe depender de MiApp.DTOs ; AutoMapper existente debe usarse desde Services si aplica; no crear infraestructura paralela de mapping; no crear provider RADICACION en este ticket; no ejecutar persistencia ni transacciones; no alterar StorageEngineV2 . CONTROLLERS / API / SWAGGER Este ticket NO debe crear controller nuevo ni endpoint nuevo. Si durante la implementacion se detecta que es inevitable tocar API/controller, aplicar obligatoriamente: DocuArchi.Api/Controllers/<Dominio>/<Componente>/
[ApiController]
[Authorize]
AppResponses<T>
Swagger/OpenAPI
05-Contratos-Api.md
06-Documento-Tecnico-Frontend.md Reglas API obligatorias si aplica: carpeta fisica, ruta HTTP y Swagger doc coherentes; no caer en cross-cutting por accidente; documentar request/response success/error; documentar codigos HTTP; documentar AppResponses<T> ; OperationFilter si hay archivos, streams, octet-stream, multipart o headers especiales; no SQL en controller; no acceso directo a repositories/repositorios desde controller; delegar a service/use case. MANEJO DE ERRORES API Este ticket no debe modificar el manejo HTTP si no toca API. Si toca API critica o validacion expuesta al frontend, debe usar o extender el patron: ErrorCatalog
ErrorDescriptor
ErrorResponseFactory
Tests de catalogo
Tests de controller
Sanitizacion La respuesta publica debe conservar: requestId
Code
UserMessage Prohibido exponer: ex.Message crudo
stack trace
SQL
tokens
passwords
connection strings
contenido documental
SQL sensible REPOSITORIES / PERSISTENCIA Este ticket NO debe crear repositories ni tocar persistencia. Si un agente propone repository para este cambio, debe detenerse y justificarlo. Si por excepcion aprobada se crea repository, debe usar obligatoriamente: DapperCrudEngine + QueryOptions Reglas obligatorias si aplica: SQL parametrizado; prohibido SQL concatenado; prohibido agregar EF u otro ORM nuevo; repository sin reglas de negocio; repository sin AppResponses<T> ; repository sin contratos HTTP. DEPENDENCY INJECTION Este ticket NO debe registrar DI nuevo. Si por excepcion aprobada se requiere DI nuevo, debe ir en: DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs
builder.Services.Add<Modulo>(builder.Configuration) Program.cs solo puede recibir una llamada de alto nivel. Las altas concretas de servicios ( AddScoped , AddTransient , AddSingleton , AddHostedService ) deben vivir en el extension method modular. No declarar bindings de servicios concretos en Program.cs ; esos bindings pertenecen al extension method modular. CONTRATO ESPERADO Agregar o ajustar modelos equivalentes: public sealed class RequestIndexSeed
{
    public IReadOnlyCollection<CampoIndexacionDto> CamposIndexacion { get; init; }
    public RequestTrdSeed? Trd { get; init; }
    public string? SourceModule { get; init; }
    public string? RequestId { get; init; }
}

public sealed class RequestTrdSeed
{
    public int IdArea { get; init; }
    public int IdSerie { get; init; }
    public int IdSubSerie { get; init; }
    public int IdTipoDocumento { get; init; }
    public string? NombreArea { get; init; }
    public string? NombreSerie { get; init; }
    public string? NombreSubSerie { get; init; }
    public string? NombreTipoDocumento { get; init; }
} Si ya existen clases equivalentes, reutilizarlas y no duplicarlas. OWNERSHIP DE CAMPOS Frontend-owned para RADICACION: IdTipoDocumento
NombreTipoDocumento
ID_TIPODOCUMENTO
TIPODOCUMENTO Provider-owned condicional: IdArea
IdSerie
IdSubSerie
NombreArea
NombreSerie
NombreSubSerie
ID_AREA
ID_SERIE
ID_SUB_SERIE
NOMBREAREA
NOMBRESERIE
NOMBRESUBSERIE Regla: El contrato debe permitir transportar ambos grupos sin resolver todavia la precedencia.
La precedencia se implementa en prompts posteriores. RUNTIME VALIDATION OBLIGATORIA Validar: request null; seed null; CamposIndexacion null; Trd null cuando la politica RADICACION lo exija; IdTipoDocumento <= 0 cuando sea obligatorio para gabinete; NombreTipoDocumento vacio cuando sea obligatorio para gabinete; strings con espacios solamente; nombres duplicados entre CamposIndexacion y Trd ; SourceModule inconsistente. Errores: usar Error Catalog existente si existe.
si no existe codigo especifico, documentar necesidad antes de crear uno nuevo. OBSERVABILIDAD Logs Information: seed construido; TRD recibido; cantidad de campos seed. Logs Warning: TRD ausente pero permitido; campos frontend-owned incompletos. Campos minimos: requestId
usuarioId
sourceModule
hasTrdSeed
camposIndexacionCount
idTipoDocumento
nombreTipoDocumentoPresent
fase/stage
durationMs
errorCode
metaStatus Prohibido registrar: tokens
passwords
connection strings
contenido documental
SQL sensible PRUEBAS OBLIGATORIAS Construye seed con CamposIndexacion . Construye seed con Trd . Conserva IdTipoDocumento y NombreTipoDocumento . Permite area/serie/subserie vacios para ser completados por provider. Falla controlado si TRD obligatorio no viene. No cambia comportamiento cuando no hay provider. Controller y endpoints permanecen intactos. Pruebas tecnicas obligatorias: build
unit
focal
mapping si toca DTO/Model
contract si cambia API/JSON
DI si toca composicion
repository si toca persistencia E2E: Tools/e2e-agent/ No ejecutar E2E si el cambio se limita al contrato interno sin endpoint nuevo ni flujo funcional end-to-end. Si se toca API, StorageEngineV2 funcional, frontend o flujo completo, ejecutar E2E o documentar justificacion formal. DOCUMENTACION TECNICA OBLIGATORIA Crear: Docs/Architecture/Almacenamiento/CabinetIndexProviders/Tickets/SCRUMCORE-[ID]/
Docs/GestorDocumental/AlmacenamientoDocumental/Core/SCRUMCORE-[ID]-contrato-radicacion-seed-trd/ Con: 01-Resumen.md
02-Cambios-Tecnicos.md
01-Arquitectura.md
02-Contrato-Seed-Trd.md
03-Diagrama-Secuencia.md
04-Diagrama-Clases.md
04-Contratos.md
05-Pruebas.md
06-Observabilidad.md
06-Changelog.md Si toca API o contrato HTTP, agregar: 02-Modelo-De-Requerimientos.md
05-Contratos-Api.md
06-Documento-Tecnico-Frontend.md
Diagramas/01-Casos-De-Uso.md
Diagramas/02-Secuencia.md
Diagramas/03-Estados.md
Diagramas/04-Clases.md Los diagramas deben incluir Mermaid o representacion grafica renderizable. Documentar funciones, parametros, retorno y errores para toda funcion nueva o modificada relevante. Actualizar si aplica: Docs/Architecture/Almacenamiento/CabinetIndexProviders/Architecture/02-Arquitectura.md
Docs/Architecture/Almacenamiento/CabinetIndexProviders/Architecture/04-Diagrama-Clases.md
Docs/Architecture/Almacenamiento/CabinetIndexProviders/Architecture/05-Diagramas-Secuencia.md CRITERIOS DE ACEPTACION Seed TRD modelado. Campos frontend-owned identificables. Campos provider-owned condicionales identificables. StorageContext o equivalente puede transportar el seed. Flujo actual sin provider no cambia. Tests verdes. Documentacion creada. ENTREGABLE FINAL Entregar: archivos modificados por repo; matriz DTO/Model/Service afectada; contratos internos agregados o ajustados; validaciones runtime implementadas; pruebas ejecutadas con comando y resultado; documentacion tecnica creada o actualizada; confirmacion de endpoints intactos; confirmacion de SQL/persistencia intacta; riesgos residuales; justificacion si no se ejecuta E2E. INSTRUCCION FINAL Implementar el contrato de seed RADICACION y TRD como insumo pre-transaccion para Cabinet Index Providers, dejando claro que IdTipoDocumento y NombreTipoDocumento pertenecen al frontend y que area/serie/subserie quedan disponibles para resolucion posterior por provider.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-278-implementacion-contrato-proveedor-radica.

## PR Composition Strategy

Strategy: pending

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Final integration PR: pending

Full reconstruct policy: pending

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | pending | pending | pending | pending | pending |