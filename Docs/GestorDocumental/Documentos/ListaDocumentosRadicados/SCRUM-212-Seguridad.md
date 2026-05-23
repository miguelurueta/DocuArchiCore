# SCRUM-212 Seguridad

## Riesgo Mitigado

Antes del fix era posible ejecutar consultas con filtros incompletos por fallback silencioso:

- `CampoRadicado` vacio terminaba en `ENLASE`.
- `Radicado` vacio terminaba en `Search`.

Eso habilitaba consultas amplias con alcance no intencional.

## Controles Implementados

- Validacion estricta de `CampoRadicado` con whitelist cerrada.
- Validacion obligatoria de `Radicado`.
- Bloqueo anticipado de requests invalidos en service y repository.
- Regla `Dapper never` en validacion fallida (no se invoca `GetAllAsync`).
- Conservacion de SQL parametrizado via `QueryOptions`.

## Resultado

La consulta solo se ejecuta cuando existe filtro explicito y valido sobre `CampoRadicado` + `Radicado`.
