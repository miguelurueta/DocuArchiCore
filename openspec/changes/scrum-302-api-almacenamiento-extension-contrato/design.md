## Context

- Jira issue key: SCRUM-302
- Jira summary: API-ALMACENAMIENTO-EXTENSION-CONTRATO
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-302

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

PROMPT ARQUITECTONICO - TICKET BE SCRUMCORE-[ID] - EXTENSION DEL CONTRATO DE SALIDA DE ALMACENAMIENTO EN BLOQUES VERSIONABLES ENTERPRISE FINAL - Response Blocks Only + Backward Compatibility + No Functional Flow Changes ROL ESPERADO Actua como Arquitecto de Software Senior Backend .NET especialista en: StorageEngineV2. API critica de almacenamiento documental. Contratos API backward-compatible. AppResponses<T>. DTOs de respuesta versionables. Clean Architecture. Observabilidad enterprise. Testing unit, focal, contract y E2E. Documentacion tecnica obligatoria. Tu trabajo es implementar exclusivamente la ampliacion del contrato de salida. No debes cambiar el funcionamiento del servicio de almacenamiento, no debes cambiar el request, no debes cambiar reglas de negocio, no debes cambiar resolucion de indices, no debes cambiar provider RADICACION y no debes cambiar persistencia. CONTEXTO La API actual de almacenamiento esta en: DocuArchi.Api/Controllers/GestorDocumental/AlmacenamientoDocumental/AlmacenamientoDocumentalController.cs El endpoint final es: POST /api/gestor-documental/almacenamiento El response actual es plano: {
  "success": true,
  "message": "OK",
  "data": {
    "IdAlmacen": 9967,
    "IdRegistroProduccionDocumental": 23040,
    "NombreArchivoFinal": "DIG00009967.pdf",
    "RequestId": "workflow-anexo-2600466700021-001"
  },
  "meta": {
    "Status": "success",
    "RequestId": "workflow-anexo-2600466700021-001"
  },
  "errors": []
} El problema no es funcional. El problema es de contrato de salida: a futuro se requiere devolver informacion adicional del documento, anexo, indice, workflow u otros bloques sin seguir agregando propiedades planas dentro de data . OBJETIVO Implementar una evolucion controlada del response para que data quede organizado por bloques versionables: Documento . AnexoRespuesta . Indice . Workflow . El alcance termina en construir y exponer el nuevo DTO de salida. El cambio debe usar informacion que ya exista en el resultado interno del flujo actual. Si un dato no esta disponible sin cambiar funcionalidad, el bloque o campo debe omitirse, marcarse como null segun contrato, o dejarse documentado como no disponible en esta fase. FUERA DE ALCANCE Queda estrictamente prohibido en este ticket: Cambiar el request. Exigir nuevos campos de entrada. Cambiar CabinetIndexSeed . Cambiar provider RADICACION. Cambiar IRadicacionCabinetIndexSourceService . Cambiar reglas de resolucion de indices. Cambiar reglas de TRD. Cambiar reglas de workflow. Cambiar reglas de AnexoRespuesta . Cambiar insercion de ra_anexos_respuesta . Cambiar transacciones. Cambiar comportamiento de upload temporal. Crear tablas. Crear repositorios. Cambiar consultas de persistencia. Cambiar DI salvo que sea indispensable para un mapper/builder de response. RESTRICCIONES CRITICAS No romper el contrato actual sin estrategia de compatibilidad. No mover logica de negocio al controller. Controller sin SQL, sin acceso directo a repositorios, debe delegar a service/use case. Mantener [ApiController] , [Authorize] y AppResponses<T> . Si se toca API/controller, respetar ruta canonica: DocuArchi.Api/Controllers/<Dominio>/<Componente>/ No introducir Entity Framework. SQL concatenado queda prohibido; toda consulta nueva debe ser parametrizada. Si por una razon excepcional se toca algun repositorio existente, debe conservar DapperCrudEngine y QueryOptions ; sin embargo, este ticket no debe crear repositorios ni cambiar persistencia. No registrar servicios directamente en Program.cs , salvo llamada de alto nivel: builder.Services.Add<Modulo>(builder.Configuration) Si se requiere DI nueva para response builder, debe vivir en: DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs El contenido documental, rutas fisicas sensibles, tokens, passwords, connection strings y SQL sensible no deben aparecer en logs. Sanitizacion obligatoria de errores y mensajes publicos. CONTRATO REQUEST No modificar el request. Este ticket no agrega ni elimina campos de entrada. El request vigente de almacenamiento, incluyendo AnexoRespuesta , Workflow , Trd , Expediente , CamposIndexacion o CabinetIndexSeed cuando ya existan en el flujo actual, debe conservar su comportamiento actual sin cambios. CONTRATO RESPONSE OBJETIVO El contrato proyectado es: {
  "success": true,
  "message": "OK",
  "data": {
    "Documento": {
      "IdAlmacen": 9967,
      "IdRegistroProduccionDocumental": 23040,
      "NombreArchivoFinal": "DIG00009967.pdf"
    },
    "AnexoRespuesta": {
      "IdAnexoRespuesta": 150,
      "IdRespuestaRadicado": 672,
      "IdAlmacen": 9967,
      "NombreGabinete": "CORRESPO",
      "NombreArchivo": "soporte-respuesta.pdf",
      "Created": true
    },
    "Indice": {
      "ProviderKey": "RADICACION",
      "Resolved": true,
      "SourceTrace": "ra_respuesta_radicado"
    },
    "Workflow": {
      "LogInserted": true,
      "IdTareaWorkflow": 933,
      "IdRutaWorkflow": 9
    }
  },
  "meta": {
    "Status": "success",
    "RequestId": "workflow-anexo-2600466700021-001",
    "ResponseVersion": "1.1"
  },
  "errors": []
} Reglas: data.Documento siempre presente. data.AnexoRespuesta solo si el flujo actual creo o reporto relacion de anexo. data.Indice solo si el flujo actual ya resolvio informacion de indice/provider; no ejecutar resoluciones nuevas para poblarlo. data.Workflow solo si el flujo actual ya reporta informacion workflow; no ejecutar operaciones nuevas para poblarlo. meta.Status , meta.RequestId y meta.ResponseVersion son obligatorios. No duplicar Status ni RequestId dentro de data . Si se mantiene compatibilidad con campos planos legacy, deben documentarse como transicionales. ESTRUCTURA AFECTADA Revisar y modificar solo lo necesario en: MiApp.DTOs/DTOs/GestorDocumental/AlmacenamientoDocumental/
MiApp.Models/Models/GestorDocumental/AlmacenamientoDocumental/Core/
MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/
DocuArchi.Api/Controllers/GestorDocumental/AlmacenamientoDocumental/AlmacenamientoDocumentalController.cs
DocuArchiCore/tests/TramiteDiasVencimiento.Tests/
Docs/GestorDocumental/AlmacenamientoDocumental/
Docs/Architecture/Almacenamiento/ No tocar rutas de provider RADICACION salvo que sea solo para leer tipos existentes y sin modificar comportamiento. RUTA ESPERADA DE NUEVOS SERVICIOS Preferir un mapper/builder de response sin logica de negocio: MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/Responses/ Nombres sugeridos: IAlmacenamientoResponseBuilder
AlmacenamientoResponseBuilder
IStorageResponseBlockMapper
StorageResponseBlockMapper Responsabilidad esperada: Transformar resultado interno existente en DTO publico. No ejecutar queries. No llamar providers. No invocar repositories. No mutar transacciones. No modificar StorageContext . No cambiar reglas de almacenamiento. REPOSITORIOS Este ticket no debe crear repositorios ni cambiar persistencia. Si falta IdAnexoRespuesta en la salida porque el flujo interno no lo propaga, preferir propagar el valor ya retornado por la operacion existente hasta el DTO, sin agregar consultas nuevas. Si por una razon excepcional se toca repositorio existente: Conservar DapperCrudEngine . Conservar QueryOptions . SQL concatenado queda prohibido; toda consulta nueva debe ser parametrizada. No introducir Entity Framework. Justificar por que no bastaba con propagar datos ya disponibles. FLUJO OFICIAL El flujo funcional no cambia: AlmacenamientoDocumentalController
  -> validar claims
  -> validar feature flag StorageEngineV2
  -> delegar a IAlmacenarDocumentoUseCase

AlmacenarDocumentoUseCase
  -> ejecutar flujo actual sin cambios
  -> recibir resultado interno actual
  -> construir response en bloques
  -> retornar AppResponses<T> El unico tramo nuevo permitido es: Resultado interno existente
  -> AlmacenamientoResponseBuilder
  -> AlmacenarDocumentoResponse version 1.1 OBSERVABILIDAD OBLIGATORIA Agregar o preservar logs estructurados solo para construccion de response, sin registrar contenido sensible: requestId
usuarioId
nombreGabinete
idAlmacen
stage/fase
durationMs
errorCode
metaStatus
responseVersion Fase minima: response.build Errores: Usar ErrorCatalog , ErrorDescriptor , ErrorResponseFactory . Incluir requestId , Code y UserMessage . Sanitizacion obligatoria. No loggear tokens. No loggear passwords. No loggear connection strings. No loggear contenido documental. No loggear SQL sensible. PRUEBAS OBLIGATORIAS Minimo: build
unit
focal Pruebas unitarias: Mapper de response: Documento siempre presente. Mapper de response: AnexoRespuesta aparece solo si existe reporte interno de anexo. Mapper de response: Indice aparece solo si existe informacion interna de indice/provider. Mapper de response: Workflow aparece solo si existe informacion interna de workflow. meta.ResponseVersion siempre presente con valor 1.1 . No se duplica Status ni RequestId dentro de data . Pruebas focales: AlmacenarDocumentoUseCase retorna AppResponses<T> con estructura por bloques. Request sin AnexoRespuesta no devuelve bloque AnexoRespuesta . Request sin indice/provider no devuelve bloque Indice . Request sin workflow no devuelve bloque Workflow . Flujo legacy de almacenamiento no cambia su comportamiento funcional. Pruebas de repositorio solo si se toca persistencia excepcionalmente: Repository usa DapperCrudEngine . Repository usa QueryOptions . No SQL concatenado. No Entity Framework. Pruebas DI solo si se agrega builder/mapper: Servicios nuevos registrados por extension modular. Program.cs solo invoca builder.Services.Add<Modulo>(builder.Configuration) . Pruebas contract/API: Swagger/OpenAPI refleja response versionado. AppResponses<T> mantiene success , message , data , meta , errors . [ApiController] y [Authorize] preservados. E2E OBLIGATORIO Por ser cambio de contrato publico en flujo end to end de API critica, ejecutar E2E en: Tools/e2e-agent/ Escenarios E2E minimos: Almacenamiento exitoso retorna data.Documento . Almacenamiento con anexo retorna data.AnexoRespuesta si el flujo actual crea el anexo. Almacenamiento sin anexo no retorna data.AnexoRespuesta . Response retorna meta.ResponseVersion = 1.1 . No cambia el resultado funcional de almacenamiento. Si no se puede ejecutar E2E por ambiente, dejar justificacion formal con: motivo
dependencia faltante
riesgo residual
prueba alternativa ejecutada
comando exacto pendiente DOCUMENTACION TECNICA OBLIGATORIA DEL CAMBIO Crear o actualizar: Docs/<Dominio>/<Componente>/StorageEngine/SCRUM-000-resumen-del-asunto/
Docs/<Dominio>/<Componente>/StorageEngine/SCRUM-000-resumen-del-asunto/01-Resumen.md
Docs/<Dominio>/<Componente>/StorageEngine/SCRUM-000-resumen-del-asunto/02-Cambios-Tecnicos.md
Docs/<Dominio>/<Componente>/StorageEngine/SCRUM-000-resumen-del-asunto/05-Contratos-Api.md
Docs/<Dominio>/<Componente>/StorageEngine/SCRUM-000-resumen-del-asunto/05-Pruebas.md
Docs/<Dominio>/<Componente>/StorageEngine/SCRUM-000-resumen-del-asunto/06-Documento-Tecnico-Frontend.md
Docs/GestorDocumental/AlmacenamientoDocumental/StorageEngine/SCRUM-[ID]-Response-Bloques-Versionables.md
Docs/GestorDocumental/AlmacenamientoDocumental/Arquitectura-Final/SCRUM-[ID]-Contrato-Response-Almacenamiento.md La documentacion debe incluir: Contrato response versionado. Ejemplo de data.Documento . Ejemplo de data.AnexoRespuesta . Ejemplo de data.Indice . Ejemplo de data.Workflow . Reglas de compatibilidad. Tabla de errores. Observabilidad. Pruebas ejecutadas. Evidencia E2E o justificacion. Documentacion de funciones, parametros, retorno y errores para servicios, mappers y DTOs publicos modificados. ACTUALIZAR DOCUMENTACION TECNICA EXISTENTE Actualizar por cambio de codigo documentado: Docs/GestorDocumental/AlmacenamientoDocumental/Arquitectura-Final/SCRUM-250-Integracion-Frontend-AnexosRespuesta.md
Docs/GestorDocumental/AlmacenamientoDocumental/StorageEngine/SCRUM-250-Implementacion-Detallada-AnexosRespuesta.md
Docs/Architecture/Almacenamiento/CabinetIndexProviders/Tickets/SCRUMCORE-267-Stable-Storage-Contract/03-Contrato-API.md No actualizar documentacion de provider RADICACION como si hubiera cambio funcional. Solo ajustar secciones de contrato de salida si mencionan response. Si algun documento no aplica, justificar explicitamente en el resumen final. El agente debe ubicar y actualizar documentacion existente relacionada con contrato de respuesta de almacenamiento. Si no puede determinar la ruta canonica de una documentacion existente, debe solicitar ruta antes de cerrar el cambio y dejar evidencia de la decision. DIAGRAMAS OBLIGATORIOS Crear o actualizar: Diagramas/01-Casos-De-Uso.md
Diagramas/02-Secuencia.md
Diagramas/03-Estados.md
Diagramas/04-Clases.md Los diagramas deben usar Mermaid o representacion renderizable y mostrar solo el cambio de response builder/DTO, no cambios funcionales del flujo de almacenamiento. CRITERIOS DE ACEPTACION No cambia el request. No cambia el funcionamiento del servicio. No cambia provider RADICACION. No cambia resolucion de indices. No cambia persistencia. Response retorna bloque Documento . Response retorna bloque AnexoRespuesta cuando el dato interno exista. Response retorna bloque Indice cuando el dato interno exista. Response retorna bloque Workflow cuando el dato interno exista. Response incluye meta.ResponseVersion = 1.1 . Errores usan ErrorCatalog , ErrorDescriptor , ErrorResponseFactory , requestId , Code , UserMessage , metaStatus . Logs incluyen requestId , usuarioId , durationMs , errorCode , metaStatus . Logs no exponen tokens, passwords, connection strings, contenido documental ni SQL sensible. Build, unit, focal y E2E ejecutados o justificados formalmente. Swagger/OpenAPI actualizado si cambia contrato publico. Documentacion tecnica nueva y existente actualizada. SALIDA ESPERADA DEL AGENTE El agente debe entregar: Resumen de cambios. Archivos modificados. Confirmacion explicita de que no cambio request ni funcionamiento del servicio. Contrato response final. Pruebas ejecutadas con comandos. Resultado E2E o justificacion. Documentacion actualizada. Riesgos residuales. Notas de compatibilidad. ENTREGABLE FINAL El entregable final debe incluir codigo, pruebas, evidencia de validacion, documentacion tecnica nueva, actualizacion de documentacion tecnica existente y resumen ejecutivo listo para revision arquitectonica. El entregable debe declarar explicitamente que el alcance fue solo contrato de salida por bloques.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-302-api-almacenamiento-extension-contrato.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Final integration PR: https://github.com/miguelurueta/DocuArchiCore/pull/393

Full reconstruct policy: required before merge

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.DTOs | implementation | focal_contract | none | response DTO contract pushed in branch `scrum-302-api-almacenamiento-extension-contrato` |
| 2 | MiApp.Models | implementation | focal_contract | MiApp.DTOs | internal result evidence pushed in branch `scrum-302-api-almacenamiento-extension-contrato` |
| 3 | MiApp.Services | implementation | focal_contract | MiApp.DTOs, MiApp.Models | response block mapping pushed in branch `scrum-302-api-almacenamiento-extension-contrato` |
| 4 | DocuArchiCore | final_integration | full_reconstruct | MiApp.DTOs, MiApp.Models, MiApp.Services | PR 393, OpenSpec strict validation and tests evidence |
