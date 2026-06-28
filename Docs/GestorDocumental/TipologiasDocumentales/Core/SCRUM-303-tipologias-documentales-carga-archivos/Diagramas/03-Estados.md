# SCRUM-303 - Diagrama de estados

```mermaid
stateDiagram-v2
    [*] --> RequestRecibido
    RequestRecibido --> AliasInvalido: falta defaulalias
    RequestRecibido --> ContextoValidado: alias valido
    ContextoValidado --> ContextoInvalido: contexto vacio/no soportado
    ContextoValidado --> ParametrosValidados: contexto soportado
    ParametrosValidados --> ParametrosInvalidos: falta parametro
    ParametrosValidados --> ConsultandoRepositorio: parametros completos
    ConsultandoRepositorio --> ResultadoSuccess: filas > 0
    ConsultandoRepositorio --> ResultadoEmpty: filas = 0
    ConsultandoRepositorio --> ErrorInfraestructura: excepcion
    AliasInvalido --> [*]
    ContextoInvalido --> [*]
    ParametrosInvalidos --> [*]
    ResultadoSuccess --> [*]
    ResultadoEmpty --> [*]
    ErrorInfraestructura --> [*]
```

## Estados

| Estado | Descripcion | Salida |
|---|---|---|
| `RequestRecibido` | Controller recibe query | Continua a claims |
| `AliasInvalido` | Falta `defaulalias` | `BadRequest` |
| `ContextoValidado` | Alias existe y service valida contexto | Continua o error |
| `ContextoInvalido` | Contexto faltante/no soportado | `TIPDOC-VAL-CONTEXT-*` |
| `ParametrosInvalidos` | Falta parametro por contexto | `TIPDOC-VAL-PARAM-REQUIRED` |
| `ConsultandoRepositorio` | Repository ejecuta SQL parametrizado | Success/empty/error |
| `ResultadoSuccess` | Hay opciones | `meta.Status=success` |
| `ResultadoEmpty` | No hay opciones | `meta.Status=empty` |
| `ErrorInfraestructura` | Falla repository | `TIPDOC-DB-QUERY-FAILED` |
