# Contratos API

## Estado

SCRUM-292 no obliga a crear una API publica nueva. Si se habilita API administrativa interna, debe quedar separada de la API de consulta:

`POST api/GestionCorrespondencia/respuestas/contexto-historico`

## API administrativa opcional

Ruta esperada si se implementa:

`DocuArchi.Api/Controllers/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/`

Reglas:

- Usar `[ApiController]`.
- Usar `[Authorize]`.
- Retornar `AppResponses<T>`.
- Documentar Swagger/OpenAPI.
- No ejecutar SQL en controller.
- No acceder directamente a repositorios.
- Delegar a service/use case.
- Exigir rol/permiso tecnico.
- Auditar `reason`, `operationId`, `requestId`, usuario y alias.

## Respuesta de gobierno esperada

Campos minimos:

| Campo | Tipo | Obligatorio | Descripcion |
|---|---|---|---|
| `contextStatus` | string | Si | `ready`, `partial`, `empty`, `stale`, `failed`. |
| `qualityScore` | decimal | Si | Calidad global normalizada. |
| `completenessScore` | decimal | Si | Cobertura de documentos y metadata. |
| `freshnessScore` | decimal | Si | Vigencia del read model. |
| `classificationConfidence` | decimal | Si | Confianza de clasificacion. |
| `possibleMisclassification` | bool | Si | Indica candidatos en otro tramite. |
| `candidateTramites` | array | No | Tramites candidatos si aplica. |
| `warnings` | array | No | Advertencias tecnicas y de usuario. |
| `evidence` | object | Si | Evidencia sanitizada sin contenido documental. |

## Errores

Usar:

- `ErrorCatalog`
- `ErrorDescriptor`
- `ErrorResponseFactory`
- Sanitizacion
- `requestId`
- `Code`
- `UserMessage`

