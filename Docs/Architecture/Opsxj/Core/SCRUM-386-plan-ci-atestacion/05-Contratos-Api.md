# Contratos API y de artefacto

## Autenticación y Claim

No aplica autenticación HTTP, Claim ni endpoint. GitHub Actions usa el secreto
de repositorio `MULTIREPO_READ_TOKEN` sólo para materializar repositorios; el
token nunca se escribe en el plan, reporte ni atestación.

## Request

El request interno es el conjunto de `baseSha`, `headSha`, manifiesto, rutas
cambiadas, evento y atestación opcional. Todos los SHA se validan como 40 hex.

## Response

El `validation-plan` responde `ready` o `blocked`. La atestación remota incluye
`origin`, `validationUnitId`, `functionalSha`, `manifestDigest`, `profiles`,
`runId`, `conclusion`, `snapshotHeadSha` y `materializedHeads`.

## Codigos HTTP

No aplica: no existe respuesta HTTP pública.

## Codigos Funcionales

Los errores sanitizados usan `OPSXJ_PLAN_*` y son visibles en el gate; no se
expone error crudo de GitHub, Git, PowerShell ni del secreto.

## Compatibilidad

`ci-pr-validation.ps1` conserva la ruta metadata previa cuando no se entrega
`ManifestPath`; el plan inmutable se habilita mediante los parámetros nuevos.

## Sanitizacion

No se serializan tokens, credenciales, rutas personales, connection strings ni
stack traces. Los artefactos contienen sólo identidad, checks y evidencia CI.
