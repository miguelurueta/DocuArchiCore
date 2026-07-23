# Observabilidad

## Logs

El service registra evento de exito:

```text
terceros_autocomplete_success
```

Campos:

```text
requestId
usuarioId
idScript
nombreCampo
resultados
durationMs
```

## Fase

Fases observables:

| Fase | Evidencia |
|---|---|
| controller.claims | Validacion de `defaulalias`. |
| service.metadata | Resolucion de script y campos del `idScript`. |
| service.validation | Validacion de pertenencia y aplicabilidad del campo. |
| repository.query | Consulta `DapperCrudEngine` con `QueryOptions`. |
| service.response | Conteo de resultados y duracion total. |

El controller y service registran errores inesperados con `requestId` y sin exponer datos sensibles al response publico.

## Metadata De Error

Los errores usan `TercerosPlantillaValidacionErrorResponseFactory`, que incluye:

- `meta.Status`
- `meta.RequestId`
- `errors[].Code`
- `errors[].UserMessage`

El factory sanitiza SQL, rutas, tokens, passwords, cookies, connection strings y stack traces.
