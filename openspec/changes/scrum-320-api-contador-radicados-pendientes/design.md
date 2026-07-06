## Context

- Jira issue key: SCRUM-320
- Jira summary: API-CONTADOR-RADICADOS-PENDIENTES
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-320

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

PROMPT ARQUITECTONICO - Backend Radicacion Core Fase BE-01C - Contador liviano de radicados pendientes ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ ROL ESPERADO ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Actua como Arquitecto Backend .NET senior especializado en: migracion legacy VB/WebForms hacia API .NET moderna; arquitectura por capas Controller -> Service -> Repository; DapperCrudEngine y QueryOptions; consultas read-only parametrizadas; contratos AppResponses<T> ; claims de usuario ( defaulalias , usuarioid ); observabilidad, trazabilidad y errores funcionales; compatibilidad incremental con frontend React; diseno de endpoints livianos para badges/contadores. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ OBJETIVO ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Crear una API liviana para consultar el numero de radicados pendientes del usuario actual: GET /api/radicacion/pendientes/contador Esta API existe para que el frontend pueda pintar un badge o indicador sin cargar el listado completo DynamicUiTableDto . Relacion con BE-01: PROMPT-01-BE-LISTADO-PENDIENTES-APPTABLE.md gobierna el listado y debe entregar DynamicUiTableDto.Pagination.Total cuando la tabla se carga; este prompt BE-01C gobierna un contador independiente para pantallas que solo necesitan el total; no duplicar la logica de listado ni retornar filas. Esta fase NO debe cambiar estados. Solo debe contar registros estado = 1 . ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ RESTRICCIONES CRITICAS ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Estas restricciones son obligatorias y bloqueantes: no consumir .asmx , Session legacy ni WebForms; no cambiar estados de radicacion; no crear workflow; no consultar documentos ni cargar soporte documental; no cargar filas completas para contar; no invertir la semantica estado = 1 pendiente y estado = 0 activo; no aceptar usuarioid , alias, plantilla ni radicador desde query/body; SQL concatenado: prohibido; SQL con valores dinamicos: siempre parametrizado; no interpolar valores de usuario, claims, ids, alias ni filtros dentro de SQL; todo valor dinamico debe viajar por QueryOptions.Filters , parametros del engine o mecanismo parametrizado equivalente; no registrar tokens, passwords, connection strings, contenido documental ni SQL sensible en logs; no exponer excepciones crudas al frontend. Controller boundary: los controllers no deben ejecutar SQL; los controllers no deben acceder directo a repositories; los controllers deben validar claims, construir contexto minimo y delegar a service/use case; todo endpoint nuevo debe declarar [ApiController] ; todo endpoint nuevo debe declarar [Authorize] ; todo endpoint nuevo debe documentarse para Swagger/OpenAPI con XML comments y ProducesResponseType . Patron de errores obligatorio para API critica: usar ErrorCatalog cuando exista en el dominio; usar ErrorDescriptor cuando exista en el dominio; usar ErrorResponseFactory cuando exista en el dominio; exigir Sanitizacion de errores antes de retornar respuesta publica; si el modulo aun no tiene esos helpers, crear/adaptar un patron equivalente sin romper contratos existentes; sanitizar errores antes de retornarlos; errores y metadata deben incluir requestId ; errores y metadata deben incluir Code ; errores y metadata deben incluir UserMessage ; los errores tecnicos internos deben quedar en logs sanitizados, no en el contrato publico. Observabilidad minima: registrar requestId ; registrar durationMs ; registrar errorCode ; registrar metaStatus ; registrar nombre de operacion; registrar totalPendientes ; registrar alias solo si el patron del repo lo permite y sin datos sensibles; no registrar JWT, Authorization , password, connection strings, contenido documental ni SQL sensible. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ RUTAS CANONICAS ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Rutas fisicas canonicas esperadas: DocuArchi.Api/Controllers/<Dominio>/<Componente>/
MiApp.DTOs/DTOs/<Dominio>/<Componente>/
MiApp.Models/Models/<Dominio>/<Componente>/
MiApp.Services/Service/<Dominio>/<Componente>/
MiApp.Repository/Repositorio/<Dominio>/<Componente>/
DocuArchi.Api\Controllers\Radicacion\Tramite\RadicacionPendientesController.cs
MiApp.Services\Service\Radicacion\Tramite\RadicacionPendientesContadorService.cs
MiApp.Repository\Repositorio\Radicador\Tramite\RadicacionPendientesContadorRepository.cs
MiApp.DTOs\DTOs\Radicacion\Tramite\RadicacionPendientesContadorDto.cs Rutas API canonicas: GET /api/radicacion/pendientes/contador DI canonico: DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs
DocuArchi.Api\Infrastructure\DependencyInjection\ Regla DI: preferir extension method modular, por ejemplo AddRadicacionPendientes(...) o extender el modulo de DI de Radicacion si ya existe; Program.cs debe quedar limitado a llamada de alto nivel del tipo builder.Services.Add<Modulo>(builder.Configuration) ; evitar seguir creciendo Program.cs con registros individuales salvo que la convencion actual no tenga alternativa y quede documentado. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ DOCUMENTACION TECNICA OBLIGATORIA ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Crear o actualizar documentacion tecnica en: Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/
Docs\Architecture\Radicacion\Core\BE-01C-contador-pendientes-radicacion\ Archivos obligatorios: 01-Resumen.md
02-Cambios-Tecnicos.md
03-Funciones.md
05-Contratos-Api.md
05-Pruebas.md
06-Documento-Tecnico-Frontend.md
Diagramas/01-Casos-De-Uso.md
Diagramas/02-Secuencia.md
Diagramas/03-Estados.md
Diagramas/04-Clases.md La documentacion debe: ubicar y actualizar documentacion existente relacionada si ya existe; si no se encuentra documentacion previa, dejarlo indicado en 01-Resumen.md ; documentar funciones, parametros, retorno y errores; documentar contrato API completo; documentar que el endpoint retorna solo total, no filas; documentar diferencia entre DynamicUiTableDto.Pagination.Total de BE-01 y este contador liviano; documentar pruebas ejecutadas y evidencia; documentar impacto frontend. cada archivo en Diagramas/ debe contener Mermaid o representacion renderizable. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ CONTEXTO OBLIGATORIO ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Prompt relacionado de listado: Docs\Architecture\Radicacion\Core\PROMPT-01-BE-LISTADO-PENDIENTES-APPTABLE.md Prompt funcional origen: docs/Architecture/RadicacionSimplificadaMigration/PROMPT-FE-04-Pendientes-Radicacion-Gestion-Documental.md Backend moderno relacionado: D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api\Controllers\Radicacion\Tramite\TramiteController.cs
D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api\Controllers\Radicacion\Tramite\RadicacionPendientesController.cs
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services\Service\Radicacion\Tramite\ListaRadicadosPendientesService.cs
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Repository\Repositorio\Radicador\Tramite\ListaRadicadosPendientesRepository.cs
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Repository\Repositorio\Radicador\PlantillaRadicado\RaRadEstadosModuloRadicacionR.cs El endpoint debe reutilizar la misma resolucion funcional del listado: leer defaulalias desde claims; leer usuarioid desde claims; resolver usuario radicador relacionado al usuario de gestion; resolver plantilla de radicacion default; contar registros ra_rad_estados_modulo_radicacion.estado = 1 . ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ CONTEXTO LEGACY EXTRAIDO ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Legacy contador: Service_solicita_numero_radicados_pendientes
Class_ra_rad_estados_modulo_radicacion.Solicita_numero_radicados_pendientes SQL legacy funcional: SELECT id_estado_radicado
FROM ra_rad_estados_modulo_radicacion
WHERE estado = 1
  AND id_usuario_radicado = @idUsuarioRadicador
  AND system_plantilla_radicado_id_Plantilla = @idPlantilla Modernizacion obligatoria: el legacy selecciona filas y luego deriva cantidad; la API moderna debe usar conteo directo; no portar ASMX ni Session. SQL moderno objetivo: SELECT COUNT(*) AS totalPendientes
FROM ra_rad_estados_modulo_radicacion AS rre
WHERE rre.estado = 1
  AND rre.id_usuario_radicado = @idUsuarioRadicador
  AND rre.system_plantilla_radicado_id_Plantilla = @idPlantilla ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ SEMANTICA DE ESTADOS ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ estado = 1
  Radicado pendiente.
  Cuenta en `totalPendientes`.
  Se muestra en lista de pendientes.
  No activa Documentos.

estado = 0
  Radicado activo/asignado para gestion documental.
  No cuenta como pendiente.
  Bloquea tomar otro pendiente.
  Habilita Documentos. Esta semantica es obligatoria. No invertirla. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ CONTRATO OBJETIVO ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Endpoint: GET /api/radicacion/pendientes/contador Response: public sealed class RadicacionPendientesContadorDto
{
    public int TotalPendientes { get; set; }
} Contrato: AppResponses<RadicacionPendientesContadorDto> Respuesta esperada con pendientes: {
  "success": true,
  "message": "YES",
  "data": {
    "totalPendientes": 7
  },
  "meta": null,
  "errors": []
} Respuesta esperada sin pendientes: {
  "success": true,
  "message": "Sin pendientes",
  "data": {
    "totalPendientes": 0
  },
  "meta": null,
  "errors": []
} No retornar error cuando el conteo sea cero. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ SERVICE ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Responsabilidades: validar idUsuarioGestion > 0 ; validar defaultDbAlias ; resolver usuario radicador relacionado desde usuario gestion; resolver plantilla default; solicitar conteo al repository; retornar success=true con TotalPendientes = 0 cuando no existan registros; mapear AppResponses<RadicacionPendientesContadorDto> ; no construir tabla dinamica; no retornar filas del listado; no consumir ASMX; no usar HttpContext.Session . ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ REPOSITORY ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Responsabilidades: ejecutar conteo directo con COUNT(*) o mecanismo equivalente del engine; filtrar solo estado = 1 ; filtrar por idUsuarioRadicador ; filtrar por plantilla default resuelta por service; usar QueryOptions o repositorio parametrizado equivalente; retornar entero no negativo; no cargar entidades completas; no usar SELECT * . Consulta objetivo funcional: SELECT COUNT(*) AS totalPendientes
FROM ra_rad_estados_modulo_radicacion AS rre
WHERE rre.estado = 1
  AND rre.id_usuario_radicado = @idUsuarioRadicador
  AND rre.system_plantilla_radicado_id_Plantilla = @idPlantilla Los nombres de parametros son ilustrativos. Deben ajustarse al patron del repository sin perder parametrizacion. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ CONTROLLER ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Ruta base recomendada: api/radicacion Endpoint: [HttpGet("pendientes/contador")] Debe: validar claim defaulalias ; validar claim usuarioid ; retornar BadRequest si falta claim; retornar error controlado si usuarioid no es entero; delegar reglas al service; retornar Ok(result) si success=true ; retornar BadRequest(result) si success=false ; no contener SQL; no contener logica de conteo. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ RELACION CON FRONTEND ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Uso recomendado: si el modal/listado de pendientes ya esta abierto, usar DynamicUiTableDto.Pagination.Total de BE-01; si solo se necesita pintar badge, campana o indicador sin abrir la tabla, consumir GET /api/radicacion/pendientes/contador ; no usar este endpoint para decidir activacion de Documentos ; la activacion de Documentos pertenece a GET /api/radicacion/pendientes/estado-activo . ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ PRUEBAS OBLIGATORIAS ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Crear o actualizar pruebas focales: tests\TramiteDiasVencimiento.Tests\RadicacionPendientesContadorServiceTests.cs
tests\TramiteDiasVencimiento.Tests\RadicacionPendientesContadorRepositoryTests.cs
tests\TramiteDiasVencimiento.Tests\RadicacionPendientesControllerTests.cs Casos minimos: contador con pendientes retorna TotalPendientes > 0 ; contador cero retorna success=true y TotalPendientes = 0 ; registros estado = 0 no incrementan el contador; claim defaulalias faltante retorna BadRequest ; claim usuarioid faltante retorna BadRequest ; usuarioid no numerico retorna error controlado; usuario gestion sin usuario radicador relacionado retorna validacion controlada; plantilla default inexistente retorna validacion controlada; repository error retorna success=false con errores sanitizados; errores sanitizados incluyen requestId , Code y UserMessage ; logs no contienen tokens, passwords, connection strings, contenido documental ni SQL sensible; prueba repository verifica conteo directo o QueryOptions equivalente, no carga de filas completas. Comandos esperados: dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~RadicacionPendientesContador|FullyQualifiedName~RadicacionPendientesController"
dotnet build DocuArchiCore.sln --configuration Debug --no-restore E2E obligatorio para Radicacion en Tools/e2e-agent/ ,  si no existe solicitar datos y reutilizar contexto de E2E anteriores. debe haber pruebas reales. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ CRITERIOS DE ACEPTACION ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Existe GET /api/radicacion/pendientes/contador . Retorna AppResponses<RadicacionPendientesContadorDto> . Retorna TotalPendientes . Retorna TotalPendientes = 0 cuando no hay pendientes. Cuenta solo registros estado = 1 . No cuenta registros estado = 0 . Resuelve usuario radicador desde usuario gestion. Resuelve plantilla default. No carga filas completas para contar. No consume ASMX. No usa Session legacy. SQL concatenado queda prohibido y no debe introducirse. Errores publicos quedan sanitizados. Tests focales cubren contador positivo, cero, claims invalidos y error repository. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ FUERA DE ALCANCE ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ No implementar en esta fase: listado de pendientes; columnas DynamicUiTableDto ; Pagination.Total del listado; GET /api/radicacion/pendientes/estado-activo ; reentrada documental por tramite activo; POST /api/radicacion/pendientes/{idEstadoRadicado}/enviar-pendiente ; POST /api/radicacion/pendientes/{idEstadoRadicado}/tomar ; creacion de workflow; cambio de estado 0 -> 1 ; cambio de estado 1 -> 0 ; integracion frontend; carga documental; digitalizacion; visor PDF; endpoints ASMX; cambios de esquema de base de datos. APIs relacionadas: GET  /api/tramite/tramites/apListaRadicadosPendientes
POST /api/tramite/tramites/apListaRadicadosPendientes
GET  /api/radicacion/pendientes/estado-activo
POST /api/radicacion/pendientes/{idEstadoRadicado}/tomar
POST /api/radicacion/pendientes/{idEstadoRadicado}/enviar-pendiente ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ ENTREGABLE FINAL ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ El cierre debe entregar: resumen tecnico de archivos modificados; ruta API implementada; contrato AppResponses<RadicacionPendientesContadorDto> documentado; evidencia de tests unitarios/build; evidencia de Swagger/OpenAPI o XML comments; documentacion tecnica creada/actualizada; evidencia de que se usa conteo directo y no carga de filas; riesgos residuales; confirmacion de que no se cambio estado de radicados; confirmacion de que no se consumio legacy; confirmacion de que SQL concatenado queda prohibido y no se introdujo; confirmacion de logs sanitizados.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-320-api-contador-radicados-pendientes.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Final integration PR: https://github.com/miguelurueta/DocuArchiCore/pull/418

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.DTOs | implementation | repo_build | none | build + tests focales |
| 2 | MiApp.Repository | implementation | repo_build | MiApp.DTOs | build + repository tests |
| 3 | MiApp.Services | implementation | repo_build | MiApp.DTOs, MiApp.Repository | build + service tests |
| 4 | DocuArchi.Api | implementation | repo_build | MiApp.DTOs, MiApp.Services, MiApp.Repository | build + controller/contract tests |
| 5 | DocuArchiCore | final_integration | full_reconstruct | all satellites | full reconstruct + E2E real |
