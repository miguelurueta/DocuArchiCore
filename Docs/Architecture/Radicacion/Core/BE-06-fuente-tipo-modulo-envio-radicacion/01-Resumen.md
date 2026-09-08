# BE-06 fuente tipo modulo envio radicacion

## SCRUM-329

Corrige la decision que determina si la radicacion entrante inserta estado en `ra_rad_estados_modulo_radicacion`.

La fuente canonica queda en backend: `tipo_doc_entrante.util_tipo_modulo_envio`. El parametro `tipoModuloRadicacion` enviado por el frontend se conserva por compatibilidad, pero solo opera como fallback cuando backend no resuelve un valor mayor que cero.

## Decision

- `util_tipo_modulo_envio = 2` ejecuta Q08.
- `util_tipo_modulo_envio = 3` ejecuta Q08.
- `util_tipo_modulo_envio = 1` no ejecuta Q08, aunque el frontend envie `tipoModuloRadicacion = 2`.
- `util_tipo_modulo_envio = 0/null` permite fallback a `tipoModuloRadicacion`.

No se crean endpoints, tablas, DTOs ni migraciones.
