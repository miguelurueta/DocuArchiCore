# Prompt 01 - Diseno base y contratos del agente redactor de respuesta

## ROL ESPERADO

Actua como arquitecto senior .NET/C# y especialista en aplicaciones de IA generativa empresariales, tool-calling, RAG gobernado, auditoria y flujos human-in-the-loop dentro de DocuArchiCore.

Debes implementar solo la base contractual del componente `AgenteRedactorRespuesta`, sin generar documentos finales, sin radicar, sin enviar comunicaciones y sin modificar estados del tramite.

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

- `<Dominio>`: `GestionCorrespondencia/Respuestas`
- `<Componente>`: `AgentContext/AgenteRedactorRespuesta`
- `<Modulo>`: `AgenteRedactorRespuesta`

## RUTA ESPERADA DE LOS NUEVOS SERVICIOS

Controller:

- `DocuArchi.Api/Controllers/GestionCorrespondencia/Respuestas/AgentContext/AgenteRedactorRespuesta/AgenteRedactorRespuestaController.cs`

DTOs:

- `MiApp.DTOs/DTOs/GestionCorrespondencia/Respuestas/AgentContext/AgenteRedactorRespuesta/GenerateResponseDraftRequestDto.cs`
- `MiApp.DTOs/DTOs/GestionCorrespondencia/Respuestas/AgentContext/AgenteRedactorRespuesta/GenerateResponseDraftResponseDto.cs`
- `MiApp.DTOs/DTOs/GestionCorrespondencia/Respuestas/AgentContext/AgenteRedactorRespuesta/ResponseDraftDto.cs`
- `MiApp.DTOs/DTOs/GestionCorrespondencia/Respuestas/AgentContext/AgenteRedactorRespuesta/ResponseDraftSourceDto.cs`
- `MiApp.DTOs/DTOs/GestionCorrespondencia/Respuestas/AgentContext/AgenteRedactorRespuesta/ResponseDraftValidationDto.cs`
- `MiApp.DTOs/DTOs/GestionCorrespondencia/Respuestas/AgentContext/AgenteRedactorRespuesta/ResponseDraftLimitsDto.cs`

Services:

- `MiApp.Services/Service/GestionCorrespondencia/Respuestas/AgentContext/AgenteRedactorRespuesta/IAgenteRedactorRespuestaService.cs`
- `MiApp.Services/Service/GestionCorrespondencia/Respuestas/AgentContext/AgenteRedactorRespuesta/AgenteRedactorRespuestaService.cs`
- `MiApp.Services/Service/GestionCorrespondencia/Respuestas/AgentContext/AgenteRedactorRespuesta/IRespuestaDraftAgent.cs`
- `MiApp.Services/Service/GestionCorrespondencia/Respuestas/AgentContext/AgenteRedactorRespuesta/RespuestaDraftAgent.cs`

Models:

- `MiApp.Models/Models/GestionCorrespondencia/Respuestas/AgentContext/AgenteRedactorRespuesta/`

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
    "estado": "valid|warning|invalid",
    "hallazgos": []
  }
}
```

## OBSERVABILIDAD OBLIGATORIA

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

Unit tests controller:

- claim `defaulalias` faltante.
- claim `usuarioid` faltante.
- request sin identificador.
- request valido retorna `draft`.
- contexto parcial retorna `partial`.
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
- solicitud con documentos pendientes -> `partial`.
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
