# Prompt 05 - API de contexto documental de solicitud para tool-calling

## ROL ESPERADO

Actua como arquitecto senior .NET/C# y especialista en diseno de APIs para tools de agentes de IA generativa.

## CONTEXTO

El agente generador necesita una tool rapida y deterministica para obtener contexto documental de la solicitud actual. La API debe leer contexto persistido en `ra_contex_solic_*` y no abrir documentos fisicos masivamente.

## OBJETIVO

Implementar:

```http
POST api/GestionCorrespondencia/solicitudes/contexto-documental
```

Retornar:

```text
AppResponses<SolicitudDocumentalContextResponseDto>
```

## RESTRICCIONES CRITICAS

- No generar respuestas.
- No ejecutar acciones transaccionales.
- No leer archivos fisicos masivamente.
- No devolver bytes.
- No devolver paths fisicos.
- No devolver URLs temporales en el contrato de contexto IA.
- No retornar texto completo sin limites.
- No SQL en controller.
- No repository directo en controller.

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

## RUTA ESPERADA DE LOS NUEVOS SERVICIOS

Controller:

- `DocuArchi.Api/Controllers/GestionCorrespondencia/GestionSolicitud/AgentContext/SolicitudDocumentalContextController.cs`

Service:

- `MiApp.Services/Service/GestionCorrespondencia/GestionSolicitud/AgentContext/ISolicitudDocumentalContextService.cs`
- `MiApp.Services/Service/GestionCorrespondencia/GestionSolicitud/AgentContext/SolicitudDocumentalContextService.cs`

## REPOSITORIOS

- Leer `ra_contex_solic_*`.
- Reutilizar funcion existente si debe listar metadata faltante.
- Usar `IDapperCrudEngine`, `DapperCrudEngine` y `QueryOptions`.
- Toda consulta debe ser parametrizada.
- No introducir Entity Framework.

## FLUJO OFICIAL

```text
Controller
  -> valida [Authorize]
  -> valida claims
  -> valida request
  -> Service
     -> consulta context_index
     -> consulta document_index
     -> consulta fragments
     -> aplica limites
     -> arma contrato tool-calling
  -> AppResponses<T>
```

## CONTRATO DE RESPUESTA TOOL-CALLING

El contrato debe retornar arrays vacios y nunca `null` en colecciones. Debe incluir como minimo:

```json
{
  "contextStatus": "ready|partial|empty|failed|stale",
  "requestId": "ctx-solic-...",
  "solicitud": {
    "radicado": "...",
    "idTareaWf": 0,
    "idSolicitud": 0
  },
  "documents": [
    {
      "sourceType": "solicitud",
      "documentId": 0,
      "stableSourceId": "solicitud:{gabinete}:{idDocumento}",
      "cabinet": "...",
      "fileName": "...",
      "documentType": "...",
      "extension": ".pdf",
      "extractionStatus": "ready|partial|pending|failed|unsupported",
      "summary": "Texto sanitizado y limitado",
      "fragments": [
        {
          "fragmentId": "solicitud:{gabinete}:{idDocumento}:{sequence}",
          "page": 1,
          "text": "Fragmento sanitizado y limitado"
        }
      ]
    }
  ],
  "missingData": [],
  "warnings": [],
  "limits": {
    "maxDocuments": 20,
    "maxFragmentsPerDocument": 5,
    "truncated": false
  },
  "sourceCoverage": {
    "documentsFound": 0,
    "documentsReturned": 0,
    "documentsWithFragments": 0,
    "documentsPending": 0,
    "documentsFailed": 0
  }
}
```

Reglas de uso por agentes:

- La solicitud actual es fuente factual primaria del caso.
- Cada hecho relevante usado en un borrador debe poder rastrearse a `stableSourceId` y, cuando aplique, `fragmentId`.
- No afirmar detalles no incluidos en fragmentos o metadata.
- No concluir que hubo vulneracion, responsabilidad, cumplimiento o incumplimiento juridico; redactar como alegacion, solicitud, manifestacion o informacion disponible.
- No mezclar antecedentes historicos como hechos del caso actual.

Controller:

- `[ApiController]`.
- `[Authorize]`.
- `AppResponses<T>`.
- Swagger/OpenAPI.
- no SQL.
- no acceso directo a repositorios.
- delegar a service/use case.

Errores:

- Usar `ErrorCatalog`, `ErrorDescriptor`, `ErrorResponseFactory` y `Sanitizacion`.
- Todo error funcional debe incluir `requestId`, `Code` y `UserMessage`.

## OBSERVABILIDAD OBLIGATORIA

Logs:

- `requestId`.
- `usuarioId`.
- `defaultDbAlias`.
- `radicado`.
- `idTareaWf`.
- `contextStatus`.
- `documentsReturned`.
- `fragmentsReturned`.
- `durationMs`.
- `errorCode`.
- `metaStatus`.

No loguear tokens, passwords, connection strings, contenido documental, SQL sensible, bytes, paths fisicos ni texto extraido completo.

## PRUEBAS OBLIGATORIAS

Controller:

- claim faltante.
- request invalido.
- `ready`.
- `partial`.
- `empty`.
- service error.

Service:

- aplica limites.
- no retorna fragmentos si `incluirFragmentos=false`.
- no retorna summary si `incluirResumen=false`.
- no retorna URLs si `incluirUrlsTemporales=false`.
- retorna arrays vacios, no null.

Pruebas de impacto:

- ejecutar `dotnet build`.
- ejecutar unit tests.
- ejecutar prueba focal controller/service/repository.

## E2E

En `Tools/e2e-agent/`:

- dataset persistido `ready`.
- dataset `partial`.
- dataset `empty`.
- validar schema tool-calling.
- validar seguridad sin bytes ni paths.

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
- `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoSolicitud/API-Contexto-Documental-Solicitud-ToolCalling.md`

Debe incluir Swagger/OpenAPI, request/response, funciones, parametros, retorno, errores y ejemplos.

## CRITERIOS DE ACEPTACION

- Existe endpoint oficial.
- Contrato apto para tool-calling.
- No devuelve bytes ni paths fisicos.
- Usa contexto persistido `ra_contex_solic_*`.
- Controller cumple `[ApiController]`, `[Authorize]`, `AppResponses<T>` y Swagger/OpenAPI.
- Pasan build, unit tests, prueba focal y E2E.

## ENTREGABLE FINAL

- Archivos creados/modificados.
- Contrato final.
- Resultado de pruebas.
- Riesgos residuales.
