## Context

- Jira issue key: SCRUM-318
- Jira summary: ACTUALIZA-API-PENDIENTES-RADICACION
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-318

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

PROMPT ARQUITECTONICO - Backend Radicacion Core Fase BE-01 - Completar consultas existentes para pendientes de radicacion ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ ROL ESPERADO ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Actua como Arquitecto Backend .NET senior especializado en: migracion legacy VB/WebForms hacia API .NET moderna; arquitectura por capas Controller -> Service -> Repository; DapperCrudEngine y QueryOptions; proyecciones read-only con alias explicitos; contratos AppResponses<T> ; DynamicUiTable; claims de usuario ( defaulalias , usuarioid ); consultas parametrizadas; trazabilidad funcional de radicacion; compatibilidad con frontend React; modernizacion incremental sin romper endpoints legacy-modernizados ya consumidos. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ OBJETIVO ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Completar la API de consulta ya existente para el flujo de pendientes de radicacion: reutilizar y ampliar el listado moderno de pendientes que ya existe en el repo; habilitar consumo del listado desde AppTable con paginacion, busqueda simple y ordenamiento server-side basico sin crear un endpoint paralelo; entregar Pagination.Total dentro del DynamicUiTableDto para que el frontend conozca el total de pendientes cuando carga la tabla. Esta fase NO debe cambiar estados. Solo debe consultar pendientes y entregar un contrato de tabla suficiente para que frontend muestre el modal y capture la accion de asignacion. La implementacion debe ser quirurgica: tocar solo las piezas necesarias, preservar compatibilidad del endpoint existente y no introducir un listado paralelo si el endpoint actual puede ampliarse. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ RESTRICCIONES CRITICAS ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Estas restricciones son obligatorias y bloqueantes: no concatenar SQL bajo ningun escenario; SQL concatenado: prohibido; no interpolar valores de usuario, claims, ids, alias ni filtros dentro de SQL; los ejemplos SQL de este prompt son especificaciones funcionales de proyeccion, no autorizan construir strings concatenados; todo valor dinamico debe viajar por QueryOptions.Filters , parametros del engine o mecanismo parametrizado equivalente; no consumir .asmx , Session legacy ni WebForms; no crear un segundo endpoint para listar pendientes si el endpoint actual puede ampliarse; no cambiar estados de radicacion en esta fase; no invertir la semantica estado = 1 pendiente y estado = 0 activo; no registrar tokens, passwords, connection strings, contenido documental ni SQL sensible en logs; no exponer excepciones crudas al frontend; no retornar datos en null para campos obligatorios del contrato nuevo; no modificar modelos de escritura si una proyeccion read-only resuelve el requerimiento con menor riesgo; no agregar dependencias nuevas sin justificar compatibilidad. Controller boundary: los controllers no deben ejecutar SQL; los controllers no deben acceder directo a repositories; los controllers deben validar claims, construir contexto minimo y delegar a service/use case; todo endpoint nuevo debe declarar [ApiController] ; todo endpoint nuevo debe declarar [Authorize] ; todo endpoint nuevo debe documentarse para Swagger/OpenAPI con XML comments y ProducesResponseType . Patron de errores obligatorio para API critica: usar ErrorCatalog cuando exista en el dominio; usar ErrorDescriptor cuando exista en el dominio; usar ErrorResponseFactory cuando exista en el dominio; exigir Sanitizacion de errores antes de retornar respuesta publica; si el modulo aun no tiene esos helpers, crear/adaptar un patron equivalente sin romper contratos existentes; sanitizar errores antes de retornarlos; errores y metadata deben incluir requestId ; errores y metadata deben incluir Code ; errores y metadata deben incluir UserMessage ; los errores tecnicos internos deben quedar en logs sanitizados, no en el contrato publico. Observabilidad minima: registrar requestId ; registrar durationMs ; registrar errorCode ; registrar metaStatus ; registrar nombre de operacion; registrar conteo de filas cuando aplique; no registrar JWT, Authorization , password, connection strings, contenido documental ni SQL sensible. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ RUTAS CANONICAS ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Rutas fisicas canonicas esperadas: DocuArchi.Api/Controllers/<Dominio>/<Componente>/
MiApp.DTOs/DTOs/<Dominio>/<Componente>/
MiApp.Models/Models/<Dominio>/<Componente>/
MiApp.Services/Service/<Dominio>/<Componente>/
MiApp.Repository/Repositorio/<Dominio>/<Componente>/
DocuArchi.Api\Controllers\Radicacion\Tramite\TramiteController.cs
DocuArchi.Api\Controllers\Radicacion\Tramite\RadicacionPendientesController.cs
MiApp.Services\Service\Radicacion\Tramite\ListaRadicadosPendientesService.cs
MiApp.Services\Service\Radicacion\Tramite\RadicacionPendientesConsultaService.cs
MiApp.Repository\Repositorio\Radicador\Tramite\ListaRadicadosPendientesRepository.cs
MiApp.Repository\Repositorio\Radicador\Tramite\RadicacionPendientesConsultaRepository.cs
MiApp.DTOs\DTOs\Radicacion\Tramite\ListaRadicadosPendientesDto.cs
MiApp.DTOs\DTOs\Radicacion\Tramite\RadicacionPendientesConsultaDtos.cs
MiApp.Models\Models\Radicacion\Tramite\ListaRadicadosPendientesRow.cs Rutas API canonicas: GET /api/tramite/tramites/apListaRadicadosPendientes
POST /api/tramite/tramites/apListaRadicadosPendientes DI canonico: DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs
DocuArchi.Api\Infrastructure\DependencyInjection\ Regla DI: preferir extension method modular, por ejemplo AddRadicacionPendientes(...) o extender el modulo de DI de Radicacion si ya existe; Program.cs debe quedar limitado a llamada de alto nivel del tipo builder.Services.Add<Modulo>(builder.Configuration) ; evitar seguir creciendo Program.cs con registros individuales salvo que la convencion actual no tenga alternativa y quede documentado. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ DOCUMENTACION TECNICA OBLIGATORIA ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Crear o actualizar documentacion tecnica en: Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/
Docs\Architecture\Radicacion\Core\BE-01-pendientes-radicacion-consultas\ Archivos obligatorios: 01-Resumen.md
02-Cambios-Tecnicos.md
03-Funciones.md
05-Contratos-Api.md
05-Pruebas.md
06-Documento-Tecnico-Frontend.md
Diagramas/01-Casos-De-Uso.md
Diagramas/02-Secuencia.md
Diagramas/03-Estados.md
Diagramas/04-Clases.md La documentacion debe: ubicar y actualizar documentacion existente relacionada si ya existe; si no se encuentra documentacion previa, dejarlo indicado en 01-Resumen.md ; documentar funciones, parametros, retorno y errores; documentar contrato API completo; documentar payload de DynamicUiTableDto ; documentar compatibilidad AppTable para FE-05; documentar decision de usar DynamicUiTableQueryRequestDto para POST server-side basico; documentar que el total del listado se entrega en DynamicUiTableDto.Pagination.Total ; documentar pruebas ejecutadas y evidencia; documentar impacto frontend. cada archivo en Diagramas/ debe contener Mermaid o representacion renderizable. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ CONTEXTO OBLIGATORIO ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Prompt funcional origen: docs/Architecture/RadicacionSimplificadaMigration/PROMPT-FE-04-Pendientes-Radicacion-Gestion-Documental.md Controllers modernos: D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api\Controllers\
D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api\Controllers\Radicacion\Tramite\TramiteController.cs Services modernos: D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services\Service\Radicacion\Tramite\ListaRadicadosPendientesService.cs
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services\Service\Mapping\Radicacion\Tramite\ListaRadicadosPendientesMapping.cs Repositories modernos: D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Repository\Repositorio\Radicador\Tramite\ListaRadicadosPendientesRepository.cs
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Repository\Repositorio\Radicador\PlantillaRadicado\RaRadEstadosModuloRadicacionR.cs DTO moderno: D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.DTOs\DTOs\Radicacion\Tramite\ListaRadicadosPendientesDto.cs Modelos relevantes: D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Models\Models\Radicacion\Tramite\raradestadosmoduloradicacion.cs
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Models\Models\Radicacion\PlantillaRadicado\RaRadEstadosModuloRadicacion.cs Tests existentes a extender: D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\tests\TramiteDiasVencimiento.Tests\ListaRadicadosPendientesServiceTests.cs
D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\tests\TramiteDiasVencimiento.Tests\ListaRadicadosPendientesRepositoryTests.cs
D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\tests\TramiteDiasVencimiento.Tests\TramiteControllerContractTests.cs Documentacion tecnica de referencia: D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\Docs\ ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ INVENTARIO ACTUAL VALIDADO ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Ya existe en el repo: GET /api/tramite/tramites/apListaRadicadosPendientes Controller: TramiteController.ApListaRadicadosPendientes() Dependencias actuales: IClaimValidationService
IListaRadicadosPendientesService
IListaRadicadosPendientesRepository
IRemitDestInternoR
ISystemPlantillaRadicadoR
IDynamicUiTableBuilder
IMapper El endpoint actual ya: lee defaulalias desde claims; lee usuarioid desde claims; resuelve usuario radicador relacionado al usuario de gestion; resuelve plantilla de radicacion default; consulta ra_rad_estados_modulo_radicacion filtrando estado = 1 ; retorna AppResponses<DynamicUiTableDto> ; usa DynamicUiTableDto como contrato para frontend. Por tanto, esta fase NO debe crear un nuevo listado paralelo. Debe ajustar lo existente donde falte contrato para el flujo FE-04. Estado actual confirmado: Controller existe:
TramiteController.ApListaRadicadosPendientes()

Service existe:
ListaRadicadosPendientesService.SolicitaListaRadicadosPendientes(...)

Repository existe:
ListaRadicadosPendientesRepository.SolicitaListaRadicadosPendientes(...)

DTO existe:
ListaRadicadosPendientesDto

Mapping existe:
ListaRadicadosPendientesMapping.Register(...) Brechas reales del listado actual: el repository actual no selecciona id_tarea_workflow ; el repository actual no hace join con tipo_doc_entrante ; el DTO actual no expone id_tarea_workflow ; el DTO actual no expone tramite ; las columnas DynamicUiTable no incluyen tramite ; la accion asignacion-tarea solo transporta id_estado_radicado . Restriccion tecnica validada: MiApp.Models\Models\Radicacion\Tramite\raradestadosmoduloradicacion.cs no contiene actualmente: id_tarea_workflow
tipo_doc_entrante_id_Tipo_Doc_Entrante
tramite Por eso NO se debe forzar una ampliacion riesgosa del modelo si puede afectar otros usos. Para el listado ampliado debe preferirse una proyeccion read-only especifica, por ejemplo: ListaRadicadosPendientesRow o un modelo de consulta equivalente con solo las columnas necesarias. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ CONTEXTO LEGACY EXTRAIDO ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Legacy listado: Service_Solicita_radicados_pendientes_radicacion
Class_ra_rad_estados_modulo_radicacion.Solicita_radicados_pendientes_radicacion SQL funcional legacy: SELECT
  id_estado_radicado,
  rre.consecutivo_radicado AS RADICADO,
  rre.remitente AS REMITENTE,
  tde.Descripcion_Doc AS TRAMITE,
  rre.fecha_registro AS FECHA,
  rre.id_tarea_workflow AS id_tarea_wf
FROM ra_rad_estados_modulo_radicacion AS rre
LEFT OUTER JOIN tipo_doc_entrante AS tde
  ON tde.id_Tipo_Doc_Entrante = rre.tipo_doc_entrante_id_Tipo_Doc_Entrante
WHERE rre.id_usuario_radicado = @idUsuarioRadicador
  AND rre.system_plantilla_radicado_id_Plantilla = @idPlantilla
  AND rre.estado = 1
ORDER BY id_estado_radicado DESC ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ SEMANTICA DE ESTADOS ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ estado = 1
  Radicado pendiente.
  Se muestra en lista de pendientes.
  No activa Documentos.

estado = 0
  Radicado activo/asignado para gestion documental.
  Bloquea tomar otro pendiente.
  Es el unico estado que habilita Documentos. Esta semantica es obligatoria. No invertirla. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ APIS A ENTREGAR EN ESTA FASE ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ 1. Listado de pendientes existente, ampliado Endpoint: GET /api/tramite/tramites/apListaRadicadosPendientes Endpoint AppTable recomendado: POST /api/tramite/tramites/apListaRadicadosPendientes Accion requerida: reutilizar endpoint actual; mantener GET para compatibilidad con consumidores existentes; agregar POST solo para consumo AppTable cuando se requiera paginacion/busqueda/ordenamiento server-side; ampliar DTO/mapper/repository para incluir id_tarea_workflow ; incluir descripcion de tramite desde tipo_doc_entrante.Descripcion_Doc ; mantener retorno AppResponses<DynamicUiTableDto> ; mantener accion de fila asignacion-tarea ; asegurar que la accion transporte: id_estado_radicado
id_tarea_workflow
consecutivo_radicado Contrato de fila esperado: type ListaRadicadosPendientesDto = {
  id_estado_radicado: number;
  consecutivo_radicado: string;
  remitente: string;
  tramite: string;
  fecha_registro: string;
  id_tarea_workflow: number;
}; Request recomendado para POST AppTable: DynamicUiTableQueryRequestDto Campos soportados en esta fase: Page
PageSize
Search
SortField
SortDir
IncludeConfig
UseColumnConfigFromDb Decision arquitectonica: usar DynamicUiTableQueryRequestDto para evitar crear contrato nuevo antes de necesitar filtros avanzados; SearchType queda fuera de alcance de BE-01; StructuredFilters queda fuera de alcance de BE-01; no crear ListaRadicadosPendientesApiRequestDto en esta fase salvo que el repo ya lo tenga o el frontend lo exija explicitamente; si FE requiere paridad completa con gestionCorrespondencia , crear una fase posterior especifica para SearchType y filtros estructurados. Proyeccion SQL requerida: rre.id_estado_radicado AS id_estado_radicado,
rre.consecutivo_radicado AS consecutivo_radicado,
rre.remitente AS remitente,
COALESCE(tde.Descripcion_Doc, '') AS tramite,
rre.fecha_registro AS fecha_registro,
rre.id_tarea_workflow AS id_tarea_workflow Join requerido: LEFT JOIN tipo_doc_entrante AS tde
  ON tde.id_Tipo_Doc_Entrante = rre.tipo_doc_entrante_id_Tipo_Doc_Entrante Regla de implementacion: usar QueryOptions ; si Columns no soporta alias/join de forma segura para el mapper, usar RawSelect o la convencion equivalente ya existente en DapperCrudEngine ; no usar SELECT * ; SQL con valores dinamicos: siempre parametrizado; usar filtros parametrizados en QueryOptions.Filters ; preservar OrderByFields por rre.id_estado_radicado DESC . si se implementa POST , aplicar Limit / Offset o mecanismo equivalente de QueryOptions ; si se implementa POST , calcular Total real del filtro, no usar solo dto.Count cuando exista paginacion server-side. Columnas DynamicUiTable requeridas: id_estado_radicado     hidden
id_tarea_workflow      hidden
consecutivo_radicado   visible
remitente              visible
tramite                visible
fecha_registro         visible Compatibilidad AppTable : DynamicUiTableDto.Rows[].Values debe incluir id_estado_radicado , id_tarea_workflow , consecutivo_radicado , remitente , tramite , fecha_registro ; DynamicUiTableDto.Columns debe exponer Field / DataIndex normalizados por DynamicUiTableBuilder ; Pagination.Page , Pagination.PageSize y Pagination.Total deben reflejar el request efectivo; Sorting.SortField y Sorting.SortDir deben reflejar el ordenamiento efectivo; la accion asignacion-tarea debe llegar en CellActions o RowActions segun patron actual, sin ejecutar mutacion en el listado. Payload de accion requerido: PayloadFields = new Dictionary<string, string>
{
    ["id_estado_radicado"] = "id_estado_radicado",
    ["id_tarea_workflow"] = "id_tarea_workflow",
    ["consecutivo_radicado"] = "consecutivo_radicado"
} 2. Total del listado Cuando el frontend carga el listado de pendientes, la misma respuesta DynamicUiTableDto debe entregar el total de registros filtrados en: Pagination.Total Regla: si se consume GET , Pagination.Total puede equivaler al total de filas retornadas por compatibilidad; si se consume POST con paginacion server-side, Pagination.Total debe venir de una consulta de conteo real con los mismos filtros funcionales; no cargar filas completas solo para contar cuando el POST use paginacion server-side; el endpoint liviano GET /api/radicacion/pendientes/contador queda fuera de alcance de BE-01 y se gobierna por PROMPT-03-BE-CONTADOR-PENDIENTES.md . ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ UBICACION ESPERADA ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Controller: DocuArchi.Api\Controllers\Radicacion\Tramite\RadicacionPendientesController.cs Tambien es valido extender TramiteController solo para apListaRadicadosPendientes , pero los nuevos endpoints deben quedar en un controller de dominio claro. Para el listado: DocuArchi.Api\Controllers\Radicacion\Tramite\TramiteController.cs Mantener GET actual y agregar POST en el mismo controller solo si se implementa DynamicUiTableQueryRequestDto para AppTable. Services: MiApp.Services\Service\Radicacion\Tramite\RadicacionPendientesConsultaService.cs Repositories: MiApp.Repository\Repositorio\Radicador\Tramite\RadicacionPendientesConsultaRepository.cs DTOs: MiApp.DTOs\DTOs\Radicacion\Tramite\RadicacionPendientesConsultaDtos.cs
MiApp.DTOs\DTOs\Radicacion\Tramite\ListaRadicadosPendientesDto.cs Proyeccion read-only recomendada: MiApp.Models\Models\Radicacion\Tramite\ListaRadicadosPendientesRow.cs Alternativa valida: MiApp.Repository\Repositorio\Radicador\Tramite\RadicacionPendientesConsultaRows.cs si el repo ya usa modelos internos de repository para proyecciones. Registro DI obligatorio mediante extension method modular: DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs
DocuArchi.Api\Infrastructure\DependencyInjection\ Relaciones DI requeridas dentro del extension method modular: IRadicacionPendientesConsultaService -> RadicacionPendientesConsultaService
IRadicacionPendientesConsultaRepository -> RadicacionPendientesConsultaRepository Program.cs solo debe invocar el extension method modular de DI con el patron builder.Services.Add<Modulo>(builder.Configuration) . Si no existe modulo de Radicacion, crearlo o extender el mas cercano respetando convenciones del repo. Si existe una convencion mas especifica en el repo, respetarla. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ REGLAS TECNICAS ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ PROHIBIDO: crear endpoint duplicado para listar pendientes si el actual puede ampliarse; SQL concatenado: prohibido; usar Session legacy; usar .asmx ; depender de parametros de usuario enviados por frontend si ya existen claims; retornar error cuando no hay pendientes; invertir semantica estado 0/1 ; romper contrato DynamicUiTableDto ; ocultar errores de claim o alias; usar SELECT * ; ampliar modelos de escritura si una proyeccion read-only resuelve el caso con menor riesgo; introducir cambios de estado en esta fase. OBLIGATORIO: usar claims defaulalias y usuarioid ; resolver usuario radicador relacionado igual que el listado actual; resolver plantilla de radicacion default igual que el listado actual; usar QueryOptions ; usar filtros parametrizados; usar alias explicitos para columnas proyectadas; retornar AppResponses<T> ; para listado POST , recibir DynamicUiTableQueryRequestDto y no aceptar ids de usuario desde el body; normalizar Page , PageSize , Search , SortField , SortDir ; aplicar allowlist de ordenamiento: id_estado_radicado , consecutivo_radicado , remitente , tramite , fecha_registro ; limitar PageSize maximo para evitar cargas completas; agregar XML comments en metodos publicos nuevos; agregar Swagger/OpenAPI con ProducesResponseType en endpoints nuevos; agregar [ApiController] y [Authorize] en controller nuevo; mantener try/catch controlado; usar errores sanitizados con requestId , Code , UserMessage y Sanitizacion ; seleccionar solo columnas necesarias; agregar/actualizar tests unitarios de service y repository; extender tests de controller para claims y contratos; si hay pruebas de integracion existentes para radicacion, extenderlas o documentar por que quedan pendientes; mantener compatibilidad de frontend React con DynamicUiTableDto . ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ PRUEBAS OBLIGATORIAS ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Pruebas focales requeridas: tests\TramiteDiasVencimiento.Tests\ListaRadicadosPendientesServiceTests.cs
tests\TramiteDiasVencimiento.Tests\ListaRadicadosPendientesRepositoryTests.cs
tests\TramiteDiasVencimiento.Tests\TramiteControllerContractTests.cs Agregar nuevos tests si se crea controller/service/repository nuevo: tests\TramiteDiasVencimiento.Tests\RadicacionPendientesControllerTests.cs
tests\TramiteDiasVencimiento.Tests\RadicacionPendientesConsultaServiceTests.cs
tests\TramiteDiasVencimiento.Tests\RadicacionPendientesConsultaRepositoryTests.cs Casos minimos: listado con pendientes; listado sin pendientes; listado incluye id_tarea_workflow ; listado incluye tramite ; accion asignacion-tarea incluye payload requerido; listado POST respeta Page ; listado POST respeta PageSize ; listado POST respeta Search simple; listado POST respeta SortField por allowlist; listado POST respeta SortDir ASC|DESC ; listado POST no acepta SearchType ni StructuredFilters como requisito de esta fase; listado retorna Pagination.Total ; listado POST calcula Pagination.Total con filtros efectivos; error claim usuarioid ; alias faltante; usuario radicador relacionado inexistente; plantilla default inexistente; errores sanitizados incluyen requestId , Code y UserMessage ; logs no contienen tokens, passwords, connection strings, contenido documental ni SQL sensible. Comandos esperados: dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~ListaRadicadosPendientes|FullyQualifiedName~RadicacionPendientes|FullyQualifiedName~TramiteControllerContract"
dotnet build DocuArchiCore.sln --configuration Debug --no-restore E2E obligatorio para esta api en Tools/e2e-agent/ . pruebas de concurrencia. revisar el contexto de pruebas reutilizar. si no tienes todos los datos solicitar las pruebas deben ser reales. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ CRITERIOS DE ACEPTACION ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ GET /api/tramite/tramites/apListaRadicadosPendientes conserva compatibilidad. POST /api/tramite/tramites/apListaRadicadosPendientes queda implementado para AppTable si se requiere server-side basico. El POST usa DynamicUiTableQueryRequestDto . SearchType queda fuera de alcance de BE-01. StructuredFilters queda fuera de alcance de BE-01. El listado agrega id_tarea_workflow . El listado agrega tramite . La columna tramite aparece en DynamicUiTableDto . La accion asignacion-tarea transporta: id_estado_radicado
id_tarea_workflow
consecutivo_radicado DynamicUiTableDto.Pagination.Total refleja el total de pendientes del listado. El contador liviano queda fuera de alcance y se implementa en PROMPT-03-BE-CONTADOR-PENDIENTES.md . No se consume legacy. SQL concatenado queda prohibido y no debe introducirse. No se invierte semantica estado = 0 / estado = 1 . No se rompe AppResponses<DynamicUiTableDto> del listado existente. Los nuevos endpoints usan AppResponses<T> tipado. Los servicios nuevos quedan registrados en DI. Tests deben cubrir: listado con pendientes; listado sin pendientes; listado incluye id_tarea_workflow ; listado incluye tramite ; accion asignacion-tarea incluye payload requerido; listado retorna Pagination.Total ; listado POST calcula Pagination.Total con filtros efectivos; error claim usuarioid ; alias faltante; usuario radicador relacionado inexistente; plantilla default inexistente. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ FUERA DE ALCANCE ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ No implementar en esta fase: GET /api/radicacion/pendientes/estado-activo ; GET /api/radicacion/pendientes/contador ; reentrada documental por tramite activo; restauracion automatica del panel Documentos ; POST /api/radicacion/pendientes/{idEstadoRadicado}/enviar-pendiente ; POST /api/radicacion/pendientes/{idEstadoRadicado}/tomar ; creacion de workflow; cambio de estado 0 -> 1 ; cambio de estado 1 -> 0 ; integracion frontend; carga documental; SearchType para listado de pendientes; StructuredFilters para listado de pendientes; contrato nuevo ListaRadicadosPendientesApiRequestDto , salvo decision explicita por necesidad frontend; refactor general de TramiteController ; migracion completa de legacy WebForms; cambios de esquema de base de datos. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ NOTAS DE COMPATIBILIDAD ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Compatibilidad obligatoria con el endpoint actual: GET /api/tramite/tramites/apListaRadicadosPendientes El frontend que ya consuma la tabla dinamica no debe perder: id_estado_radicado ; consecutivo_radicado ; remitente ; fecha_registro ; estructura DynamicUiTableDto ; accion asignacion-tarea . Los campos nuevos deben ser aditivos: tramite ; id_tarea_workflow ; payload adicional de accion. Compatibilidad AppTable: GET mantiene compatibilidad legacy-modernizada; POST debe ser aditivo y usar el mismo path; POST no reemplaza ni elimina el GET ; busqueda avanzada tipo gestionCorrespondencia queda diferida a una fase posterior. La ausencia de filas debe responder como caso funcional, no como error tecnico. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ RESULTADO ESPERADO DE LA IMPLEMENTACION ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Al finalizar, backend debe permitir al frontend: cargar pendientes de radicacion con tramite e id de tarea workflow; conocer el total de pendientes cuando carga la tabla mediante DynamicUiTableDto.Pagination.Total ; alimentar AppTable con contrato DynamicUiTableDto y server-side basico; operar sin consumir legacy .asmx ni Session. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ ENTREGABLE FINAL ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ El cierre debe entregar: resumen tecnico de archivos modificados; rutas API implementadas; contratos AppResponses<T> documentados; evidencia de tests unitarios/build; evidencia de Swagger/OpenAPI o XML comments; documentacion tecnica creada/actualizada; evidencia de Pagination.Total en el contrato de listado; referencia a BE-01C si se requiere contador liviano sin cargar tabla; decision AppTable: DynamicUiTableQueryRequestDto en BE-01 y filtros avanzados fuera de alcance; riesgos residuales; confirmacion de que no se cambio estado de radicados; confirmacion de que no se consumio legacy; confirmacion de que SQL concatenado queda prohibido y no se introdujo; confirmacion de logs sanitizados.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-318-actualiza-api-pendientes-radicacion.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Final integration PR: https://github.com/miguelurueta/DocuArchiCore/pull/416

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.DTOs | compatible_contract_extension | repo_build | none | DTO adds only additive fields |
| 2 | MiApp.Models | compatible_projection | repo_build | none | read-only row projection only |
| 3 | MiApp.Repository | compatible_repository_update | repo_build + repository tests | MiApp.Models | DapperCrudEngine + QueryOptions, no SQL value concatenation |
| 4 | MiApp.Services | compatible_service_update | repo_build + service tests | MiApp.DTOs, MiApp.Models, MiApp.Repository | DynamicUiTable contract and total validated |
| 5 | DocuArchi.Api | compatible_api_update | api build + controller contract tests | MiApp.DTOs, MiApp.Services, MiApp.Repository | GET compatible and POST additive |
| 6 | DocuArchiCore | final_integration | solution build + focal tests + E2E live | all satellites | final reconstruct/publish only after architecture review |
