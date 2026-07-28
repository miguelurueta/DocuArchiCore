# Pruebas

## Comandos Ejecutados

| Comando | Resultado | Observaciones |
|---|---|---|
| `dotnet build DocuArchiCore.sln` | PASS | Warnings preexistentes de nullable, paquetes y plataforma Windows. |
| `dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "ConsultaPreviaRadicado" --no-restore` | PASS 21/21 | Incluye BE-01, BE-02, controller, service, repository, DI, errores y `search` general sin `nombreCanonico`. |
| `RUN_CONSULTA_PREVIA_QUERY_LIVE_E2E=1 CONSULTA_PREVIA_TOKEN_SIN_DEFAULTALIAS=<jwt-local> node --test Tools/e2e-agent/test/consultaPreviaRadicadoQuery.live.e2e.test.js` | PASS 1/1 | Ejecutado contra API local, DB real, JWT real y token negativo firmado localmente sin `defaulalias`. Evidencia `evidence-2026-07-28T15-58-03-764Z.json`. |

## Cobertura Actual

| Escenario | Estado |
|---|---|
| Service request valido con filtro texto | Cubierto. |
| Busqueda general `search` sin campo explicito | Cubierto por prueba focal y E2E real con `RAD-33` y NIT `892002`. |
| Campo dinamico propio visible aparece en columns/rows | Cubierto con `placa`. |
| Campo no permitido | Cubierto. |
| DI registra repository/query service | Cubierto. |
| Error factory sanitiza SQL/path/secretos | Cubierto por prueba existente. |
| Build multi-proyecto | Cubierto. |
| Controller request null, claim faltante, usuarioid invalido y service OK | Cubierto. |
| Service rango de fecha, campo invisible, operador invalido, page/pageSize invalido, sort invalido y tabla vacia | Cubierto. |
| Repository captura `QueryOptions`, parametros y rechazo de columnas frontend | Cubierto. |
| E2E negativo sin `defaulalias` | Cubierto con JWT local valido sin el claim. |

## Pendiente Antes De Cierre

- Sin pendientes de cobertura focal o E2E para el alcance SCRUM-351.

## Evidencia E2E Live

El E2E real uso `rad_gestion` con plantilla `67`, tipo `entrante`, `783` radicados consultables, fechas reales entre `2015-08-04` y `2026-07-16`, columnas AppTable, acciones, filtros texto/fecha/combinados, `search` general por texto y NIT, campo dinamico `identificacionRemitente` y negativos principales.

Negativos reales cubiertos:

- Campo no permitido: `400`.
- Operador invalido: `400`.
- Fecha rango invertido: `400`.
- `pageSize` invalido: `400`.
- Sort no permitido: `400`.
- Sin token: `401`.
- JWT valido sin `defaulalias`: `400`.
