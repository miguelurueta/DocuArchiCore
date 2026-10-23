# Prompt 06 - API, observabilidad, pruebas E2E y documentacion del agente redactor

## ROL ESPERADO

Actua como arquitecto senior .NET/C# especializado en APIs enterprise, seguridad, Swagger/OpenAPI, observabilidad, pruebas automatizadas, E2E y documentacion tecnica mantenible.

## CONTRATO COMUN Y DEPENDENCIAS DE ESTA RONDA

Leer [contrato transversal](../../Integracion-AgentContext-Respuestas-IA.md), [consulta historica actualizada](../../ContextoHistorico/Prompts/06-api-contexto-historico-tool-calling.md), [extraccion historica asincrona](../../ContextoHistorico/Prompts/12-operacion-extraccion-e2e-full-pipeline-contexto-historico.md) y [contrato OCR compartido](../../../../../ServicioDocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/00-contrato-comun.md). Revalidar codigo y commits en repos hermanos antes de implementar. La exploracion local no encontro implementacion del agente; DA reporto MySQL 5.1.37-community sin ra_agent_*. No asumir despliegue de solicitud/solicitante ni de las nuevas fases OCR.

Reutilizar contratos y servicios de contexto existentes, mediante adaptadores autorizados. No consultar sus tablas crudas, abrir archivos, lanzar OCR, encolar extraccion ni esperar workers desde generacion, tools o validacion. Un contexto partial puede no contener texto: evaluar suficiencia de evidencia factual antes de generar. Sin evidencia critica devolver insufficient_context sin borrador; partial del agente requiere borrador sustentable con faltantes no bloqueantes. Fallo tecnico de proveedor requerido no equivale a empty; definir mapping a failed y errores sanitizados. Historico/solicitante opcionales pueden degradar cobertura, nunca suplir hechos actuales.

SourceRef debe resolver version exacta: sourceType, stableSourceId, fragmentId, contextRequestId y sourceVersion/extractionRef o snapshot equivalente. Reutilizar mapping compatible del paso 1; no regenerar IDs ni resolver al ultimo texto. Respetar permisos actuales aunque exista snapshot. No imponer referencias OCR a metadata/politicas. El proveedor historico conserva Fuentes/DatosFaltantes y casing real hasta una transicion probada; no asumir el ejemplo JSON como contrato HTTP existente.

Definir schemaVersion del borrador, arrays vacios, semantica de errores y de estados de validacion. No declarar valid cuando no se ejecuto validacion. Identificar caso y solicitante desde ambito autorizado del servidor, comprobar coherencia entre radicado/idTareaWf/idSolicitud; claims/IDs por si solos no conceden acceso.

Rutas nuevas del agente se alinean con GestionCorrespondencia/GestionRespuesta/AgentContext/AgenteRedactorRespuesta. Reutilizar namespaces existentes si aparece implementacion posterior; no mover codigo ajeno por uniformidad. Cada fase publica evidencia en su SCRUM real conforme a la guia, sin mezclar entregas anteriores. Aplican ERR-01 a ERR-08 segun la seccion de errores; PASS textual no certifica runtime.

## ALCANCE EJECUTABLE DEL PASO 20

Completar el mismo controller, servicio y DTOs creados en 01; no crear una segunda API de borrador. Cerrar integracion de 02/03/04/05 y dependencias reales. La pantalla React inspeccionada contiene un mensaje fijo de asistente sin llamada al backend: estos seis prompts son backend, no acreditan integracion React. Documentar contrato para el futuro consumidor y no declararlo entregado.

Habilitar solo con proveedor/modelo configurado, tools requeridas, resolver versionado, auditoria y validador operativos. Con dependencias ausentes, respuesta controlada sin borrador simulado. Inspeccionar contratos publicos de contexto y serializacion real; probar casing, schemaVersion y envelope AppResponses. Mantener autorizacion sobre caso y fuentes antes de texto/conteos.

E2E integra datos sinteticos autorizados, APIs/DB reales y al menos un camino de generacion con proveedor configurado; separar pruebas deterministas con dobles de E2E real. No declarar cierre con mocks. Verificar OCR pendiente sin evidencia -> insufficient_context sin llamar modelo, partial sustentable -> partial, referencia exacta tras reindexacion, permisos revocados, inyeccion documental, reintento idempotente, timeout, edicion invalidando validacion y fallo de auditoria. Ningun recorrido de generacion espera OCR ni ejecuta extraccion.

Probar ERR-01 a ERR-08 en HTTP serializado/Production y correlacion de fallos internos o upstream, preservando causa segura sin exponer texto documental. Documentar evidencia por requisito, comandos y commits reales. La activacion y rollback no deben afectar radicacion, envio ni estados institucionales.

## CONTEXTO

El `AgenteRedactorRespuesta` expone un endpoint para generar borradores revisables. Debe integrarse con patrones enterprise existentes: `[ApiController]`, `[Authorize]`, `AppResponses<T>`, errores estandarizados, logs estructurados y documentacion tecnica.

## OBJETIVO

Completar la capa API creada en 01 y sus pruebas integrales:

- controller.
- Swagger/OpenAPI.
- respuestas `AppResponses<T>`.
- errores sanitizados.
- observabilidad.
- pruebas unitarias.
- pruebas focales.
- E2E.
- documentacion tecnica actualizada.

## RESTRICCIONES CRITICAS

- No SQL en controller.
- No repositorio directo en controller.
- No devolver payloads sensibles.
- No exponer stack traces.
- No exponer prompts internos completos.
- No devolver bytes, paths ni URLs temporales.
- No permitir acceso sin `[Authorize]`.
- No omitir validacion de claims.
- No ejecutar radicacion/envio ni cambios de estado institucional; persistir auditoria propia de forma consistente.

## ESTRUCTURA AFECTADA

Rutas:

- `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`
- `DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs`
- `DocuArchi.Api/Controllers/GestionCorrespondencia/GestionRespuesta/AgentContext/AgenteRedactorRespuesta/`
- `DocuArchi.Api/Infrastructure/DependencyInjection/`
- `MiApp.DTOs/DTOs/GestionCorrespondencia/GestionRespuesta/AgentContext/AgenteRedactorRespuesta/`
- `MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/AgenteRedactorRespuesta/`
- `Tools/e2e-agent/`
- `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/AgenteRedactorRespuesta/`

## RUTA ESPERADA DE LOS NUEVOS SERVICIOS

Controller:

- `AgenteRedactorRespuestaController.cs`

DI:

- `AgenteRedactorRespuestaServiceCollectionExtensions.cs`
- debe usar extension method modular en `DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs`.
- Program.cs debe limitarse a llamada de alto nivel: `builder.Services.Add<Modulo>(builder.Configuration)`.

Tests:

- ubicar siguiendo convenciones existentes en `DocuArchiCore/tests`.
- crear pruebas focales por controller, service, generation, validation y repositories si aplican.

## REPOSITORIOS

- No se usan desde controller.
- Si la API registra auditoria, hacerlo por services.
- Toda consulta mediante repositorios parametrizados.
- No introducir Entity Framework.

## FLUJO OFICIAL

```text
POST api/GestionCorrespondencia/respuestas/agente-redactor/borrador
  -> [Authorize]
  -> valida defaulalias
  -> valida usuarioid
  -> valida body
  -> AgenteRedactorRespuestaService.GenerateDraftAsync
  -> AppResponses<GenerateResponseDraftResponseDto>
```

Errores:

- usar `ErrorCatalog`.
- usar `ErrorDescriptor`.
- usar `ErrorResponseFactory`.
- usar `Sanitizacion`.
- incluir `requestId`, `Code`, `UserMessage`.

## OBSERVABILIDAD OBLIGATORIA

Campos:

- `requestId`.
- `executionId`.
- `usuarioId`.
- `defaultDbAlias`.
- `radicado`.
- `idTareaWf`.
- `idSolicitud`.
- `agentName`.
- `agentVersion`.
- `draftStatus`.
- `validationStatus`.
- `toolCallsCount`.
- `documentsUsed`.
- `historicalResponsesUsed`.
- `solicitanteItemsUsed`.
- `durationMs`.
- `errorCode`.
- `metaStatus`.

Metricas recomendadas:

- total solicitudes de borrador.
- borradores `draft`.
- borradores `partial`.
- respuestas `insufficient_context`.
- fallos tecnicos.
- latencia por tool.
- latencia total.
- hallazgos de validacion por tipo.

No loguear:

- borrador completo.
- fragmentos completos.
- documentos completos.
- prompts completos.
- passwords.
- connection strings.
- contenido documental.
- SQL sensible.
- secretos.
- tokens.
- paths.
- bytes.
- URLs temporales.

## PRUEBAS OBLIGATORIAS

Controller:

- sin authorize/claims -> error.
- request nulo -> error.
- request sin identificador -> error.
- service retorna `draft`.
- service retorna `partial`.
- service retorna `insufficient_context`.
- service lanza error -> respuesta sanitizada.

Service:

- llama orquestador.
- registra auditoria.
- aplica limites.
- respeta flags de contexto.
- no ejecuta acciones transaccionales.

Generation:

- salida JSON valida.
- salida no JSON controlada.
- fuentes obligatorias.
- advertencias cuando contexto parcial.

Validation:

- claims soportados.
- claims no soportados.
- fuente faltante.
- historico mal usado.

Security:

- no bytes.
- no paths.
- no URLs temporales.
- no secretos en logs.

Pruebas de impacto:

- ejecutar `dotnet build`.
- ejecutar unit tests.
- ejecutar prueba focal controller/service/repository.
- ejecutar E2E cuando aplique.

## E2E

Ruta:

```text
Tools/e2e-agent/
```

Escenarios minimos:

1. Solicitud con contexto completo:
   - retorna `draft`.
   - incluye `fundamento`.
   - incluye `contextRequestIds`.
   - validacion `valid` o `warning` justificada.

2. Solicitud con contexto parcial y evidencia factual suficiente:
   - retorna `partial`.
   - incluye `advertencias`.
   - incluye `datosFaltantes`.

3. Solicitud sin evidencia:
   - retorna `insufficient_context`.
   - no inventa borrador extenso.

4. Historico disponible:
   - se usa como tono/patron.
   - no se usa como hecho actual.

5. Antecedente mismo solicitante:
   - incluye `relationshipReason`.
   - respeta confianza.
   - no asume mismos hechos.

6. Seguridad:
   - no paths.
   - no bytes.
   - no URLs temporales.
   - no secretos.

## DOCUMENTACION TECNICA OBLIGATORIA DEL CAMBIO

Actualizar documentacion tecnica existente por todo codigo documentado que se toque.

Crear/actualizar:

- `API-Agente-Redactor-Respuesta.md`
- `Contrato-Borrador-Respuesta.md`
- `Configuracion-Agente-Redactor-Respuesta.md`
- `Orquestacion-RAG-Agente-Redactor-Respuesta.md`
- `Validacion-Borrador-Contra-Fuentes.md`
- `Persistencia-Auditoria-Agente-Redactor-Respuesta.md`
- `Pruebas-E2E-Agente-Redactor-Respuesta.md`
- `Diagramas/01-Casos-De-Uso.md`
- `Diagramas/02-Secuencia.md`
- `Diagramas/03-Estados.md`
- `Diagramas/04-Clases.md`

Cada documento debe incluir, segun aplique:

- endpoint.
- request/response.
- funciones.
- parametros.
- retorno.
- errores.
- observabilidad.
- pruebas.
- riesgos.
- ejemplos sanitizados.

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

- Endpoint oficial implementado.
- API documentada con Swagger/OpenAPI.
- Errores estandarizados y sanitizados.
- Logs estructurados sin datos sensibles.
- E2E cubre `draft`, `partial`, `insufficient_context` y seguridad.
- Documentacion tecnica actualizada.
- Pasan build, unit tests y pruebas focales.

## ENTREGABLE FINAL

- Archivos creados/modificados.
- Contrato API final.
- Evidencia de build.
- Evidencia de unit tests.
- Evidencia E2E.
- Documentacion actualizada.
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
