## Context

- Jira issue key: SCRUM-295
- Jira summary: AGENTE-RESP-CONTEXT-HISTORY-FIX
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-295

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

Prompt 10 - Eliminar compatibilidad Core y normalizar namespaces de contexto historico ROL ESPERADO Actua como arquitecto senior .NET/C# especializado en refactorizaciones multi-repo, contratos publicos, arquitectura limpia, validacion CI/CD y migraciones incrementales sin ruptura. Debes ejecutar una limpieza tecnica definitiva: eliminar la capa temporal de compatibilidad creada para permitir merges parciales entre repositorios y dejar el dominio de contexto historico organizado en sus rutas canonicas finales. Tu responsabilidad no es solo compilar. Debes asegurar que la arquitectura final sea coherente, que no queden wrappers obsoletos, que los consumidores usen los namespaces correctos y que la documentacion tecnica existente quede actualizada con el cambio real. CONTEXTO Durante SCRUM-287 se movieron contratos, modelos, repositorios y servicios relacionados con contexto historico de respuestas hacia una estructura mas ordenada: GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico Tambien se crearon carpetas Core para separar contratos existentes de funcionalidad transversal de GestionRespuesta. Para evitar ruptura durante la validacion multi-repo, se agregaron archivos temporales CoreCompatibility.cs o equivalentes que mantienen namespaces antiguos y delegan hacia las implementaciones nuevas. Ejemplos de compatibilidad temporal: MiApp.DTOs/DTOs/GestionCorrespondencia/GestionRespuesta/DocumentoAdjuntoRespuestaRadicadoDto.Compatibility.cs
MiApp.Models/Models/GestionCorrespondencia/CoreCompatibility.cs
MiApp.Repository/Repositorio/GestionCorrespondencia/GestionRespuesta/CoreCompatibility.cs
MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/CoreCompatibility.cs Esta compatibilidad ya no debe permanecer como solucion final. El objetivo de este prompt es eliminarla de forma ordenada, actualizando todos los consumidores a las rutas definitivas. OBJETIVO Eliminar completamente la compatibilidad temporal CoreCompatibility.cs y archivos equivalentes, normalizando todos los namespaces, usings, inyecciones, registros DI, referencias y documentacion hacia las rutas finales del dominio. El resultado esperado es: Cero archivos CoreCompatibility.cs . Cero clases duplicadas solo para compatibilidad. Cero namespaces antiguos usados por consumidores activos. Cero referencias a DTOs/modelos/repositorios/servicios en ubicaciones obsoletas. Contratos de contexto historico ubicados bajo AgentContext/ContextoHistorico . Contratos base de GestionRespuesta ubicados bajo Core solo cuando correspondan al dominio base y no al contexto historico. Documentacion tecnica actualizada con rutas reales, clases, funciones, parametros, alcance y pruebas. Validacion local y GitHub Actions multi-repo en verde. Merge normal sin force, sin admin bypass y sin omitir validaciones. RESTRICCIONES CRITICAS No dejar wrappers de compatibilidad como solucion final. No crear nuevos archivos Compatibility , Legacy , Bridge , Adapter o equivalentes para esconder el problema. No duplicar modelos o DTOs para sostener namespaces antiguos. No cambiar nombres de tablas, columnas, stored procedures ni contratos SQL sin prompt especifico. No introducir Entity Framework. No mover logica de negocio a controllers. No acceder a repositories directamente desde controllers. No mezclar dominio ContextoHistorico dentro de Core . No mezclar contratos base de GestionRespuesta dentro de ContextoHistorico si no pertenecen a ese dominio. No modificar comportamiento funcional fuera del alcance de namespaces/rutas/DI/documentacion. No hacer force push. No hacer merge con checks fallidos. No usar --admin , bypass, disable checks ni merge manual que evada validacion. No borrar documentacion tecnica existente; debe actualizarse. No dejar referencias rotas en markdown, diagramas, rutas o tablas tecnicas. No omitir E2E si el cambio toca API, service, repository o DI. ESTRUCTURA AFECTADA Repositorios potencialmente afectados: DocuArchiCore
DocuArchi.Api
MiApp.DTOs
MiApp.Models
MiApp.Repository
MiApp.Services Rutas canonicas enterprise: DocuArchi.Api/Controllers/<Dominio>/<Componente>/
MiApp.DTOs/DTOs/<Dominio>/<Componente>/
MiApp.Models/Models/<Dominio>/<Componente>/
MiApp.Repository/Repositorio/<Dominio>/<Componente>/
MiApp.Services/Service/<Dominio>/<Componente>/
Docs/GestionCorrespondencia/GestionRespuesta/AgentContext/
Docs/GestionCorrespondencia/Respuestas/AgentContext/ Para este cambio: <Dominio>: GestionCorrespondencia
<Componente base>: GestionRespuesta
<Dominio agente>: GestionRespuesta/AgentContext/ContextoHistorico RUTA ESPERADA DE CONTRATOS BASE Los contratos base de GestionRespuesta que no pertenecen exclusivamente al contexto historico deben quedar en Core . DTOs base: MiApp.DTOs/DTOs/GestionCorrespondencia/GestionRespuesta/Core/ Models base: MiApp.Models/Models/GestionCorrespondencia/Core/ Repositories base: MiApp.Repository/Repositorio/GestionCorrespondencia/GestionRespuesta/Core/ Services base: MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/Core/ Ejemplos esperados: DocumentoAdjuntoRespuestaRadicadoDto
RaRespuestaRadicado
RaAnexoRespuesta
SolicitaDocumentosAdjuntosRespuestaRadicadoRepository
SolicitaEstructuraRespuestaIdTareaRepository
ServiceSolicitaDocumentosAdjuntosRespuestaRadicado
ServiceSolicitaEstructuraRespuesta Regla: si el tipo es usado por GestionRespuesta general, no debe vivir en ContextoHistorico . RUTA ESPERADA DE CONTEXTO HISTORICO Todo lo propio del agente de contexto historico debe quedar bajo AgentContext/ContextoHistorico . DTOs de contexto historico: MiApp.DTOs/DTOs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/ Models de contexto historico: MiApp.Models/Models/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/ Repositories de contexto historico: MiApp.Repository/Repositorio/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/ Services de contexto historico: MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/ Controllers de contexto historico: DocuArchi.Api/Controllers/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/ Documentacion tecnica: DocuArchiCore/Docs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/
DocuArchiCore/Docs/GestionCorrespondencia/Respuestas/AgentContext/ContextoHistorico/ Regla: si el tipo existe solo para consulta, indexacion, backfill, evidencias, read model, fuentes, documentos historicos, tool-calling o gobierno del contexto historico, debe estar en ContextoHistorico . REPOSITORIOS Y CAMBIOS ESPERADOS MiApp.DTOs Eliminar archivos de compatibilidad como: DTOs/GestionCorrespondencia/GestionRespuesta/DocumentoAdjuntoRespuestaRadicadoDto.Compatibility.cs Actualizar todos los consumidores para usar: MiApp.DTOs.DTOs.GestionCorrespondencia.GestionRespuesta.Core
MiApp.DTOs.DTOs.GestionCorrespondencia.GestionRespuesta.AgentContext.ContextoHistorico No debe quedar uso activo de: MiApp.DTOs.DTOs.GestionCorrespondencia.GestionRespuesta.DocumentoAdjuntoRespuestaRadicadoDto cuando el contrato real este en Core . MiApp.Models Eliminar archivos de compatibilidad como: Models/GestionCorrespondencia/CoreCompatibility.cs Actualizar todos los consumidores para usar: MiApp.Models.Models.GestionCorrespondencia.Core
MiApp.Models.Models.GestionCorrespondencia.GestionRespuesta.AgentContext.ContextoHistorico No debe quedar uso activo del namespace raiz: MiApp.Models.Models.GestionCorrespondencia para tipos que ya viven en Core o ContextoHistorico . MiApp.Repository Eliminar: Repositorio/GestionCorrespondencia/GestionRespuesta/CoreCompatibility.cs Actualizar interfaces, implementaciones y consumidores hacia: MiApp.Repository.Repositorio.GestionCorrespondencia.GestionRespuesta.Core
MiApp.Repository.Repositorio.GestionCorrespondencia.GestionRespuesta.AgentContext.ContextoHistorico Validar que los repositories usen: IDapperCrudEngine
DapperCrudEngine
QueryOptions y que todas las consultas sigan parametrizadas. MiApp.Services Eliminar: Service/GestionCorrespondencia/GestionRespuesta/CoreCompatibility.cs Actualizar services, interfaces, constructores y consumidores hacia: MiApp.Services.Service.GestionCorrespondencia.GestionRespuesta.Core
MiApp.Services.Service.GestionCorrespondencia.GestionRespuesta.AgentContext.ContextoHistorico Actualizar inyecciones de repository hacia las interfaces finales. No mantener interfaces duplicadas en namespace antiguo. DocuArchi.Api Actualizar: controllers; registros DI; programacion de dependencias; Swagger/OpenAPI si referencia tipos por namespace; pruebas o fixtures que usen contratos antiguos. Los controllers de contexto historico deben usar service/use case final. No deben usar repositories directamente. FLUJO OFICIAL Ejecuta el cambio en este orden: Inventariar compatibilidad temporal. Buscar CoreCompatibility.cs . Buscar Compatibility.cs . Buscar namespaces antiguos. Buscar [Obsolete] agregado por compatibilidad temporal. Identificar consumidores. rg "MiApp.DTOs.DTOs.GestionCorrespondencia.GestionRespuesta" rg "MiApp.Models.Models.GestionCorrespondencia" rg "MiApp.Repository.Repositorio.GestionCorrespondencia.GestionRespuesta" rg "MiApp.Services.Service.GestionCorrespondencia.GestionRespuesta" Separar referencias base Core de referencias de ContextoHistorico . Actualizar contratos base. Cambiar usings hacia Core . Cambiar referencias directas de tipo hacia namespace final. Ajustar DI si aplica. Actualizar dominio contexto historico. Cambiar usings hacia AgentContext.ContextoHistorico . Validar rutas fisicas y namespace. Validar que no dependa de compatibilidad temporal. Eliminar compatibilidad. Borrar CoreCompatibility.cs . Borrar *.Compatibility.cs . Borrar duplicados temporales. Borrar aliases o wrappers que solo existan por transicion. Compilar por repo. DTOs. Models. Repository. Services. API. Solution completa. Ejecutar validaciones OpenSpec y OPSXJ. Actualizar documentacion tecnica. Publicar PRs por repo. Mergear en orden de dependencias, con checks verdes: MiApp.DTOs MiApp.Models MiApp.Repository MiApp.Services DocuArchi.Api DocuArchiCore OBSERVABILIDAD OBLIGATORIA El cambio debe dejar evidencia observable de que la compatibilidad fue retirada: Reportar en documentacion tecnica la lista de archivos eliminados. Reportar namespaces antiguos eliminados. Reportar namespaces finales por repo. Registrar comandos de busqueda usados para confirmar que no quedan referencias antiguas. Registrar resultados de build local. Registrar resultados de GitHub Actions multi-repo. Registrar estado final de opsxj:orchestrate:status . Si se toca API o DI, validar que logs, errores y tracing existentes no pierdan: requestId ; usuario; dependencia invocada; codigo funcional de error; tiempo de ejecucion; resultado de operacion; sanitizacion de datos sensibles. No agregar logs con contenido documental, SQL sensible, tokens, passwords, connection strings, paths fisicos o URLs temporales. PRUEBAS OBLIGATORIAS Ejecutar como minimo: dotnet build D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.DTOs\MiApp.DTOs.csproj
dotnet build D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Models\MiApp.Models.csproj
dotnet build D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Repository\MiApp.Repository.csproj
dotnet build D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services\MiApp.Services.csproj
dotnet build D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api\DocuArchi.Api.csproj
dotnet build D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\DocuArchiCore.sln --configuration Release Ejecutar busquedas obligatorias: rg -n "CoreCompatibility|Compatibility.cs|\\.Compatibility" D:\imagenesda\GestorDocumental\DocuArchiCore
rg -n "Obsolete\\(" D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.DTOs D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Models D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Repository D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services
rg -n "MiApp.DTOs.DTOs.GestionCorrespondencia.GestionRespuesta;" D:\imagenesda\GestorDocumental\DocuArchiCore
rg -n "MiApp.Models.Models.GestionCorrespondencia;" D:\imagenesda\GestorDocumental\DocuArchiCore
rg -n "MiApp.Repository.Repositorio.GestionCorrespondencia.GestionRespuesta;" D:\imagenesda\GestorDocumental\DocuArchiCore
rg -n "MiApp.Services.Service.GestionCorrespondencia.GestionRespuesta;" D:\imagenesda\GestorDocumental\DocuArchiCore La busqueda puede retornar documentacion historica solo si esta documentacion explica la migracion. No debe retornar codigo activo apuntando a namespaces antiguos. Ejecutar validacion OpenSpec: openspec.cmd validate scrum-287-agente-resp-context-history-contrato --strict Ejecutar estado OPSXJ: npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:status -- SCRUM-287 -NonInteractive E2E OBLIGATORIO Si el cambio toca controller, API, service, repository, DI o contratos consumidos por endpoint, ejecutar E2E. E2E minimo: API de contexto historico tool-calling. API administrativa de indexacion si existe en el estado actual del repo. Validacion de Swagger/OpenAPI. Validacion de que los endpoints resuelven dependencias DI sin excepcion. Comandos esperados, ajustando URLs segun ambiente local: dotnet run --project D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api\DocuArchi.Api.csproj --urls http://localhost:5022 Validar: GET http://localhost:5022/swagger/v1/swagger.json
POST http://localhost:5022/api/GestionCorrespondencia/respuestas/contexto-historico Si no se puede ejecutar E2E por dependencia externa, registrar: causa exacta; comando ejecutado; error recibido; alternativa de validacion usada; riesgo residual. DOCUMENTACION TECNICA OBLIGATORIA Actualizar la documentacion tecnica existente cada vez que se toque codigo documentado. Documentos minimos a revisar y actualizar: D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\Docs\GestionCorrespondencia\GestionRespuesta\AgentContext\ContextoHistorico\SCRUM-287-agente-resp-context-history-contrato\03-Cambios-Tecnicos.md
D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\Docs\GestionCorrespondencia\GestionRespuesta\AgentContext\ContextoHistorico\SCRUM-287-agente-resp-context-history-contrato\06-Documento-Tecnico-Frontend.md Tambien revisar cualquier documento que mencione: CoreCompatibility.cs
Compatibility.cs
namespace antiguo
GestionRespuesta/Core
GestionRespuesta/AgentContext/ContextoHistorico La documentacion tecnica debe incluir obligatoriamente: resumen ejecutivo del cambio; problema arquitectonico resuelto; alcance exacto por repo; tabla de archivos eliminados; tabla de archivos modificados; tabla de namespaces antiguos y namespaces finales; descripcion de funciones, clases, interfaces y parametros afectados; ubicacion dentro del repo; impacto en DI; impacto en API; impacto en repository; impacto en services; impacto en DTOs; impacto en models; comandos de validacion ejecutados; resultado de pruebas; resultado E2E; riesgos residuales; decisiones de arquitectura; evidencia de que no quedan wrappers de compatibilidad. Tabla minima requerida: | Repo | Archivo | Tipo de cambio | Namespace anterior | Namespace final | Consumidores actualizados | Validacion |
|---|---|---|---|---|---|---|
| MiApp.DTOs | ... | Eliminado/Modificado | ... | ... | ... | Build PASS | CRITERIOS DE ACEPTACION El cambio solo se considera terminado cuando: No existe ningun CoreCompatibility.cs . No existe ningun *.Compatibility.cs creado para esta transicion. No hay clases duplicadas por compatibilidad temporal. No hay [Obsolete] asociado a wrappers de esta migracion. Todos los consumidores usan namespaces finales. Los proyectos compilan individualmente. La solution compila en Release. OpenSpec valida en modo strict. OPSXJ queda en estado PASS o sin bloqueos atribuibles a este cambio. GitHub Actions multi-repo pasa en cada PR. Los PRs se mergean en orden de dependencias. La documentacion tecnica existente queda actualizada. La documentacion contiene evidencia de busqueda, build, E2E y CI. SALIDA ESPERADA DEL AGENTE El agente debe entregar: lista de repos modificados; lista de archivos eliminados; lista de archivos modificados; tabla de namespaces normalizados; comandos ejecutados y resultado; PRs creados o actualizados; orden de merge propuesto o ejecutado; estado final de validaciones; ubicacion de documentacion tecnica actualizada. No cerrar la tarea si queda algun PR pendiente, check fallido, archivo de compatibilidad o documentacion tecnica desactualizada.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-295-agente-resp-context-history-fix.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Final integration PR: https://github.com/miguelurueta/DocuArchiCore/pull/379

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.Services | cleanup | repo_build | n/a | required |
| 2 | MiApp.Repository | cleanup | repo_build | MiApp.Services main actualizado | required |
| 3 | MiApp.DTOs | cleanup | repo_build | MiApp.Repository main actualizado | required |
| 4 | MiApp.Models | cleanup | repo_build | MiApp.Repository main actualizado | required |
| 5 | DocuArchiCore | final_integration | full_reconstruct | all previous | required |

Execution note: no bridge PRs, compatibility wrappers, workflow edits or admin bypass were used. The sequence starts at `MiApp.Services` because deleting its wrapper is independent; after that `MiApp.Repository` validates against `main` without the services wrapper, and finally DTOs/Models validate after the repository wrapper has been removed from `main`.




