# Prompt 07 - Gobierno, calidad y operacion del contexto historico

## ROL ESPERADO

Actua como arquitecto senior .NET/C#, especialista en gobierno de datos, operacion productiva, calidad de contexto para IA generativa y sistemas documentales enterprise.

Debes disenar e implementar las reglas de gobierno, calidad, retencion, operacion y confiabilidad del componente de contexto historico de respuestas. Este componente no formula respuestas y no ejecuta acciones transaccionales; solo consolida, califica y entrega contexto historico para consumo por tool calling.

## CONTEXTO

Ya existe diseno dividido para:

- contratos base.
- persistencia/read model.
- backfill historico.
- indexacion incremental.
- extraccion documental.
- API para tool calling.
- observabilidad, pruebas y E2E.

Falta cerrar el diseno operativo y de gobierno:

- cuando un contexto es confiable.
- cuando debe marcarse `ready`, `partial`, `empty`, `stale` o `failed`.
- como priorizar historicos.
- como detectar posible mala clasificacion por `TRAMITE_DOCUMENTO`.
- como manejar retencion, versionado y reconstruccion del read model.
- como auditar reintentos, pausas, reanudaciones y reprocesos.

Fuente principal:

- Tabla `ra_respuesta_radicado`.
- Volumen aproximado: 500.000 registros y creciendo.
- `TRAMITE_DOCUMENTO` agrupa por tipo de tramite, pero puede estar mal clasificado por el usuario.
- `FECHA_RESPUESTA != NULL` identifica respuesta efectiva.
- `ID_IMAGEN_RESPUESTA` permite resolver documento principal en gabinete `IMP03GESTIONTMP`.

## OBJETIVO

Disenar e implementar la capa de gobierno, calidad y operacion del contexto historico:

- politica de estados del contexto.
- score de completitud/calidad.
- reglas de priorizacion.
- reglas de deteccion de posible mala clasificacion.
- politica de retencion y versionado.
- controles de reindexacion y reconstruccion.
- tablero/auditoria tecnica de operacion si aplica.
- reglas de gobierno para APIs administrativas internas de construccion, reindexacion, reconciliacion, estado y reintentos.

## RESTRICCIONES CRITICAS

- No generar respuestas con IA.
- No ejecutar acciones transaccionales.
- No modificar documentos fuente.
- No depender exclusivamente de `TRAMITE_DOCUMENTO`.
- No borrar contexto sin politica de retencion aprobada.
- No guardar bytes documentales.
- No guardar paths fisicos en contratos publicos.
- No exponer contenido documental sensible en logs.
- No introducir busqueda semantica/embeddings como dependencia obligatoria en esta fase.
- Si se propone busqueda semantica, debe quedar como fase opcional, desacoplada y gobernada por filtros estructurados/permisos/read model.

## ESTRUCTURA AFECTADA

Rutas canonicas enterprise que deben respetarse:

- `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`
- `MiApp.DTOs/DTOs/<Dominio>/<Componente>/`
- `MiApp.Models/Models/<Dominio>/<Componente>/`
- `MiApp.Services/Service/<Dominio>/<Componente>/`
- `MiApp.Repository/Repositorio/<Dominio>/<Componente>/`
- `Tools/e2e-agent/`

Para este cambio:

- `<Dominio>`: `GestionCorrespondencia`
- `<Componente>`: `GestionRespuesta/AgentContext`

Services:

- `MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/Governance/IRespuestaHistoricalContextGovernanceService.cs`
- `MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/Governance/RespuestaHistoricalContextGovernanceService.cs`

Models/DTOs:

- `MiApp.Models/Models/GestionCorrespondencia/AgentContext/`
- `MiApp.DTOs/DTOs/GestionCorrespondencia/GestionRespuesta/AgentContext/`

Repository:

- `MiApp.Repository/Repositorio/GestionCorrespondencia/GestionRespuesta/AgentContext/`
- Usar `IDapperCrudEngine`, `DapperCrudEngine` y `QueryOptions`.
- Toda consulta debe ser parametrizada.
- No introducir Entity Framework.

API administrativa opcional:

- No exponer endpoints administrativos como tools del agente.
- No mezclar operaciones administrativas con la API de consulta `POST api/GestionCorrespondencia/respuestas/contexto-historico`.
- Si se habilita controller administrativo, debe seguir el prompt `09-api-operativa-indexacion-contexto-historico.md`.
- Debe estar en `DocuArchi.Api/Controllers/GestionCorrespondencia/GestionRespuesta/AgentContext/`, usar `[ApiController]`, `[Authorize]`, `AppResponses<T>`, Swagger/OpenAPI, no SQL, no acceso directo a repositorios y delegar a service/use case.
- Debe exigir rol/permiso tecnico y auditar `reason`, `operationId`, `requestId`, usuario y alias.

Errores:

- Usar `ErrorCatalog`, `ErrorDescriptor`, `ErrorResponseFactory` y `Sanitizacion`.
- Todo error funcional debe incluir `requestId`, `Code` y `UserMessage`.

## FLUJO OFICIAL

```text
Backfill / Incremental / Extraccion
  -> actualiza read model
  -> GovernanceService
     -> calcula contextStatus
     -> calcula qualityScore/completenessScore
     -> detecta stale/partial/failed
     -> detecta posible mala clasificacion
     -> registra evento de gobierno
  -> API contexto
     -> entrega estado, advertencias y evidencia
```

## REGLAS DE ESTADO

Definir reglas deterministicas para:

- `ready`: contexto suficiente, documentos principales procesados o no requeridos, sin errores bloqueantes.
- `partial`: hay contexto util, pero faltan documentos, anexos o extraccion.
- `empty`: no hay historicos compatibles con los filtros.
- `stale`: el read model esta atrasado contra fuente o checkpoint.
- `failed`: hubo error tecnico que impide confiar en el contexto.

Cada estado debe tener:

- regla de entrada.
- regla de salida.
- metadata minima.
- impacto en tool calling.
- mensaje tecnico y mensaje de usuario si aplica.

## CALIDAD Y PRIORIZACION

Definir:

- `qualityScore`.
- `completenessScore`.
- `freshnessScore`.
- `classificationConfidence`.

Priorizar historicos por:

- coincidencia exacta por `idRespuestaRadicado`.
- coincidencia por `idTareaWf`.
- coincidencia por `radicado`.
- coincidencia por `TRAMITE_DOCUMENTO`.
- fecha de respuesta mas reciente.
- existencia de documento principal.
- existencia de anexos.
- estado exitoso de extraccion.

No usar `TRAMITE_DOCUMENTO` como identificador unico.

## MALA CLASIFICACION Y BUSQUEDA SEMANTICA

Como el usuario puede clasificar mal el tramite:

- detectar historicos candidatos en otros `TRAMITE_DOCUMENTO`.
- devolver advertencia `possibleMisclassification`.
- incluir `candidateTramites`.
- no cambiar automaticamente el tramite fuente.

Busqueda semantica/embeddings:

- queda como fase opcional.
- no debe ser dependencia para el MVP.
- si se disena, debe implementarse como RAG hibrido gobernado: primero se delimita el universo por permisos, metadata, `TRAMITE_DOCUMENTO`, radicado, tarea o respuesta; despues se aplica recuperacion semantica sobre fragmentos autorizados.
- debe indicar que texto se vectoriza, donde se almacena, como se versiona y como se combina con filtros relacionales.
- no debe recuperar libremente sobre todo el corpus documental.
- no requiere motor especial en esta fase; el MVP puede operar con read model relacional y reglas deterministicas.

## RETENCION Y VERSIONADO

Definir:

- cuanto tiempo conservar resumenes y fragmentos.
- cuando purgar eventos operativos antiguos.
- como versionar algoritmo de extraccion y scoring.
- como marcar registros para reindexacion.
- como reconstruir el read model desde fuente sin perder auditoria.
- como manejar documentos fuente eliminados o no disponibles.

## OBSERVABILIDAD OBLIGATORIA

Logs/eventos:

- `requestId` o `correlationId`.
- `usuarioId` si aplica.
- `idRespuestaRadicado`.
- `contextStatus`.
- `qualityScore`.
- `completenessScore`.
- `freshnessScore`.
- `classificationConfidence`.
- `possibleMisclassification`.
- `stableSourceId` y `fragmentId` en eventos donde aplique.
- `durationMs`.
- `errorCode`.
- `metaStatus`.

No loguear:

- tokens.
- passwords.
- connection strings.
- contenido documental.
- SQL sensible.
- bytes.
- paths fisicos.
- texto extraido completo.

## PRUEBAS OBLIGATORIAS

Unit tests:

- estado `ready`.
- estado `partial`.
- estado `empty`.
- estado `stale`.
- estado `failed`.
- score bajo por documentos pendientes.
- score bajo por extraccion fallida.
- posible mala clasificacion por candidatos en otro tramite.
- priorizacion por `idRespuestaRadicado`, `idTareaWf`, `radicado` y `TRAMITE_DOCUMENTO`.
- retencion no borra registros sin politica aprobada.

Repository tests:

- consultas con `DapperCrudEngine` y `QueryOptions`.
- filtros parametrizados.
- eventos de gobierno.

Pruebas de impacto obligatorias:

- Ejecutar `dotnet build` del proyecto/solucion impactada.
- Ejecutar unit tests.
- Ejecutar prueba focal de governance/service/repository.
- Si algun test existente falla por causa no relacionada, reportarlo con evidencia.

## E2E

Crear o extender pruebas en:

```text
Tools/e2e-agent/
```

Escenarios:

1. Contexto confiable:
   - dataset con respuesta efectiva, documento procesado y anexos.
   - validar `ready` y scores altos.

2. Contexto parcial:
   - documento pendiente o extractor fallido.
   - validar `partial` y advertencias.

3. Contexto atrasado:
   - checkpoint atrasado o fuente mas nueva que read model.
   - validar `stale`.

4. Mala clasificacion:
   - historico relevante en otro `TRAMITE_DOCUMENTO`.
   - validar `possibleMisclassification` y `candidateTramites`.

5. Seguridad:
   - validar que no se exponen bytes, paths fisicos ni contenido documental completo.

## DOCUMENTACION TECNICA OBLIGATORIA

Ubicar documentacion existente, actualizar documentacion existente y solicitar ruta al usuario si no se encuentra la documentacion canonica.

Crear o actualizar:

- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/01-Resumen.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/02-Cambios-Tecnicos.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/05-Pruebas.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/05-Contratos-Api.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/06-Documento-Tecnico-Frontend.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/Diagramas/01-Casos-De-Uso.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/Diagramas/02-Secuencia.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/Diagramas/03-Estados.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/Diagramas/04-Clases.md`
- `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoHistorico/Gobierno-Calidad-Operacion-Contexto-Historico.md`

Debe incluir:

- estados y transiciones.
- criterios de calidad.
- reglas de priorizacion.
- reglas de mala clasificacion.
- politica de retencion.
- politica de versionado/reindexacion.
- Swagger/OpenAPI esperado solo si se habilita API administrativa.
- funciones, parametros, retorno y errores.

## CRITERIOS DE ACEPTACION

- Existe diseno e implementacion de gobierno/calidad/operacion del contexto historico.
- `contextStatus` tiene reglas deterministicas para `ready`, `partial`, `empty`, `stale` y `failed`.
- Existen scores de calidad, completitud, frescura y confianza de clasificacion.
- `TRAMITE_DOCUMENTO` no se usa como identificador unico.
- Existe deteccion de posible mala clasificacion sin modificar la fuente.
- La busqueda semantica queda definida como fase opcional, no obligatoria para MVP.
- La busqueda semantica, si se habilita, queda definida como RAG hibrido gobernado y acotado por filtros estructurados.
- Existe politica de retencion, versionado y reindexacion.
- Los repositorios usan `IDapperCrudEngine`, `DapperCrudEngine` y `QueryOptions`.
- Las consultas quedan parametrizadas y no se introduce Entity Framework.
- Si se crea API administrativa, mantiene `[ApiController]`, `[Authorize]`, `AppResponses<T>`, Swagger/OpenAPI, no SQL, no acceso directo a repositorios y delegar a service/use case.
- Los errores usan `ErrorCatalog`, `ErrorDescriptor`, `ErrorResponseFactory`, `Sanitizacion`, `requestId`, `Code` y `UserMessage`.
- La observabilidad incluye `requestId`, `usuarioId`, `durationMs`, `errorCode` y `metaStatus`.
- Los logs no exponen tokens, passwords, connection strings, contenido documental, SQL sensible, bytes, paths fisicos ni texto extraido completo.
- Pasan build, unit tests, prueba focal y E2E.

## ENTREGABLE FINAL

Entregar:

- Archivos creados/modificados.
- Matriz de estados del contexto.
- Reglas de calidad y priorizacion.
- Politica de retencion/versionado/reindexacion.
- Resultado de `dotnet build`.
- Resultado de unit tests, pruebas focales y E2E.
- Ruta de documentacion tecnica actualizada.
- Riesgos residuales.
