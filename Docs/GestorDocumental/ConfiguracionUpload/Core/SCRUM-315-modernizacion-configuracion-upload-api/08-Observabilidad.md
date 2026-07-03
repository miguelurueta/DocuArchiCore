# Observabilidad

## Controller

El controller registra eventos estructurados con:

- `requestId`
- `nameProceso`
- `stage`
- `metaStatus`
- `rows`

## Stages

| Stage | Descripcion |
|---|---|
| `api.start` | Request recibido |
| `api.claims` | Validacion de claim |
| `api.validation` | Validacion de query |
| `api.result` | Resultado del service |

## Sanitizacion

No se registra:

- JWT completo.
- Header `Authorization`.
- Passwords.
- Connection strings.
- SQL sensible.
