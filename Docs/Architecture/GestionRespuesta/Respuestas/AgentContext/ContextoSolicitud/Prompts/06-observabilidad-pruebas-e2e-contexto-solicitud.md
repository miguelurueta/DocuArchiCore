# Prompt 06 - Observabilidad, pruebas y E2E del contexto documental de solicitud

## ROL ESPERADO

Actua como arquitecto senior .NET/C# especializado en calidad, observabilidad, pruebas automatizadas y validacion E2E de APIs para tool-calling.

## CONTEXTO

El contexto documental de solicitud sera consumido por agentes mediante tool-calling. Debe ser rapido, seguro, trazable y estable.

## OBJETIVO

Implementar/validar:

- logs estructurados.
- metricas.
- unit tests.
- pruebas focales.
- E2E en `Tools/e2e-agent`.
- documentacion de evidencia.

## RESTRICCIONES CRITICAS

- No usar datos sensibles reales en tests.
- No exponer contenido documental en logs.
- No depender de servicios externos no controlados.
- No sleeps largos.
- No E2E fragil.
- Si se requiere BD real, documentar prerequisitos.

## ESTRUCTURA AFECTADA

Rutas canonicas enterprise:

- `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`
- `MiApp.DTOs/DTOs/<Dominio>/<Componente>/`
- `MiApp.Models/Models/<Dominio>/<Componente>/`
- `MiApp.Services/Service/<Dominio>/<Componente>/`
- `MiApp.Repository/Repositorio/<Dominio>/<Componente>/`
- `Tools/e2e-agent/`

Para este cambio:

- `<Dominio>`: `GestionCorrespondencia`
- `<Componente>`: `GestionSolicitud/AgentContext`

Contrato API a validar:

- `DocuArchi.Api/Controllers/GestionCorrespondencia/GestionSolicitud/AgentContext/SolicitudDocumentalContextController.cs`.
- `[ApiController]`.
- `[Authorize]`.
- `AppResponses<T>`.
- Swagger/OpenAPI.
- no SQL.
- no acceso directo a repositorios.
- delegar a service/use case.

Repositorios:

- `IDapperCrudEngine`, `DapperCrudEngine` y `QueryOptions`.
- consultas parametrizadas.
- sin Entity Framework.

Errores:

- `ErrorCatalog`, `ErrorDescriptor`, `ErrorResponseFactory`, `Sanitizacion`.
- `requestId`, `Code`, `UserMessage`.

## FLUJO OFICIAL

```text
Tests
  -> preparan dataset ra_contex_solic_*
  -> ejecutan indexacion/extraccion si aplica
  -> llaman API
  -> validan contrato tool-calling
  -> validan seguridad y observabilidad
```

## OBSERVABILIDAD OBLIGATORIA

Campos:

- `requestId`.
- `usuarioId`.
- `defaultDbAlias`.
- `radicado`.
- `idTareaWf`.
- `contextStatus`.
- `documentsFound`.
- `documentsReturned`.
- `documentsIndexed`.
- `documentsFailed`.
- `fragmentsReturned`.
- `durationMs`.
- `errorCode`.
- `metaStatus`.

No loguear tokens, passwords, connection strings, contenido documental, SQL sensible, bytes, paths fisicos ni texto extraido completo.

## PRUEBAS OBLIGATORIAS

Unit tests:

- controller.
- service.
- repository.
- indexing.
- extraction.

Casos minimos:

- `ready`.
- `partial`.
- `empty`.
- `failed`.
- `stale`.
- documento no soportado.
- documento pendiente.
- request sin identificador.
- request con solo `idTareaWf` resuelve `NombreGabinete`, `CampoRadicado` y `Radicado` efectivo.
- request con solo `idSolicitud` resuelve `NombreGabinete`, `CampoRadicado` y `Radicado` efectivo o falla con error funcional sanitizado.
- fallo de adapter antes de llamar `SolicitaDocumentosRelacionadosAsync(...)`.
- claim faltante.
- truncamiento por limites.
- sin bytes ni paths.
- sin URLs temporales.
- `stableSourceId` presente en documentos.
- `fragmentId` presente en fragmentos.
- `sourceCoverage` consistente con documentos y fragmentos retornados.
- no hay afirmaciones sin fuente en ejemplos de salida.

Pruebas de impacto:

- ejecutar `dotnet build`.
- ejecutar unit tests.
- ejecutar prueba focal por capa.

## E2E

Ruta:

```text
Tools/e2e-agent/
```

Escenarios:

1. Solicitud con documentos:
   - dataset con documentos relacionados.
   - indexar.
   - consultar API.
   - validar `ready`.

2. Solicitud sin documentos:
   - validar `empty`.

3. Documento pendiente/fallido:
   - validar `partial`.

4. Seguridad:
   - validar sin bytes, paths fisicos ni URLs temporales.

5. Tool-calling:
   - validar schema estable, arrays vacios, limites, `stableSourceId`, `fragmentId`, `missingData`, `warnings` y `sourceCoverage`.

6. Adapter documental:
   - preparar solicitud con `idTareaWf`/`idSolicitud`.
   - resolver gabinete/campo/radicado efectivo.
   - verificar que el request legacy se construye como `ListaDocumentosRadicadosTreeQueryRequestDto`.
   - verificar que no se duplica la consulta documental existente.

## DOCUMENTACION TECNICA OBLIGATORIA

Crear/actualizar:

- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/01-Resumen.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/02-Cambios-Tecnicos.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/05-Pruebas.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/05-Contratos-Api.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/06-Documento-Tecnico-Frontend.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/Diagramas/01-Casos-De-Uso.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/Diagramas/02-Secuencia.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/Diagramas/03-Estados.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/Diagramas/04-Clases.md`
- `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoSolicitud/Pruebas-E2E-Observabilidad-Contexto-Solicitud.md`

Debe incluir matriz de pruebas, comandos ejecutados, funciones, parametros, retorno, errores, evidencia y riesgos.

## CRITERIOS DE ACEPTACION

- Existe cobertura de observabilidad y E2E.
- La API cumple contrato enterprise.
- Los logs no exponen datos sensibles.
- El contrato tool-calling es estable.
- Pasan build, unit tests, pruebas focales y E2E.

## ENTREGABLE FINAL

- Matriz de pruebas.
- Evidencia de ejecucion.
- Resultado de build.
- Resultado de E2E.
- Riesgos residuales.
