# Prompt 04 - Indexacion incremental continua del contexto historico

## ROL ESPERADO

Actua como arquitecto senior .NET/C# especializado en workers incrementales, consistencia eventual, checkpoints y observabilidad.

## CONTEXTO

El backfill inicial no es suficiente porque `ra_respuesta_radicado` sigue creciendo. El sistema debe alimentar continuamente el contexto historico.

Actualmente no se confirma una fecha confiable de modificacion en `ra_respuesta_radicado`. Se requiere implementar o preparar soporte para una marca de modificacion.

Campo recomendado:

- `UPDATED_AT`
- o `FECHA_ACTUALIZACION_CONTEXTO`

Fallback inicial:

- `ID_RESPUESTA_RADICADO > ultimo_id_procesado`
- reconciliacion periodica de registros antiguos.

## OBJETIVO

Implementar la estrategia incremental:

- detectar nuevos registros;
- detectar cambios cuando exista campo de actualizacion;
- procesar anexos/documentos nuevos;
- actualizar read model;
- reconciliar registros antiguos.

## RESTRICCIONES CRITICAS

- No depender exclusivamente de `TRAMITE_DOCUMENTO`.
- No hacer scans completos frecuentes.
- No bloquear escritura operativa.
- No reprocesar documentos sin cambios.
- No borrar contexto antiguo sin politica de retencion.
- No asumir que todos los cambios llegan por el mismo flujo.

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

- `MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/Incremental/`

Repository:

- `MiApp.Repository/Repositorio/GestionCorrespondencia/GestionRespuesta/AgentContext/`

SQL:

- scripts para campo de modificacion si se aprueba.

API/Tool administrativo:

- No crear endpoint publico salvo autorizacion explicita.
- Si se crea controller administrativo en tarea separada, debe estar en `DocuArchi.Api/Controllers/GestionCorrespondencia/GestionRespuesta/AgentContext/`, usar `[ApiController]`, `[Authorize]`, `AppResponses<T>`, Swagger/OpenAPI, no SQL, no acceso directo a repositorios y delegar a service/use case.

Repository:

- Usar `IDapperCrudEngine`, `DapperCrudEngine` y `QueryOptions`.
- Toda consulta debe ser parametrizada.
- No introducir Entity Framework.

## FLUJO OFICIAL

```text
IncrementalWorker
  -> lee checkpoint
  -> busca nuevos por ID o actualizados por UPDATED_AT
  -> procesa lote
  -> guarda read model
  -> registra evento
  -> actualiza checkpoint

ReconciliationWorker
  -> toma ventana antigua
  -> recalcula hash/fuente
  -> actualiza si cambio
```

## REQUERIMIENTO DE CAMPO DE MODIFICACION

Si se implementa:

- agregar campo `UPDATED_AT` o `FECHA_ACTUALIZACION_CONTEXTO`.
- debe actualizarse cuando cambien:
  - estado;
  - aprobacion;
  - fecha respuesta;
  - documento respuesta;
  - anexos asociados;
  - metadata que afecte contexto.

Si no se implementa:

- usar checkpoint por `ID_RESPUESTA_RADICADO`.
- ejecutar reconciliacion programada.

## OBSERVABILIDAD OBLIGATORIA

Logs:

- `requestId` o `correlationId`.
- checkpoint anterior/nuevo.
- modo: `by_id`, `by_updated_at`, `reconciliation`.
- cantidad detectada.
- cantidad actualizada.
- cantidad omitida por hash igual.
- errores por etapa.
- `durationMs`.
- `errorCode`.
- `metaStatus`.

No loguear:

- contenido documental.
- paths fisicos.
- tokens.
- passwords.
- connection strings.
- SQL sensible.

Metricas sugeridas:

- lag incremental.
- registros pendientes.
- documentos pendientes.
- errores por tipo.

## PRUEBAS OBLIGATORIAS

Unit tests:

- detecta nuevos por ID.
- detecta actualizados por fecha si existe.
- no reprocesa hash igual.
- procesa cambios de anexos.
- reconciliacion detecta cambio antiguo.
- checkpoint no avanza si falla lote completo.

Integration tests:

- tabla fuente + read model con casos incremental.

Pruebas de impacto obligatorias:

- Ejecutar `dotnet build` del proyecto/solucion impactada.
- Ejecutar pruebas unitarias relacionadas.
- Ejecutar prueba focal de indexacion incremental.
- Ejecutar prueba focal de repositorios con `DapperCrudEngine` y `QueryOptions`.
- Si algun test existente falla por causa no relacionada, reportarlo con evidencia.

## E2E

En `Tools/e2e-agent`:

- ejecutar backfill inicial.
- insertar/simular nueva respuesta.
- ejecutar incremental.
- verificar contexto actualizado.
- simular cambio antiguo.
- ejecutar reconciliacion.
- verificar actualizacion.

## DOCUMENTACION TECNICA OBLIGATORIA

Ubicar documentacion existente, actualizar documentacion existente y solicitar ruta al usuario si no se encuentra la documentacion canonica.

Crear:

- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/01-Resumen.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/02-Cambios-Tecnicos.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/05-Pruebas.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/05-Contratos-Api.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/06-Documento-Tecnico-Frontend.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/Diagramas/01-Casos-De-Uso.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/Diagramas/02-Secuencia.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/Diagramas/03-Estados.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/Diagramas/04-Clases.md`
- `Docs/GestionCorrespondencia/Respuestas/AgentContext/ContextoHistorico/Indexacion-Incremental-Contexto-Respuestas.md`

Incluir:

- estrategia por ID.
- estrategia por fecha.
- reconciliacion.
- limites.
- riesgos.
- plan de migracion para campo `UPDATED_AT`.
- Swagger/OpenAPI esperado solo si se habilita API administrativa.
- funciones, parametros, retorno y errores.
- impacto en API/tool calling.

## CRITERIOS DE ACEPTACION

- Existe estrategia incremental para alimentar el contexto historico despues del backfill.
- El proceso detecta nuevos registros por `ID_RESPUESTA_RADICADO`.
- El proceso soporta deteccion por `UPDATED_AT` o `FECHA_ACTUALIZACION_CONTEXTO` cuando el campo sea aprobado.
- Existe reconciliacion periodica para cubrir cambios antiguos o fuentes sin fecha confiable.
- No se hacen scans completos frecuentes sobre `ra_respuesta_radicado`.
- No se bloquea la escritura operativa.
- No se reprocesan documentos cuando el hash/fuente no cambia.
- Los checkpoints evitan duplicados y permiten reintentos.
- Los repositorios usan `IDapperCrudEngine`, `DapperCrudEngine` y `QueryOptions`.
- Las consultas quedan parametrizadas y no se introduce Entity Framework.
- Si se crea API administrativa, mantiene `[ApiController]`, `[Authorize]`, `AppResponses<T>`, Swagger/OpenAPI, no SQL, no acceso directo a repositorios y delegar a service/use case.
- La observabilidad incluye `requestId`/`correlationId`, `durationMs`, `errorCode` y `metaStatus`.
- Los logs no exponen contenido documental, paths fisicos, tokens, passwords, connection strings ni SQL sensible.
- Pasan build, unit tests, prueba focal y E2E.

## ENTREGABLE FINAL

Entregar:

- Archivos creados/modificados.
- Resumen de estrategia incremental.
- Resumen de checkpoint y reconciliacion.
- Resultado de `dotnet build`.
- Resultado de pruebas unitarias, focales y E2E.
- Ruta de documentacion tecnica actualizada.
- Riesgos residuales.
