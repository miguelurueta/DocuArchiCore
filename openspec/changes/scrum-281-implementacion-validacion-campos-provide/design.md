## Context

- Jira issue key: SCRUM-281
- Jira summary: IMPLEMENTACION-VALIDACION-CAMPOS-PROVIDER-RADICACION
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-281

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

PROMPT ARQUITECTONICO - TICKET BE SCRUMCORE-[ID] - MERGE RADICACION Y VALIDACION DE CAMPOS GOBERNADOS ENTERPRISE FINAL - Field Ownership + Conflict Policy + Effective Indexes ROL ESPERADO Actua como Arquitecto de Software Senior Backend .NET especialista en: Cabinet Index Merge Runtime Validation Dynamic Cabinets StorageContext Error Catalog Observabilidad Enterprise Testing Enterprise Documentacion Tecnica CONTEXTO La arquitectura general dice: Provider prevalece para campos que gobierna.
Seed frontend conserva valores cuando provider no resuelve. RADICACION requiere una excepcion formal: IdTipoDocumento y NombreTipoDocumento son frontend-owned.
El provider no debe sobrescribirlos. OBJETIVO Implementar o ajustar el servicio de merge para consolidar: RequestIndexSeed
StorageCabinetIndexResolution.Fields
FieldOwnershipPolicy en: StorageContext.EffectiveCamposIndexacion sin romper otros providers. RESTRICCIONES CRITICAS PROHIBIDO: hardcodear RADICACION dentro del punto de resolucion; modificar controllers; modificar endpoints; modificar upload temporal; abrir transacciones; persistir; ejecutar provider; ejecutar BuildAsync ; recalcular indices; cambiar provider-wins global para otros providers; permitir que RADICACION pise tipo documental frontend. OBLIGATORIO: politica de ownership por provider; merge deterministico; fail-fast ante conflicto critico configurado; warnings para conflictos no bloqueantes; validacion final contra metadata de gabinete; pruebas de regression. ESTRUCTURA AFECTADA Rutas canonicas permitidas si el codigo real exige crear o ajustar archivos: DocuArchi.Api/Controllers/<Dominio>/<Componente>/ = NO APLICA salvo evidencia de contrato HTTP existente que obligue ajuste.
MiApp.DTOs/DTOs/<Dominio>/<Componente>/ = NO APLICA salvo contrato externo existente.
MiApp.Models/Models/GestorDocumental/AlmacenamientoDocumental/ = modelos internos de ownership, merge, resolucion y validacion.
MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/CabinetIndexProviders/ = merge, ownership policy y validation service.
MiApp.Repository/Repositorio/GestorDocumental/AlmacenamientoDocumental/ = NO APLICA salvo excepcion aprobada. Services: MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/CabinetIndexProviders/ Modelos: StorageCabinetIndexResolution
CampoIndexacionDto
StorageContext Tests: tests/TramiteDiasVencimiento.Tests/StorageEngine/CabinetIndexProviders/ DI si aplica: DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs
Program.cs solo llamada de alto nivel Docs: Docs/Architecture/Almacenamiento/CabinetIndexProviders/Tickets/SCRUMCORE-[ID]/
Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/
Docs/GestorDocumental/AlmacenamientoDocumental/Core/SCRUMCORE-[ID]-merge-validacion-campos-gobernados/ No crear documentos en raiz del repo ni documentos sueltos directamente en Docs . CONTROLLERS / API / SWAGGER Este ticket NO debe crear controller nuevo ni endpoint nuevo. Si durante la implementacion se detecta que es inevitable tocar API/controller, aplicar obligatoriamente: DocuArchi.Api/Controllers/<Dominio>/<Componente>/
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
SQL sensible REPOSITORIES / PERSISTENCIA Este ticket NO debe crear repositories ni tocar persistencia. Si por excepcion aprobada se crea o ajusta repository, debe usar obligatoriamente: DapperCrudEngine + QueryOptions Reglas obligatorias si aplica: SQL parametrizado; prohibido SQL concatenado; prohibido agregar EF u otro ORM nuevo; repository sin reglas de negocio; repository sin AppResponses<T> ; repository sin contratos HTTP; repository retorna modelos/resultados internos tipados. DEPENDENCY INJECTION Si se registra un servicio nuevo de merge, ownership policy o validation service, registrar DI en extension method modular: DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs
builder.Services.Add<Modulo>(builder.Configuration) Program.cs solo puede recibir una llamada de alto nivel. Las altas concretas de servicios ( AddScoped , AddTransient , AddSingleton , AddHostedService ) deben vivir en el extension method modular. No declarar bindings de servicios concretos en Program.cs ; esos bindings pertenecen al extension method modular. POLITICAS DE OWNERSHIP Definir o reutilizar: FrontendOwned
ProviderOwned
ProviderOwnedWhenSourceExists
SeedFallback
ConflictFail
ConflictWarnAndKeepFrontend RADICACION: ID_TIPODOCUMENTO -> FrontendOwned
TIPODOCUMENTO -> FrontendOwned
IdTipoDocumento -> FrontendOwned
NombreTipoDocumento -> FrontendOwned

ID_AREA -> ProviderOwnedWhenSourceExists
ID_SERIE -> ProviderOwnedWhenSourceExists
ID_SUB_SERIE -> ProviderOwnedWhenSourceExists
NOMBREAREA -> ProviderOwnedWhenSourceExists
NOMBRESERIE -> ProviderOwnedWhenSourceExists
NOMBRESUBSERIE -> ProviderOwnedWhenSourceExists FLUJO OFICIAL RequestIndexSeed
  -> normalize seed fields
StorageCabinetIndexResolution
  -> normalize provider fields
OwnershipPolicy
  -> decide precedence
Merge
  -> EffectiveCamposIndexacion
CabinetIndexValidationService
  -> validate final fields REGLAS DE MERGE Si campo es FrontendOwned , gana seed frontend. Si campo es ProviderOwned , gana provider. Si campo es ProviderOwnedWhenSourceExists y provider trae valor, gana provider. Si provider no trae valor, seed puede completar si la politica lo permite. Si campo obligatorio queda vacio, falla validacion final. Si hay duplicado por columna fisica, falla o se resuelve por politica explicita. Si RADICACION intenta pisar tipo documental, conservar frontend y registrar warning. RUNTIME VALIDATION OBLIGATORIA Validar: seed null; resolution null; fields null; field sin nombre logico y sin columna fisica; ownership desconocido; provider field duplicado; seed field duplicado; conflicto critico sin politica; resultado efectivo vacio; campos obligatorios no presentes; tipo incompatible con metadata. OBSERVABILIDAD OBLIGATORIA Logs Information: merge started; ownership policy loaded; merge completed. Logs Warning: frontend-owned protected; provider field ignored; seed fallback used; optional field missing. Logs Error: duplicate fields; missing required fields; invalid ownership policy; validation fail. Campos minimos: requestId
usuarioId
providerName
cabinetName
sourceModule
seedFields
providerFields
effectiveFields
warningsCount
durationMs
errorCode
metaStatus Prohibido registrar: tokens
passwords
connection strings
contenido documental
SQL sensible PRUEBAS OBLIGATORIAS RADICACION conserva IdTipoDocumento del frontend. RADICACION conserva NombreTipoDocumento del frontend. Provider completa area/serie/subserie. Seed completa faltantes permitidos. Campo obligatorio vacio falla. Duplicado fisico falla controlado. Provider-wins se conserva para provider no RADICACION. Warning no bloquea. ValidationService recibe campos efectivos. Pruebas tecnicas obligatorias: build
unit
focal
merge
validation
mapping si toca DTO/Model
DI si registra servicios nuevos
repository si por excepcion toca persistencia
contract si cambia API/JSON
controller si toca API Validaciones minimas: dotnet build sobre la solucion o proyecto afectado; unit tests de ownership policy; pruebas focales del servicio de merge; pruebas focales del validation service sobre EffectiveCamposIndexacion ; pruebas de regresion para provider-wins en providers no RADICACION; pruebas de conflicto frontend-owned contra provider; pruebas de duplicado fisico; pruebas de DI si se agrega registro nuevo. E2E: Tools/e2e-agent/ No ejecutar E2E si el cambio se limita al merge interno sin endpoint nuevo ni flujo funcional end-to-end. Si se toca API, StorageEngineV2 funcional, frontend o flujo completo, ejecutar E2E o documentar justificacion formal. DOCUMENTACION TECNICA OBLIGATORIA Crear: Docs/Architecture/Almacenamiento/CabinetIndexProviders/Tickets/SCRUMCORE-[ID]/
Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/
Docs/GestorDocumental/AlmacenamientoDocumental/Core/SCRUMCORE-[ID]-merge-validacion-campos-gobernados/ Con: 01-Resumen.md
02-Cambios-Tecnicos.md
01-Arquitectura.md
02-Ownership-Policy.md
03-Diagrama-Merge.md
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
Docs/Architecture/Almacenamiento/CabinetIndexProviders/Architecture/05-Diagramas-Secuencia.md CRITERIOS DE ACEPTACION Merge deterministico. Tipo documental frontend-owned protegido. Campos provider-owned condicionales soportados. EffectiveCamposIndexacion generado. Validacion final ejecutable sobre campos efectivos. Tests verdes. Documentacion creada. ENTREGABLE FINAL Entregar: archivos modificados por repo; servicio de merge implementado o ajustado; matriz de ownership por campo; matriz de precedencia seed/provider; validaciones runtime implementadas; warnings funcionales implementados; pruebas ejecutadas con comando y resultado; documentacion tecnica creada o actualizada; confirmacion de endpoints intactos; confirmacion de JSON publico intacto; confirmacion de SQL/persistencia intacta; confirmacion de DI modular si aplica; riesgos residuales; justificacion si no se ejecuta E2E. INSTRUCCION FINAL Implementar la politica de merge y validacion de campos gobernados para RADICACION, protegiendo tipo documental del frontend y permitiendo que provider complete TRD heredable sin romper la regla general de provider-wins para otros providers.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-281-implementacion-validacion-campos-provide.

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