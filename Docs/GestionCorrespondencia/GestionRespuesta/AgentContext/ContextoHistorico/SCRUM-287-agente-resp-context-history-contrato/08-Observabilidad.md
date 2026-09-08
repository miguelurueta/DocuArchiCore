# Observabilidad

## Controller

Registra:

- `requestId`
- `usuarioId`
- `alias`
- filtros recibidos
- `success`
- `status`
- `durationMs`

## Service

Registra:

- `requestId`
- `usuarioId`
- `alias`
- `contextStatus`
- cantidad de respuestas
- cantidad de documentos
- `durationMs`

## Repository

Registra:

- `requestId`
- `alias`
- filas retornadas

## Datos Prohibidos En Logs

- texto documental completo.
- bytes.
- paths fisicos.
- URLs temporales.
- connection strings.
- tokens.
- passwords.
- SQL sensible.
