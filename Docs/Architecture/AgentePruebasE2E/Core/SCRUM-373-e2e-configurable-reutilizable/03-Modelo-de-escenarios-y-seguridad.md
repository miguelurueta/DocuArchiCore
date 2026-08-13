# Modelo de escenarios y seguridad

## Ubicación y contrato

Los escenarios viven en `Tools/e2e-agent/scenarios/*.scenario.json` y usan `schemaVersion: 1`. Son versionados y no incluyen secretos. El archivo local `config.local.json` contiene el alias de `authProfile`, URL y datos de prueba no versionados.

| Campo | Propósito | Restricción |
| --- | --- | --- |
| `id`, `ticket`, `objective`, `tags` | Trazabilidad y descubrimiento. | `id` estable y único. |
| `authProfile` | Alias de `authProfiles` local. | No usuario, password ni token. |
| `claims.required/forbidden` | Precondiciones del JWT. | Se registra solo bandera, no JWT ni lista completa de permisos. |
| `steps` | Método, ruta, query, body, headers y expectativa. | No permite `Authorization` ni cookies declaradas. |
| `operation` | Clasificación y seguridad de mutaciones. | `safe` y razón son obligatorios en operaciones no GET. |
| `expect` | HTTP, AppResponse, contrato y campos no sensibles. | Debe declarar estados esperados. |

## Política de ejecución

1. `scenario:dry` valida el JSON y nunca contacta una API.
2. `scenario:run` hace login con el perfil local y decodifica el JWT solo en memoria.
3. Si faltan claims requeridos o aparece uno prohibido, se detiene antes de los pasos de negocio.
4. `POST`, `PUT` y `PATCH` están bloqueados salvo `--allow-mutations` y metadatos de operación segura.
5. Un `DELETE` requiere revisión declarada, `flow.allowDestructiveMethods=true` y `--allow-destructive`.
6. Un caso negativo 403 no concede autorización: debe usar `dryRun` o una entrada inocua y mantener las guardas activas.

## Evidencia

Los reportes contienen código HTTP, duración, resultado de aserciones, nombres de headers no sensibles y banderas de claims. `masking.js` oculta JWT, Authorization, cookies, contraseñas y cadenas de conexión. No se registra body de login ni el contenido completo de respuestas.

## Ejemplo RBAC

`scrum-364-context-read-only.scenario.json` reutiliza el alcance de SCRUM-364: exige `gcor.ctxhist.index.estado`, prohíbe `gcor.ctxhist.index.operar`, consulta estado y prueba que body, query y header no elevan el permiso operativo. Requiere datos locales y autorización antes de ejecutar la llamada real.
