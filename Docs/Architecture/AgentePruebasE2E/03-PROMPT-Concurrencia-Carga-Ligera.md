# Prompt 3: Concurrencia, carga ligera y resiliencia E2E

## Objetivo

Implementar la fase de pruebas de concurrencia y carga ligera del agente E2E en:

```text
D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\Tools\e2e-agent
```

Este alcance debe extender el agente existente para ejecutar pruebas concurrentes controladas sobre:

- `probe` tecnico.
- `flow` generico.
- endpoints filtrados por `target`, `tag`, `path` o `operationId`.
- flujos con datos de entrada declarativos.
- flujos que requieran archivos temporales o datos de negocio.

## Estrategia de implementacion recomendada

Este prompt conserva la vision completa de concurrencia, pero la implementacion debe hacerse por fases para evitar un cambio demasiado grande y riesgoso.

La implementacion recomendada para iniciar es:

```text
Fase 1 -> MVP de concurrencia
Fase 2 -> Concurrencia usable con inputs reales
Fase 3 -> hardening y escenarios avanzados
```

Regla de ejecucion:

- Si el ticket actual no pide explicitamente todo el alcance, implementar primero la Fase 1.
- No eliminar del prompt los requisitos de Fase 2 y Fase 3.
- Marcar en el reporte final que queda implementado y que queda pendiente.
- No mezclar stress testing avanzado con el MVP inicial.

## Fase 1 obligatoria: MVP de concurrencia

Objetivo:

Crear una primera version funcional y segura de concurrencia sobre el motor `flow` existente.

Debe incluir:

- comando `flow:load`.
- parametros `--target`, `--users`, `--iterations`.
- soporte de `--input-file`.
- reutilizacion de la validacion contrato/input de `flow:auto`.
- soporte de `--allow-mutations`.
- bloqueo de destructivos por defecto.
- ejecucion concurrente controlada.
- metricas basicas.
- reporte JSON.
- reporte HTML.
- carpeta unica por ejecucion.
- masking de secretos.
- exit codes.
- pruebas unitarias minimas.

Metricas minimas:

- total requests.
- passed.
- failed.
- durationMs.
- minMs.
- maxMs.
- avgMs.
- p95Ms.
- throughputPerSecond.
- errorRate.

Comando minimo esperado:

```powershell
npm.cmd --prefix Tools/e2e-agent run flow:load -- --target almacenamiento --input-file reports\...\inputs.json --users 3 --iterations 5 --allow-mutations
```

Dry-run minimo esperado:

```powershell
npm.cmd --prefix Tools/e2e-agent run flow:load -- --target almacenamiento --dry-run
```

Resultado esperado:

```text
Tools/e2e-agent/reports/api-e2e-load-{timestamp}-{target}/
  api-e2e-load-{timestamp}.summary.json
  api-e2e-load-{timestamp}.report.html
```

No incluir todavia en Fase 1 salvo que sea necesario:

- `probe:load`.
- `duration`.
- `ramp-up`.
- `auth-per-user`.
- `--force`.
- p50/p90/p99.
- degradacion avanzada.
- scheduler sofisticado.
- stress/soak.

## Fase 2 recomendada: concurrencia usable con inputs reales

Objetivo:

Conectar la concurrencia con el flujo real de datos que ya genera `flow:dry`.

Debe incluir:

- `flow:dry` como insumo oficial de concurrencia.
- reutilizacion de `inputs.json`.
- reutilizacion de `inputs.csv`.
- reutilizacion de `inputs.xls`.
- validacion previa de tipos, requeridos, enums y limites antes de ejecutar cada iteracion.
- placeholders por usuario virtual.
- placeholders por iteracion.
- copia del input efectivo dentro de la carpeta del run.
- percentiles p50, p90, p95, p99.
- reporte de errores por endpoint.
- reporte de status codes.
- soporte de `--request-delay-ms`.
- soporte de `--max-failures`.
- soporte de `--stop-on-error`.

Secuencia esperada:

```powershell
npm.cmd --prefix Tools/e2e-agent run flow:dry -- --target almacenamiento
```

El usuario completa los datos generados por `flow:dry`.

Luego ejecuta:

```powershell
npm.cmd --prefix Tools/e2e-agent run flow:auto -- --target almacenamiento --input-file reports\...\inputs.json --allow-mutations
```

Si una prueba real individual funciona, ejecuta concurrencia:

```powershell
npm.cmd --prefix Tools/e2e-agent run flow:load -- --target almacenamiento --input-file reports\...\inputs.json --users 5 --iterations 10 --allow-mutations
```

Regla:

```text
flow:dry -> input-file -> flow:auto -> flow:load
```

Regla de validacion:

```text
flow:load reutiliza la validacion de flow:auto
```

Si una iteracion no cumple contrato/input antes de enviar:

```text
client_validation_failed
```

Si la API responde una regla funcional real:

```text
business_or_validation
```

## Fase 3 opcional: hardening y escenarios avanzados

Objetivo:

Completar capacidades avanzadas de carga ligera sin convertir el agente en una herramienta de stress testing agresivo.

Debe incluir:

- `probe:load`.
- `duration`.
- `ramp-up`.
- `auth-per-user`.
- `--force` con guardas.
- deteccion de rate limiting.
- degradacion por endpoint.
- metricas completas.
- errores agregados.
- plan avanzado en dry-run.
- validacion de limites configurables.
- documentacion avanzada.

No debe incluir:

- pruebas de horas.
- pruebas de stress destructivas.
- saturacion intencional de infraestructura.
- herramientas externas obligatorias.

Debe medir y reportar:

- concurrencia configurada.
- iteraciones ejecutadas.
- total de requests.
- requests exitosos.
- requests fallidos.
- errores por clasificacion.
- tiempos minimos.
- tiempos maximos.
- promedio.
- p50.
- p90.
- p95.
- p99.
- throughput aproximado.
- timeouts.
- respuestas 401/403/409/422/429/500.
- errores por endpoint.
- degradacion por endpoint.
- evidencia por carpeta de ejecucion.

No debe implementar todavia:

- pruebas de stress agresivas.
- pruebas de soak de larga duracion.
- pruebas destructivas masivas.
- escalamiento automatico de infraestructura.
- integracion obligatoria con herramientas externas como k6, JMeter o Postman.
- mutaciones sin autorizacion explicita.
- limpieza destructiva de datos no creados por el agente.

## Contexto del repo

El agente E2E ya existe en:

```text
Tools/e2e-agent
```

Debe reutilizar lo ya implementado:

- carga de `config.local.json`.
- autenticacion JWT.
- lectura de Swagger/OpenAPI.
- descubrimiento de endpoints.
- planner generico.
- ejecucion `probe`.
- ejecucion `flow:auto`.
- ejecucion `flow:dry`.
- input files `inputs.json`.
- importacion desde CSV/Excel.
- reportes JSON/HTML por carpeta de ejecucion.
- masking de secretos.
- bloqueo de metodos destructivos por defecto.

API local esperada:

```text
http://localhost:5022
```

Swagger esperado:

```text
/swagger/v1/swagger.json
```

Login esperado:

```http
POST /api/accout/ValidaUserAplicacion
```

Nota: la ruta actual esta escrita como `accout`, no `account`.

Respuesta esperada:

```text
data.token
```

## Principio arquitectonico obligatorio

La concurrencia debe ser una capa sobre el motor generico existente.

Regla:

```text
JWT fijo -> Swagger discovery -> planner generico -> input data -> scheduler concurrente -> metricas -> reporte
```

No se permite crear un runner fijo para un controller especifico.

Ejemplo:

```text
almacenamiento
```

puede ser un `target` detectado por Swagger o configurado por input, pero no debe existir una implementacion hardcodeada exclusiva para almacenamiento.

## Alcance funcional

Implementar comandos oficiales para concurrencia:

```powershell
npm.cmd --prefix Tools/e2e-agent run probe:load -- --target almacenamiento --users 5 --iterations 10
```

```powershell
npm.cmd --prefix Tools/e2e-agent run flow:load -- --target almacenamiento --users 5 --iterations 10
```

```powershell
npm.cmd --prefix Tools/e2e-agent run flow:load -- --target almacenamiento --input-file reports\...\inputs.json --users 3 --iterations 5 --allow-mutations
```

```powershell
npm.cmd --prefix Tools/e2e-agent run flow:load -- --target almacenamiento --duration 60 --ramp-up 10 --users 10
```

Comandos equivalentes desde la carpeta del agente:

```powershell
cd Tools/e2e-agent
npm run probe:load -- --target almacenamiento --users 5 --iterations 10
npm run flow:load -- --target almacenamiento --users 5 --iterations 10
```

## CLI obligatorio

Agregar opciones:

```text
--target <text>
--tag <text>
--path <path>
--operation-id <id>
--config <file>
--input-file <file>
--users <number>
--iterations <number>
--duration <seconds>
--ramp-up <seconds>
--request-delay-ms <number>
--timeout-ms <number>
--max-failures <number>
--stop-on-error
--allow-mutations
--allow-destructive-methods
--dry-run
--report-prefix <text>
```

Reglas:

- `users` define usuarios virtuales concurrentes.
- `iterations` define cuantas veces ejecuta cada usuario virtual.
- `duration` permite ejecutar por tiempo en vez de iteraciones fijas.
- `ramp-up` reparte el inicio de usuarios virtuales en una ventana de tiempo.
- `request-delay-ms` permite espaciar requests dentro de cada usuario virtual.
- `max-failures` detiene la prueba si se supera el umbral.
- `stop-on-error` detiene al primer error critico.
- `dry-run` no ejecuta requests de negocio, solo planifica y valida concurrencia.

Validaciones:

- `users` debe ser mayor que 0.
- `iterations` debe ser mayor que 0 si no hay `duration`.
- `duration` debe ser mayor que 0 si no hay `iterations`.
- `ramp-up` no puede ser negativo.
- `timeout-ms` debe ser mayor que 0.
- `max-failures` no puede ser negativo.
- no permitir `users` excesivo sin confirmacion explicita.

Limites por defecto:

```json
{
  "load": {
    "defaultUsers": 3,
    "defaultIterations": 5,
    "maxUsersWithoutForce": 20,
    "maxIterationsWithoutForce": 100,
    "defaultRampUpSeconds": 0,
    "defaultRequestDelayMs": 0,
    "stopOnError": false,
    "maxFailures": 0,
    "allowMutations": false,
    "allowDestructiveMethods": false
  }
}
```

## Seguridad obligatoria

Por defecto:

- NO ejecutar `DELETE`.
- NO ejecutar metodos destructivos sin `--allow-mutations`.
- NO ejecutar cleanup destructivo automatico.
- NO imprimir JWT.
- NO imprimir password.
- NO guardar headers sensibles.
- NO guardar body de login real.
- NO guardar secretos.
- NO exponer connection strings.
- NO repetir datos sensibles en HTML.

Si se usa:

```text
--allow-mutations
```

entonces se permiten mutaciones no destructivas controladas segun el planner.

Si se usa:

```text
--allow-destructive-methods
```

entonces se permite ejecutar `DELETE` u operaciones destructivas, pero solo sobre datos marcados como creados por el agente o explicitamente autorizados en `input-file`.

Debe existir una advertencia clara en el reporte cuando se habiliten mutaciones o destructivos.

## Autenticacion y JWT

El login sigue siendo el unico paso fijo obligatorio.

Reglas:

- Ejecutar login una vez por corrida por defecto.
- Reutilizar JWT en memoria.
- Permitir modo opcional `--auth-per-user` para autenticar cada usuario virtual.
- No guardar JWT completo en reportes.
- Detectar expiracion de token.
- Reportar `auth_failed` si el token no existe.
- Reportar `auth_expired` si falla por expiracion durante la prueba.

Opcion adicional:

```text
--auth-per-user
```

Uso:

```powershell
npm.cmd --prefix Tools/e2e-agent run flow:load -- --target almacenamiento --users 5 --iterations 10 --auth-per-user
```

## Scheduler concurrente

Implementar un scheduler propio y liviano en Node.js.

No usar frameworks pesados.

Permitido:

- `Promise.all`.
- colas simples.
- `AbortController`.
- timers nativos.
- `performance.now`.

Crear modulos sugeridos:

```text
src/loadRunner.js
src/loadScheduler.js
src/loadMetrics.js
src/loadReporter.js
src/loadGuards.js
```

Integrar con modulos existentes:

```text
src/cli.js
src/config.js
src/auth.js
src/openapi.js
src/probeRunner.js
src/flowRunner.js
src/reporter.js
src/masking.js
src/utils.js
```

## Modo probe:load

`probe:load` debe ejecutar pruebas tecnicas concurrentes sobre endpoints descubiertos.

Debe soportar:

- discovery por Swagger.
- filtro por target/tag/path/operationId.
- payload minimo.
- clasificacion de endpoints no ejecutables.
- ejecucion concurrente segura.
- no mutar por defecto.

Debe clasificar:

- `passed`
- `warning`
- `business_or_validation`
- `auth_failed`
- `auth_expired`
- `unexpected_500`
- `timeout`
- `network_error`
- `not_executable`
- `destructive_method_disabled`
- `unsupported_content_type`
- `missing_path_param`
- `missing_required_schema`
- `rate_limited`

## Modo flow:load

`flow:load` debe ejecutar el flow generico concurrentemente.

Debe soportar:

- usar planner generico.
- usar `input-file`.
- usar valores dinamicos por usuario virtual.
- evitar colisiones de `requestId`.
- evitar colisiones de nombres temporales.
- reutilizar fixtures cuando sea seguro.
- generar variables por iteracion.
- reportar pasos por usuario virtual.

Cada usuario virtual debe tener:

```json
{
  "virtualUserId": "vu-001",
  "iteration": 1,
  "requestId": "e2e-load-20260531-vu-001-it-001",
  "status": "passed",
  "durationMs": 1234
}
```

## Datos dinamicos por usuario virtual

El agente debe evitar que todos los usuarios virtuales envien exactamente los mismos identificadores cuando el endpoint requiera unicidad.

Soportar placeholders:

```text
{{runId}}
{{timestamp}}
{{virtualUserId}}
{{iteration}}
{{sequence}}
{{uuid}}
{{randomNumber}}
{{requestId}}
```

Ejemplo:

```json
{
  "requestId": "e2e-{{runId}}-{{virtualUserId}}-{{iteration}}",
  "nombreDocumento": "Documento E2E {{virtualUserId}} {{iteration}}"
}
```

Reglas:

- resolver placeholders antes de cada iteracion.
- registrar valores resueltos en reporte con masking si aplica.
- no modificar el archivo original.
- guardar una copia del input efectivo por corrida si no contiene secretos.

## Inputs y archivos

Debe reutilizar el formato actual:

```text
*.inputs.json
*.inputs.csv
*.inputs.xls
```

Requisitos:

- `flow:load --dry-run` debe generar o validar inputs.
- `flow:load` debe aceptar `--input-file`.
- `flow:load` debe indicar campos faltantes como `needs_input`.
- si se requieren archivos, debe validar existencia del fixture.
- si el fixture no existe, clasificar como `missing_fixture`.
- no versionar archivos reales sensibles.

Ejemplo:

```powershell
npm.cmd --prefix Tools/e2e-agent run flow:load -- --target almacenamiento --dry-run
```

Debe generar una carpeta con:

```text
reports/api-e2e-load-{timestamp}-almacenamiento/
  api-e2e-load-{timestamp}.summary.json
  api-e2e-load-{timestamp}.report.html
  api-e2e-load-{timestamp}.inputs.json
  api-e2e-load-{timestamp}.inputs.csv
  api-e2e-load-{timestamp}.inputs.xls
```

## Reportes por carpeta

Cada ejecucion debe crear una carpeta unica:

```text
Tools/e2e-agent/reports/api-e2e-load-{timestamp}-{target}/
```

Ejemplo:

```text
Tools/e2e-agent/reports/api-e2e-load-20260531T140000Z-almacenamiento/
```

Contenido obligatorio:

```text
api-e2e-load-{timestamp}.summary.json
api-e2e-load-{timestamp}.report.html
api-e2e-load-{timestamp}.metrics.json
api-e2e-load-{timestamp}.errors.json
api-e2e-load-{timestamp}.inputs.json
```

Si hay dry-run:

```text
api-e2e-load-{timestamp}.plan.json
api-e2e-load-{timestamp}.inputs.csv
api-e2e-load-{timestamp}.inputs.xls
```

## Reporte JSON

El summary debe incluir:

```json
{
  "runId": "api-e2e-load-20260531T140000Z",
  "environment": "local",
  "baseUrl": "https://localhost:7101",
  "target": "almacenamiento",
  "mode": "flow:load",
  "startedAt": "2026-05-31T14:00:00.000Z",
  "finishedAt": "2026-05-31T14:01:00.000Z",
  "durationMs": 60000,
  "load": {
    "users": 5,
    "iterations": 10,
    "durationSeconds": null,
    "rampUpSeconds": 0,
    "requestDelayMs": 0,
    "authPerUser": false,
    "allowMutations": true,
    "allowDestructiveMethods": false
  },
  "summary": {
    "totalRequests": 50,
    "passed": 48,
    "failed": 2,
    "timeouts": 0,
    "unexpected500": 0,
    "businessOrValidation": 2,
    "rateLimited": 0
  },
  "metrics": {
    "minMs": 80,
    "maxMs": 2100,
    "avgMs": 340,
    "p50Ms": 220,
    "p90Ms": 700,
    "p95Ms": 950,
    "p99Ms": 1900,
    "throughputPerSecond": 3.8
  },
  "endpoints": [],
  "virtualUsers": [],
  "errors": []
}
```

Cada endpoint debe incluir:

```json
{
  "method": "POST",
  "path": "/api/gestor-documental/almacenamiento",
  "operationId": "AlmacenarDocumento",
  "total": 50,
  "passed": 48,
  "failed": 2,
  "statusCodes": {
    "200": 48,
    "409": 2
  },
  "metrics": {
    "minMs": 90,
    "maxMs": 2100,
    "avgMs": 360,
    "p50Ms": 230,
    "p90Ms": 720,
    "p95Ms": 980,
    "p99Ms": 1900
  },
  "classification": "warning"
}
```

## Reporte HTML

El HTML debe incluir:

- resumen ejecutivo.
- configuracion de concurrencia.
- advertencias de seguridad.
- tabla de endpoints.
- tabla de usuarios virtuales.
- tabla de errores.
- status codes agrupados.
- percentiles.
- throughput.
- filtros por clasificacion.
- filtros por endpoint.
- seccion de degradacion.
- seccion de evidencias.

No debe incluir:

- password.
- JWT completo.
- headers sensibles.
- body de login real.
- rutas fisicas sensibles.

## Metricas obligatorias

Implementar calculo de:

- `minMs`
- `maxMs`
- `avgMs`
- `p50Ms`
- `p90Ms`
- `p95Ms`
- `p99Ms`
- `throughputPerSecond`
- `errorRate`
- `successRate`

Reglas:

- percentiles deben calcularse sobre duraciones ordenadas.
- excluir endpoints `not_executable` de latencia global.
- incluir timeouts en conteo de error.
- conservar status codes reales.
- no convertir 409/422 automaticamente en fallo tecnico si corresponde a negocio.

## Clasificacion de resultados

Clasificaciones obligatorias:

```text
passed
warning
business_or_validation
auth_failed
auth_expired
unexpected_500
timeout
network_error
rate_limited
not_executable
destructive_method_disabled
missing_input
missing_fixture
unsupported_content_type
missing_path_param
missing_required_schema
load_guard_blocked
```

## Guardas de seguridad de carga

Antes de ejecutar:

- validar que la API este disponible.
- validar Swagger.
- validar autenticacion.
- validar que el target existe.
- validar que el input-file existe si fue indicado.
- validar limites de usuarios.
- validar limites de iteraciones.
- validar mutaciones.
- validar destructivos.

Si se supera limite:

```text
load_guard_blocked
```

Debe sugerir:

```text
--force
```

pero solo si el usuario entiende el riesgo.

Agregar opcion:

```text
--force
```

Regla:

- `--force` permite superar limites locales.
- `--force` no debe exponer secretos.
- `--force` no debe activar destructivos por si solo.

## Exit codes

```text
0 = ejecucion completada sin fallos criticos
1 = fallos funcionales o degradacion sobre umbral
2 = config/auth/swagger/input error
3 = load guard blocked
4 = unexpected500 o error tecnico critico
```

## Configuracion

Extender `config.local.example.json`:

```json
{
  "load": {
    "defaultUsers": 3,
    "defaultIterations": 5,
    "maxUsersWithoutForce": 20,
    "maxIterationsWithoutForce": 100,
    "defaultRampUpSeconds": 0,
    "defaultRequestDelayMs": 0,
    "authPerUser": false,
    "stopOnError": false,
    "maxFailures": 0,
    "failOnUnexpected500": true,
    "failOnTimeout": true,
    "timeoutMs": 30000
  }
}
```

## Documentacion obligatoria

Actualizar:

```text
Tools/e2e-agent/README.md
Tools/e2e-agent/docs/USAGE.md
Tools/e2e-agent/docs/CONFIGURATION.md
```

Crear:

```text
Tools/e2e-agent/docs/LOAD_TESTING.md
```

Debe explicar:

- diferencia entre `probe:load` y `flow:load`.
- cuando usar concurrencia.
- riesgos de mutaciones.
- como usar `--dry-run`.
- como usar `--input-file`.
- como interpretar percentiles.
- como interpretar 409/422.
- como interpretar 500.
- como ubicar reportes.
- como repetir una prueba.
- como limpiar reportes.

Ejemplos obligatorios:

```powershell
npm.cmd --prefix Tools/e2e-agent run flow:load -- --target almacenamiento --dry-run
```

```powershell
npm.cmd --prefix Tools/e2e-agent run flow:load -- --target almacenamiento --input-file reports\...\inputs.json --users 3 --iterations 5 --allow-mutations
```

```powershell
npm.cmd --prefix Tools/e2e-agent run probe:load -- --tag GestorDocumental --users 5 --iterations 10
```

## Pruebas obligatorias

Agregar pruebas para:

- validacion de `users` invalido.
- validacion de `iterations` invalido.
- validacion de `duration` invalido.
- guardas de limites sin `--force`.
- `--force` permite superar limite.
- `--allow-mutations` no activa `DELETE`.
- `--allow-destructive-methods` requiere autorizacion explicita.
- scheduler ejecuta N usuarios por M iteraciones.
- ramp-up retrasa inicios.
- percentiles correctos.
- throughput calculado.
- timeouts clasificados.
- network errors clasificados.
- 500 clasificado como `unexpected_500`.
- reportes JSON generados.
- reportes HTML generados.
- secrets enmascarados.
- input-file con placeholders resuelto por iteracion.
- `dry-run` no ejecuta requests de negocio.

## Criterios de aceptacion

- Existe comando `probe:load`.
- Existe comando `flow:load`.
- `flow:load --dry-run` genera plan e inputs.
- `flow:load` ejecuta concurrencia controlada.
- El login JWT sigue funcionando.
- El planner generico se reutiliza.
- No existe flow hardcodeado por controller.
- Los reportes se guardan en carpeta unica por corrida.
- Las metricas incluyen p50/p90/p95/p99.
- Los errores se clasifican correctamente.
- Los secretos no aparecen en consola ni reportes.
- `DELETE` no se ejecuta por defecto.
- Las mutaciones requieren `--allow-mutations`.
- Los destructivos requieren `--allow-destructive-methods`.
- Build/test del agente pasan.
- Documentacion tecnica queda actualizada.

## Fuera de alcance

- Stress test agresivo.
- Soak test de horas.
- Integracion obligatoria con k6/JMeter/Postman.
- Dashboard en tiempo real.
- Graficas avanzadas.
- Conexion directa a base de datos.
- Limpieza destructiva generalizada.
- IA externa en runtime.

## Entregables

Codigo:

- comandos `probe:load` y `flow:load`.
- scheduler concurrente.
- metricas.
- reportes extendidos.
- guardas de seguridad.
- soporte de placeholders por usuario virtual.

Documentacion:

- `LOAD_TESTING.md`.
- actualizacion de `README.md`.
- actualizacion de `USAGE.md`.
- actualizacion de `CONFIGURATION.md`.

Pruebas:

- unitarias de scheduler.
- unitarias de metricas.
- unitarias de validacion CLI.
- unitarias de reportes.
- pruebas de seguridad/masking.

Reporte final:

- archivos modificados.
- comandos ejecutados.
- pruebas pasadas/fallidas.
- riesgos residuales.
- checklist de cierre.

## Instruccion final

Implementar concurrencia y carga ligera en el agente E2E garantizando:

- ejecucion generica.
- seguridad por defecto.
- metricas auditables.
- reportes por carpeta.
- compatibilidad con el motor actual.
- sin hardcodear controllers.
- sin exponer secretos.
- sin operaciones destructivas por defecto.
