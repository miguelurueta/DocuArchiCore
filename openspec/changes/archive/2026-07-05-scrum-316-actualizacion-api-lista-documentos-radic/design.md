## Context

- Jira issue key: SCRUM-316
- Jira summary: ACTUALIZACION-API-LISTA-DOCUMENTOS-RADICADO-OPTION-ANEXO-PAGINACION
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-316

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

PROMPT ARQUITECTONICO - Backend Gestor Documental / Radicacion Correccion BE - ListaDocumentosRadicados paginacion y scope de anexos de respuesta ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ ROL ESPERADO ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Actua como Arquitecto Backend .NET senior especializado en: .NET API por capas Controller -> Service -> Repository; DapperCrudEngine y QueryOptions; contratos AppResponses<T> ; DynamicUiTableDto / AppTreeTable / AppTable; almacenamiento documental; anexos de respuesta ( ra_anexos_respuesta ); gabinetes documentales dinamicos; consultas parametrizadas; migracion legacy controlada; observabilidad y errores funcionales; compatibilidad con frontend React. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ OBJETIVO ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Corregir el endpoint: POST /api/GestorDocumental/Documentos/ListaDocumentosRadicados/query para resolver dos problemas: respetar EnablePagination = false sin aplicar Limit/Offset ; permitir que el consumidor decida si la lista incluye o excluye anexos de respuesta creados por Gestion Respuesta. La correccion debe mantener compatibilidad con el contrato actual y evitar que los anexos aparezcan o desaparezcan por accidente. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ CASO REAL QUE ORIGINA EL CAMBIO ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Flujo: POST /api/gestor-documental/almacenamiento almacena correctamente un anexo desde Gestion Respuesta. Datos validados: Radicado: 2500466700035
IdTareaWf: 933
IdRutaWf: 9
NombreGabinete: CORRESPO
IdAlmacen creado: 9964
IdRegistroProduccionDocumental: 22223
Archivo final esperado: DIG00009964.pdf
RequestId almacenamiento: documental-6c017409-c9be-4f05-812f-9b50379c3c95 El almacenamiento responde OK: idAlmacen: 9964
idRegistroProduccionDocumental: 22223
AnexoRespuesta.Created: true Validacion SQL: SELECT ID, ENLASE, TIPODOCUMENTO
FROM CORRESPO
WHERE ID = 9964; Resultado: ID   = 9964
ENLASE = 2500466700035
TIPODOCUMENTO = Radicado Validacion anexo: SELECT id_anexo_respuesta,
       ra_respuesta_radicado_ID_RESPUESTA_RADICADO,
       id_imagen_gabinete,
       nombre_gabinete,
       nombre_archivo
FROM ra_anexos_respuesta
WHERE id_imagen_gabinete = 9964
  AND nombre_gabinete = 'CORRESPO'; Resultado observado: id_anexo_respuesta = 156
ra_respuesta_radicado_ID_RESPUESTA_RADICADO = 640
id_imagen_gabinete = 9964
nombre_gabinete = CORRESPO
nombre_archivo = DIG00009926.PDF El documento existe y esta asociado al radicado, pero el refresh del arbol devuelve: success: true
rows: 25
backendTotal: 25
message: OK El problema confirmado: para el radicado hay mas de 25 documentos; el request envia EnablePagination = false ; el repository aplica siempre Limit = PageSize ; con SortField = ID y SortDir = ASC , ID = 9964 queda fuera de los primeros 25. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ RESTRICCIONES CRITICAS ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Estas restricciones son obligatorias y bloqueantes: SQL concatenado: prohibido; SQL con valores dinamicos: siempre parametrizado; no interpolar NombreGabinete , CampoRadicado , Radicado , filtros ni sort dentro de SQL; NombreGabinete solo puede usarse como identificador de tabla despues de validacion estricta por whitelist/regex existente; CampoRadicado debe seguir limitado a RADICADO o ENLASE ; no consumir .asmx ; no usar Session legacy; no cambiar el endpoint publico; no romper AppResponses<object> ; no romper DynamicUiTableDto ; no cambiar almacenamiento documental; no cambiar la escritura de ra_anexos_respuesta en esta fase; no mezclar anexos por defecto en el listado principal si no se solicita explicitamente; no ocultar errores funcionales; no exponer excepciones crudas al frontend; no registrar tokens, passwords, connection strings, contenido documental ni SQL sensible. Controller boundary: el controller no debe ejecutar SQL; el controller no debe acceder directo a repositories; el controller debe validar claims y delegar a service/use case; el endpoint debe mantener [ApiController] ; el endpoint debe mantener [Authorize] ; documentar Swagger/OpenAPI y XML comments si se toca el controller. Patron de errores obligatorio: usar ErrorCatalog cuando exista en el dominio; usar ErrorDescriptor cuando exista en el dominio; usar ErrorResponseFactory cuando exista en el dominio; exigir Sanitizacion de errores antes de retornar respuesta publica; si el modulo aun no tiene esos helpers, usar patron equivalente sin romper contratos existentes; errores y metadata deben incluir requestId cuando el patron del modulo lo soporte; errores y metadata deben incluir Code ; errores y metadata deben incluir UserMessage . Observabilidad minima: registrar requestId si esta disponible; registrar durationMs ; registrar errorCode ; registrar metaStatus ; registrar ViewMode ; registrar NombreGabinete ; registrar CampoRadicado ; registrar hash o valor sanitizado del radicado segun convencion del modulo; registrar DocumentRelationScope ; registrar EnablePagination ; registrar rowCount ; registrar totalRecords ; no registrar JWT, Authorization , password, connection strings, contenido documental ni SQL sensible. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ RUTAS CANONICAS ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Rutas fisicas canonicas esperadas: DocuArchi.Api/Controllers/<Dominio>/<Componente>/
MiApp.DTOs/DTOs/<Dominio>/<Componente>/
MiApp.Models/Models/<Dominio>/<Componente>/
MiApp.Services/Service/<Dominio>/<Componente>/
MiApp.Repository/Repositorio/<Dominio>/<Componente>/
DocuArchi.Api\Controllers\GestorDocumental\Documentos\ListaDocumentosRadicadoController.cs
MiApp.DTOs\DTOs\GestorDocumental\Documentos\ListaDocumentosRadicados\ListaDocumentosRadicadosDtos.cs
MiApp.Services\Service\GestorDocumental\Documentos\ListaDocumentosRadicados\ListaDocumentosRadicadoService.cs
MiApp.Repository\Repositorio\GestorDocumental\Documentos\ListaDocumentosRadicados\IListaDocumentosRadicadosRepository.cs Pruebas relacionadas: tests\TramiteDiasVencimiento.Tests\ListaDocumentosRadicadosRepositoryTests.cs
tests\TramiteDiasVencimiento.Tests\ListaDocumentosRadicadoServiceTests.cs
tests\TramiteDiasVencimiento.Tests\ListaDocumentosRadicadosContractRegressionTests.cs
tests\TramiteDiasVencimiento.Tests\ListaDocumentosRadicadosRepositoryIntegrationTests.cs DI canonico: DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs
builder.Services.Add<Modulo>(builder.Configuration) Si el modulo aun esta registrado en Program.cs , no ampliar deuda salvo que sea necesario para la correccion. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ DOCUMENTACION TECNICA OBLIGATORIA ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Crear o actualizar documentacion tecnica en: Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/
Docs\Architecture\Radicacion\ListaDocumentosRadicadosAnexos\
Docs\GestorDocumental\Documentos\ListaDocumentosRadicados\ Archivos obligatorios en la carpeta del Scrum o cambio: 01-Resumen.md
02-Cambios-Tecnicos.md
03-Funciones.md
05-Contratos-Api.md
07-Pruebas.md
06-Documento-Tecnico-Frontend.md
Diagramas/01-Casos-De-Uso.md
Diagramas/02-Secuencia.md
Diagramas/03-Estados.md
Diagramas/04-Clases.md La documentacion debe: ubicar y actualizar documentacion existente relacionada si ya existe; si no se encuentra documentacion previa, dejarlo indicado en 01-Resumen.md ; documentar funciones, parametros, retorno y errores; documentar contrato API completo; documentar DocumentRelationScope ; documentar correccion de EnablePagination ; documentar impacto frontend; documentar pruebas ejecutadas y evidencia; cada archivo en Diagramas/ debe contener Mermaid o representacion renderizable. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ CONTEXTO OBLIGATORIO ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Backend actual: MiApp.DTOs\DTOs\GestorDocumental\Documentos\ListaDocumentosRadicados\ListaDocumentosRadicadosDtos.cs
MiApp.Services\Service\GestorDocumental\Documentos\ListaDocumentosRadicados\ListaDocumentosRadicadoService.cs
MiApp.Repository\Repositorio\GestorDocumental\Documentos\ListaDocumentosRadicados\IListaDocumentosRadicadosRepository.cs Almacenamiento/anexos relacionados: MiApp.DTOs\DTOs\GestorDocumental\AlmacenamientoDocumental\AlmacenarDocumentoRequest.cs
MiApp.DTOs\DTOs\GestorDocumental\AlmacenamientoDocumental\AnexoRespuestaStorageDto.cs
MiApp.Services\Service\GestorDocumental\AlmacenamientoDocumental\Transaction\StorageTransactionCoordinator.cs
MiApp.Repository\Repositorio\GestionCorrespondencia\GestionRespuesta\Core\RespuestaRadicadoAnexoWriteRepository.cs Documentacion relacionada: Docs\GestorDocumental\Documentos\ListaDocumentosRadicados\
Docs\Architecture\ApiOrganizacion\API_ROUTE_CANONICAL_MATRIX.md
Docs\Architecture\ApiOrganizacion\API_INVENTORY_LEGACY.md Pruebas existentes relevantes: ListaDocumentosRadicadosRepositoryTests
ListaDocumentosRadicadoServiceTests
StorageTransactionCoordinatorAnexoRespuestaTests
StorageAnexoRespuestaContractTests ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ HALLAZGO TECNICO CONFIRMADO ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ El repository actual construye filtros: filters[campoRadicado] = radicado; y consulta: TableName = gabinete
Columns = ID, DBT, PAG, TIPODOCUMENTO, ESTADO_FIRMA_DIGITAL, ENLASE
Limit = pageSize
Offset = (page - 1) * pageSize Problemas: ignora EnablePagination = false ; meta.Total y Pagination.Total quedan basados en rows.Count ; no hay forma contractual de incluir/excluir anexos de respuesta; el listado no consulta ra_anexos_respuesta , aunque los anexos se relacionan por: ra_anexos_respuesta.nombre_gabinete = NombreGabinete
ra_anexos_respuesta.id_imagen_gabinete = gabinete.ID ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ CONTRATO OBJETIVO ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Agregar al request: public string DocumentRelationScope { get; set; } = "documentsOnly"; Valores permitidos: documentsOnly
  Lista documentos relacionados al radicado excluyendo anexos de respuesta.

includeResponseAttachments
  Lista documentos relacionados al radicado incluyendo anexos de respuesta.

responseAttachmentsOnly
  Lista solo documentos que tienen relacion en ra_anexos_respuesta. Default: documentsOnly Justificacion: evita mezclar anexos de respuesta en el arbol principal por defecto; permite al frontend solicitar todos los documentos cuando lo necesite; permite construir una vista futura exclusiva de anexos sin nuevo endpoint obligatorio. Payload recomendado para lista principal: {
  "ViewMode": "flatDocuments",
  "DocumentRelationScope": "documentsOnly",
  "EnablePagination": false,
  "CampoRadicado": "ENLASE",
  "Radicado": "2500466700035",
  "NombreGabinete": "CORRESPO"
} Payload recomendado para lista con todo: {
  "ViewMode": "flatDocuments",
  "DocumentRelationScope": "includeResponseAttachments",
  "EnablePagination": false,
  "CampoRadicado": "ENLASE",
  "Radicado": "2500466700035",
  "NombreGabinete": "CORRESPO"
} Payload recomendado para vista exclusiva de anexos: {
  "ViewMode": "flatDocuments",
  "DocumentRelationScope": "responseAttachmentsOnly",
  "EnablePagination": true,
  "Page": 1,
  "PageSize": 25,
  "CampoRadicado": "ENLASE",
  "Radicado": "2500466700035",
  "NombreGabinete": "CORRESPO"
} ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ REGLAS DE PAGINACION ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Reglas obligatorias: EnablePagination = false
  No aplicar Limit.
  No aplicar Offset.
  Retornar todas las filas filtradas.
  Total = cantidad real de filas retornadas o conteo real equivalente.

EnablePagination = true o null
  Aplicar Limit = PageSize.
  Aplicar Offset = (Page - 1) * PageSize.
  Calcular Total real de filas filtradas sin paginacion. meta.Total y DynamicUiTableDto.Pagination.Total deben representar total real filtrado, no solo rows.Count , cuando haya paginacion. Si EnablePagination = false , Pagination puede ser null segun contrato actual, pero meta.Total debe ser total real. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ REGLAS DE SCOPE DOCUMENTAL ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ El scope debe aplicarse despues del filtro base por radicado: gabinete.CampoRadicado = Radicado documentsOnly Excluir filas del gabinete que sean anexos de respuesta: WHERE NOT EXISTS (
  SELECT 1
  FROM ra_anexos_respuesta ar
  WHERE ar.nombre_gabinete = @NombreGabinete
    AND ar.id_imagen_gabinete = g.ID
) includeResponseAttachments No aplicar filtro extra por ra_anexos_respuesta . responseAttachmentsOnly Incluir solo filas relacionadas como anexos de respuesta: WHERE EXISTS (
  SELECT 1
  FROM ra_anexos_respuesta ar
  WHERE ar.nombre_gabinete = @NombreGabinete
    AND ar.id_imagen_gabinete = g.ID
) Implementacion tecnica: si DapperCrudEngine/QueryOptions soporta EXISTS parametrizado de forma segura, usarlo; si no lo soporta, crear metodo repository focal con SQL parametrizado usando el mecanismo aceptado por el proyecto; no construir SQL concatenando valores; NombreGabinete como tabla dinamica solo se permite tras validacion estricta ya existente; DocumentRelationScope debe tener allowlist. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ SERVICE ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Responsabilidades: validar idUsuarioGestion > 0 ; validar defaultDbAlias ; validar ViewMode ; validar NombreGabinete ; validar CampoRadicado ; validar Radicado ; normalizar DocumentRelationScope ; default DocumentRelationScope = documentsOnly ; delegar consulta al repository; construir DynamicUiTableDto sin perder acciones actuales; mapear meta.Total con total real del repository; mapear Pagination.Total con total real cuando pagination exista; no inferir anexos en frontend; no consultar almacenamiento directo desde controller. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ REPOSITORY ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Responsabilidades: construir consulta base sobre la tabla gabinete validada; filtrar por CampoRadicado = Radicado ; aplicar DocumentRelationScope ; aplicar filtros estructurados permitidos; aplicar ordenamiento por allowlist; respetar EnablePagination ; calcular total real cuando EnablePagination = true ; retornar filas y total real. Modelo de retorno recomendado: public sealed class ListaDocumentosRadicadosQueryResult
{
    public IReadOnlyList<ListaDocumentosRadicadosLegacyRowDto> Rows { get; init; } = [];
    public int TotalRecords { get; init; }
} Si no se crea nuevo modelo, extender AppResponses con meta.Total correctamente poblado sin romper consumidores. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ CONTROLLER ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Debe mantener: POST /api/GestorDocumental/Documentos/ListaDocumentosRadicados/query Debe: validar defaulalias ; validar usuarioid ; retornar BadRequest si faltan claims; delegar reglas al service; no contener SQL; no contener reglas de scope. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ PRUEBAS OBLIGATORIAS ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Crear/actualizar pruebas focales: ListaDocumentosRadicadosRepositoryTests.cs
ListaDocumentosRadicadoServiceTests.cs
ListaDocumentosRadicadosContractRegressionTests.cs Casos minimos: EnablePagination=false no aplica Limit ; EnablePagination=false no aplica Offset ; EnablePagination=true aplica Limit y Offset ; EnablePagination=true retorna TotalRecords real, no rows.Count ; DocumentRelationScope ausente usa documentsOnly ; documentsOnly excluye filas con relacion en ra_anexos_respuesta ; includeResponseAttachments no excluye anexos; responseAttachmentsOnly retorna solo anexos; scope invalido retorna validacion controlada; NombreGabinete invalido no consulta repository; CampoRadicado invalido no consulta repository; filtros estructurados no permiten campos fuera de whitelist; SortField fuera de whitelist vuelve a ID ; response mantiene AppResponses<object> ; flatDocuments mantiene columna principal y acciones existentes; caso real simulado: 43 filas, EnablePagination=false , incluye ID=9964 cuando includeResponseAttachments ; caso real simulado: 43 filas, EnablePagination=true , PageSize=25 , SortDir=ASC , no requiere que ID=9964 aparezca en primera pagina pero Total=43 . Comandos esperados: dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~ListaDocumentosRadicados|FullyQualifiedName~ListaDocumentosRadicado"
dotnet build DocuArchiCore.sln --configuration Debug --no-restore Si existe E2E viable para almacenamiento + refresh de lista, agregar prueba end-to-end en Tools/e2e-agent/ . Si no existe ambiente deterministico, documentar justificacion formal. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ CRITERIOS DE ACEPTACION ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ EnablePagination=false devuelve todos los documentos filtrados. EnablePagination=false no aplica Limit/Offset . EnablePagination=true mantiene paginacion. meta.Total refleja total real filtrado. Pagination.Total refleja total real filtrado cuando Pagination exista. DocumentRelationScope=documentsOnly excluye anexos de respuesta. DocumentRelationScope=includeResponseAttachments incluye documentos y anexos. DocumentRelationScope=responseAttachmentsOnly devuelve solo anexos. Default de DocumentRelationScope es documentsOnly . El caso ID=9964 aparece cuando EnablePagination=false y DocumentRelationScope=includeResponseAttachments . El caso ID=9964 no aparece en documentsOnly si existe relacion en ra_anexos_respuesta . No se cambia la escritura de ra_anexos_respuesta . No se cambia POST /api/gestor-documental/almacenamiento . No se rompe la visualizacion existente. No se consume legacy ASMX. SQL concatenado queda prohibido y no se introduce. Tests focales pasan. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ FUERA DE ALCANCE ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ No implementar en esta fase: nuevo endpoint exclusivo de anexos; cambios en almacenamiento documental; cambios en ra_anexos_respuesta ; cambios fisicos de archivos; eliminacion de anexos; visualizacion de anexos; cambios frontend, salvo documentar el nuevo parametro; migracion completa de ListaDocumentosRadicados ; refactor general de DapperCrudEngine . ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ ENTREGABLE FINAL ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ El cierre debe entregar: resumen tecnico de archivos modificados; contrato actualizado con DocumentRelationScope ; evidencia de correccion EnablePagination=false ; evidencia de TotalRecords real; evidencia de scope documentsOnly ; evidencia de scope includeResponseAttachments ; evidencia de scope responseAttachmentsOnly ; pruebas unitarias/build ejecutadas; documentacion tecnica actualizada; riesgos residuales; confirmacion de que no se cambio almacenamiento; confirmacion de que no se consumio ASMX; confirmacion de que SQL concatenado queda prohibido y no se introdujo.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-316-actualizacion-api-lista-documentos-radic.

## PR Composition Strategy

Strategy: single_repo

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Final integration PR: https://github.com/miguelurueta/DocuArchiCore/pull/414

Full reconstruct policy: final_pr_only

Full reconstruct rationale: The final integration PR must be validated from a full reconstructed workspace because the implementation spans the coordinator repository plus sibling code repositories (`MiApp.DTOs`, `MiApp.Services`, and `MiApp.Repository`) even though OPSXJ tracks the publishable PR from `DocuArchiCore`.

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | DocuArchiCore | final_integration | full_reconstruct | none | OpenSpec strict validation, backend architecture review approved, build passed, focal tests passed, E2E/API verification passed, PR #414 reviewed/mergeable |
