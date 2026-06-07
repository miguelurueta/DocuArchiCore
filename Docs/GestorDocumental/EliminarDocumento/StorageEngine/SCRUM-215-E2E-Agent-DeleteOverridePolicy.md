# SCRUM-215 - E2E Agent DeleteOverridePolicy

## Estado real

SCRUM-239 deja creada la matriz completa de fixtures E2E solicitada por el documento fuente `Arquitectura-Final/TIKET/SCRUM-215-Prompt-Implementacion-DeleteOverridePolicy.md`.

Estado al cierre documental:

| Frente | Estado | Evidencia |
|---|---|---|
| Fixtures obligatorios | Cumplido | `Tools/e2e-agent/fixtures/scrum-215-delete-*.inputs.json` |
| Metadata por fixture | Cumplido | `expectedResponse`, `preconditions`, `requestDefaults`, `notes` |
| Test suite interna del agente | Cumplido | `npm.cmd --prefix Tools/e2e-agent test` -> `79/79` |
| Dry-run autenticado | Cumplido | `31/31` fixtures passed con API local `https://localhost:7101` |
| E2E real seguro/concurrente | Cumplido | `DELETE_NOT_FOUND` passed; `DELETE_ALREADY_REMOVED` reproducido por concurrencia same-id con `idAlmacen=16138`; concurrencia multi-id `DELETE_OK` passed con `idAlmacen=16130..16137` |
| E2E real destructivo | Cumplido para restricciones anulables | allow real de `DELETE_RADICADO_INVENTORY_BLOCKED`, `DELETE_SIGNED_DOCUMENT_BLOCKED` y `DELETE_SIGNED_VERSIONS_BLOCKED` con semillas controladas |
| Validacion automatica de `expectedResponse` | Pendiente tecnico | el agente conserva metadata, pero aun no la afirma automaticamente |

## Comandos oficiales

Pruebas internas del agente:

```powershell
npm.cmd --prefix Tools\e2e-agent test
```

Dry-run por fixture:

```powershell
npm.cmd --prefix Tools\e2e-agent run flow:dry -- --target eliminar-documento --input-file Tools/e2e-agent/fixtures/<fixture>.inputs.json
```

E2E real destructivo solo con semilla descartable:

```powershell
npm.cmd --prefix Tools\e2e-agent run flow:auto -- --target eliminar-documento --input-file Tools/e2e-agent/fixtures/<fixture>.inputs.json --allow-mutations --allow-destructive
```

Si se usa configuracion local:

```powershell
npm.cmd --prefix Tools\e2e-agent run flow:auto -- --config config.local.json --target eliminar-documento --input-file Tools/e2e-agent/fixtures/<fixture>.inputs.json --allow-mutations --allow-destructive
```

## Intento dry-run registrado

Comando ejecutado:

```powershell
npm.cmd --prefix Tools\e2e-agent run flow:dry -- --target eliminar-documento --input-file Tools/e2e-agent/fixtures/scrum-215-delete-override-workflow-never-override.inputs.json
```

Resultado: genero reportes, pero no pudo autenticar contra API local: `Login failed with HTTP 0`. No ejecuto mutaciones ni requests de negocio.

## Dry-run matriz completa ejecutado

Luego de levantar `DocuArchi.Api` local en `https://localhost:7101`, el dry-run autenticado de la matriz completa paso para los 31 fixtures `scrum-215-delete*.inputs.json`.

| Campo | Resultado |
|---|---|
| API | `https://localhost:7101` |
| Login | Passed |
| Swagger discovery | Passed |
| Fixtures | `31/31` passed |
| Endpoint planificado | `DELETE /api/gestor-documental/eliminar-documento/{idAlmacen}` |
| Missing inputs | `0` |
| Mutaciones | Ninguna, modo `flow:dry` |
| Reportes | `Tools/e2e-agent/reports/api-e2e-auto-20260606T205049Z-eliminar-documento` a `api-e2e-auto-20260606T205114Z-eliminar-documento` |

## E2E real seguro ejecutado

Se ejecuto un caso real no destructivo con feature flag activo:

```text
FeatureFlags__DELETE_STORAGE_ENGINE_V2=true
```

Comando:

```powershell
npm.cmd --prefix Tools\e2e-agent run flow:auto -- --target eliminar-documento --input-file Tools/e2e-agent/.tmp/scrum-239-delete-not-found-real.inputs.json --allow-mutations --allow-destructive
```

Resultado:

| Campo | Valor |
|---|---|
| Reporte | `Tools/e2e-agent/reports/api-e2e-auto-20260606T205418Z-eliminar-documento/api-e2e-auto-20260606T205418Z.summary.json` |
| Request | `DELETE /api/gestor-documental/eliminar-documento/16132555?nombreGabinete=Contabil&sourceModule=PRODUCCION` |
| HTTP | `404` |
| Codigo | `DELETE_NOT_FOUND` |
| `meta.Status` | `not_found` |
| `errors[0].Message` | `No existe documento para el idAlmacen indicado` |
| `errors[0].UserMessage` | `No se encontro el documento solicitado` |
| Mutacion | Ninguna esperada; documento inexistente |

## E2E real concurrente `DELETE_ALREADY_REMOVED`

Se ejecuto una prueba destructiva controlada por concurrencia con una semilla descartable:

```text
idAlmacen=16138
nombreGabinete=CONTABIL
sourceModule=WORKFLOW
```

Comando:

```powershell
npm.cmd --prefix Tools\e2e-agent run flow:load -- --target eliminar-documento --input-file Tools/e2e-agent/.tmp/scrum-239-delete-concurrency-already-removed.inputs.json --users 5 --iterations 1 --allow-mutations --allow-destructive-methods --force
```

Resultado del agente:

| Campo | Valor |
|---|---|
| Reporte | `Tools/e2e-agent/reports/api-e2e-load-20260606T211630Z-eliminar-documento/api-e2e-load-20260606T211630Z.summary.json` |
| Total requests | `5` |
| HTTP `200` | `1` |
| HTTP `409` | `1` |
| HTTP `404` | `3` |
| Unexpected 500 | `0` |
| Timeouts/network errors | `0` |

Evidencia del codigo funcional en log API:

```text
Delete orchestrator DB phase end requestId=fe372d963d954b52a13ce4f2c6befd35 idAlmacen=16138 success=False code=DELETE_ALREADY_REMOVED
```

Interpretacion: la carrera fue efectiva. Un request elimino el documento, otro habia pasado validaciones iniciales y fallo en la fase DB al no encontrar fila lockeable, devolviendo `DELETE_ALREADY_REMOVED`; los tres restantes entraron despues y devolvieron `DELETE_NOT_FOUND`.

## E2E real concurrente multi-id `DELETE_OK`

Se ejecuto una prueba destructiva controlada con documentos descartables diferentes para validar que eliminaciones simultaneas sobre IDs distintos no introducen bloqueos cruzados, 500, timeouts ni errores de red.

Semillas provistas:

```text
idAlmacen=16130..16137
nombreGabinete=CONTABIL
sourceModule=WORKFLOW
```

Comando:

```powershell
npm.cmd --prefix Tools\e2e-agent run flow:load -- --target eliminar-documento --input-file Tools/e2e-agent/.tmp/scrum-239-delete-multi-id-concurrency.inputs.json --users 8 --iterations 1 --allow-mutations --allow-destructive-methods --force
```

Resultado del agente:

| Campo | Valor |
|---|---|
| Reporte | `Tools/e2e-agent/reports/api-e2e-load-20260606T212747Z-eliminar-documento/api-e2e-load-20260606T212747Z.summary.json` |
| Total requests | `8` |
| HTTP `200` | `8` |
| HTTP `4xx/5xx` | `0` |
| Unexpected 500 | `0` |
| Timeouts/network errors | `0` |
| Duracion | `322 ms` |
| Latencia | min `228 ms`, max `319 ms`, avg `285.875 ms` |

Evidencia funcional en log API:

| idAlmacen | Resultado confirmado |
|---:|---|
| `16130` | `DELETE_DB_OK`, `DELETE_PHYSICAL_OK`, `DELETE_OK` |
| `16131` | `DELETE_DB_OK`, `DELETE_PHYSICAL_OK`, `DELETE_OK` |
| `16132` | `DELETE_DB_OK`, `DELETE_PHYSICAL_OK`, `DELETE_OK` |
| `16133` | `DELETE_DB_OK`, `DELETE_PHYSICAL_OK`, `DELETE_OK` |
| `16134` | `DELETE_DB_OK`, `DELETE_PHYSICAL_OK`, `DELETE_OK` |
| `16135` | `DELETE_DB_OK`, `DELETE_PHYSICAL_OK`, `DELETE_OK` |
| `16136` | `DELETE_DB_OK`, `DELETE_PHYSICAL_OK`, `DELETE_OK` |
| `16137` | `DELETE_DB_OK`, `DELETE_PHYSICAL_OK`, `DELETE_OK` |

Observacion: se observaron registros de compensacion `DEL-FS-XML-INDEX-RECONCILE` con `persisted=False` para reconciliacion XML de expediente en algunas semillas. La compensacion no fallo la solicitud; todas las respuestas fueron `200`, sin 500 ni timeout, y la auditoria fisica final registro `DELETE_PHYSICAL_OK`.

## E2E real allow `DELETE_RADICADO_INVENTORY_BLOCKED`

| Campo | Valor |
|---|---|
| Reporte | `Tools/e2e-agent/reports/api-e2e-auto-20260607T114056Z-eliminar-documento/api-e2e-auto-20260607T114056Z.summary.json` |
| Request | `DELETE /api/gestor-documental/eliminar-documento/14831?nombreGabinete=CONTABIL&sourceModule=PRODUCCION` |
| HTTP | `200` |
| Resultado | `DELETE_OK` |
| Permiso temporal | `MASTER_ELIMINAR_REGISTRO=1` para `IdUsuarioDa=4`, restaurado a `0` al finalizar. |
| Evidencia API | `DELETE_RADICADO_INVENTORY_BLOCKED` con `canDelete=True`; `overrideGranted=True`, `permissionCode=MASTER_ELIMINAR_REGISTRO`, `decisionReason=permission_granted`; `DELETE_DB_OK`, `DELETE_PHYSICAL_OK`, `DELETE_OK`. |

## E2E real allow `DELETE_SIGNED_DOCUMENT_BLOCKED`

| Campo | Valor |
|---|---|
| Reporte | `Tools/e2e-agent/reports/api-e2e-auto-20260607T115645Z-eliminar-documento/api-e2e-auto-20260607T115645Z.summary.json` |
| Request | `DELETE /api/gestor-documental/eliminar-documento/15303?nombreGabinete=CONTABIL&sourceModule=PRODUCCION` |
| HTTP | `200` |
| Resultado | `DELETE_OK` |
| Permiso temporal | `UTIL_FIR_MASTER_ELIMINA_DOCUMENTO=1` para usuario `141`, restaurado a `0` al finalizar. |
| Evidencia API | `DELETE_SIGNED_DOCUMENT_BLOCKED` con `overrideGranted=True`, `permissionCode=gd.firma.master.elimina.documento`, `decisionReason=permission_granted`; `DELETE_DB_OK`, `DELETE_PHYSICAL_OK`, `DELETE_OK`. |

## E2E real allow `DELETE_SIGNED_VERSIONS_BLOCKED`

| Campo | Valor |
|---|---|
| Reporte | `Tools/e2e-agent/reports/api-e2e-auto-20260607T120522Z-eliminar-documento/api-e2e-auto-20260607T120522Z.summary.json` |
| Request | `DELETE /api/gestor-documental/eliminar-documento/15353?nombreGabinete=CONTABIL&sourceModule=PRODUCCION` |
| HTTP | `200` |
| Resultado | `DELETE_OK` |
| Permiso temporal | `UTIL_FIR_MASTER_ELIMINA_DOCUMENTO=1` para usuario `141`, restaurado a `0` al finalizar. |
| Evidencia API | `DELETE_SIGNED_VERSIONS_BLOCKED` con `overrideGranted=True`, `permissionCode=gd.firma.master.elimina.documento`, `decisionReason=permission_granted`; `DELETE_DB_OK`, `DELETE_PHYSICAL_OK`, `DELETE_OK`. |

## Matriz completa de fixtures

| Fixture | Escenario | Modulo | Permiso esperado | HTTP | Codigo esperado | Decision | Ejecucion |
|---|---|---|---|---:|---|---|---|
| `scrum-215-delete-not-found.inputs.json` | Documento inexistente | `PRODUCCION` | No aplica | 404 | `DELETE_NOT_FOUND` | Deny | Dry-run passed; real seguro passed con fixture temporal |
| `scrum-215-delete-already-removed.inputs.json` | Documento ya eliminado | `PRODUCCION` | No aplica | 409 | `DELETE_ALREADY_REMOVED` | Deny | Reproducido por concurrencia con fixture temporal sobre `16138` |
| `scrum-215-delete-shared-active.inputs.json` | Compartido activo | `PRODUCCION` | `MASTER_ELIMINAR_REGISTRO` | 409 | `DEL-BIZ-SHARED-ACTIVE` | Deny | Real ejecutado con semilla manual `7950 / CORRESPO`; log confirma bloqueo compartido activo |
| `scrum-215-delete-production-radicado-active.inputs.json` | Produccion con radicado activo | `PRODUCCION` | `MASTER_ELIMINAR_REGISTRO` | 409 | `DEL-BIZ-PRODUCTION-RADICADO-ACTIVE` | Deny | Real ejecutado con semilla manual `17071 / PRODUCIONDOC`; log confirma bloqueo |
| `scrum-215-delete-workflow-blocked-produccion.inputs.json` | Workflow activo desde produccion | `PRODUCCION` | `MASTER_ELIMINAR_REGISTRO` | 409 | `DELETE_WORKFLOW_BLOCKED` | Deny | Real ejecutado con semilla manual `16174 / CONTABIL`; log confirma bloqueo |
| `scrum-215-delete-workflow-blocked-docuarchi.inputs.json` | Workflow activo desde DocuArchi | `DOCUARCHI` | `gd.firma.master.elimina.documento` | 409 | `DELETE_WORKFLOW_BLOCKED` | Deny | Pendiente semilla |
| `scrum-215-delete-radicado-inventory-deny.inputs.json` | Inventario/radicado sin master | `PRODUCCION` | Sin master | 409 | `DELETE_RADICADO_INVENTORY_BLOCKED` | Deny | Real ejecutado con semilla manual `15546 / CONTABIL`; bloqueo confirmado |
| `scrum-215-delete-radicado-inventory-allow.inputs.json` | Inventario/radicado con master | `PRODUCCION` | `MASTER_ELIMINAR_REGISTRO` | 200 | `DELETE_OK` | Allow | Real ejecutado con semilla `14831 / CONTABIL`; reporte `api-e2e-auto-20260607T114056Z` |
| `scrum-215-delete-radicado-inventory-docuarchi-deny.inputs.json` | Inventario/radicado modulo incorrecto | `DOCUARCHI` | `MASTER_ELIMINAR_REGISTRO` | 409/403 | no debe permitir override | Deny | Pendiente semilla |
| `scrum-215-delete-expediente-blocked-master.inputs.json` | Expediente cerrado con master | `PRODUCCION` | `MASTER_ELIMINAR_REGISTRO` | 409 | `DELETE_EXPEDIENTE_BLOCKED` | Deny | Real ejecutado con semilla manual `16167 / CONTABIL`; log confirma bloqueo |
| `scrum-215-delete-expediente-blocked-firma.inputs.json` | Expediente cerrado con permiso firma | `PRODUCCION` | `gd.firma.master.elimina.documento` | 409 | `DELETE_EXPEDIENTE_BLOCKED` | Deny | Pendiente semilla |
| `scrum-215-delete-signed-document-deny.inputs.json` | Documento firmado sin permiso | `PRODUCCION` | Sin firma master | 409 | `DELETE_SIGNED_DOCUMENT_BLOCKED` | Deny | Real ejecutado con semilla manual `15397 / CONTABIL`; bloqueo confirmado |
| `scrum-215-delete-signed-document-allow.inputs.json` | Documento firmado con firma master | `PRODUCCION` | `gd.firma.master.elimina.documento` | 200 | `DELETE_OK` | Allow | Real ejecutado con semilla `15303 / CONTABIL`; reporte `api-e2e-auto-20260607T115645Z` |
| `scrum-215-delete-signed-document-master-deny.inputs.json` | Documento firmado con master registro | `PRODUCCION` | `MASTER_ELIMINAR_REGISTRO` | 409 | `DELETE_SIGNED_DOCUMENT_BLOCKED` | Deny | Pendiente semilla |
| `scrum-215-delete-signed-versions-deny.inputs.json` | Versiones firmadas sin permiso | `PRODUCCION` | Sin firma master | 409 | `DELETE_SIGNED_VERSIONS_BLOCKED` | Deny | Real ejecutado con semilla manual `15355 / CONTABIL`; bloqueo confirmado |
| `scrum-215-delete-signed-versions-allow.inputs.json` | Versiones firmadas con firma master | `PRODUCCION` | `gd.firma.master.elimina.documento` | 200 | `DELETE_OK` | Allow | Real ejecutado con semilla `15353 / CONTABIL`; reporte `api-e2e-auto-20260607T120522Z` |
| `scrum-215-delete-signed-versions-master-deny.inputs.json` | Versiones firmadas con master registro | `PRODUCCION` | `MASTER_ELIMINAR_REGISTRO` | 409 | `DELETE_SIGNED_VERSIONS_BLOCKED` | Deny | Pendiente semilla |
| `scrum-215-delete-snapshot-inconsistent.inputs.json` | Snapshot inconsistente | `PRODUCCION` | `MASTER_ELIMINAR_REGISTRO` | 409/500 | `DELETE_SNAPSHOT_INCONSISTENT` | Deny | Real ejecutado con semilla manual `13287 / CONTABIL`; bloqueo confirmado |
| `scrum-215-delete-workflow-owner-allow.inputs.json` | WORKFLOW owner login match | `WORKFLOW` | No aplica | 200 | `DELETE_OK` | No aplica | Ejecutado con fixture temporal multi-id `16130..16137`; fixture versionado queda pendiente de semilla estable |
| `scrum-215-delete-workflow-owner-deny.inputs.json` | WORKFLOW no owner sin master | `WORKFLOW` | Sin permiso | 403 | `DELETE_FORBIDDEN_OWNER` | No aplica | Real ejecutado con semilla manual `15514 / CONTABIL`; agente clasifica 403 como `auth_failed` aunque API bloqueo correctamente |
| `scrum-215-delete-docuarchi-eliminar-registro.inputs.json` | DOCUARCHI con `ELIMINAR_REGISTRO` | `DOCUARCHI` | `ELIMINAR_REGISTRO` | 200 | `DELETE_OK` | No aplica | Pendiente semilla disposable |
| `scrum-215-delete-docuarchi-master.inputs.json` | DOCUARCHI con master registro | `DOCUARCHI` | `MASTER_ELIMINAR_REGISTRO` | 200 | `DELETE_OK` | No aplica | Pendiente semilla disposable |
| `scrum-215-delete-docuarchi-no-idusuario.inputs.json` | DOCUARCHI sin usuario resuelto | `DOCUARCHI` | No aplica | 403 | `DELETE_FORBIDDEN_OWNER` | No aplica | Pendiente semilla |
| `scrum-215-delete-docuarchi-no-gabinete-permission.inputs.json` | DOCUARCHI sin permiso gabinete | `DOCUARCHI` | Sin permiso | 403 | `DELETE_FORBIDDEN_OWNER` | No aplica | Real ejecutado con semilla manual `14034 / CONTABIL`; gabinete denegado confirmado |
| `scrum-215-delete-produccion-alias.inputs.json` | Alias `GD_PRODUCCION` | `GD_PRODUCCION` | Segun caso base | 200/409 | normalizacion a `PRODUCCION` | Segun regla | Pendiente semilla |
| `scrum-215-delete-docuarchi-alias.inputs.json` | Alias `DA_CONSULTA_LIBRE` | `DA_CONSULTA_LIBRE` | Segun caso base | 200/403 | normalizacion a `DOCUARCHI` | Segun regla | Pendiente semilla |
| `scrum-215-delete-source-invalid-radicacion.inputs.json` | SourceModule invalido | `RADICACION` | No aplica | 400 | sourceModule invalido | Deny | Real ejecutado con fixture temporal; reporte `api-e2e-auto-20260607T111231Z` |

Fixtures iniciales previos que se conservan para compatibilidad:

| Fixture | Uso |
|---|---|
| `scrum-215-delete-override-radicado-inventory-produccion.inputs.json` | Caso principal inventario/radicado desde `PRODUCCION`. |
| `scrum-215-delete-override-signed-document.inputs.json` | Caso principal documento firmado. |
| `scrum-215-delete-override-signed-versions.inputs.json` | Caso principal versiones firmadas con alias legacy. |
| `scrum-215-delete-override-workflow-never-override.inputs.json` | Caso principal workflow como `NeverOverride`. |

## Contrato minimo por fixture

Cada fixture debe contener:

| Campo | Uso |
|---|---|
| `target` | Debe ser `eliminar-documento`. |
| `defaults.idAlmacen` | Placeholder o id semilla. |
| `defaults.nombreGabinete` | Placeholder o gabinete semilla. |
| `defaults.sourceModule` | Modulo canonico o alias que se quiere probar. |
| `requestDefaults.requestId` | Trazabilidad del request. |
| `expectedResponse.httpStatus` | HTTP esperado. |
| `expectedResponse.code` | Codigo funcional esperado. |
| `expectedResponse.override` | `Allow`, `Deny` o `No aplica`. |
| `preconditions.documentState` | Estado de datos requerido. |
| `preconditions.permissions` | Permisos necesarios o ausentes. |
| `preconditions.disposableSeed` | Si el dato debe ser descartable. |
| `preconditions.destructive` | Si el flujo ejecuta delete real. |
| `preconditions.seedRequired` | Si requiere preparacion de datos. |

## Clasificacion de riesgo E2E

| Decision | Riesgo | Politica de ejecucion |
|---|---|---|
| Deny 400/403/404/409 | Bajo/medio | Puede ejecutarse contra datos controlados no destructivos. |
| Allow 200 | Alto | Solo con `--allow-mutations --allow-destructive` y semilla disposable. |
| Alias de modulo | Medio | Validar que el modulo normalizado no active reglas distintas por datos ambiguos. |
| Workflow | Alto | No usar documentos productivos; requiere tarea workflow controlada. |

## Brecha tecnica conocida

El agente actualmente acepta los fixtures y ejecuta el flujo, pero no afirma automaticamente todos los campos de `expectedResponse` como contrato semantico. La metadata queda versionada para que el siguiente paso amplie de forma compatible:

- `contractValidator`
- `businessRules`
- `reporter`
- tests del agente

Hasta cerrar esa mejora, la comparacion de `expectedResponse.code`, `expectedResponse.override` y banderas de response debe revisarse manualmente en los reportes generados.
