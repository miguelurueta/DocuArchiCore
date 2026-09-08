# Prompt 03 - Indexacion de antecedentes del contexto relacionado del solicitante

## ROL ESPERADO

Actua como arquitecto senior .NET/C# especializado en workers, indexacion incremental, consistencia eventual, datos personales, auditoria y read models para IA.

## CONTEXTO

La API online de `SolicitanteRelatedContext` no debe consultar masivamente tablas/documentos fuente ni procesar archivos. Debe apoyarse en un read model de antecedentes indexados, filtrados por permisos y con datos minimizados.

Documento base:

```text
Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoSolicitante/Diseno-Contexto-Solicitante-Respuestas-IA.md
```

## OBJETIVO

Implementar indexacion controlada:

- identificar solicitantes en solicitudes/radicados/respuestas.
- normalizar identidad.
- calcular hashes.
- crear/actualizar `ra_context_solicitante_index`.
- crear/actualizar `ra_context_solicitante_case_link`.
- calcular `relationshipReason`.
- calcular `confidence`.
- registrar eventos y checkpoints.

## RESTRICCIONES CRITICAS

- No ejecutar indexacion masiva dentro de request HTTP.
- No leer documentos fisicos en la API online.
- No guardar datos personales completos si basta hash.
- No indexar casos no autorizados para el usuario final.
- No marcar duplicidad automaticamente.
- No fallar todo el lote por un caso defectuoso.
- No guardar bytes, paths ni URLs temporales.
- No introducir Entity Framework.

## ESTRUCTURA AFECTADA

Rutas canonicas:

- `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`
- `MiApp.Services/Service/<Dominio>/<Componente>/`
- `MiApp.Repository/Repositorio/<Dominio>/<Componente>/`
- `MiApp.Models/Models/<Dominio>/<Componente>/`
- `DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs`
- `Tools/e2e-agent/`

## RUTA ESPERADA DE LOS NUEVOS SERVICIOS

Services:

- `MiApp.Services/Service/GestionCorrespondencia/Solicitantes/AgentContext/ContextoSolicitante/Indexing/ISolicitanteRelatedContextIndexingService.cs`
- `MiApp.Services/Service/GestionCorrespondencia/Solicitantes/AgentContext/ContextoSolicitante/Indexing/SolicitanteRelatedContextIndexingService.cs`
- `MiApp.Services/Service/GestionCorrespondencia/Solicitantes/AgentContext/ContextoSolicitante/Indexing/ISolicitanteCaseCandidateProvider.cs`
- `MiApp.Services/Service/GestionCorrespondencia/Solicitantes/AgentContext/ContextoSolicitante/Indexing/SolicitanteCaseCandidateProvider.cs`
- `MiApp.Services/Service/GestionCorrespondencia/Solicitantes/AgentContext/ContextoSolicitante/Matching/ISolicitanteMatchScoringService.cs`
- `MiApp.Services/Service/GestionCorrespondencia/Solicitantes/AgentContext/ContextoSolicitante/Matching/SolicitanteMatchScoringService.cs`

Options:

- `SolicitanteRelatedContextIndexingOptions`.

DI:

- `DocuArchi.Api/Infrastructure/DependencyInjection/SolicitanteRelatedContextServiceCollectionExtensions.cs`.
- Program.cs debe limitarse a llamada de alto nivel: `builder.Services.Add<Modulo>(builder.Configuration)`.

Controller si se expone API administrativa:

- debe ubicarse bajo `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`.
- debe usar `[ApiController]`.
- debe usar `[Authorize]`.
- debe retornar `AppResponses<T>`.
- debe documentarse con Swagger/OpenAPI.
- no debe contener SQL.
- no debe acceder directo a repositorios.

## REPOSITORIOS

- Usar repositorios `ra_context_solicitante_*`.
- Usar `DapperCrudEngine` + `QueryOptions`.
- Toda consulta debe ser parametrizada.
- No introducir Entity Framework.
- No SQL en controller.

## FLUJO OFICIAL

```text
SolicitanteRelatedContextIndexingService
  -> obtiene candidatos de casos/radicados/respuestas
  -> normaliza identidad
  -> valida identificadores fuertes o senales suficientes
  -> calcula solicitante_key y hashes
  -> calcula relationshipReason
  -> calcula confidence
  -> upsert index
  -> upsert case_link
  -> registra eventos
  -> actualiza checkpoint
```

Orden de matching:

```text
1. Documento de identidad exacto
2. Id tercero/remitente/destinatario exacto
3. Correo exacto
4. Nombre normalizado + otro dato
5. Direccion normalizada + nombre
6. Similitud difusa de nombre solo como candidato debil
```

## OBSERVABILIDAD OBLIGATORIA

Logs:

- `requestId` o `correlationId`.
- `usuarioId` si aplica.
- `defaultDbAlias`.
- `processName`.
- `casesScanned`.
- `casesIndexed`.
- `casesSkipped`.
- `casesFailed`.
- `relationshipReason`.
- `confidence`.
- `durationMs`.
- `errorCode`.
- `metaStatus`.

No loguear:

- documento de identidad completo.
- correo completo.
- direccion completa.
- contenido documental.
- datos sensibles.
- SQL sensible.
- tokens.
- passwords.
- connection strings.
- bytes.
- paths fisicos.
- URLs temporales.

## PRUEBAS OBLIGATORIAS

Unit tests:

- caso con documento exacto -> indexa `confidence=alta`.
- caso con id tercero exacto -> indexa `confidence=alta`.
- caso con correo exacto -> indexa razon correcta.
- nombre similar sin identificador -> candidato debil.
- nombre similar con documento distinto -> no se trata como alta confianza.
- caso defectuoso -> evento failed sin romper lote.
- respeta limites.
- actualiza checkpoint.
- no guarda bytes, paths ni URLs temporales.

Pruebas focales:

- indexing service.
- candidate provider.
- match scoring service.
- checkpoint repository.

## E2E

En `Tools/e2e-agent/`:

- simular dataset de tres solicitantes.
- ejecutar indexacion.
- validar tablas `ra_context_solicitante_*`.
- consultar API y validar `ready`, `partial` o `empty`.
- documentar justificacion formal si no existe infraestructura viable.

## DOCUMENTACION TECNICA OBLIGATORIA DEL CAMBIO

Actualizar documentacion tecnica existente por todo codigo documentado que se toque.

Crear/actualizar:

- `Indexacion-Contexto-Solicitante.md`
- `Matching-Identidad-Solicitante.md`
- `Pruebas-Indexacion-Contexto-Solicitante.md`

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

- La indexacion no corre masivamente dentro del request online.
- Se priorizan identificadores fuertes.
- Se registran eventos/checkpoints.
- No se concluye duplicidad automaticamente.
- Pasan build, unit tests, prueba focal y E2E.

## ENTREGABLE FINAL

- Archivos creados/modificados.
- Flujo de indexacion.
- Resultado de pruebas.
- Documentacion actualizada.
- Riesgos residuales.
