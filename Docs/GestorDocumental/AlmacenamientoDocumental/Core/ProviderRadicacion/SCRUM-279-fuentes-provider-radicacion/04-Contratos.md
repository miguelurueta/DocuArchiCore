# Contratos internos

## RadicacionCabinetIndexSourceStatus

Estados:

```text
Found
NotFound
Ambiguous
InvalidInput
TechnicalError
```

Uso:

- `Found`: fuente encontrada con TRD heredable.
- `NotFound`: no hay dato, pero el flujo puede continuar con fallback.
- `InvalidInput`: parametros insuficientes o invalidos.
- `TechnicalError`: fallo tecnico o metadata invalida.
- `Ambiguous`: reservado para fuentes futuras con multiples coincidencias.

## RadicacionTrdHerenciaResult

Campos:

- `Status`
- `Found`
- `SourceName`
- `IdExpediente`
- `IdArea`
- `IdSerie`
- `IdSubSerie`
- `NombreArea`
- `NombreSerie`
- `NombreSubSerie`
- `Warnings`
- `ErrorCode`
- `ErrorMessage`

## Contratos publicos

SCRUM-279 no modifica:

- Controllers.
- Endpoints.
- Swagger.
- JSON publico.
- DTOs HTTP.
- `AppResponses<T>`.

## Propiedad de campos

| Campo | Autoridad |
| --- | --- |
| `ID_AREA` | Provider cuando existe fuente |
| `ID_SERIE` | Provider cuando existe fuente |
| `ID_SUB_SERIE` | Provider cuando existe fuente |
| `NOMBREAREA` | Provider cuando existe fuente |
| `NOMBRESERIE` | Provider cuando existe fuente |
| `NOMBRESUBSERIE` | Provider cuando existe fuente |
| `ID_TIPODOCUMENTO` | Frontend |
| `TIPODOCUMENTO` | Frontend |

