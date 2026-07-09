# Pruebas

## Build

```powershell
dotnet build DocuArchiCore.sln
```

Resultado:

```text
Compilacion correcta
9 advertencias existentes
0 errores
```

## Focales Ejecutadas

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~AuditModuleCatalogTests|FullyQualifiedName~RegistrarRadicacionEntranteRepositoryTransactionTests|FullyQualifiedName~RegistrarRadicacionEntranteServiceTests"
```

Resultado:

```text
PASS 79/79
```

## Cobertura

| Prueba | Escenario |
|---|---|
| `AuditModuleCatalogTests` | Normaliza modalidades y variantes con tilde a `RADICACION`. |
| `RegistrarRadicacionEntranteRepositoryTransactionTests` | Builder Q07 emite `MODULO_REGISTRO = RADICACION` y rechaza modulos no radicacion. |
| `RegistrarRadicacionEntranteServiceTests` | Service no pasa `Descripcion_tipo_radicacion` al repository como `moduloRegistro`. |

## E2E

```powershell
$env:RUN_SCRUM326_LIVE_E2E='1'; $env:E2E_BASE_URL='http://localhost:5000'; npm.cmd --prefix Tools/e2e-agent test -- test/scrum326ModuloRegistroRadicacion.live.e2e.test.js
```

Resultado:

```text
PASS 3/3
```

Datos reales usados:

| Campo | Valor |
|---|---|
| `IdPlantilla` | `67` |
| `TipoPlantillaRadicado.IdTipoPlantillaRdicado` | `1` |
| `Remitente.id_Dest_Ext` | `7` |
| `Destinatario.id_Remit_Dest_Int` | `136` |
| `Tipo_tramite.tipo_doc_entrante` | `2` |
| `Tipo_tramite.Descripcion` | `SOLICITUD` |
| `numeroFolios` | `10` |

Evidencia:

- Login JWT real contra API local.
- Request real al endpoint `POST /api/radicacion/registrar-entrante?tipoModuloRadicacion=1`.
- No se presento `ModuloRegistro invalido para radicacion`.
- No se presento `RAD_TXN_Q07`.
- El flujo real secuencial inserto en tablas, retorno `HTTP 200`, `success=true`, `message=OK`, `idRespuestaRadicado=673` y `MODULO_REGISTRO=RADICACION`.
- El cleanup secuencial elimino filas en `ra_log_respuesta_radicado`, `ra_respuesta_radicado`, `ra_registro_general_radicacion` y `RAD_GESTION`.
- Evidencia JSON: `Tools/e2e-agent/reports/scrum-326-modulo-registro-radicacion-live/summary.json`.

## E2E Concurrente Con Cleanup

```powershell
$env:RUN_SCRUM326_LIVE_E2E='1'; $env:SCRUM326_RUN_CONCURRENCY_E2E='1'; $env:SCRUM326_CONCURRENCY='20'; $env:E2E_BASE_URL='http://localhost:5000'; $env:SCRUM326_TIPO_DOC_ENTRANTE='2'; $env:SCRUM326_TIPO_TRAMITE_DESCRIPCION='SOLICITUD'; npm.cmd --prefix Tools/e2e-agent test -- test/scrum326ModuloRegistroRadicacion.live.e2e.test.js
```

Resultado:

```text
PASS 3/3
```

Detalle real de concurrencia:

| Campo | Valor |
|---|---|
| `baseUrl` | `http://localhost:5000` |
| `concurrency` | `20` |
| `beforeMaxRespuesta` | `672` |
| `statusCode` | `200` en las 20 solicitudes |
| `message` | `OK` |
| `idRespuestaRadicado` creados | `675` a `694` |
| `idRadicado` creados | `915` a `934` |
| `cleanup ra_log_respuesta_radicado` | `20` filas |
| `cleanup ra_respuesta_radicado` | `20` filas |
| `cleanup ra_registro_general_radicacion` | `20` filas |
| `cleanup RAD_GESTION` | `20` filas |
| `verificacion post-cleanup` | `0` filas pendientes en tablas principales |

Estadisticas reales de rendimiento del bloque concurrente:

| Metrica | Valor |
|---|---:|
| Requests totales | `20` |
| Duracion total | `193346 ms` |
| Throughput efectivo | `0.1034 req/s` |
| Min | `143 ms` |
| Avg | `221.85 ms` |
| P50 | `217 ms` |
| P90 | `287 ms` |
| P95 | `299 ms` |
| P99 | `308 ms` |
| Max | `308 ms` |

La prueba ejecuta requests concurrentes reales con JWT y payload real. El cleanup borro los registros creados por la corrida en `ra_log_respuesta_radicado`, `ra_respuesta_radicado`, `ra_registro_general_radicacion` y la tabla dinamica de plantilla `RAD_GESTION` resuelta desde `system_plantilla_radicado`. `ra_rad_estados_modulo_radicacion` y `ra_entr_relacion_radicados` no tuvieron filas para esos IDs en esta modalidad de tramite. Las metricas de latencia corresponden al camino exitoso real con insercion y cleanup.

Verificacion SQL post-cleanup:

```text
ra_log_respuesta_radicado        0
ra_respuesta_radicado            0
ra_registro_general_radicacion   0
RAD_GESTION                      0
```
