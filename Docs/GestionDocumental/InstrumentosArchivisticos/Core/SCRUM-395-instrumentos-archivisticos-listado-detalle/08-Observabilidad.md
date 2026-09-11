# SCRUM-395 — Observabilidad

## Correlación por requestId

El controller propaga `HttpContext.TraceIdentifier`; las respuestas exitosas y de error lo publican como `meta.requestId`.

## Fases y errores

Las fases funcionales son autenticación, resolución de scope, consulta y mapeo. Cada error entrega un código estable (`INSTRUMENTO_*`) y `meta.status` sin detalle sensible.

## Log y soporte

El consumidor conserva el requestId y código funcional. Los logs estándar del host correlacionan la solicitud HTTP; nunca deben incluir token, contraseña, SQL, cadena de conexión ni respuesta completa del negocio.
