# SCRUM-406 — E2E real aprobado

## Resultado

El 15 de septiembre de 2026 (evidencia UTC del 16 de septiembre) se ejecutó sin mocks el recorrido `autenticación → estructura → autocomplete → query` contra la API local integrada y la base real configurada.

- Ejecutadas: 1.
- Aprobadas: 1.
- Fallidas: 0.
- Omitidas: 0.
- Duración del caso: 11,848 ms.

Posteriormente se ejecutó la matriz obligatoria de los diez campos fijos: 1 prueba aprobada, 0 fallidas y 0 omitidas en 108,156 ms.

## Escenario descubierto

- Fuente del escenario: `rad_gestion`.
- Plantilla: 67.
- Tipo: `entrante`.
- Campo canónico: `radicado`.
- El prefijo y el valor real no se guardan en la evidencia.

## Recorrido validado

1. Login real y JWT válido.
2. `GET /api/radicacion/consulta-previa/plantillas/67/estructura?tipo=entrante`: HTTP 200, `control=autocomplete`.
3. `POST /api/radicacion/consulta-previa/plantillas/67/campos/radicado/autocomplete`: HTTP 200, 20 sugerencias `{value,label}`.
4. Reutilización de `value` en `POST /api/radicacion/consulta-previa/query`: HTTP 200.

La matriz final repitió ese recorrido para `radicado`, `codigoBarras`, `remitente`, `destinatario`, `cargoDestinatario`, `areaDestinatario`, `asunto`, `expedienteRelacionado` y `descripcionTramite`. Para `remitente` exigió la semilla real `EMS`. `fechaRadicacion` fue validado como control `date` y autocomplete no habilitado (HTTP 400 esperado).

## Defectos encontrados y corregidos durante el E2E

1. `campo_sistema` no existe físicamente en `detalle_plantilla_radicado`. Se reemplazó por una derivación servidor-side compatible con el código legacy: `CITARADICADO` y `FECHALIMITERESPUESTA` son sistema; los demás registros son dinámicos.
2. `CAST(... AS NVARCHAR(4000))` no era compatible con MySQL. Se corrigió a `CAST(... AS CHAR)`.

## Evidencia

`Tools/e2e-agent/reports/scrum-406-autocomplete-consulta-previa/evidence-2026-09-16T00-53-03-789Z.json`

`Tools/e2e-agent/reports/scrum-406-todos-campos-fijos/summary.json`

El archivo contiene únicamente estados HTTP, indicadores de éxito, cantidad de resultados y datos no sensibles del escenario. No contiene credenciales, JWT, cadena de conexión ni el valor del radicado.

## Comando

```powershell
$env:RUN_SCRUM406_LIVE_E2E='1'
node --test Tools/e2e-agent/test/scrum406AutocompleteConsultaPrevia.live.e2e.test.js
```
