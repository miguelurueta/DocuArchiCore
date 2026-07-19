## Context

- Jira issue key: SCRUM-343
- Jira summary: ACTUALIZACION-API-ID-CLASE-DOCUMENTO
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-343

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md
- Docs/GestorDocumental/AlmacenamientoDocumental/StorageEngine/Core/SCRUM-343-resolved-expediente-id-clase-documento/

## Problem Statement

PROMPT ARQUITECTONICO - Ticket BE SCRUMCORE-[ID] - Completar IdClaseDocumento en expediente resuelto por provider (ENTERPRISE HOTFIX - CabinetIndexProvider + StorageExpediente + E2E Real) ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ ROL ESPERADO ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Actua como Arquitecto de Software Senior Backend .NET y QA tecnico, especialista en: StorageEngine Cabinet Index Providers providers por modulo expediente/unidad legacy upload temporal pruebas E2E reales regresion funcional observabilidad ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ CONTEXTO ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Existe un error real al adjuntar un anexo de respuesta desde Gestion Respuesta/Workflow usando almacenamiento documental. El payload del cliente NO envia Expediente , pero SI envia CabinetIndexSeed con provider RADICACION . El backend resuelve internamente: IdExpediente = 576 pero no resuelve: IdClaseDocumento Luego AlmacenarDocumentoUseCase aplica el expediente resuelto al command y el validador falla: EXP_CLASE_REQUIRED
IdClaseDocumento requerido cuando se informa IdExpediente Evidencia E2E real: POST /api/gestor-documental/almacenamiento/upload-temporal/init      200
PUT  /api/gestor-documental/almacenamiento/upload-temporal/.../chunk 200
GET  /api/gestor-documental/almacenamiento/upload-temporal/.../status 200
POST /api/gestor-documental/almacenamiento/upload-temporal/.../complete 200
POST /api/gestor-documental/almacenamiento                         400 business_or_validation
DELETE /api/gestor-documental/almacenamiento/upload-temporal/...    200 Log backend observado: stage=validation.ExpedienteUnidadRulesValidator
idExpediente=576
code=EXP_CLASE_REQUIRED
message=IdClaseDocumento requerido cuando se informa IdExpediente
errorCode=STO-VAL-STORAGE-INVALID ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ OBJETIVO ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Corregir la regla de completitud de StorageExpediente cuando un CabinetIndexProvider resuelve IdExpediente . La solucion debe garantizar: Si un provider resuelve IdExpediente > 0
y no resuelve IdClaseDocumento
y el request trae StorageTrd.IdTipoDocumento > 0
entonces IdClaseDocumento debe completarse desde StorageTrd.IdTipoDocumento. La regla NO debe implementarse en frontend. La regla NO debe duplicarse por modulo. La regla debe vivir en backend, en la frontera comun donde se aplica el expediente resuelto por provider al command de almacenamiento. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ DATOS REALES OBLIGATORIOS PARA E2E ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Usar estos datos reales del caso reportado, directamente o mediante el fixture ya creado: Tools/e2e-agent/fixtures/gestion-respuesta-anexo-correspo-2600466700021.inputs.json Payload base: {
  "NombreGabinete": "CORRESPO",
  "RutaTemporalId": "{{rutaTemporalId}}",
  "NombreDocumento": "Anexo workflow respuesta 2600466700021",
  "RequestId": "documental-93a96ef2-28b0-426e-a977-8b0f449d8e38-{{rutaTemporalId}}",
  "Documentos": [
    {
      "IdDocumento": "wf-anexo-documental-93a96ef2-28b0-426e-a977-8b0f449d8e38",
      "ArchivoTemporalId": "{{archivoTemporalId}}",
      "NombreOriginal": "adenda-no-3-inv-pub-063-2026-gestion-documental-cronograma (1).pdf",
      "Extension": ".pdf"
    }
  ],
  "Inventario": {
    "IdUsuarioGestion": 136,
    "IdEmpresa": 2,
    "Radicado": "2600466700021",
    "FechaElaboracion": "2026-07-18"
  },
  "Trd": {
    "IdTipoDocumento": 70,
    "NombreTipoDocumento": "Anexos Tutela"
  },
  "Workflow": {
    "IdTareaWorkflow": 951,
    "IdRutaWorkflow": 9
  },
  "CabinetIndexSeed": {
    "SourceModule": "RADICACION",
    "ProviderKey": "RADICACION",
    "Version": "1.0.0",
    "Payload": {
      "ModoResolucion": "RespuestaRadicado",
      "ProveedorExterno": null,
      "RadicadoExterno": null,
      "MatriculaSII": null
    }
  },
  "AnexoRespuesta": {
    "IdRespuestaRadicado": 672,
    "NombreArchivo": "adenda-no-3-inv-pub-063-2026-gestion-documental-cronograma (1).pdf",
    "TipoAdjunto": "respuesta",
    "Observacion": "Anexo cargado desde workflow"
  }
} Regla obligatoria del fixture: El payload no debe enviar Expediente.
La prueba debe demostrar que IdClaseDocumento se completa en backend desde Trd.IdTipoDocumento. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ PRUEBA E2E REAL OBLIGATORIA ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Debe ejecutarse una prueba E2E real contra API levantada. Puede reutilizarse esta prueba: Tools/e2e-agent/test/gestionRespuestaAnexoCorrespo.live.e2e.test.js Comando esperado: $env:RUN_GESTION_RESPUESTA_ANEXO_LIVE_E2E='1'
npm.cmd --prefix Tools/e2e-agent test -- test/gestionRespuestaAnexoCorrespo.live.e2e.test.js La prueba debe validar el flujo completo: 1. Login real.
2. Upload temporal init.
3. Upload chunk.
4. Upload status.
5. Upload complete.
6. POST /api/gestor-documental/almacenamiento.
7. Cleanup temporal. Resultado esperado despues del fix: POST /api/gestor-documental/almacenamiento = 200
classification = passed La prueba debe fallar si aparece cualquiera de estos textos: EXP_CLASE_REQUIRED
STO-VAL-DOCUMENTOS-REQUIRED
IdClaseDocumento requerido cuando se informa IdExpediente No se acepta validacion solo con unit tests. No se acepta mock del endpoint de almacenamiento. No se acepta prueba que solo valide el cliente. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ REGLA FUNCIONAL A IMPLEMENTAR ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Prioridad para construir IdClaseDocumento efectivo: 1. current.StorageExpediente.IdClaseDocumento
2. provider.ResolvedExpediente.IdClaseDocumento
3. request.StorageTrd.IdTipoDocumento Solo aplicar el fallback del punto 3 cuando: provider.ResolvedExpediente.IdExpediente > 0
provider.ResolvedExpediente.IdClaseDocumento esta vacio o <= 0
request.StorageTrd.IdTipoDocumento > 0 No sobrescribir IdClaseDocumento si ya venia en el request o si lo resolvio el provider. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ OBSERVABILIDAD OBLIGATORIA ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Agregar log informativo cuando se aplique el fallback: CabinetIndex IdClaseDocumento fallback aplicado
requestId=<requestId>
provider=<provider>
nombreGabinete=<gabinete>
idExpediente=<idExpediente>
idClaseDocumento=<StorageTrd.IdTipoDocumento>
source=StorageTrd.IdTipoDocumento El log debe permitir diagnosticar que el dato vino del TRD del request y no de la fuente heredada del provider. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ VALIDACIONES DE REGRESION ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Validar que: Si el provider ya resuelve ID_CLASE_DOCUMENTO , ese valor prevalece. Si el request trae StorageExpediente.IdClaseDocumento , ese valor prevalece. Si no hay IdExpediente , no se fuerza IdClaseDocumento . Si no hay StorageTrd.IdTipoDocumento , no se inventa valor. IdTipoDocumento sigue persistiendo como ID_TIPODOCUMENTO . IdClaseDocumento se persiste como ID_CLASE_DOCUMENTO . ClaseDocumento y UnidadConserva siguen resolviendose desde ra_tipo_documento . No hay cambios en controller. No hay cambios requeridos en frontend. No se crea un camino paralelo de almacenamiento. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ RESTRICCIONES CRITICAS ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Restricciones de alcance: No implementar cambios en frontend. No cambiar el contrato publico del controller si no es estrictamente necesario. No crear DTOs paralelos para resolver este caso. No crear un flujo alterno de almacenamiento. No abrir transaccion antes de terminar la resolucion de provider. No sobrescribir valores explicitos del request. No cambiar la semantica de ID_TIPODOCUMENTO ; debe seguir representando StorageTrd.IdTipoDocumento . No cambiar la semantica de ID_CLASE_DOCUMENTO ; debe seguir representando StorageExpediente.IdClaseDocumento . No registrar tokens, passwords, connection strings, contenido documental ni SQL sensible. Restricciones de controller/API si el impacto obliga tocar endpoint: Ruta fisica canonica generica obligatoria: DocuArchi.Api/Controllers/<Dominio>/<Componente>/ . Ruta fisica canonica: DocuArchi.Api/Controllers/GestorDocumental/AlmacenamientoDocumental/ . Todo controller nuevo o modificado debe conservar [ApiController] . Todo controller nuevo o modificado debe conservar [Authorize] . Toda respuesta publica debe conservar AppResponses<T> . El controller debe cumplir: No SQL. El controller debe cumplir: no acceso directo a repositorios. El controller debe delegar en service/use case. Swagger/OpenAPI debe reflejar request/response, codigos HTTP y AppResponses<T> si el contrato cambia. Restricciones de errores: Usar el patron vigente de errores criticos: ErrorCatalog . Usar ErrorDescriptor cuando corresponda. Usar ErrorResponseFactory cuando corresponda. Sanitizar mensajes y metadata. Los errores funcionales deben exponer requestId , Code funcional y UserMessage . No filtrar detalles internos, SQL, rutas fisicas sensibles, tokens ni contenido de documentos. Restricciones de documentacion: Ubicar y actualizar documentacion existente antes de crear documentos nuevos. Si no se encuentra la ruta vigente, solicitar la ruta antes de cerrar el ticket. Ruta obligatoria generica de documentacion tecnica: Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/ . Actualizar la documentacion tecnica en: Docs/Architecture/Almacenamiento/CabinetIndexProviders/Tickets/SCRUMCORE-[ID]-resolved-expediente-id-clase-documento/ La carpeta tecnica debe incluir como minimo: 01-Resumen.md
02-Cambios-Tecnicos.md
05-Pruebas.md
05-Contratos-Api.md
06-Documento-Tecnico-Frontend.md
Diagramas/01-Casos-De-Uso.md
Diagramas/02-Secuencia.md
Diagramas/03-Estados.md
Diagramas/04-Clases.md Documentar funciones, parametros, retorno y errores de cualquier funcion publica o interna relevante modificada. Rutas canonicas por repo si se crean o modifican componentes: DocuArchi.Api/Controllers/<Dominio>/<Componente>/
MiApp.DTOs/DTOs/<Dominio>/<Componente>/
MiApp.Models/Models/<Dominio>/<Componente>/
MiApp.Services/Service/<Dominio>/<Componente>/
MiApp.Repository/Repositorio/<Dominio>/<Componente>/
Tools/jira-open/ Restricciones de repositorio: Todo repositorio nuevo o modificado debe usar DapperCrudEngine + QueryOptions . Usar DapperCrudEngine como mecanismo estandar de acceso. Usar QueryOptions para parametrizacion, filtros, paginacion, ordenamiento o configuracion de consulta cuando aplique. No introducir SQL concatenado. No introducir Entity Framework. Restricciones de DI: Si se agrega DI, debe vivir en extension method modular. Ruta canonica: DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs . Program.cs solo puede invocar llamada de alto nivel: builder.Services.Add<Modulo>(builder.Configuration) . Prohibido colocar registros DI de bajo nivel directamente en Program.cs ; deben quedar dentro del extension method modular. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ PRUEBAS OBLIGATORIAS ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Ejecutar y reportar salida detallada de: dotnet build Ejecutar pruebas focales segun impacto: Unit tests del merge/fallback de StorageExpediente.
Unit tests del provider RADICACION si se modifica su construccion de ResolvedExpediente.
Contract tests del ErrorCatalog/ErrorDescriptor/ErrorResponseFactory si se agrega error nuevo.
DI tests si se agrega helper/service nuevo.
Repository tests solo si se modifica una consulta legacy. Ejecutar E2E real obligatorio: $env:RUN_GESTION_RESPUESTA_ANEXO_LIVE_E2E='1'
npm.cmd --prefix Tools/e2e-agent test -- test/gestionRespuestaAnexoCorrespo.live.e2e.test.js El reporte de pruebas debe incluir: comando ejecutado exit code resumen de tests ruta del reporte E2E JSON ruta del reporte E2E HTML codigos HTTP de cada paso estado de POST /api/gestor-documental/almacenamiento ausencia de EXP_CLASE_REQUIRED No se acepta cerrar con: pruebas unitarias solamente mock de almacenamiento validacion solo de cliente E2E sin API real levantada E2E sin mutacion controlada de upload temporal ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ OBSERVABILIDAD DETALLADA ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ El log del fallback debe incluir: requestId
usuarioId
fase/stage
durationMs
provider
nombreGabinete
idExpediente
idClaseDocumento
source=StorageTrd.IdTipoDocumento
metaStatus
errorCode cuando aplique No registrar: tokens
passwords
connection strings
contenido documental
SQL sensible ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ CRITERIOS DE ACEPTACION ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ La implementacion se considera completa solo si: El E2E real con los datos de Gestion Respuesta pasa. POST /api/gestor-documental/almacenamiento responde 200 . El payload de entrada sigue sin enviar Expediente . El backend aplica IdClaseDocumento = Trd.IdTipoDocumento solo como fallback. No aparece EXP_CLASE_REQUIRED . Hay log de fallback con requestId y source. Las pruebas de regresion cubren prioridad de valores. La documentacion tecnica refleja la regla. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ INSTRUCCION FINAL ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Implementar la regla de completitud de ResolvedExpediente para providers de CabinetIndex y validar con E2E real usando los datos del caso CORRESPO / 2600466700021 / Gestion Respuesta . No cerrar el ticket con pruebas unitarias solamente. No cerrar el ticket si el E2E no ejecuta API real. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ ENTREGABLE FINAL ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ El cierre debe entregar: Resumen tecnico de la causa raiz. Archivos modificados. Regla implementada y prioridad aplicada. Evidencia de que no cambio el contrato frontend. Evidencia de que no cambio controller, o justificacion si fue inevitable. Salida detallada de dotnet build . Salida detallada de pruebas focales. Salida detallada del E2E real. Rutas de reportes E2E JSON/HTML. Documentacion tecnica actualizada en la ruta definida. Diagramas actualizados. Confirmacion de sanitizacion de logs. Confirmacion de que AppResponses<T> , [ApiController] , [Authorize] , Swagger/OpenAPI y patron ErrorCatalog / ErrorDescriptor / ErrorResponseFactory se conservan cuando aplique.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-343-actualizacion-api-id-clase-documento.

## PR Composition Strategy

Strategy: multi_repo_independent

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Final integration PR: https://github.com/miguelurueta/DocuArchiCore/pull/441

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.Services | implementation | repo_build | none | dotnet build MiApp.Services, focused E2E gate documented |
| 2 | DocuArchiCore | final_integration | full_reconstruct | MiApp.Services | openspec validate, prompt-review PASS, docs-review PASS, focused E2E gate documented |
