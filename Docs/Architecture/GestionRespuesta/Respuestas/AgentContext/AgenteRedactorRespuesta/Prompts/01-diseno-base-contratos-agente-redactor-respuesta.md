# Prompt 01 - Diseno base y contratos del agente redactor de respuesta

## ROL ESPERADO

Actua como arquitecto senior .NET/C# y especialista en aplicaciones de IA generativa empresariales, tool-calling, RAG gobernado, auditoria y flujos human-in-the-loop dentro de DocuArchiCore.

Debes implementar solo la base contractual del componente `AgenteRedactorRespuesta`, sin generar documentos finales, sin radicar, sin enviar comunicaciones y sin modificar estados del tramite.

## CONTRATO COMUN Y DEPENDENCIAS DE ESTA RONDA

Leer [contrato transversal](../../Integracion-AgentContext-Respuestas-IA.md), [consulta historica actualizada](../../ContextoHistorico/Prompts/06-api-contexto-historico-tool-calling.md), [extraccion historica asincrona](../../ContextoHistorico/Prompts/12-operacion-extraccion-e2e-full-pipeline-contexto-historico.md) y [contrato OCR compartido](../../../../../ServicioDocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/00-contrato-comun.md). Revalidar codigo y commits en repos hermanos antes de implementar. La exploracion local no encontro implementacion del agente; DA reporto MySQL 5.1.37-community sin ra_agent_*. No asumir despliegue de solicitud/solicitante ni de las nuevas fases OCR.

Reutilizar contratos y servicios de contexto existentes, mediante adaptadores autorizados. No consultar sus tablas crudas, abrir archivos, lanzar OCR, encolar extraccion ni esperar workers desde generacion, tools o validacion. Un contexto partial puede no contener texto: evaluar suficiencia de evidencia factual antes de generar. Sin evidencia critica devolver insufficient_context sin borrador; partial del agente requiere borrador sustentable con faltantes no bloqueantes. Fallo tecnico de proveedor requerido no equivale a empty; definir mapping a failed y errores sanitizados. Historico/solicitante opcionales pueden degradar cobertura, nunca suplir hechos actuales.

SourceRef debe resolver version exacta: sourceType, stableSourceId, fragmentId, contextRequestId y sourceVersion/extractionRef o snapshot equivalente. Reutilizar mapping compatible del paso 1; no regenerar IDs ni resolver al ultimo texto. Respetar permisos actuales aunque exista snapshot. No imponer referencias OCR a metadata/politicas. El proveedor historico conserva Fuentes/DatosFaltantes y casing real hasta una transicion probada; no asumir el ejemplo JSON como contrato HTTP existente.

Definir schemaVersion del borrador, arrays vacios, semantica de errores y de estados de validacion. No declarar valid cuando no se ejecuto validacion. Identificar caso y solicitante desde ambito autorizado del servidor, comprobar coherencia entre radicado/idTareaWf/idSolicitud; claims/IDs por si solos no conceden acceso.

Rutas nuevas del agente se alinean con GestionCorrespondencia/GestionRespuesta/AgentContext/AgenteRedactorRespuesta. Reutilizar namespaces existentes si aparece implementacion posterior; no mover codigo ajeno por uniformidad. Cada fase publica evidencia en su SCRUM real conforme a la guia, sin mezclar entregas anteriores. Aplican ERR-01 a ERR-08 segun la seccion de errores; PASS textual no certifica runtime.

## ALCANCE EJECUTABLE DEL PASO 15

Crear una sola base contractual, controller y DI. No implementar generacion ni persistencia anticipadamente ni simular borradores exitosos en produccion. Mientras falten capacidades, mantener endpoint deshabilitado para usuarios con respuesta funcional documentada; los fixtures de draft/partial son pruebas de contrato, no una implementacion del agente. El prompt 06 completa este mismo controller.

Cerrar DTOs de SourceRef, schemaVersion, executionId, draftId/revision y validacion vinculada a revision/hash del borrador. El contrato minimo ilustrativo debe ampliarse con estos campos antes de publicarlo. Definir representacion no ejecutada de validacion (sin estado valid ficticio) cuando no haya borrador. No asignar alta confianza por defecto. Generar contratos de adapters/resolver, no otra copia de DTOs de proveedores.

Los escenarios ready->draft de este prompt se verifican con dobles identificados como tales y se ejecutan realmente al cerrar 04/05/06. La habilitacion requiere proveedores, auditoria, resolver y validador operativos. Registrar responsabilidades por fase y no declarar E2E de generacion en esta entrega.

## CONTEXTO

Documento de referencia obligatorio:

```text
Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/AgenteRedactorRespuesta/Exploracion-Agente-Redactor-Respuesta-IA.md
```

El agente debe consumir proveedores de contexto ya definidos o en proceso de implementacion:

```text
get_solicitud_document_context
get_historical_response_context
get_solicitante_related_context
```

El agente no debe reemplazar a esos proveedores. Su responsabilidad es orquestar contexto, evaluar suficiencia, redactar un borrador trazable y devolverlo para revision humana.

## OBJETIVO

Crear la base contractual del componente:

- DTOs request/response.
- modelos de salida estructurada.
- contratos de fuentes usadas.
- estados del agente.
- servicio principal.
- controller base.
- DI modular.
- validaciones iniciales.
- reglas de gobierno.

Endpoint oficial:

```http
POST api/GestionCorrespondencia/respuestas/agente-redactor/borrador
```

Caso de uso:

```text
generate_response_draft
```

Nombre tecnico sugerido:

```text
RespuestaDraftAgent
```

Nombre funcional:

```text
AgenteRedactorRespuesta
```

## RESTRICCIONES CRITICAS

- No generar respuesta final oficial.
- No radicar.
- No enviar correos.
- No modificar estados del tramite.
- No aprobar borradores automaticamente.
- No leer PDFs, DOCX, imagenes ni archivos fisicos directamente.
- No llamar servicios de visualizacion documental para obtener bytes, paths o URLs temporales.
- No exponer paths fisicos, bytes, URLs temporales, tokens, secretos, connection strings ni SQL sensible.
- No inventar hechos no soportados por fuentes.
- No concluir juridicamente vulneracion, responsabilidad, cumplimiento o incumplimiento.
- No mezclar contexto historico como hecho de la solicitud actual.
- No asumir que antecedentes del mismo solicitante son los mismos hechos.
- No introducir Entity Framework.
- No acoplar el dominio a un proveedor IA especifico.
- No agregar dependencias nuevas sin justificacion tecnica documentada.

## ESTRUCTURA AFECTADA

Rutas canonicas enterprise:

- `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`
- `MiApp.DTOs/DTOs/<Dominio>/<Componente>/`
- `MiApp.Models/Models/<Dominio>/<Componente>/`
- `MiApp.Services/Service/<Dominio>/<Componente>/`
- `MiApp.Repository/Repositorio/<Dominio>/<Componente>/`
- `DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs`
- `Tools/e2e-agent/`

Para este cambio:

- `<Dominio>`: `GestionCorrespondencia/GestionRespuesta`
- `<Componente>`: `AgentContext/AgenteRedactorRespuesta`
- `<Modulo>`: `AgenteRedactorRespuesta`

## RUTA ESPERADA DE LOS NUEVOS SERVICIOS

Controller:

- `DocuArchi.Api/Controllers/GestionCorrespondencia/GestionRespuesta/AgentContext/AgenteRedactorRespuesta/AgenteRedactorRespuestaController.cs`

DTOs:

- `MiApp.DTOs/DTOs/GestionCorrespondencia/GestionRespuesta/AgentContext/AgenteRedactorRespuesta/GenerateResponseDraftRequestDto.cs`
- `MiApp.DTOs/DTOs/GestionCorrespondencia/GestionRespuesta/AgentContext/AgenteRedactorRespuesta/GenerateResponseDraftResponseDto.cs`
- `MiApp.DTOs/DTOs/GestionCorrespondencia/GestionRespuesta/AgentContext/AgenteRedactorRespuesta/ResponseDraftDto.cs`
- `MiApp.DTOs/DTOs/GestionCorrespondencia/GestionRespuesta/AgentContext/AgenteRedactorRespuesta/ResponseDraftSourceDto.cs`
- `MiApp.DTOs/DTOs/GestionCorrespondencia/GestionRespuesta/AgentContext/AgenteRedactorRespuesta/ResponseDraftValidationDto.cs`
- `MiApp.DTOs/DTOs/GestionCorrespondencia/GestionRespuesta/AgentContext/AgenteRedactorRespuesta/ResponseDraftLimitsDto.cs`

Services:

- `MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/AgenteRedactorRespuesta/IAgenteRedactorRespuestaService.cs`
- `MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/AgenteRedactorRespuesta/AgenteRedactorRespuestaService.cs`
- `MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/AgenteRedactorRespuesta/IRespuestaDraftAgent.cs`
- `MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/AgenteRedactorRespuesta/RespuestaDraftAgent.cs`

Models:

- `MiApp.Models/Models/GestionCorrespondencia/GestionRespuesta/AgentContext/AgenteRedactorRespuesta/`

DI:

- `DocuArchi.Api/Infrastructure/DependencyInjection/AgenteRedactorRespuestaServiceCollectionExtensions.cs`

Program.cs:

- solo debe invocar `builder.Services.AddAgenteRedactorRespuesta(builder.Configuration)`.

## REPOSITORIOS

En este prompt no se debe implementar persistencia compleja. Si se requiere registrar eventos minimos, crear interfaces y contratos, pero dejar la implementacion de tablas al prompt de persistencia.

Reglas:

- No acceder a repositorios desde controller.
- No SQL en controller.
- Usar repositorios solo desde services/use cases.
- Toda futura consulta debe ser parametrizada.
- No introducir Entity Framework.

## FLUJO OFICIAL

```text
AgenteRedactorRespuestaController
  -> valida [Authorize]
  -> valida claims defaulalias/usuarioid
  -> valida request
  -> AgenteRedactorRespuestaService
     -> resuelve configuracion activa del agente
     -> valida precondiciones
     -> invoca RespuestaDraftAgent
     -> retorna borrador estructurado
  -> AppResponses<GenerateResponseDraftResponseDto>
```

Contrato request minimo:

```json
{
  "radicado": "RAD-2026-0001",
  "idTareaWf": 10245,
  "idSolicitud": 7781,
  "tramiteDocumento": "ACCION_TUTELA_SALUD",
  "incluirContextoHistorico": true,
  "incluirContextoSolicitante": true,
  "maxHistoricalResponses": 3,
  "maxSolicitanteItems": 5,
  "draftStyle": "institucional",
  "forceRegenerate": false
}
```

Contrato response minimo:

```json
{
  "schemaVersion": "draft-response-v1",
  "estado": "draft|partial|insufficient_context|failed",
  "requestId": "draft-...",
  "tituloSugerido": "Respuesta a solicitud...",
  "resumenSolicitud": "Resumen breve...",
  "borrador": "Texto editable...",
  "fundamento": [],
  "advertencias": [],
  "datosFaltantes": [],
  "nivelConfianza": "alta|media|baja",
  "contextRequestIds": [],
  "sourceCoverage": {
    "currentRequestUsed": true,
    "historicalContextUsed": false,
    "solicitanteContextUsed": false,
    "unsupportedClaims": false
  },
  "validacion": {
    "estado": "not_evaluated|valid|warning|invalid",
    "hallazgos": []
  }
}
```

## OBSERVABILIDAD OBLIGATORIA

El contrato inicial incorpora validacion.estado=not_evaluated para respuestas sin borrador o capacidades no habilitadas. No equivale a valid ni permite publicacion. Con borrador candidato y fallo del validador, registrar error y bloquear publicacion. Alinear este estado con DTOs, orquestador 04, validador 05, persistencia 03 y E2E 06 antes de exponer API; si ya hubiera consumidor, exigir transicion compatible.

Logs estructurados:

- `requestId`.
- `executionId`.
- `usuarioId`.
- `defaultDbAlias`.
- `radicado`.
- `idTareaWf`.
- `idSolicitud`.
- `agentName`.
- `agentVersion`.
- `modelProvider`.
- `modelName`.
- `promptVersion`.
- `responseSchemaVersion`.
- `draftStatus`.
- `contextStatusSolicitud`.
- `contextStatusHistorico`.
- `contextStatusSolicitante`.
- `toolCallsCount`.
- `durationMs`.
- `errorCode`.
- `metaStatus`.

No loguear:

- texto completo del borrador.
- contenido documental completo.
- datos sensibles innecesarios.
- tokens.
- passwords.
- connection strings.
- SQL sensible.
- paths fisicos.
- bytes.
- URLs temporales.

## PRUEBAS OBLIGATORIAS

Los casos de generacion siguientes son fixtures contractuales en esta fase; ejecucion real en 04/05/06.

Unit tests controller:

- claim `defaulalias` faltante.
- claim `usuarioid` faltante.
- request sin identificador.
- request valido retorna `draft`.
- contexto parcial con evidencia suficiente retorna `partial`; sin evidencia critica retorna `insufficient_context`.
- contexto insuficiente retorna `insufficient_context`.
- error service retorna error sanitizado.

Unit tests service:

- valida request nulo.
- valida ausencia de identificadores.
- no genera borrador si no hay contexto de solicitud.
- respeta `incluirContextoHistorico=false`.
- respeta `incluirContextoSolicitante=false`.
- retorna arrays vacios, no null.
- no devuelve bytes, paths ni URLs temporales.
- no ejecuta acciones transaccionales.

## E2E

Crear o extender en:

```text
Tools/e2e-agent/
```

Escenarios:

- solicitud con contexto ready -> `draft`.
- solicitud con documentos pendientes: `partial` solo con evidencia suficiente; sin evidencia critica -> `insufficient_context`.
- solicitud sin evidencia suficiente -> `insufficient_context`.
- historico deshabilitado.
- contexto solicitante deshabilitado.
- validacion de contrato tool-calling.
- validacion de seguridad sin bytes, paths ni URLs temporales.

## DOCUMENTACION TECNICA OBLIGATORIA DEL CAMBIO

Actualizar documentacion tecnica existente cuando se toque codigo documentado. Si no existe documentacion canonica, crearla en:

```text
Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/AgenteRedactorRespuesta/
```

Crear/actualizar:

- `API-Agente-Redactor-Respuesta.md`
- `Contrato-Borrador-Respuesta.md`
- `Gobierno-Human-In-The-Loop-Agente-Redactor.md`
- `Pruebas-E2E-Agente-Redactor-Respuesta.md`

Debe incluir:

- endpoint.
- Swagger/OpenAPI.
- request/response.
- estados.
- reglas de gobierno.
- limites.
- errores.
- ejemplos sanitizados.
- evidencia de pruebas.

Documentacion canonica enterprise obligatoria:

- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/01-Resumen.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/02-Cambios-Tecnicos.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/03-Funciones.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/04-Contratos.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/05-Pruebas.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/06-Observabilidad.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/02-Modelo-De-Requerimientos.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/05-Contratos-Api.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/06-Documento-Tecnico-Frontend.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/Diagramas/01-Casos-De-Uso.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/Diagramas/02-Secuencia.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/Diagramas/03-Estados.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/Diagramas/04-Clases.md`

Documentar funciones, parametros, retorno y errores. Los diagramas deben usar Mermaid.

## VALIDACIONES ENTERPRISE OBLIGATORIAS

- API critica debe exigir `ErrorCatalog`, `ErrorDescriptor`, `ErrorResponseFactory` y `Sanitizacion`.
- Todo error funcional debe incluir `requestId`, `Code` y `UserMessage`.
- Si se toca repository/repositorio/persistencia, exigir `DapperCrudEngine` + `QueryOptions`; no implementar SQL artesanal si existe patron local aplicable.
- Program.cs debe limitarse a llamada de alto nivel: `builder.Services.Add<Modulo>(builder.Configuration)`.
- No SQL en controller.
- No acceso directo a repositories desde controller.
- Controller debe delegar a service/use case.

## CRITERIOS DE ACEPTACION

- Existe endpoint contractual para generar borrador.
- El agente no lee documentos fisicos.
- El agente no modifica tramite ni envia respuestas.
- El contrato incluye fuentes, advertencias, datos faltantes, validacion y cobertura de fuentes.
- Controller usa `[ApiController]`, `[Authorize]`, `AppResponses<T>` y Swagger/OpenAPI.
- No hay SQL ni acceso directo a repositorios en controller.
- No se devuelven bytes, paths ni URLs temporales.
- Pasan build, unit tests, prueba focal y E2E.

## ENTREGABLE FINAL

- Archivos creados/modificados.
- Contrato request/response.
- Reglas de gobierno implementadas.
- Resultado de build.
- Resultado de pruebas.
- Ruta de documentacion.
- Riesgos residuales.


## APLICABILIDAD / CONTRATO DE ERRORES

Tipo: API nueva.
Alcance: Contribuir desde la capa delimitada por este prompt al nuevo POST api/GestionCorrespondencia/respuestas/agente-redactor/borrador. Las fases de contratos/configuracion/persistencia no acreditan generacion real ni cierre HTTP antes de sus dependencias.

Aplicar ERR-01 a ERR-08 de `Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md` durante diseno, implementacion y pruebas. Incluir esta ruta en el traspaso a cada repo hermano: AGENTS del coordinador no se hereda alli. Reutilizar ErrorCatalog, ErrorDescriptor, ErrorResponseFactory y Sanitizacion existentes; no crear otro mecanismo por defecto ni ordenar migracion general de APIs.

ERR-01/02: Se debe publicar en la respuesta HTTP diagnostico sanitizado con etapa (Stage), operacion (Operation), codigo tecnico (TechnicalCode) y detalle (TechnicalDetail) disponibles, preferentemente en meta.Metadata. Separar errors[].Code estable y errors[].UserMessage funcional, conservar message y meta.RequestId. No inventar informacion desconocida.

ERR-03: Preservar la causa y cadena interna entre repositorio, servicio y frontera HTTP, incluso un resultado fallido (Success=false). Conservar la causa principal y distinguir fallos secundarios de compensacion o rollback. No descartar upstreamErrors sin extraer la causa segura disponible.

ERR-04: Exigir sanitizacion antes de truncar. No exponer ex.Message crudo, ex.ToString(), SQL, secretos, rutas absolutas, stack traces ni datos personales/documentales. Preferir descripciones controladas cuando no se pueda garantizar la limpieza del proveedor.

ERR-05: Correlacionar respuesta y logs por RequestId; registrar stage, operation, errorCode, metaStatus, durationMs y usuarioId cuando resuelto y pertinente. No registrar tokens, passwords, connection strings, contenido documental ni SQL sensible.

ERR-06: Mantener diagnostico seguro disponible en Production, visible en Network sin depender de stdout ni Development. Console requiere comportamiento frontend y no se promete automaticamente.

ERR-07: Inspeccionar consumidores, serializadores y resolucion de HTTP status; conservar significado de message, codigos y estados existentes. Exigir evidencia y pruebas de compatibilidad. Si existe diagnostico equivalente, documentar contrato alternativo y evidencia de equivalencia sin migrarlo. Para API nueva registrar el contrato inicial y la compatibilidad de infraestructura compartida; justificar cualquier requisito no aplicable conforme a la norma.

ERR-08: Ejecutar pruebas de contrato, sanitizacion, propagacion de causa, compatibilidad y correlacion observable. Una aprobacion textual no demuestra cumplimiento runtime ni resuelve el incidente original.

Inspeccionar codigo y ejecutar pruebas de respuesta HTTP serializada: causa conocida/desconocida, resultado fallido sin excepcion, fallo secundario de compensacion cuando exista, secretos/rutas/datos personales, sanitizacion antes del truncado y configuracion Production. Registrar por requisito en architecture-review.json.apiErrorReview explicacion, referencias y hashes de codigo/prueba/resultado, comando ejecutado y resultado, con commits revisados. No declarar passed sin ejecutar y examinar las aserciones. En entregas internas de persistencia/configuracion, probar la propagacion interna y vincular la verificacion HTTP a la entrega de API dependiente; no inventar un controller para aprobar esta fase ni declarar cierre HTTP anticipado.

## EXPLORACION E2E Y EVIDENCIA DE ENTREGA

Antes de implementar, realizar inventario local E2E de `Tools/e2e-agent/` y pruebas .NET relacionadas. Registrar rutas, contratos cubiertos, entorno requerido y decision de reutilizar/extender/crear en la documentacion del ticket. Distinguir inspeccion estatica de archivos, unit tests con dobles e integracion HTTP real. Un test que busca texto con regex no acredita E2E HTTP.

Ejecutar build, unit tests y prueba focal segun la capa afectada. Ejecutar E2E real del recorrido que esta entrega habilita, con fixtures sinteticos autorizados y evidencia sanitizada; documentar dependencias pendientes sin declarar el recorrido completo aprobado. Las verificaciones de seguridad y errores son incrementales, no se posponen al ultimo prompt.

## DOCUMENTACION Y TRAZABILIDAD DE ESTA ENTREGA

Ubicar documentacion existente y actualizar documentacion existente cuando cambie el componente; conservar sus enlaces y no duplicar reportes. Para tickets nuevos usar `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/`, sustituyendo placeholders por el dominio/componente y ticket reales segun la guia de orden de implementacion.

Para nuevas entregas, la numeracion canonica es: `01-Resumen.md`, `02-Modelo-De-Requerimientos.md`, `03-Cambios-Tecnicos.md`, `04-Funciones.md`, `05-Contratos-Api.md`, `06-Documento-Tecnico-Frontend.md`, `07-Pruebas.md`, `08-Observabilidad.md`, `09-Riesgos-Y-Compatibilidad.md`, mas contexto del ticket y `Diagramas/01-Casos-De-Uso.md`, `Diagramas/02-Secuencia.md`, `Diagramas/03-Estados.md`, `Diagramas/04-Clases.md` en Mermaid. Documentar funciones, parametros, retorno y errores.

Los nombres `02-Cambios-Tecnicos.md` y `05-Pruebas.md` presentes en instrucciones anteriores son convenciones historicas: actualizar esos archivos si ya existen en el ticket, pero no crear una segunda copia junto a `03-Cambios-Tecnicos.md` y `07-Pruebas.md`. Esta regla resuelve la numeracion documental anterior de este prompt; no renombrar historicos sin actualizar enlaces. Los documentos de Architecture conservan el diseno; la evidencia de implementacion va en la carpeta tecnica del ticket. Registrar matriz requisito → codigo → prueba → resultado y los commits de repos hermanos.
