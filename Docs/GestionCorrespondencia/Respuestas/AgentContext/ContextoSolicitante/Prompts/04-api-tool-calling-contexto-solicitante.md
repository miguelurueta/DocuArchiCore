# Prompt 04 - API y tool-calling del contexto relacionado del solicitante

## ROL ESPERADO

Actua como arquitecto senior .NET/C# especializado en APIs para agentes IA, tool-calling, contratos JSON estables, privacidad y RAG gobernado.

## CONTEXTO

`get_solicitante_related_context` es una tool de consulta. Debe entregar antecedentes relacionados al mismo solicitante con razon de relacion y confianza, sin afirmar duplicidad ni mezclar antecedentes con hechos actuales.

Endpoint:

```http
POST api/GestionCorrespondencia/solicitantes/contexto-relacionado
```

## OBJETIVO

Implementar la API tool-calling:

- controller.
- service de consulta.
- DTOs tool-calling.
- limites.
- sanitizacion.
- errores enterprise.
- Swagger/OpenAPI.
- ejemplos.

## RESTRICCIONES CRITICAS

- No retornar documentos completos.
- No retornar datos personales completos salvo campos autorizados y minimizados.
- No retornar bytes, paths fisicos ni URLs temporales.
- No consultar archivos fisicos.
- No ejecutar acciones transaccionales.
- No concluir duplicidad.
- No permitir busqueda amplia por nombre sin advertencia y limite.
- No retornar `null` en colecciones; usar arrays vacios.
- No exponer SQL sensible ni stack traces.

## ESTRUCTURA AFECTADA

Rutas canonicas:

- `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`
- `MiApp.DTOs/DTOs/<Dominio>/<Componente>/`
- `MiApp.Services/Service/<Dominio>/<Componente>/`
- `MiApp.Repository/Repositorio/<Dominio>/<Componente>/`
- `DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs`
- `Tools/e2e-agent/`

## RUTA ESPERADA DE LOS NUEVOS SERVICIOS

Controller:

- `DocuArchi.Api/Controllers/GestionCorrespondencia/Solicitantes/AgentContext/ContextoSolicitante/SolicitanteRelatedContextController.cs`

Services:

- `ISolicitanteRelatedContextService.cs`
- `SolicitanteRelatedContextService.cs`
- `ISolicitanteRelatedContextQueryService.cs`
- `SolicitanteRelatedContextQueryService.cs`

DTOs:

- `SolicitanteRelatedContextRequestDto.cs`
- `SolicitanteRelatedContextResponseDto.cs`
- `SolicitanteRelatedCaseDto.cs`
- `SolicitanteRelatedSourceDto.cs`
- `SolicitanteRelatedWarningsDto.cs`

DI:

- `DocuArchi.Api/Infrastructure/DependencyInjection/SolicitanteRelatedContextServiceCollectionExtensions.cs`
- Program.cs debe limitarse a llamada de alto nivel: `builder.Services.Add<Modulo>(builder.Configuration)`.

## REPOSITORIOS

- Leer read model `ra_context_solicitante_*`.
- Usar `DapperCrudEngine` + `QueryOptions`.
- Toda consulta debe ser parametrizada.
- No introducir Entity Framework.
- No SQL en controller.

## FLUJO OFICIAL

```text
Controller
  -> valida [Authorize]
  -> valida claims
  -> valida request
  -> Service
     -> valida identificador suficiente
     -> consulta antecedentes autorizados
     -> aplica minConfidence
     -> aplica maxCasos
     -> sanitiza datos personales
     -> arma contrato tool-calling
  -> AppResponses<T>
```

Controller:

- `[ApiController]`.
- `[Authorize]`.
- `AppResponses<T>`.
- Swagger/OpenAPI.
- no SQL.
- no acceso directo a repositorios.
- delegar a service/use case.

Contrato response minimo:

```json
{
  "contextStatus": "ready|partial|empty|failed",
  "requestId": "ctx-solicitante-...",
  "solicitante": {
    "nombre": "Nombre sanitizado",
    "documentoIdentidadMasked": "*******890",
    "matchConfidence": "alta|media|baja"
  },
  "relatedCases": [
    {
      "radicado": "2025-009812",
      "idTareaWf": 456,
      "idSolicitud": 7781,
      "idRespuestaRadicado": 88012,
      "fecha": "2025-11-18T00:00:00Z",
      "tramiteDocumento": "ACCION_TUTELA_SALUD",
      "asunto": "Texto sanitizado",
      "relationshipReason": "documento_identidad_exact_match",
      "confidence": "alta",
      "caseStatus": "cerrado",
      "summary": "Resumen sanitizado y limitado",
      "sources": [
        {
          "sourceId": "solicitante:radicado:2025-009812",
          "fragmentId": "solicitante:radicado:2025-009812:001"
        }
      ],
      "warnings": []
    }
  ],
  "warnings": [
    "Los antecedentes relacionados no prueban los hechos del caso actual."
  ],
  "limits": {
    "maxCasos": 10,
    "truncated": false
  }
}
```

## OBSERVABILIDAD OBLIGATORIA

Logs:

- `requestId`.
- `usuarioId`.
- `defaultDbAlias`.
- `radicado`.
- `idTareaWf`.
- `idSolicitud`.
- `matchConfidence`.
- `relatedCasesReturned`.
- `contextStatus`.
- `durationMs`.
- `errorCode`.
- `metaStatus`.

No loguear:

- documento de identidad completo.
- correo completo.
- direccion completa.
- contenido documental.
- SQL sensible.
- tokens.
- passwords.
- connection strings.
- bytes.
- paths fisicos.
- URLs temporales.

## PRUEBAS OBLIGATORIAS

Controller:

- claim faltante.
- request invalido.
- `ready`.
- `partial`.
- `empty`.
- service error.

Service:

- aplica `maxCasos`.
- aplica `minConfidence`.
- retorna arrays vacios, no null.
- no retorna documento completo.
- no retorna bytes, paths ni URLs temporales.
- en coincidencia debil incluye warning.
- no afirma duplicidad.

Pruebas focales:

- controller.
- service.
- query repository.
- sanitizacion.

## E2E

En `Tools/e2e-agent/`:

- dataset persistido con coincidencia fuerte.
- dataset con coincidencia debil.
- dataset sin antecedentes.
- validacion schema tool-calling.
- validacion seguridad sin datos sensibles completos.
- documentar justificacion formal si no existe infraestructura viable.

## DOCUMENTACION TECNICA OBLIGATORIA DEL CAMBIO

Actualizar documentacion tecnica existente por todo codigo documentado que se toque.

Crear/actualizar:

- `API-Contexto-Relacionado-Solicitante-ToolCalling.md`
- `Contrato-ToolCalling-Contexto-Solicitante.md`
- `Ejemplos-Contexto-Solicitante.md`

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

- Existe endpoint oficial.
- Contrato apto para tool-calling.
- Cada antecedente incluye `relationshipReason` y `confidence`.
- No devuelve bytes, paths ni URLs temporales.
- No afirma duplicidad.
- Pasan build, unit tests, prueba focal y E2E.

## ENTREGABLE FINAL

- Archivos creados/modificados.
- Contrato API final.
- Resultado de pruebas.
- Documentacion actualizada.
- Riesgos residuales.
