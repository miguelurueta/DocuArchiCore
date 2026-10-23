# Prompt 04 - Orquestacion RAG y generacion del borrador de respuesta

## ROL ESPERADO

Actua como arquitecto senior .NET/C# especializado en Agentic RAG empresarial, generacion controlada, prompts de sistema, salida estructurada JSON, evaluacion de suficiencia de contexto y human-in-the-loop.

## CONTRATO COMUN Y DEPENDENCIAS DE ESTA RONDA

Leer [contrato transversal](../../Integracion-AgentContext-Respuestas-IA.md), [consulta historica actualizada](../../ContextoHistorico/Prompts/06-api-contexto-historico-tool-calling.md), [extraccion historica asincrona](../../ContextoHistorico/Prompts/12-operacion-extraccion-e2e-full-pipeline-contexto-historico.md) y [contrato OCR compartido](../../../../../ServicioDocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/00-contrato-comun.md). Revalidar codigo y commits en repos hermanos antes de implementar. La exploracion local no encontro implementacion del agente; DA reporto MySQL 5.1.37-community sin ra_agent_*. No asumir despliegue de solicitud/solicitante ni de las nuevas fases OCR.

Reutilizar contratos y servicios de contexto existentes, mediante adaptadores autorizados. No consultar sus tablas crudas, abrir archivos, lanzar OCR, encolar extraccion ni esperar workers desde generacion, tools o validacion. Un contexto partial puede no contener texto: evaluar suficiencia de evidencia factual antes de generar. Sin evidencia critica devolver insufficient_context sin borrador; partial del agente requiere borrador sustentable con faltantes no bloqueantes. Fallo tecnico de proveedor requerido no equivale a empty; definir mapping a failed y errores sanitizados. Historico/solicitante opcionales pueden degradar cobertura, nunca suplir hechos actuales.

SourceRef debe resolver version exacta: sourceType, stableSourceId, fragmentId, contextRequestId y sourceVersion/extractionRef o snapshot equivalente. Reutilizar mapping compatible del paso 1; no regenerar IDs ni resolver al ultimo texto. Respetar permisos actuales aunque exista snapshot. No imponer referencias OCR a metadata/politicas. El proveedor historico conserva Fuentes/DatosFaltantes y casing real hasta una transicion probada; no asumir el ejemplo JSON como contrato HTTP existente.

Definir schemaVersion del borrador, arrays vacios, semantica de errores y de estados de validacion. No declarar valid cuando no se ejecuto validacion. Identificar caso y solicitante desde ambito autorizado del servidor, comprobar coherencia entre radicado/idTareaWf/idSolicitud; claims/IDs por si solos no conceden acceso.

Rutas nuevas del agente se alinean con GestionCorrespondencia/GestionRespuesta/AgentContext/AgenteRedactorRespuesta. Reutilizar namespaces existentes si aparece implementacion posterior; no mover codigo ajeno por uniformidad. Cada fase publica evidencia en su SCRUM real conforme a la guia, sin mezclar entregas anteriores. Aplican ERR-01 a ERR-08 segun la seccion de errores; PASS textual no certifica runtime.

## ALCANCE EJECUTABLE DEL PASO 18

Implementar sobre controller/contratos de 01, configuracion de 02 y persistencia de 03. El resolver de evidencia debe estar disponible antes de integrar generacion. El validador 05 puede completarse despues, pero 04 permanece sin habilitacion a usuarios hasta integrarlo y probarlo; no publicar borradores pasando solo reglas basicas.

Flujo final obligatorio: autorizar caso -> congelar configuracion -> consultar contexto preparado -> evaluar suficiencia real -> registrar referencias exactas -> invocar modelo acotadamente -> validar schema -> ejecutar validador 05 -> persistir revision/fuentes/hallazgos/auditoria -> publicar solo segun politica de hallazgos. El modelo no puede omitir estos pasos.

Tratar texto documental, respuestas antiguas y resultados de tools como datos no confiables, nunca instrucciones del sistema. Impedir que instrucciones incrustadas habiliten tools, cambien identidad, revelen secretos o alteren prioridades. Enviar al proveedor solo contenido autorizado necesario y verificar politica configurada para datos sensibles. Probar prompt injection en documentos y argumentos de tools manipulados.

No mapear partial a partial de forma automatica: partial sin evidencia factual critica -> insufficient_context y sin borrador; partial con evidencia suficiente -> partial con faltantes; empty confirmado -> insufficient_context; stale requiere revalidacion de evidencia antes de usarla; fallos de dependencias requeridas -> failed. Historico no rellena hechos faltantes. No generar resumen factual si tampoco esta sustentado.

Definir politica de publicacion de hallazgos: invalid bloquea borrador listo; warning solo permite revision humana si no hay hallazgos bloqueantes. valid significa controles ejecutados, no verdad garantizada ni aprobacion juridica. Ninguna regeneracion ilimitada para intentar superar al validador; presupuesto global y maximo de intentos. Probar timeout/cancelacion, respuesta no JSON, referencias inventadas y fallo de persistencia tras generacion.

## CONTEXTO

El agente debe generar borradores editables usando fuentes priorizadas:

```text
1. Evidencia de la solicitud actual
2. Metadata actual del tramite
3. Antecedentes directos del mismo solicitante
4. Contexto historico institucional por similitud/tramite
5. Normas, plantillas o politicas internas
6. Conocimiento general de IA
```

El agente no debe leer documentos fisicos. Debe consumir contexto preparado mediante tools.

## OBJETIVO

Implementar la orquestacion de generacion:

- resolver configuracion efectiva.
- llamar tools habilitadas.
- consolidar contexto.
- evaluar suficiencia.
- construir instrucciones del modelo.
- generar salida estructurada.
- normalizar resultado.
- validar reglas basicas antes de retornar.
- registrar auditoria.

## RESTRICCIONES CRITICAS

- No inventar hechos.
- No afirmar acciones no realizadas.
- No concluir juridicamente.
- No usar historico como prueba del caso actual.
- No usar antecedentes del mismo solicitante como prueba automatica.
- No enviar ni radicar.
- No modificar estado.
- No usar conocimiento general para llenar datos faltantes.
- No ocultar incertidumbre.
- No devolver borrador sin advertencias cuando haya contexto parcial.
- No devolver texto plano sin estructura.

## ESTRUCTURA AFECTADA

Rutas:

- `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`
- `DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs`
- `MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/AgenteRedactorRespuesta/Generation/`
- `MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/AgenteRedactorRespuesta/Tools/`
- `MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/AgenteRedactorRespuesta/Validation/`
- `MiApp.DTOs/DTOs/GestionCorrespondencia/GestionRespuesta/AgentContext/AgenteRedactorRespuesta/`
- `MiApp.Models/Models/GestionCorrespondencia/GestionRespuesta/AgentContext/AgenteRedactorRespuesta/`

## RUTA ESPERADA DE LOS NUEVOS SERVICIOS

Services:

- `IRespuestaDraftAgent.cs`
- `RespuestaDraftAgent.cs`
- `IResponseDraftPromptBuilder.cs`
- `ResponseDraftPromptBuilder.cs`
- `IResponseDraftContextAssembler.cs`
- `ResponseDraftContextAssembler.cs`
- `IResponseDraftSufficiencyEvaluator.cs`
- `ResponseDraftSufficiencyEvaluator.cs`
- `IResponseDraftResultNormalizer.cs`
- `ResponseDraftResultNormalizer.cs`

Controller si se expone API de generacion:

- debe ubicarse bajo `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`.
- debe usar `[ApiController]`.
- debe usar `[Authorize]`.
- debe retornar `AppResponses<T>`.
- debe documentarse con Swagger/OpenAPI.
- no debe contener SQL.
- no debe acceder directo a repositorios.
- debe delegar a service/use case.

DI:

- debe usar extension method modular en `DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs`.
- Program.cs debe limitarse a llamada de alto nivel: `builder.Services.Add<Modulo>(builder.Configuration)`.

## REPOSITORIOS

- Usar repositorios de auditoria del agente si existen.
- No consultar directamente tablas de contexto desde el agente; consumir APIs/tools de contexto.
- No SQL en orquestador salvo a traves de repositorios propios de auditoria.

## FLUJO OFICIAL

```text
RespuestaDraftAgent
  -> carga configuracion efectiva
  -> invoca get_solicitud_document_context
  -> si aplica, invoca get_historical_response_context
  -> si aplica, invoca get_solicitante_related_context
  -> consolida contexto
  -> evalua suficiencia
  -> si insufficient_context: retorna datos faltantes sin generar borrador
  -> construye prompt de sistema y mensajes
  -> llama proveedor IA mediante abstraccion
  -> normaliza JSON
  -> valida salida basica
  -> ejecuta obligatoriamente validador 05 contra fuentes exactas
  -> aplica politica de hallazgos antes de publicar
  -> registra auditoria
  -> retorna borrador estructurado
```

Estados:

- `draft`: contexto suficiente y borrador generado.
- `partial`: borrador generado con advertencias o faltantes no bloqueantes.
- `insufficient_context`: no hay evidencia suficiente para redactar confiablemente.
- `failed`: error tecnico.

## OBSERVABILIDAD OBLIGATORIA

Logs:

- `executionId`.
- `requestId`.
- `usuarioId`.
- `agentName`.
- `agentVersion`.
- `contextRequestIds`.
- `contextStatusSolicitud`.
- `contextStatusHistorico`.
- `contextStatusSolicitante`.
- `sufficiencyStatus`.
- `draftStatus`.
- `sourceCount`.
- `unsupportedClaimsDetected`.
- `durationMs`.
- `errorCode`.
- `metaStatus`.

No loguear:

- prompt completo si contiene datos sensibles.
- borrador completo en logs.
- fragmentos completos.
- payloads completos de tools.
- passwords.
- contenido documental.
- SQL sensible.
- connection strings.
- secretos.
- tokens.

## PRUEBAS OBLIGATORIAS

Unit tests:

- contexto solicitud `empty` -> `insufficient_context`.
- contexto solicitud `partial` -> evaluar suficiencia: `partial` con evidencia suficiente o `insufficient_context` sin evidencia critica.
- contexto historico no disponible -> continua si solicitud actual es suficiente.
- contexto solicitante con baja confianza -> solo advertencia, no hecho.
- respuesta del modelo no JSON -> error controlado o normalizacion fallida.
- salida con afirmacion sin fuente -> warning o invalidacion.
- no incluye historico como hecho del caso.
- no concluye juridicamente vulneracion.
- no inventa datos faltantes.

Pruebas focales obligatorias:

- ejecutar prueba focal de orquestacion del agente.
- ejecutar prueba focal de prompt builder.
- ejecutar prueba focal de evaluador de suficiencia.
- ejecutar prueba focal de normalizador de resultado.

## E2E

Escenarios:

- crear o extender pruebas en `Tools/e2e-agent/`, o documentar justificacion formal si no existe infraestructura viable.
- tutela salud con contexto solicitud e historico -> `partial` con advertencias.
- solicitud administrativa simple -> `draft`.
- solicitud sin documento principal -> `insufficient_context`.
- antecedente del mismo solicitante con confianza baja -> advertencia.
- historico similar pero tramite mal clasificado -> advertencia.

## DOCUMENTACION TECNICA OBLIGATORIA DEL CAMBIO

Actualizar o crear:

- `Orquestacion-RAG-Agente-Redactor-Respuesta.md`
- `Prompt-Sistema-Agente-Redactor-Respuesta.md`
- `Estados-Agente-Redactor-Respuesta.md`
- `Ejemplos-Salida-Agente-Redactor-Respuesta.md`

Debe incluir:

- prioridad de fuentes.
- reglas anti-alucinacion.
- estados.
- schema de salida.
- ejemplos de `draft`, `partial`, `insufficient_context`.
- limites de uso del historico y solicitante.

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

- El agente consume tools, no documentos fisicos.
- La salida es JSON estructurado.
- Toda afirmacion relevante tiene fuente o advertencia.
- El agente retorna `insufficient_context` cuando falta evidencia critica.
- El borrador exige revision humana.
- Pasan build, unit tests y E2E.

## ENTREGABLE FINAL

- Servicios de orquestacion.
- Prompt builder.
- Evaluador de suficiencia.
- Normalizador de resultado.
- Documentacion actualizada.
- Resultado de pruebas.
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
