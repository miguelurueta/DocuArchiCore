## Context

- Jira key: `SCRUM-212`
- Jira summary: `FIX-VALIDACION-CAMPOS-LISTA-DOCUMENTOS`
- Endpoint: `POST /api/GestorDocumental/Documentos/ListaDocumentosRadicados/query`
- Context refs:
  - `openspec/context/multi-repo-context.md`
  - `openspec/context/OPSXJ_BACKEND_RULES.md`

## Problem

El flujo actual permite fallback silencioso cuando faltan campos críticos (`CampoRadicado`, `Radicado`) y termina habilitando consultas amplias por gabinete. Eso rompe el principio de validación temprana y eleva riesgo de exposición documental.

## Design Goals

- Eliminar fallback silencioso en service y repository.
- Bloquear consultas generales cuando faltan filtros obligatorios.
- Mantener contrato JSON actual (`AppResponses`) y compatibilidad frontend.
- Garantizar validación antes de tocar `QueryOptions`/`DapperCrudEngine`.
- Mantener trazabilidad y observabilidad con logs estructurados.

## Non-Goals

- No cambiar endpoint ni ruta HTTP.
- No cambiar DTOs ni claims esperados por frontend.
- No rediseñar arquitectura base (`Controller -> Service -> Repository`).
- No introducir SQL manual ni concatenación dinámica insegura.

## Impacted Components

- `DocuArchi.Api/Controllers/GestorDocumental/Documentos/ListaDocumentosRadicadoController.cs`
- `MiApp.Services/Service/GestorDocumental/Documentos/ListaDocumentosRadicados/ListaDocumentosRadicadoService.cs`
- `MiApp.Repository/Repositorio/GestorDocumental/Documentos/ListaDocumentosRadicados/IListaDocumentosRadicadosRepository.cs`
- Tests en `tests/...` para controller/service/repository y contrato.

## Validation Model

### Entry Preconditions

- Claims requeridos: `defaulalias`, `usuarioid`.
- Request no nulo y contrato completo (payload y metadata mínima).
- `NombreGabinete` requerido y válido con regex `^[A-Za-z0-9_]+$`.
- `CampoRadicado` requerido y whitelist estricta: `RADICADO`, `ENLASE`.
- `Radicado` requerido, no vacío ni whitespace.

### Normalization Rules

- `NombreGabinete`, `CampoRadicado`, `Radicado` se validan sobre `Trim()`.
- No se aceptan equivalencias implícitas ni reemplazo automático de campo.
- `alias` de seguridad se toma exclusivamente de claim (`defaulalias`).

### Failure Contract

Si una validación falla:
- Retornar inmediatamente respuesta `validation`.
- No invocar `_dapperCrudEngine.GetAllAsync`.
- No construir ni ejecutar `QueryOptions`.
- Mensajes canónicos:
  - `CampoRadicado requerido`
  - `CampoRadicado invalido`
  - `Radicado requerido`
  - `NombreGabinete requerido`
  - `NombreGabinete invalido`

## Query Gating and Data Access

- Repository sólo ejecuta consulta si recibe request ya validado.
- Repository mantiene validación defensiva para evitar bypass desde otros callers.
- Acceso a datos: `QueryOptions` + `DapperCrudEngine` + SQL parametrizado.
- Prohibido:
  - fallback a `Search`
  - fallback a `ENLASE`
  - query amplia por gabinete con filtros vacíos
  - SQL manual con `QueryAsync/ExecuteAsync` directo para este flujo

## Error Handling and Observability

- `try/catch` en controller, service y repository.
- No exponer stacktrace en respuesta.
- Logging estructurado por etapa:
  - `Information`: inicio validación, query permitida, query bloqueada
  - `Warning`: validaciones fallidas/fallback bloqueado
  - `Error`: excepciones runtime en validación o acceso a datos
- Campos mínimos de log:
  - `requestId`, `usuarioid`, `alias`, `nombreGabinete`, `campoRadicado`, `radicado`, `validationStage`, `duracionMs`

## Testing Strategy

- Unit (Service):
  - `CampoRadicado` vacío/inválido.
  - `Radicado` vacío/whitespace.
  - request nulo o contrato parcial.
  - caso válido sin fallback.
  - evidencia `Dapper never` cuando hay `validation`.
- Unit (Controller):
  - claims inválidos.
  - respuesta `validation` y respuesta de éxito.
- Integration/Repository:
  - `QueryOptions` correcto con parámetros seguros.
  - no consulta general con filtros inválidos.
- Contract:
  - forma `AppResponses` sin cambios (`success/message/meta/errors/data` según flujo).

## Documentation Outputs

Actualizar en `Docs/GestorDocumental/Documentos/ListaDocumentosRadicados/`:
- implementación del fix
- seguridad y mitigación de consultas amplias
- matriz de pruebas y evidencia
- integración frontend (compatibilidad de contrato)
- observabilidad y metadata de ticket
