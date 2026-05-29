# Prompt 2: Motor generico de flows E2E, planner automatico y concurrencia

## Objetivo

Terminar la implementacion del agente de pruebas E2E en:

```text
D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\Tools\e2e-agent
```

Este segundo alcance debe extender el MVP tecnico ya implementado para crear un motor generico capaz de:

- Mantener JWT como unico paso fijo obligatorio.
- Leer Swagger/OpenAPI.
- Descubrir endpoints.
- Inferir candidatos de flujo sin hardcodear controllers.
- Ejecutar flows declarativos cuando la inferencia automatica no sea suficiente.
- Encadenar valores de respuestas previas hacia path/query/body de pasos posteriores.
- Soportar fixtures genericos para archivos.
- Ejecutar concurrencia sobre probe o flow generico.
- Generar reportes extendidos JSON y HTML.
- Reportar datos faltantes como `needs_input`.
- Bloquear mutaciones/destructivos por defecto.

No debe implementar:

- Flow fijo hardcodeado para `almacenamiento-documental`.
- Flow fijo hardcodeado para `eliminar-documento`.
- Conexion directa obligatoria a BD.
- IA externa embebida en runtime.
- Ejecucion destructiva sin autorizacion explicita.
- Cleanup destructivo automatico sobre datos no creados por el agente.

## Contexto del repo

El MVP tecnico ya existe en:

```text
Tools/e2e-agent
```

Comando actual implementado:

```bash
npm.cmd --prefix Tools/e2e-agent run probe -- --config config.local.json
```

Dry-run actual implementado:

```bash
npm.cmd --prefix Tools/e2e-agent run probe -- --config config.local.json --dry-run
```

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

El agente no debe nacer con conocimiento fijo de un controller.

Regla:

```text
JWT fijo -> Swagger discovery -> planner generico -> ejecucion segura
```

Los flujos deben surgir por:

- Inferencia desde OpenAPI.
- Relaciones entre rutas.
- Parametros compartidos.
- Campos de request/response.
- Tags.
- OperationId.
- Configuracion declarativa opcional.

Ejemplo: `almacenamiento-documental` puede aparecer como flow detectado o configurado, pero no debe ser un modulo hardcodeado obligatorio.

## Estructura obligatoria

Extender:

```text
Tools/e2e-agent/
  package.json
  config.local.example.json
  README.md
  docs/
    CONFIGURACION.md
    ALMACENAMIENTO_DOCUMENTAL.md
  fixtures/
    files/
      small.txt
      small.pdf
  src/
    cli.js
    config.js
    auth.js
    openapi.js
    payloadFactory.js
    probeRunner.js
    httpClient.js
    reporter.js
    masking.js
    utils.js
    flowPlanner.js
    flowRegistry.js
    flowRunner.js
    fixtureManager.js
    concurrencyRunner.js
    businessRules.js
  reports/
```

`reports/`, `.tmp/`, `.env`, `config.local.json` y secretos locales deben quedar ignorados por git.

## Tecnologia permitida

Usar Node.js.

Dependencias permitidas:

- `axios`
- `commander`
- `dotenv`

Evitar:

- Frameworks pesados.
- ORMs.
- Dependencias innecesarias.
- Motores externos de testing si `node:test` es suficiente.

## Comandos oficiales

### Instalacion

Desde la raiz del repo:

```bash
npm.cmd --prefix Tools/e2e-agent install
```

### Probe tecnico existente

```bash
npm.cmd --prefix Tools/e2e-agent run probe -- --config config.local.json
```

### Probe tecnico dry-run

```bash
npm.cmd --prefix Tools/e2e-agent run probe -- --config config.local.json --dry-run
```

### Motor generico dry-run

Debe implementarse:

```bash
npm.cmd --prefix Tools/e2e-agent run e2e-agent -- --config config.local.json --flow auto --dry-run
```

Debe:

- Hacer login.
- Leer Swagger.
- Descubrir endpoints.
- Inferir candidatos de flujo.
- Reportar plan.
- Reportar `needs_input` si falta informacion.
- No ejecutar negocio.

### Motor generico no interactivo

Debe implementarse:

```bash
npm.cmd --prefix Tools/e2e-agent run e2e-agent -- --config config.local.json --flow auto --no-interactive
```

Debe:

- Ejecutar solo pasos permitidos por config.
- Bloquear mutaciones si no estan autorizadas.
- No preguntar.
- Reportar faltantes.

### Motor generico con mutaciones controladas

Debe implementarse:

```bash
npm.cmd --prefix Tools/e2e-agent run e2e-agent -- --config config.local.json --flow auto --allow-mutations --no-interactive
```

Debe permitir:

- `POST`
- `PUT`
- `PATCH`

No debe permitir:

- `DELETE`

salvo que exista autorizacion separada.

### Motor generico con destructivos

Debe implementarse con barrera explicita:

```bash
npm.cmd --prefix Tools/e2e-agent run e2e-agent -- --config config.local.json --flow auto --allow-mutations --allow-destructive --no-interactive
```

Debe:

- Requerir `allowDestructiveMethods=true` en config.
- Requerir `environment` distinto de `production`.
- Requerir que el recurso haya sido creado por el agente o este marcado como seguro.

### Concurrencia

Debe implementarse:

```bash
npm.cmd --prefix Tools/e2e-agent run e2e-agent -- --config config.local.json --flow auto --concurrency 20 --duration 30s --no-interactive
```

Debe:

- Ejecutar el plan inferido o configurado con N workers.
- Medir latencias.
- Medir errores.
- Generar estadisticas.

## Configuracion

Extender `config.local.example.json` sin romper el config actual.

Ejemplo:

```json
{
  "baseUrl": "http://localhost:5022",
  "openApiUrl": "/swagger/v1/swagger.json",
  "environment": "local",
  "auth": {
    "loginUrl": "/api/accout/ValidaUserAplicacion",
    "method": "POST",
    "tokenPath": "data.token",
    "body": {
      "IdEmpresa": 1,
      "IdModulo": 1,
      "User": "${E2E_USER}",
      "Password": "${E2E_PASSWORD}"
    }
  },
  "probe": {
    "includeMethods": ["GET", "POST", "PUT", "DELETE", "PATCH"],
    "allowDestructiveMethods": false,
    "defaultRequiresAuth": true,
    "timeoutMs": 15000,
    "maxEndpoints": 0,
    "requestDelayMs": 0,
    "failOnUnexpected500": true,
    "denylistEndpoints": []
  },
  "flow": {
    "allowMutations": false,
    "allowDestructiveMethods": false,
    "defaultMode": "auto",
    "maxSteps": 25,
    "stopOnFailure": true,
    "requestDelayMs": 0
  },
  "fixtures": {
    "files": {
      "smallText": "fixtures/files/small.txt",
      "smallPdf": "fixtures/files/small.pdf"
    }
  },
  "defaults": {
    "IdEmpresa": 1,
    "IdModulo": 1
  },
  "flows": {
    "auto": {
      "mode": "inferred"
    }
  },
  "businessRules": []
}
```

El usuario puede crear flows declarativos opcionales:

```json
{
  "flows": {
    "storage-like": {
      "mode": "declared",
      "allowMutations": true,
      "steps": [
        {
          "name": "init",
          "method": "POST",
          "path": "/api/gestor-documental/almacenamiento/upload-temporal/init",
          "bodyFrom": "schema",
          "save": {
            "rutaTemporalId": "data.RutaTemporalId",
            "archivoTemporalId": "data.ArchivoTemporalId"
          }
        },
        {
          "name": "status",
          "method": "GET",
          "path": "/api/gestor-documental/almacenamiento/upload-temporal/{{rutaTemporalId}}/{{archivoTemporalId}}/status"
        }
      ]
    }
  }
}
```

Importante:

- Este ejemplo no implica hardcodear almacenamiento.
- Es solo una definicion declarativa que el usuario puede crear.

## Validacion runtime obligatoria

Validar:

- Config null.
- `baseUrl` vacio.
- `openApiUrl` vacio.
- `auth.loginUrl` vacio.
- `auth.tokenPath` vacio.
- `flow.allowMutations` boolean.
- `flow.allowDestructiveMethods` boolean.
- `flow.maxSteps` numerico positivo.
- `concurrency` numerico positivo cuando se use.
- `duration` con formato valido.
- Fixture inexistente.
- Flow declarado inexistente.
- Step declarado sin method/path.
- Metodo HTTP invalido.
- Path declarado no encontrado en Swagger, salvo que `allowUnknownDeclaredSteps=true`.

Si falla:

- Detener ejecucion.
- Mostrar mensaje claro.
- Usar exit code `2`.

## CLI

Extender `src/cli.js`.

Debe soportar:

```text
probe
e2e-agent
```

Opciones para `e2e-agent`:

```text
--config <path>
--flow <name>
--env <environment>
--dry-run
--no-interactive
--allow-mutations
--allow-destructive
--concurrency <number>
--duration <value>
```

Flujo CLI:

1. Cargar config.
2. Resolver variables de entorno.
3. Validar config.
4. Login.
5. Leer Swagger.
6. Descubrir endpoints.
7. Resolver flow:
   - declarado en config,
   - o `auto` inferido.
8. Planear pasos.
9. Si `--dry-run`, reportar plan sin ejecutar.
10. Validar politicas de mutacion.
11. Ejecutar plan o concurrencia.
12. Generar reportes.
13. Terminar con exit code correcto.

## JWT como unico paso fijo

El agente siempre debe:

- Ejecutar login.
- Resolver JWT.
- Guardarlo solo en memoria.
- Usarlo en requests protegidos.
- Enmascararlo en logs/reportes.

Ningun otro paso de negocio debe ser fijo.

## Flow planner generico

Crear:

```text
src/flowPlanner.js
```

Debe inferir candidatos de flujo usando:

- Prefijos de path.
- Tags.
- OperationId.
- Verbos comunes: `init`, `create`, `upload`, `chunk`, `status`, `complete`, `cancel`, `delete`.
- Parametros path compartidos.
- Campos de response que aparecen luego como path/query/body.
- RequestBody properties.
- Responses documentadas.

Salida esperada:

```json
{
  "flow": "auto",
  "status": "planned",
  "confidence": 0.82,
  "steps": [
    {
      "name": "step-1",
      "method": "POST",
      "path": "/api/example/init",
      "requiresAuth": true,
      "mutating": true,
      "destructive": false,
      "inputs": [],
      "outputs": ["data.id"]
    }
  ],
  "missingInputs": [],
  "warnings": []
}
```

Si no puede inferir:

```json
{
  "flow": "auto",
  "status": "needs_input",
  "missingInputs": [
    {
      "field": "nombreGabinete",
      "reason": "required body field without default"
    }
  ],
  "recommendations": [
    "Agregar defaults.nombreGabinete en config.local.json",
    "Agregar flow declarado para este endpoint"
  ]
}
```

## Flow registry declarativo

Crear:

```text
src/flowRegistry.js
```

Debe:

- Leer `config.flows`.
- Resolver `--flow`.
- Retornar flow declarado si existe.
- Usar planner si `--flow auto`.
- Validar steps.
- No ejecutar nada.

Un step declarado puede tener:

```json
{
  "name": "crear",
  "method": "POST",
  "path": "/api/recurso",
  "headers": {},
  "body": {},
  "bodyFrom": "schema",
  "fixture": "smallPdf",
  "contentType": "application/octet-stream",
  "save": {
    "id": "data.id"
  },
  "expect": {
    "status": [200, 201, 400, 409],
    "noUnexpected500": true
  }
}
```

## Flow runner generico

Crear:

```text
src/flowRunner.js
```

Debe:

- Ejecutar steps en orden.
- Reemplazar templates `{{variable}}`.
- Resolver path/query/body.
- Generar payload desde schema si `bodyFrom=schema`.
- Usar fixtures si el step lo requiere.
- Guardar outputs con JSON path.
- Registrar cada step.
- Clasificar resultado.
- Respetar `stopOnFailure`.
- No ejecutar mutaciones si no estan autorizadas.
- No ejecutar destructivos si no estan autorizados.

Clasificaciones:

- `passed`
- `warning`
- `business_or_validation`
- `auth_failed`
- `unexpected_500`
- `not_executable`
- `needs_input`
- `blocked_by_policy`
- `fixture_missing`
- `missing_required_schema`

## Politicas de seguridad

Por defecto:

```text
allowMutations=false
allowDestructiveMethods=false
```

Metodos mutantes:

- `POST`
- `PUT`
- `PATCH`

Metodo destructivo:

- `DELETE`

Reglas:

- Si `allowMutations=false`, no ejecutar `POST`, `PUT`, `PATCH` en modo flow.
- Si `allowDestructiveMethods=false`, no ejecutar `DELETE`.
- Si `environment=production`, no ejecutar mutaciones/destructivos aunque el flag venga activo, salvo override explicito `allowProductionMutations=true` y confirmacion no interactiva prohibida.
- En modo `--no-interactive`, nunca pedir confirmacion.
- En modo interactivo, preguntar solo cuando falten datos o haya riesgo.

## Fixture manager

Crear:

```text
src/fixtureManager.js
```

Debe:

- Resolver fixture por nombre.
- Validar existencia.
- Calcular:
  - nombre archivo,
  - extension,
  - tamano bytes,
  - SHA256,
  - content type inferido.
- Leer bytes solo para ejecutar el step.
- No guardar contenido del archivo en reportes.

Fixtures minimos:

```text
Tools/e2e-agent/fixtures/files/small.txt
Tools/e2e-agent/fixtures/files/small.pdf
```

Si `small.pdf` real no es viable, crear un fixture PDF minimo valido o documentar que debe ser agregado por QA.

## Business rules declarativas

Crear:

```text
src/businessRules.js
```

Debe soportar matrices declarativas desde config:

```json
{
  "businessRules": [
    {
      "endpoint": "DELETE /api/gestor-documental/eliminar-documento/{idAlmacen}",
      "flow": "delete-documento",
      "rules": [
        {
          "code": "DELETE_NOT_FOUND",
          "description": "Documento no existe",
          "expectedHttpStatus": 404,
          "dataRequired": ["idAlmacen inexistente", "nombreGabinete valido"]
        }
      ]
    }
  ]
}
```

Debe:

- Incluir reglas en reporte.
- Marcar `not_executed` si no hay datos seguros.
- No ejecutar `DELETE` por defecto.
- No inventar datos destructivos.

## Concurrency runner

Crear:

```text
src/concurrencyRunner.js
```

Debe:

- Ejecutar plan con N workers.
- Respetar `duration`.
- Registrar iteraciones.
- Reusar login/JWT de forma segura.
- Calcular metricas.

Metricas obligatorias:

- `vus`
- `durationSeconds`
- `iterations`
- `totalRequests`
- `successfulRequests`
- `failedRequests`
- `errorRate`
- `requestsPerSecond`
- `avgDurationMs`
- `p50DurationMs`
- `p90DurationMs`
- `p95DurationMs`
- `p99DurationMs`
- `maxDurationMs`
- `httpStatus`
- `errorsByEndpoint`
- `thresholds`

Thresholds minimos:

```json
{
  "errorRateBelow1Percent": true,
  "p95Below1000Ms": true,
  "noUnexpected500": true
}
```

## Reporte JSON extendido

Generar:

```text
reports/api-e2e-{flow}-{timestamp}.summary.json
```

Debe incluir:

- `runId`
- `flow`
- `environment`
- `baseUrl`
- `startedAt`
- `finishedAt`
- `status`
- `summary`
- `auth`
- `context`
- `plannedSteps`
- `executedSteps`
- `missingInputs`
- `createdResources`
- `businessRuleValidations`
- `concurrency`
- `failures`
- `warnings`
- `recommendations`

Ejemplo:

```json
{
  "runId": "api-e2e-auto-20260529T120000Z",
  "flow": "auto",
  "status": "needs_input",
  "summary": {
    "plannedSteps": 5,
    "executedSteps": 0,
    "blockedSteps": 3
  },
  "missingInputs": [
    {
      "field": "nombreGabinete",
      "source": "requestBody",
      "recommendation": "Agregar defaults.nombreGabinete"
    }
  ]
}
```

## Reporte HTML extendido

Generar:

```text
reports/api-e2e-{flow}-{timestamp}.report.html
```

Debe incluir:

- Resumen.
- Estado del flow.
- Plan de steps.
- Steps ejecutados.
- Datos faltantes.
- Recursos creados.
- Reglas de negocio.
- Concurrencia.
- Fallas.
- Recomendaciones.

## Exit codes

```text
0 = passed o dry-run sin fallas criticas
1 = fallas criticas de ejecucion: unexpected_500, auth_failed, threshold fallido
2 = error de config, auth inicial, swagger o flow invalido
3 = needs_input en modo --no-interactive
```

## Seguridad obligatoria

- No imprimir password.
- No guardar JWT completo.
- No guardar body login real.
- No guardar secrets.
- No guardar connection strings.
- No guardar contenido completo de fixtures.
- No ejecutar mutaciones por defecto.
- No ejecutar `DELETE` por defecto.
- No ejecutar destructivos en production.
- Enmascarar headers sensibles.

## Pruebas obligatorias

Agregar pruebas con `node:test` para:

- CLI reconoce `e2e-agent`.
- `--flow auto --dry-run` genera plan sin ejecutar negocio.
- Planner agrupa endpoints por prefijo y parametros compartidos.
- Planner devuelve `needs_input` cuando faltan datos.
- Flow declarado invalido falla con exit code `2`.
- Mutaciones bloqueadas por defecto.
- `allow-mutations` permite `POST/PUT/PATCH`.
- `DELETE` sigue bloqueado sin `allow-destructive`.
- Fixture inexistente clasifica `fixture_missing`.
- Fixture metadata calcula bytes, extension y SHA256.
- Runner reemplaza `{{variables}}`.
- Runner guarda outputs desde JSON path.
- Business rules se reportan como `not_executed`.
- Concurrency calcula percentiles.
- Reporte extendido incluye campos obligatorios.
- Masking sigue protegiendo secretos.

## Criterios de aceptacion

- `npm.cmd --prefix Tools/e2e-agent run probe -- --config config.local.json` sigue funcionando.
- `npm.cmd --prefix Tools/e2e-agent run probe -- --config config.local.json --dry-run` sigue funcionando.
- `npm.cmd --prefix Tools/e2e-agent run e2e-agent -- --config config.local.json --flow auto --dry-run` funciona.
- `--flow auto` no requiere flow hardcodeado.
- JWT es el unico paso fijo.
- El planner genera candidatos o `needs_input`.
- Flows declarativos por config funcionan.
- Mutaciones bloqueadas por defecto.
- Destructivos bloqueados por defecto.
- Fixtures genericos funcionan.
- Concurrencia genera estadisticas.
- Reportes JSON/HTML extendidos se generan.
- Secretos siguen enmascarados.
- Tests pasan.
- OpenSpec valida.

## Fuera de alcance

- BD directa obligatoria.
- IA externa obligatoria.
- Deduccion perfecta de todos los flujos sin configuracion.
- Flow fijo de almacenamiento.
- Flow fijo de eliminacion.
- Cleanup destructivo automatico.
- Ejecucion destructiva en production.

## Guia de ejemplo: almacenamiento como flow inferible o declarado

Esta guia es solo un ejemplo de uso del motor generico. No debe implementarse como codigo fijo.

El planner podria detectar endpoints relacionados:

```text
POST /api/gestor-documental/almacenamiento/upload-temporal/init
PUT  /api/gestor-documental/almacenamiento/upload-temporal/{rutaTemporalId}/{archivoTemporalId}/chunk/{chunkIndex}
GET  /api/gestor-documental/almacenamiento/upload-temporal/{rutaTemporalId}/{archivoTemporalId}/status
POST /api/gestor-documental/almacenamiento/upload-temporal/{rutaTemporalId}/{archivoTemporalId}/complete
POST /api/gestor-documental/almacenamiento
```

Relaciones inferibles:

- `init` produce `RutaTemporalId`.
- `init` produce `ArchivoTemporalId`.
- `chunk`, `status` y `complete` consumen esos IDs.
- `POST /almacenamiento` consume `RutaTemporalId`.
- `Documentos[].ArchivoTemporalId` consume `ArchivoTemporalId`.

Si faltan datos como `NombreGabinete`, el agente debe responder:

```json
{
  "status": "needs_input",
  "missingInputs": [
    {
      "field": "NombreGabinete",
      "recommendation": "Agregar defaults.NombreGabinete o flow declarado"
    }
  ]
}
```

## Instruccion final

Implementar el motor generico de flows E2E garantizando:

- JWT como unico paso fijo.
- Sin flows hardcodeados por controller.
- Planner generico por Swagger/OpenAPI.
- Flows declarativos opcionales por config.
- Politicas seguras de mutacion/destructivos.
- Fixtures genericos.
- Concurrencia.
- Reportes extendidos.
- Compatibilidad con el MVP `probe`.
- Tests y validacion OpenSpec.
