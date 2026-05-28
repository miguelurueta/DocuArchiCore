# Agente de pruebas E2E para DocuArchi.Api

## Objetivo

Definir un agente de pruebas para `DocuArchi.Api` capaz de descubrir APIs, deducir flujos de negocio, consultar datos reales de apoyo, ejecutar pruebas E2E y concurrencia, y generar reportes trazables.

El agente debe cubrir dos necesidades:

- Pruebas tecnicas automaticas de contrato, autenticacion, claims, status HTTP y errores inesperados.
- Pruebas reales de negocio usando flujos compuestos, fixtures y datos validos de BD.

## Modos de interaccion

### Modo asistido con IA

La IA participa en discovery y preparacion:

1. Escanea Swagger/OpenAPI.
2. Lee controllers, DTOs, use cases, pipelines y reglas.
3. Consulta BD en modo lectura para encontrar datos validos.
4. Deduce flujos compuestos.
5. Propone escenarios y datos.
6. Pregunta solo lo ambiguo o riesgoso.
7. Ejecuta previa confirmacion del usuario.
8. Interpreta y reporta resultados.

Este modo sirve para crear pruebas nuevas, entender reglas de negocio y preparar fixtures reales.

### Modo automatico

El script ejecuta pruebas ya configuradas sin preguntas:

1. Lee configuracion.
2. Hace login.
3. Reutiliza JWT.
4. Usa fixtures conocidos.
5. Ejecuta flujos o pruebas tecnicas.
6. Genera reportes.
7. Falla con exit code distinto de cero si hay errores criticos.

Este modo sirve para regresion local, QA o CI/CD.

## Comandos esperados

Modo asistido:

```bash
npm run e2e-agent
```

Modo automatico:

```bash
npm run e2e-agent -- --flow almacenamiento-documental --env local --no-interactive
```

Prueba tecnica general:

```bash
npm run e2e-agent -- --flow all --mode technical --env local
```

Concurrencia:

```bash
npm run e2e-agent -- --flow almacenamiento-documental --concurrency 20 --duration 30s
```

## Entradas

Configuracion minima:

```json
{
  "baseUrl": "http://localhost:5022",
  "openApiUrl": "/swagger/v1/swagger.json",
  "environment": "local",
  "auth": {
    "loginUrl": "/api/accout/ValidaUserAplicacion",
    "method": "POST",
    "tokenPath": "data.token"
  }
}
```

Configuracion extendida:

```json
{
  "baseUrl": "http://localhost:5022",
  "openApiUrl": "/swagger/v1/swagger.json",
  "environment": "local",
  "auth": {
    "loginUrl": "/api/accout/ValidaUserAplicacion",
    "method": "POST",
    "body": {
      "IdEmpresa": 1,
      "IdModulo": 1,
      "User": "${E2E_USER}",
      "Password": "${E2E_PASSWORD}"
    },
    "tokenPath": "data.token"
  },
  "database": {
    "mode": "read-only",
    "connectionStringName": "DefaultConnection"
  },
  "defaults": {
    "empresa": "Imagenes S.A.",
    "modulo": "Gestor Documental",
    "usuario": "QA_GESTOR",
    "gabinete": "GAB_PRUEBAS"
  }
}
```

No deben versionarse passwords, JWT completos ni connection strings sensibles.

## Capacidades requeridas

- Descubrir endpoints desde Swagger/OpenAPI.
- Leer controllers y DTOs cuando Swagger no sea suficiente.
- Detectar endpoints protegidos por JWT.
- Ejecutar login y reutilizar `Authorization: Bearer`.
- Validar claims requeridos por endpoint.
- Consultar BD para encontrar datos validos.
- Deducir flujos compuestos entre endpoints.
- Generar payloads basicos desde schemas.
- Usar fixtures de archivos reales.
- Ejecutar pruebas tecnicas.
- Ejecutar pruebas E2E de negocio.
- Ejecutar pruebas de concurrencia.
- Limpiar datos creados cuando sea posible.
- Generar reporte JSON y HTML.

## Pruebas tecnicas automaticas

Para cada endpoint descubierto, el agente debe validar:

- Endpoint existe.
- Metodo HTTP correcto.
- Endpoint protegido responde `401` sin token cuando aplique.
- Token invalido responde `401`.
- Token valido no falla por autenticacion.
- Respuesta JSON cuando aplique.
- No hay `500` inesperado.
- Body vacio produce error controlado cuando aplique.
- Payload minimo desde schema produce exito o error de negocio clasificado.

Estas pruebas son reales porque llaman la API viva, pero no garantizan negocio completo.

## Deduccion de flujos compuestos

El agente debe relacionar endpoints por:

- IDs generados en respuestas y usados como parametros posteriores.
- DTOs y nombres de propiedades compartidas.
- Rutas y nombres de metodos.
- Controllers, use cases y services.
- Tests existentes.
- Datos requeridos desde BD.

Ejemplo para almacenamiento documental:

1. Login.
2. Validar JWT y claims.
3. `POST /api/gestor-documental/almacenamiento/upload-temporal/init`.
4. `PUT /api/gestor-documental/almacenamiento/upload-temporal/{rutaTemporalId}/{archivoTemporalId}/chunk/{chunkIndex}`.
5. `GET /api/gestor-documental/almacenamiento/upload-temporal/{rutaTemporalId}/{archivoTemporalId}/status`.
6. `POST /api/gestor-documental/almacenamiento/upload-temporal/{rutaTemporalId}/{archivoTemporalId}/complete`.
7. `POST /api/gestor-documental/almacenamiento`.
8. Validar resultado.
9. Limpiar si existe endpoint seguro.

## Fixtures de archivos

El agente debe administrar archivos de prueba:

```text
Tools/e2e-agent/fixtures/files/small.pdf
Tools/e2e-agent/fixtures/files/small.txt
Tools/e2e-agent/fixtures/files/image.jpg
Tools/e2e-agent/fixtures/files/empty.pdf
Tools/e2e-agent/fixtures/files/invalid.exe
```

Reglas:

- Fixtures pequenos se pueden versionar.
- Archivos grandes se generan bajo demanda en `.tmp`.
- El agente calcula tamano, extension y SHA256.
- El agente divide archivos en chunks segun el flujo.
- El reporte no guarda contenido completo de archivos.

## Validacion de reglas de negocio

El agente debe analizar controllers, use cases, pipelines, services y rules para identificar restricciones reales de negocio por endpoint.

Para cada endpoint con reglas, debe construir una matriz de escenarios:

```json
{
  "endpoint": "DELETE /api/gestor-documental/eliminar-documento/{idAlmacen}",
  "flow": "eliminar-documento",
  "rules": [
    {
      "code": "DELETE_NOT_FOUND",
      "description": "Documento no existe",
      "expectedHttpStatus": 404,
      "dataRequired": ["idAlmacen inexistente", "nombreGabinete valido"]
    },
    {
      "code": "DELETE_FORBIDDEN_OWNER",
      "description": "Usuario sin permiso o no propietario",
      "expectedHttpStatus": 403,
      "dataRequired": ["usuario sin permiso", "documento de otro propietario"]
    },
    {
      "code": "DELETE_WORKFLOW_BLOCKED",
      "description": "Documento vinculado a workflow activo",
      "expectedHttpStatus": 409,
      "dataRequired": ["documento con IdTareaWorkflow > 0"]
    },
    {
      "code": "DELETE_SIGNED_DOCUMENT_BLOCKED",
      "description": "Documento firmado electronicamente",
      "expectedHttpStatus": 409,
      "dataRequired": ["documento firmado"]
    }
  ]
}
```

El agente debe:

- Leer codigos de error.
- Identificar mensajes esperados.
- Identificar status HTTP esperado.
- Identificar campos y claims requeridos.
- Buscar datos en BD que disparen cada regla.
- Proponer escenarios ejecutables.
- Marcar escenarios no ejecutables por falta de datos.
- Pedir confirmacion antes de ejecutar acciones destructivas.

### Ejemplo: eliminar documento

Endpoint:

```http
DELETE /api/gestor-documental/eliminar-documento/{idAlmacen}?nombreGabinete={gabinete}&sourceModule={sourceModule}
```

Requiere:

- JWT.
- Claim `defaulalias`.
- Claim `usuarioid`.
- `sourceModule` en `GD_PRODUCCION`, `WORKFLOW` o `DA_CONSULTA_LIBRE`.
- Feature flag `DELETE_STORAGE_ENGINE_V2`.

Reglas deducidas:

- `DELETE_NOT_FOUND`: documento inexistente.
- `DELETE_ALREADY_REMOVED`: documento ya marcado como eliminado.
- `DEL-BIZ-SHARED-ACTIVE`: documento compartido activo.
- `DEL-BIZ-PRODUCTION-RADICADO-ACTIVE`: documento con produccion y radicado activo.
- `DELETE_FORBIDDEN_OWNER`: usuario sin permiso o no propietario.
- `DELETE_WORKFLOW_BLOCKED`: documento vinculado a workflow activo.
- `DELETE_RADICADO_INVENTORY_BLOCKED`: documento asociado a inventario con radicado.
- `DELETE_EXPEDIENTE_BLOCKED`: documento asociado a expediente cerrado o inactivo.
- `DELETE_SIGNED_DOCUMENT_BLOCKED`: documento firmado electronicamente.
- `DELETE_SIGNED_VERSIONS_BLOCKED`: documento con versiones firmadas.
- `DELETE_SNAPSHOT_INCONSISTENT`: snapshot incompleto.

Niveles de seguridad para endpoints destructivos:

- `discovery`: analiza codigo y BD, no ejecuta `DELETE`.
- `negative-only`: ejecuta solo casos que deben fallar y no modifican datos.
- `safe-delete`: elimina solo datos creados por el agente o marcados como E2E/QA.
- `full`: ejecuta casos destructivos con autorizacion explicita.

## Concurrencia

El agente debe soportar escenarios de concurrencia cuando el flujo lo requiera.

Escenarios minimos para almacenamiento:

- Varios uploads temporales en paralelo.
- Chunks del mismo archivo enviados en paralelo.
- Reenvio del mismo chunk.
- `complete` simultaneo para el mismo archivo.
- `cancel` mientras hay chunks en curso.
- `status` concurrente durante upload.
- Mismo `RequestId` en paralelo.
- Mismo `ArchivoTemporalId` reutilizado.

Escenarios minimos para eliminar documento:

- Dos `DELETE` simultaneos sobre el mismo `idAlmacen`.
- `DELETE` repetido con el mismo `X-Request-Id`.
- `DELETE` sobre documento ya eliminado.
- Mezcla de usuarios con y sin permisos.

Metricas requeridas:

- Usuarios virtuales.
- Duracion.
- Iteraciones.
- Requests totales.
- Requests por segundo.
- Error rate.
- Latencia promedio, p50, p90, p95, p99 y maxima.
- Status codes.
- Errores por endpoint.
- Duplicados.
- Uploads incompletos.
- Recursos temporales huerfanos.
- Thresholds pasados/fallidos.

## Reportes

Cada ejecucion debe generar:

```text
reports/{flow}-{timestamp}.summary.json
reports/{flow}-{timestamp}.report.html
```

El JSON debe incluir:

- `runId`.
- `flow`.
- `environment`.
- `baseUrl`.
- `startedAt`.
- `finishedAt`.
- `status`.
- `summary`.
- `context`.
- `createdResources`.
- `steps`.
- `businessRuleValidations`.
- `concurrency`.
- `failures`.
- `warnings`.
- `recommendations`.

Ejemplo de validacion de regla:

```json
{
  "businessRuleValidations": [
    {
      "rule": "DELETE_WORKFLOW_BLOCKED",
      "scenario": "Documento con workflow activo",
      "input": {
        "idAlmacen": 12345,
        "nombreGabinete": "GAB_PRUEBAS",
        "sourceModule": "WORKFLOW"
      },
      "expected": {
        "httpStatus": 409,
        "errorCode": "DELETE_WORKFLOW_BLOCKED"
      },
      "actual": {
        "httpStatus": 409,
        "errorCode": "DELETE_WORKFLOW_BLOCKED"
      },
      "status": "passed"
    }
  ]
}
```

Ejemplo de concurrencia:

```json
{
  "concurrency": {
    "enabled": true,
    "scenario": "storage-parallel-uploads",
    "vus": 20,
    "durationSeconds": 30,
    "iterations": 600,
    "summary": {
      "totalRequests": 2400,
      "successfulRequests": 2378,
      "failedRequests": 22,
      "errorRate": 0.0091,
      "requestsPerSecond": 80,
      "avgDurationMs": 145,
      "p50DurationMs": 110,
      "p90DurationMs": 260,
      "p95DurationMs": 410,
      "p99DurationMs": 900,
      "maxDurationMs": 1320
    },
    "httpStatus": {
      "200": 2378,
      "400": 18,
      "500": 4
    },
    "businessChecks": {
      "duplicateRequestId": 0,
      "duplicateArchivoTemporalId": 0,
      "incompleteUploads": 2,
      "orphanTemporaryUploads": 1,
      "doubleCompleteAccepted": 0
    },
    "thresholds": {
      "errorRateBelow1Percent": {
        "passed": true,
        "actual": 0.0091
      },
      "p95Below1000Ms": {
        "passed": true,
        "actual": 410
      },
      "noUnexpected500": {
        "passed": false,
        "actual": 4
      }
    }
  }
}
```

## Seguridad

El agente debe cumplir estas restricciones:

- No guardar passwords en reportes.
- No guardar JWT completo.
- No guardar connection strings sensibles.
- Enmascarar datos sensibles.
- No modificar BD sin autorizacion.
- No ejecutar acciones destructivas sin confirmacion.
- No ejecutar pruebas destructivas en produccion.
- Mantener inventario de recursos creados.
- Intentar limpieza cuando el flujo lo permita.

## Criterios de aceptacion

- El agente descubre endpoints desde Swagger.
- El agente puede autenticarse y reutilizar JWT.
- El agente valida claims requeridos.
- El agente deduce al menos un flujo compuesto real.
- El agente pregunta datos faltantes mediante cuestionario.
- El agente ejecuta el flujo de almacenamiento documental completo con fixture de archivo.
- El agente genera matriz de reglas para `DeleteDocumentoController`.
- El agente valida status HTTP y codigos de error esperados por regla.
- El agente registra estadisticas de concurrencia.
- El agente genera reporte JSON y HTML.
- El agente falla con exit code distinto de cero ante errores criticos.
