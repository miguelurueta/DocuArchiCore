## Context

- Jira issue key: SCRUM-348
- Jira summary: IMPLEMENTACION-PRUEBAS-UBICACION-TERCERO
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-348

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

PROMPT ARQUITECTONICO - Backend Terceros/Remitentes BE-09 - Pruebas ubicacion condicional tercero ROL ESPERADO Actua como arquitecto senior .NET, QA backend y desarrollador de pruebas de DocuArchiCore. Implementa pruebas para blindar la migracion de ubicacion condicional de terceros/remitentes, garantizando que no se introduzca deuda tecnica legacy. Valida API critica respetando Controller -> Service -> Repository, AppResponses<T> , seguridad por claims/permisos, DapperCrudEngine , QueryOptions , ErrorCatalog, Swagger/OpenAPI, extension method modular de DI y documentacion enterprise. CONTEXTO Este prompt prueba el alcance definido en: Docs/Architecture/Radicacion/TercerosRemitentes/PROMPT-BE-08-UBICACION-CONDICIONAL-TERCERO.md Rutas legacy que deben citarse en la documentacion de pruebas: D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\radicador\ClassRadicador.vb
D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\radicador\Class_plantilla_validacion.vb
D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\Defaul\Class_config_general_service.vb
D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\webservice\WebService_plantilla_validacion.asmx.vb
D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\radicador\WebFormGestionPlantillasvalidacion.aspx.vb OBJETIVO Crear pruebas unitarias, focales, de contrato y de repository para: estado de ubicacion por idScript ; enriquecimiento condicional del formulario; catalogos de paises, departamentos y municipios; reconstruccion de valores en modo editar; errores controlados; ausencia de deuda tecnica legacy. UBICACION ESPERADA Proyecto de pruebas: tests/TramiteDiasVencimiento.Tests/ Archivos sugeridos: TercerosPlantillaUbicacionControllerTests.cs
TercerosPlantillaUbicacionServiceTests.cs
TercerosPlantillaUbicacionRepositoryTests.cs
TercerosPlantillaUbicacionContractTests.cs
TercerosPlantillaUbicacionDebtGuardTests.cs Archivos de produccion bajo prueba: DocuArchi.Api/Controllers/Radicacion/PlantillaRadicado/TercerosPlantillaValidacionController.cs
MiApp.Services/Service/Radicacion/PlantillaValidacion/TercerosPlantillaValidacionService.cs
MiApp.Services/Service/Radicacion/PlantillaValidacion/TercerosPlantillaUbicacionService.cs
MiApp.Repository/Repositorio/Radicador/PlantillaValidacion/TercerosPlantillaUbicacionRepository.cs
MiApp.DTOs/DTOs/Radicacion/PlantillaValidacion/TercerosPlantillaValidacionDtos.cs Controller fisico canonico obligatorio bajo prueba: DocuArchi.Api/Controllers/Radicacion/PlantillaRadicado/TercerosPlantillaValidacionController.cs
DocuArchi.Api/Controllers/<Dominio>/<Componente>/ El controller debe ser probado para exigir: [ApiController] ; [Authorize] ; ActionResult<AppResponses<TerceroFormularioResponseDto>> en formulario enriquecido; ActionResult<AppResponses<IReadOnlyList<TerceroCampoOpcionDto>>> en cascadas; Swagger/OpenAPI con request, response, codigos HTTP y AppResponses<T> ; No SQL, no acceso directo a repositories, delegar a service/use case. INYECCION DE DEPENDENCIAS La DI debe implementarse con extension method modular: DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs
DocuArchi.Api/Infrastructure/DependencyInjection/TercerosPlantillaValidacionServiceCollectionExtensions.cs Program.cs debe limitarse a una llamada de alto nivel: builder.Services.Add<Modulo>(builder.Configuration) Para este modulo: builder.Services.AddTercerosPlantillaValidacion(builder.Configuration) Pruebas obligatorias de DI: resolver controller, service, repository y factories de error desde el contenedor; fallar si hay registros individuales del modulo directamente en Program.cs ; verificar que el extension method modular registra las dependencias de ubicacion. CASOS DE PRUEBA OBLIGATORIOS Estado de ubicacion idScript <= 0 retorna error TERCEROS_UBICACION_ID_SCRIPT_INVALIDO . Si Habilita_Ubicacion = 1 , el service retorna habilitada = true . Si Habilita_Ubicacion = 0 , null o sin registros, el formulario no incluye cascadas obligatorias. Si el repository falla, se retorna AppResponses<T> con error controlado y sin filtrar SQL ni detalles sensibles. Formulario Cuando ubicacion esta deshabilitada, POST /api/PlantillaRadicado/terceros/formulario no exige Pais , Departemento , Municipio . Cuando ubicacion esta habilitada y los campos existen en metadata, los campos se enriquecen con: nombreCampoLegacy ; nombreCanonico ; control = select ; dependencias padre/hijo; opciones iniciales de pais. Cuando ubicacion esta habilitada pero falta un campo requerido en metadata, retorna error funcional controlado o metadata incompleta documentada segun decision de implementacion. No debe lanzar NullReferenceException . Catalogos Paises consulta solo columnas esperadas: Id_Pais_Radicacion , Nombre_Pais . Paises filtra Estado_Pais = 1 si la columna existe en el modelo. Departamentos exige idPais > 0 . Departamentos filtra por Pais_Radicacion_Id_Pais_Radicacion . Municipios exige idDepartamento > 0 . Municipios filtra por Depart_Radicacion_Id_Depart_Radicacion . Listas vacias son respuesta exitosa con data = [] , no excepcion. Modo editar Si el registro dinamico guarda texto visible COLOMBIA , el backend resuelve idValorActual contra pais_radicacion . Si el registro guarda nombre de departamento, resuelve idValorActual contra depart_radicacion dentro del pais seleccionado cuando sea posible. Si el valor historico ya no existe en catalogo, la respuesta conserva valorActual y marca idValorActual = null o una advertencia controlada. No debe inventar IDs. Contrato Los DTOs no exponen nombres legacy de infraestructura como Class_config_general_service_drowlist , ilist_row_drowlist , drow_name_controls_destino o campo_tip . Los DTOs usan nombres modernos: TerceroUbicacionMetadataDto , TerceroCampoSeleccionDto , TerceroCampoOpcionDto , TerceroCampoDependenciaDto . El contrato mantiene compatibilidad de datos con Pais , Departemento , Municipio mediante nombreCampoLegacy . La etiqueta publica de Departemento debe ser Departamento . PRUEBAS DE DEUDA TECNICA Agregar pruebas o guardas focales que fallen si en codigo productivo nuevo aparecen referencias a: FindControl
UpdatePanel
Hidden
HiddenField
HtmlInputHidden
DropDownList
Buttonllenardepartamento
Buttonllenarciudad
drowlist
drowlis
llenardepartamento
llenarciudad
seleccionmuicipio Estos terminos solo pueden aparecer en documentacion, comentarios de analisis legacy o tests de guardia. No deben aparecer en services, repositories, controllers, DTOs, models ni extensiones DI modernas. La aparicion de Departemento solo se permite en: mapeo de compatibilidad legacy; constantes documentadas; tests que validan compatibilidad. No permitir Departemento como nombre de clase, metodo o DTO moderno. PRUEBAS DE REPOSITORY Verificar que: se usa IDapperCrudEngine ; se construye QueryOptions ; DefaultAlias se propaga desde claims/configuracion; los filtros usan parametros tipados; no hay SQL concatenado con idScript , idPais o idDepartamento ; las columnas proyectadas son explicitas. Escenarios minimos: ObtenerEstadoUbicacionAsync_con_idScript_valido_configura_filtro_parametrizado
ObtenerPaisesAsync_filtra_estado_y_ordena_por_nombre
ObtenerDepartamentosPorPaisAsync_filtra_por_idPais
ObtenerMunicipiosPorDepartamentoAsync_filtra_por_idDepartamento PRUEBAS DE CONTROLLER Verificar: [ApiController] ; [Authorize] ; AppResponses<T> ; BadRequest para request invalido; Ok para listas vacias y listas con datos; no acceso directo a repositories; Swagger/OpenAPI documenta endpoints de ubicacion si se agregan. Endpoints esperados si se implementan como endpoints separados: GET /api/PlantillaRadicado/terceros/ubicacion/paises?idScript={idScript}
GET /api/PlantillaRadicado/terceros/ubicacion/departamentos?idScript={idScript}&idPais={idPais}
GET /api/PlantillaRadicado/terceros/ubicacion/municipios?idScript={idScript}&idDepartamento={idDepartamento} Si se decide resolver todo desde formulario, las pruebas deben cubrir la respuesta extendida de: POST /api/PlantillaRadicado/terceros/formulario PATRON DE ERRORES Y OBSERVABILIDAD La API critica debe implementar y probar: ErrorCatalog ; ErrorDescriptor ; ErrorResponseFactory ; Sanitizacion de errores tecnicos; Tests del catalogo y factory. Los errores deben incluir requestId , Code , UserMessage y metadata con metaStatus . Las pruebas deben validar observabilidad con: requestId ; usuarioId ; fase/stage; durationMs ; errorCode ; metaStatus . Las pruebas de logs/sanitizacion deben prohibir: tokens; passwords; connection strings; contenido documental; SQL sensible con parametros de usuario. Las excepciones tecnicas simuladas no deben exponerse al frontend. Deben convertirse con ErrorResponseFactory a mensajes funcionales sanitizados. DOCUMENTACION TECNICA Crear documentacion tecnica obligatoria en: Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/
Docs/Radicacion/TercerosRemitentes/Core/SCRUM-000-ubicacion-condicional-tercero/ Si es una actualizacion o FIX, ubicar documentacion existente, actualizarla y solicitar ruta si no se encuentra. Archivos obligatorios: 01-Resumen.md
02-Cambios-Tecnicos.md
05-Contratos-Api.md
05-Pruebas.md
06-Documento-Tecnico-Frontend.md
Diagramas/01-Casos-De-Uso.md
Diagramas/02-Secuencia.md
Diagramas/03-Estados.md
Diagramas/04-Clases.md Debe incluir: arquitectura; implementacion detallada; integracion frontend; pruebas; riesgos y compatibilidad; evidencia legacy con rutas exactas; contrato request/response de cada endpoint; codigos HTTP; ejemplos AppResponses<T> ; documentacion de funciones, parametros, retorno y errores; observabilidad. Los diagramas deben ser Mermaid o representacion renderizable. PRUEBAS OBLIGATORIAS Cubrir: build de la solucion/proyecto impactado; pruebas unitarias del service; pruebas focales del controller; pruebas del repository con QueryOptions ; pruebas de contrato AppResponses<TerceroFormularioResponseDto> ; pruebas de contrato AppResponses<IReadOnlyList<TerceroCampoOpcionDto>> ; pruebas de DI para controller/service/repository; Swagger/OpenAPI expone request/response; pruebas E2E reales en Tools/e2e-agent para la API completa si el entorno lo permite; request invalido retorna error funcional con requestId , Code , UserMessage y metaStatus ; pruebas de ausencia de deuda tecnica en codigo productivo. Si alguna prueba no aplica por limitacion del entorno, dejar justificacion formal y evidencia. DOCUMENTACION DE PRUEBAS Crear o actualizar: Docs/Radicacion/TercerosRemitentes/Core/SCRUM-000-ubicacion-condicional-tercero/04-Pruebas.md
Docs/Radicacion/TercerosRemitentes/Core/SCRUM-000-ubicacion-condicional-tercero/09-Riesgos-Y-Compatibilidad.md Debe quedar explicado: por que la ubicacion es condicional; como se valida Habilita_Ubicacion ; que deuda legacy se bloqueo; que nombres se normalizaron; que compatibilidad se mantiene con campos legacy. CRITERIOS DE ACEPTACION Controller ubicado en ruta fisica canonica. Controller usa [ApiController] , [Authorize] y AppResponses<T> . Controller no contiene SQL ni repositories directos. Swagger/OpenAPI documenta request, response y codigos HTTP. DI usa extension method modular y Program.cs se limita a llamada de alto nivel. Tests cubren ubicacion habilitada y deshabilitada. Tests cubren pais, departamento y municipio con filtros correctos. Tests cubren modo editar con valores legacy guardados como texto. Tests de deuda tecnica impiden migrar WebForms/JS/SQL concatenado. El contrato queda documentado y verificable para frontend. Errores usan ErrorCatalog , ErrorDescriptor , ErrorResponseFactory y Sanitizacion. Errores incluyen requestId , Code , UserMessage y metadata con metaStatus . Observabilidad incluye requestId , usuarioId , fase/stage, durationMs , errorCode y metaStatus . Documentacion tecnica y diagramas quedan completos. Pruebas obligatorias pasan o quedan justificadas si alguna no aplica. RESTRICCIONES CRITICAS No migrar jQuery, data.d , WebForms, ASMX, ids HTML ni estados globales. No construir HTML en backend. No introducir FindControl , UpdatePanel , Hidden , HiddenField , HtmlInputHidden , DropDownList , drowlist ni drowlis en codigo productivo. No aceptar alias, tabla, columna ni SQL desde frontend. No concatenar SQL con valores de request. No exponer excepciones tecnicas crudas. No registrar tokens, passwords, connection strings, contenido documental ni SQL sensible. No relajar autorizacion: la seguridad real debe estar en backend. No cambiar nombres de tablas ni estructura fisica de base de datos sin migracion explicita. No omitir AppResponses<T> . No omitir requestId , Code , UserMessage ni metadata de error. No usar CampoPlantillaDTO , ConfigServiceDrowlisDTO ni contratos drowlist como modelo backend moderno de ubicacion. ENTREGABLE FINAL Entregar: pruebas unitarias, focales, contrato, repository y DI; pruebas de ErrorCatalog, ErrorDescriptor, ErrorResponseFactory y Sanitizacion; Swagger/OpenAPI validado; documentacion tecnica en la ruta obligatoria; diagramas renderizables; evidencia de build/test ejecutado; evidencia de pruebas E2E reales ejecutadas en Tools/e2e-agent o justificacion formal si no aplica; reporte de deuda legacy bloqueada; rutas legacy consultadas y decision tecnica sobre cada query probada.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-348-implementacion-pruebas-ubicacion-tercero.

## PR Composition Strategy

Strategy: single_repo

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Final integration PR: DocuArchiCore PR https://github.com/miguelurueta/DocuArchiCore/pull/456

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | DocuArchiCore | final_integration | full_reconstruct | none | dotnet build/test focal terceros/ubicacion, OpenSpec strict, docs-review PASS, architecture review vigente |
