# Observabilidad

La evidencia QA debe correlacionar cada ejecución con `requestId`, ambiente,
fecha, duración y resultado. Cada log estructurado debe incluir la **fase**
(`login`, `claims`, `menu`, `route` o `api`) y, cuando aplique, `usuarioId`,
alias, código de error y estado de la fuente. Se prohíbe registrar JWT,
contraseñas, headers de autorización, SQL, connection strings y datos
personales.

El caso de fuente RBAC no disponible debe dejar una advertencia sanitizada y
mantener el comportamiento *fail closed* para nodos y claims administrativos.
El log de evidencia debe conservar el `requestId`, no el contenido sensible de
la solicitud ni de la respuesta.
