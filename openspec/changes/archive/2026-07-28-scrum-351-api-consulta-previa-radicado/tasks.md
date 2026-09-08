## 1. Discovery

- [x] 1.1 Leer completo `Docs/Architecture/Radicacion/ConsultaPrevia/PROMPT-BE-02-QUERY-RADICADOS-CONSULTA-PREVIA-APPTABLE.md`.
- [x] 1.2 Leer contexto obligatorio BE-00 y BE-01 de Consulta Previa.
- [x] 1.3 Confirmar estructuras ya implementadas por SCRUM-350 para validar campos permitidos.
- [x] 1.4 Revisar referencias AppTable/DynamicUiTable (`WorkflowInboxGestion`, `DynamicUiTableDtos`, `useDynamicUiTableQuery`).
- [x] 1.5 Confirmar repos impactados y rutas canonicas antes de crear archivos.

## 2. OpenSpec y Arquitectura

- [x] 2.1 Completar `specs/jira-scrum-351/spec.md` con requisitos testables de query AppTable.
- [x] 2.2 Ejecutar `openspec validate scrum-351-api-consulta-previa-radicado`.
- [x] 2.3 Leer `Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md`.
- [x] 2.4 Clasificar PR composition como `multi_repo_compatible_sequence`.

## 3. DTOs y Models

- [x] 3.1 Crear `ConsultaPreviaRadicadoQueryRequestDto`, `ConsultaPreviaRadicadoFiltroDto`, `ConsultaPreviaRadicadoSortDto` y `ConsultaPreviaRadicadoQueryLimitsDto`.
- [x] 3.2 Reutilizar `DynamicUiTableDto`, `UiColumnDto`, `UiRowDto`, `UiActionDto`, `UiCellActionDto`, `PaginationDto` y `SortingDto`.
- [x] 3.3 Crear modelos internos `ConsultaPreviaRadicadoQuery`, filtros/sort normalizados, campo permitido, row model y query result.
- [x] 3.4 Garantizar arrays vacios, no null, para filtros/columns/rows/actions.

## 4. Repository

- [x] 4.1 Crear `IConsultaPreviaRadicadoRepository` y `ConsultaPreviaRadicadoRepository`.
- [x] 4.2 Implementar `QueryRadicadosAsync` con `DapperCrudEngine + QueryOptions`.
- [x] 4.3 Construir filtros parametrizados desde campos validados.
- [x] 4.4 Construir proyeccion desde metadata BE-01, no desde lista hardcoded global.
- [x] 4.5 Calcular total con consulta parametrizada equivalente.
- [x] 4.6 Prohibir tabla, columna, alias, where, SQL y order by desde frontend.

## 5. Services

- [x] 5.1 Crear fachada `ConsultaPreviaRadicadoService` en `Core/`.
- [x] 5.2 Crear `ConsultaPreviaRadicadoQueryService` en `Query/`.
- [x] 5.3 Validar `idPlantilla`, `tipo`, `page`, `pageSize`, filtros, operadores, rangos de fecha y sort.
- [x] 5.4 Validar campos contra estructura BE-01 y rechazar campos no permitidos, invisibles o no consultables.
- [x] 5.5 Construir `DynamicUiTableDto` con columnas, rows, pagination, sorting, cellActions, menuActions y userClaims.
- [x] 5.6 Implementar columna `acciones` y accion `acciones_consulta_previa`.
- [x] 5.7 Implementar menu actions `detalle_radicado`, `copiar_datos_radicado`, `anexar_expediente`, `relacionar_radicado`.
- [x] 5.8 Incluir campos operativos requeridos en `UiRowDto.Values` o `Meta`.
- [x] 5.9 Construir tabla vacia con columnas/acciones/paginacion coherentes cuando no haya resultados.
- [x] 5.10 Implementar busqueda general `search` sobre campos fijos y dinamicos visibles/consultables de texto.

## 6. Error Pattern

- [x] 6.1 Crear `ConsultaPreviaRadicadoErrorCatalog`.
- [x] 6.2 Crear `ConsultaPreviaRadicadoErrorDescriptor`.
- [x] 6.3 Crear `ConsultaPreviaRadicadoErrorResponseFactory`.
- [x] 6.4 Implementar sanitizacion de SQL, paths, tokens, passwords, connection strings y stack traces.
- [x] 6.5 Cubrir codigos funcionales minimos del prompt BE-02.

## 7. Controller y DI

- [x] 7.1 Crear/actualizar `ConsultaPreviaRadicadoController`.
- [x] 7.2 Agregar accion `QueryAsync` en `POST /api/radicacion/consulta-previa/query`.
- [x] 7.3 Validar body, `defaulalias`, `usuarioid` y `requestId`.
- [x] 7.4 No acceder a repositories desde controller.
- [x] 7.5 Crear `AddConsultaPreviaRadicado` en extension DI modular.
- [x] 7.6 Mantener `Program.cs` limitado a llamada de alto nivel.
- [x] 7.7 Confirmar Swagger/OpenAPI request/response/codigos HTTP.

## 8. Documentacion Tecnica

- [x] 8.1 Crear `Docs/Radicacion/ConsultaPrevia/Core/SCRUM-351-query-radicados-consulta-previa-apptable/`.
- [x] 8.2 Documentar contexto Jira, alcance, componentes existentes, reglas criticas, criterios y decision de implementacion.
- [x] 8.3 Documentar cambios tecnicos, funciones, contratos API, documento frontend, pruebas, observabilidad y riesgos.
- [x] 8.4 Crear diagramas de casos de uso, secuencia, estados y clases.
- [x] 8.5 Confirmar que la documentacion no contradice SCRUM-350/BE-01.

## 9. Pruebas Unitarias y Focales

- [x] 9.1 Controller: request null, claim faltante, usuarioid invalido, service OK.
- [x] 9.2 Service: request valido con filtro texto.
- [x] 9.3 Service: request valido con rango de fecha.
- [x] 9.4 Service: campo dinamico propio visible/consultable aparece en columns y rows.values.
- [x] 9.5 Service: campo frecuente ausente no crea columna artificial.
- [x] 9.6 Service: campo no permitido, campo invisible, operador invalido, page/pageSize invalido, sort invalido.
- [x] 9.7 Service: sin resultados retorna `rows=[]`, `pagination.total=0`, columnas y acciones.
- [x] 9.8 Repository: usa `QueryOptions`, parametros y whitelist dinamica.
- [x] 9.9 Repository: no acepta tabla/columna/alias/SQL/order by desde request.
- [x] 9.10 Error catalog/factory: codigos unicos y sanitizacion.
- [x] 9.11 DI: controller/service/repository resuelven desde contenedor.
- [x] 9.12 Swagger/OpenAPI: expone `AppResponses<DynamicUiTableDto>`.
- [x] 9.13 Service/Repository: `search` general genera plan sobre campos permitidos y no requiere `nombreCanonico`.

## 10. E2E Real

- [x] 10.1 Crear `Tools/e2e-agent/test/consultaPreviaRadicadoQuery.live.e2e.test.js`.
- [x] 10.2 Ejecutar contra API real y DB real con JWT real.
- [x] 10.3 Validar `200 OK`, `success=true`, columns, rows, pagination, sorting.
- [x] 10.4 Validar columna `acciones`, `cellActions` y las cuatro `menuActions`.
- [x] 10.5 Validar campos operativos en row values/meta.
- [x] 10.6 Validar negativos: campo no permitido, pageSize invalido, sort no permitido, falta token, falta `defaulalias`.
- [x] 10.7 Guardar evidencia en `Tools/e2e-agent/reports/consulta-previa-radicado-query/evidence-<timestamp>.json`.
- [x] 10.8 Validar E2E real de `search` general con texto/NIT sin enviar campo.

## 11. Validacion Final

- [x] 11.1 Ejecutar `dotnet build DocuArchiCore.sln`.
- [x] 11.2 Ejecutar `dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "ConsultaPreviaRadicado"`.
- [x] 11.3 Ejecutar E2E real o documentar bloqueo de ambiente sin cerrar el ticket.
- [x] 11.4 Ejecutar revision arquitectonica backend y registrar `architecture-review.json`.
- [x] 11.5 Ejecutar `opsxj:orchestrate:publish` solo con pruebas y revision vigentes.
