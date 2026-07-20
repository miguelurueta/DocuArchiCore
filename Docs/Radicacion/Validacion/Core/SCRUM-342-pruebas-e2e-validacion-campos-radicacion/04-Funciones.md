# Funciones

## `discoverScenario`

Ruta: `Tools/e2e-agent/test/scrum342ValidacionDinamicaRadicacionContract.live.e2e.test.js`

Firma:

```js
function discoverScenario()
```

Responsabilidad: localizar en MySQL un script activo de validacion dinamica, su plantilla de radicacion, plantilla de validacion, campo fuente, campo destino y registro fuente.

Parametros: usa `SCRUM342_E2E_ID_SCRIPT`, `SCRUM341_E2E_ID_SCRIPT` o `799`.

Retorno: objeto con `idScript`, `idPlantillaRadicacion`, `campoRadicacion`, `plantillaValidacion`, `primaryKey`, `idRegistroValidacion`, `campoFuente`, `valorFuente`, `campoDestino`, `tipoCampoDestino` y `tamCampoDestino`.

Errores: falla el test si no existe configuracion real o si la metadata no es valida.

Dependencias: `rows`, MySQL, `Tools/e2e-agent/src/mysqlQuery.ps1`.

Observabilidad: registra los identificadores descubiertos en `summary.json`, sin connection string.

Pruebas: cubierta por `scrum342ValidacionDinamicaRadicacionContract.live.e2e.test.js`.

## `loadLiveConfig`

Ruta: `Tools/e2e-agent/test/scrum342ValidacionDinamicaRadicacionContract.live.e2e.test.js`

Firma:

```js
function loadLiveConfig()
```

Responsabilidad: cargar `config.local.json` y aplicar overrides de entorno.

Parametros: `E2E_CONFIG`, `E2E_BASE_URL`, `E2E_ENVIRONMENT`, `E2E_TIMEOUT_MS`.

Retorno: configuracion lista para `createHttpClient`.

Errores: propaga errores de carga de configuracion del e2e-agent.

Dependencias: `loadConfig`.

Observabilidad: aporta `baseUrl` y `environment` a la evidencia.

Pruebas: cubierta por la prueba live SCRUM-342.

## `query` / `rows`

Ruta: `Tools/e2e-agent/test/scrum342ValidacionDinamicaRadicacionContract.live.e2e.test.js`

Firma:

```js
function query(sql)
function rows(sql)
```

Responsabilidad: ejecutar SQL de solo lectura mediante `Tools/e2e-agent/src/mysqlQuery.ps1`.

Parametros: SQL de descubrimiento.

Retorno: filas separadas por tabulador.

Restriccion: no imprime connection string.

Errores: propaga salida no exitosa del script PowerShell y falla la prueba.

Dependencias: `execFileSync`, PowerShell, `mysqlQuery.ps1`, connection string desde entorno o appsettings.

Observabilidad: no persiste SQL completo ni credenciales; persiste solo resultado funcional descubierto.

Pruebas: cubierta por el descubrimiento de escenario en E2E live.

## `sanitizePayload`

Ruta: `Tools/e2e-agent/test/scrum342ValidacionDinamicaRadicacionContract.live.e2e.test.js`

Firma:

```js
function sanitizePayload(payload)
```

Responsabilidad: eliminar tokens bearer si aparecieran en payloads de evidencia.

Parametros: objeto JSON.

Retorno: objeto JSON sanitizado.

Errores: retorna el valor original cuando el payload no es objeto.

Dependencias: `redactSensitiveValues`.

Observabilidad: permite guardar response sanitizado sin tokens ni valores reales de campos `Valor`.

Pruebas: validada por inspeccion de `summary.json` generado.

## `writeEvidence`

Ruta: `Tools/e2e-agent/test/scrum342ValidacionDinamicaRadicacionContract.live.e2e.test.js`

Firma:

```js
function writeEvidence(evidence)
```

Responsabilidad: guardar resumen de la prueba.

Parametros: evidencia estructurada.

Retorno: ruta del archivo `summary.json`.

Errores: propaga errores de escritura de filesystem.

Dependencias: `fs`, `path`.

Observabilidad: genera el artefacto principal de auditoria E2E.

Pruebas: el test valida `fs.existsSync(evidencePath)`.
