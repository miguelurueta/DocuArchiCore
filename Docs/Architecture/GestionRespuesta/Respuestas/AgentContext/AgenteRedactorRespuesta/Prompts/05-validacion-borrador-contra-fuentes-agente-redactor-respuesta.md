# Prompt 05 - Validacion del borrador contra fuentes

## ROL ESPERADO

Actua como arquitecto senior .NET/C# especialista en validacion de salidas IA, trazabilidad RAG, control de alucinaciones, auditoria y revision humana asistida.

## CONTRATO COMUN Y DEPENDENCIAS DE ESTA RONDA

Leer [contrato transversal](../../Integracion-AgentContext-Respuestas-IA.md), [consulta historica actualizada](../../ContextoHistorico/Prompts/06-api-contexto-historico-tool-calling.md), [extraccion historica asincrona](../../ContextoHistorico/Prompts/12-operacion-extraccion-e2e-full-pipeline-contexto-historico.md) y [contrato OCR compartido](../../../../../ServicioDocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/00-contrato-comun.md). Revalidar codigo y commits en repos hermanos antes de implementar. La exploracion local no encontro implementacion del agente; DA reporto MySQL 5.1.37-community sin ra_agent_*. No asumir despliegue de solicitud/solicitante ni de las nuevas fases OCR.

Reutilizar contratos y servicios de contexto existentes, mediante adaptadores autorizados. No consultar sus tablas crudas, abrir archivos, lanzar OCR, encolar extraccion ni esperar workers desde generacion, tools o validacion. Un contexto partial puede no contener texto: evaluar suficiencia de evidencia factual antes de generar. Sin evidencia critica devolver insufficient_context sin borrador; partial del agente requiere borrador sustentable con faltantes no bloqueantes. Fallo tecnico de proveedor requerido no equivale a empty; definir mapping a failed y errores sanitizados. Historico/solicitante opcionales pueden degradar cobertura, nunca suplir hechos actuales.

SourceRef debe resolver version exacta: sourceType, stableSourceId, fragmentId, contextRequestId y sourceVersion/extractionRef o snapshot equivalente. Reutilizar mapping compatible del paso 1; no regenerar IDs ni resolver al ultimo texto. Respetar permisos actuales aunque exista snapshot. No imponer referencias OCR a metadata/politicas. El proveedor historico conserva Fuentes/DatosFaltantes y casing real hasta una transicion probada; no asumir el ejemplo JSON como contrato HTTP existente.

Definir schemaVersion del borrador, arrays vacios, semantica de errores y de estados de validacion. No declarar valid cuando no se ejecuto validacion. Identificar caso y solicitante desde ambito autorizado del servidor, comprobar coherencia entre radicado/idTareaWf/idSolicitud; claims/IDs por si solos no conceden acceso.

Rutas nuevas del agente se alinean con GestionCorrespondencia/GestionRespuesta/AgentContext/AgenteRedactorRespuesta. Reutilizar namespaces existentes si aparece implementacion posterior; no mover codigo ajeno por uniformidad. Cada fase publica evidencia en su SCRUM real conforme a la guia, sin mezclar entregas anteriores. Aplican ERR-01 a ERR-08 segun la seccion de errores; PASS textual no certifica runtime.

## ALCANCE EJECUTABLE DEL PASO 19

Validar contra evidencia exacta consultada mediante resolver autorizado comun, no contra ultima version ni texto suministrado libremente por cliente/modelo. Comprobar sourceVersion/extractionRef o snapshot, identidad/ambito, retencion y permisos actuales. Fuente expirada, eliminada o version no recuperable produce hallazgo no resoluble y nunca valid por omision. No leer originales ni disparar OCR para resolverla.

Vincular validationId, validatorVersion y resultado a draftId/revision/hash y al conjunto de referencias. Edicion invalida validacion anterior; una respuesta tardia del validador no valida otra revision. Revalidar antes de publicar y evitar revelar contenido revocado en hallazgos. El resolver no es un segundo extractor ni otro proveedor de contexto.

Definir severidad y efecto de cada hallazgo, separando existencia de cita de soporte semantico de la afirmacion. Una coincidencia textual o una validacion del mismo modelo no garantiza veracidad. Registrar alcance/limitaciones del metodo y estado no evaluado cuando no haya borrador; falta/fallo del validador no produce valid. Mantener catalogo de hallazgos existente y mapping compatible.

Pruebas obligatorias: fuente correcta con afirmacion no sustentada, fragmento/version equivocados, reindexacion concurrente, permisos revocados, snapshot expirado, contexto truncado, edicion de borrador durante validacion e instrucciones maliciosas en evidencia. Integrar obligatoriamente con 04 antes de habilitacion; no dejar llamada a criterio del modelo.

## CONTEXTO

El agente debe validar el borrador antes de presentarlo al usuario. La validacion no reemplaza revision juridica ni aprobacion humana; reduce riesgo detectando afirmaciones sin soporte, mal uso de historico y datos inventados.

Tool conceptual:

```text
validate_response_against_context
```

## OBJETIVO

Implementar validacion estructurada:

- verificar fuentes citadas.
- detectar afirmaciones sin soporte.
- detectar fechas, nombres, entidades o obligaciones no presentes en contexto.
- detectar conclusiones juridicas indebidas.
- detectar uso de historico como hecho actual.
- detectar antecedentes del solicitante tratados como mismos hechos.
- producir hallazgos estructurados.
- actualizar `validacion` en la salida.

## RESTRICCIONES CRITICAS

- No aprobar automaticamente.
- No corregir inventando informacion.
- No ocultar hallazgos.
- No eliminar advertencias criticas.
- No considerar historico como evidencia directa del caso.
- No considerar `misma persona` como `mismos hechos`.
- No guardar payloads sensibles completos.
- No exponer fuentes no autorizadas.

## ESTRUCTURA AFECTADA

Rutas:

- `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`
- `DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs`
- `MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/AgenteRedactorRespuesta/Validation/`
- `MiApp.DTOs/DTOs/GestionCorrespondencia/GestionRespuesta/AgentContext/AgenteRedactorRespuesta/Validation/`
- `MiApp.Models/Models/GestionCorrespondencia/GestionRespuesta/AgentContext/AgenteRedactorRespuesta/Validation/`

## RUTA ESPERADA DE LOS NUEVOS SERVICIOS

Services:

- `IResponseDraftValidationService.cs`
- `ResponseDraftValidationService.cs`
- `IResponseDraftClaimExtractor.cs`
- `ResponseDraftClaimExtractor.cs`
- `IResponseDraftSourceMatcher.cs`
- `ResponseDraftSourceMatcher.cs`
- `IResponseDraftRiskClassifier.cs`
- `ResponseDraftRiskClassifier.cs`

DTOs/modelos:

- `ResponseDraftValidationRequestDto.cs`
- `ResponseDraftValidationResponseDto.cs`
- `ResponseDraftValidationFindingDto.cs`
- `ResponseDraftClaimDto.cs`
- `ResponseDraftSourceMatchDto.cs`

Controller si se expone API de validacion:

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

- Persistir validaciones mediante repositorio de auditoria si existe.
- No consultar tablas crudas de contexto; usar los contextos usados en la ejecucion o sus `contextRequestIds`.
- No SQL en controller.

## FLUJO OFICIAL

```text
ResponseDraftValidationService
  -> recibe borrador, fuentes usadas y contextos usados
  -> extrae claims verificables
  -> compara claims contra fragmentos y metadata
  -> clasifica hallazgos
  -> calcula estado valid|warning|invalid
  -> persiste validacion
  -> retorna resultado estructurado
```

Tipos de hallazgo:

```text
unsupported_claim
unsupported_detail
missing_source
historical_context_used_as_current_fact
weak_solicitante_match_used_as_fact
legal_conclusion_without_review
medical_detail_not_supported
action_not_performed
sensitive_data_risk
source_not_found
truncated_context
```

## OBSERVABILIDAD OBLIGATORIA

Logs:

- `validationId`.
- `draftId`.
- `executionId`.
- `usuarioId`.
- `claimsDetected`.
- `claimsSupported`.
- `findingsCount`.
- `validationStatus`.
- `durationMs`.
- `errorCode`.
- `metaStatus`.

No loguear:

- borrador completo.
- fragmentos completos.
- datos sensibles no necesarios.
- payloads completos.
- passwords.
- contenido documental.
- SQL sensible.
- connection strings.
- secretos.
- tokens.

## PRUEBAS OBLIGATORIAS

Unit tests:

- borrador con fuentes validas -> `valid`.
- afirmacion sin fuente -> `warning` o `invalid`.
- fecha inventada -> `unsupported_detail`.
- conclusion juridica fuerte -> `legal_conclusion_without_review`.
- historico usado como hecho actual -> hallazgo.
- antecedente solicitante debil usado como hecho -> hallazgo.
- fuente inexistente -> `missing_source`.
- contexto truncado -> warning.

Pruebas focales obligatorias:

- ejecutar prueba focal de `ResponseDraftValidationService`.
- ejecutar prueba focal de `ResponseDraftClaimExtractor`.
- ejecutar prueba focal de `ResponseDraftSourceMatcher`.
- ejecutar prueba focal de `ResponseDraftRiskClassifier`.

## E2E

Escenarios:

- crear o extender pruebas en `Tools/e2e-agent/`, o documentar justificacion formal si no existe infraestructura viable.
- borrador tutela salud con datos faltantes -> `warning`.
- borrador que afirma medicamento no presente -> `invalid`.
- borrador que dice "se autorizo" sin evidencia -> `action_not_performed`.
- borrador con fuente historica usada solo como tono -> valido con advertencia informativa.

## DOCUMENTACION TECNICA OBLIGATORIA DEL CAMBIO

Actualizar o crear:

- `Validacion-Borrador-Contra-Fuentes.md`
- `Catalogo-Hallazgos-Validacion-Borrador.md`
- `Matriz-Riesgos-Alucinacion-Agente-Redactor.md`

Debe incluir:

- tipos de hallazgo.
- reglas.
- ejemplos.
- limites.
- relacion con revision humana.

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

- Existe validacion estructurada.
- Los hallazgos son trazables.
- El borrador no se presenta como seguro si hay claims sin soporte.
- La validacion no reemplaza aprobacion humana.
- Pasan build, unit tests y E2E.

## ENTREGABLE FINAL

- Servicios de validacion.
- DTOs/modelos.
- Persistencia de validacion si aplica.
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
