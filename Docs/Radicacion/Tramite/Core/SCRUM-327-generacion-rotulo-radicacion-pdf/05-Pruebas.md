# Pruebas

## Unitarias y focales

Comando ejecutado:

```txt
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~RotuloRadicacion"
```

Resultado:

```txt
Superado: 15, Total: 15
```

## Unitarias workflow typo

Comando ejecutado:

```txt
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~GruposWorkflowRTests"
```

Resultado:

```txt
Superado: 1, Total: 1
```

## Build

Comando ejecutado:

```txt
dotnet build DocuArchiCore.sln
```

Resultado:

```txt
Compilacion correcta. 0 errores.
```

## E2E real secuencial

Comando ejecutado:

```txt
RUN_SCRUM327_ROTULO_LIVE_E2E=1
E2E_BASE_URL=http://localhost:5000
npm.cmd --prefix Tools/e2e-agent test -- test/scrum327RotuloRadicacionPdf.live.e2e.test.js
```

Resultado:

```txt
Pass: 1, Fail: 0, Skipped: 1
```

Evidencia:

```txt
Tools/e2e-agent/reports/scrum-327-rotulo-radicacion-pdf-live/sequential-summary.json
```

Datos relevantes:

- `idEstadoRadicado`: 203
- HTTP: 200
- `Content-Type`: `application/pdf`
- `Content-Disposition`: `inline`
- Encabezado PDF: valido
- Bytes: 1267

## Cobertura por contrato alterno

Se agrego prueba focal del controller para `GET /api/radicacion/rotulos/por-radicado/{consecutivoRadicado}/pdf`, validando que retorne archivo PDF con `Cache-Control: no-store` y `Content-Disposition: inline`.

Se agrego prueba focal del repositorio para el caso confirmado donde el radicado no existe en `ra_rad_estados_modulo_radicacion` pero si existe en `ra_registro_general_radicacion`.

## E2E real concurrencia

Comando ejecutado:

```txt
RUN_SCRUM327_ROTULO_LIVE_E2E=1
SCRUM327_RUN_CONCURRENCY_E2E=1
SCRUM327_CONCURRENCY=20
E2E_BASE_URL=http://localhost:5000
npm.cmd --prefix Tools/e2e-agent test -- test/scrum327RotuloRadicacionPdf.live.e2e.test.js
```

Resultado:

```txt
Pass: 2, Fail: 0, Skipped: 0
```

Evidencia:

```txt
Tools/e2e-agent/reports/scrum-327-rotulo-radicacion-pdf-live/concurrency-summary.json
```

Estadisticas:

- Total solicitudes: 20
- HTTP 200: 20
- Duracion total: 61 ms
- Throughput: 327.8689 req/s
- Min: 24 ms
- Promedio: 39.25 ms
- P50: 39 ms
- P90: 52 ms
- P95: 54 ms
- P99: 55 ms
- Max: 55 ms

## Nota de datos reales

La prueba usa credenciales y conexion del contexto E2E existente. No se imprimen secretos en esta documentacion. El radicado preferido `2200466700018` se uso como criterio inicial; al no existir en la base activa, el E2E resolvio un `id_estado_radicado` real compatible con el usuario autenticado.

## Pruebas no ejecutadas

No se ejecuto impresion fisica en impresora. La validacion cubierta es generacion HTTP del PDF, encabezado `%PDF`, headers de respuesta y consumo como blob, que es el contrato requerido para Print.js.

No se ejecuto prueba destructiva sobre insercion/eliminacion de radicados porque la API de rotulo es read-only. La concurrencia E2E ejecutada no crea ni borra registros.
