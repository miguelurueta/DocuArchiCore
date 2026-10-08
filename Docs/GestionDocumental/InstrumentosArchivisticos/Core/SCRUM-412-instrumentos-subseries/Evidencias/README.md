# Evidencia E2E real de subseries

Ejecución UTC: `2026-10-07T21:18:45.435Z`.

Ambiente: API local compilada desde los repositorios SCRUM-412 alineados, autenticación real mediante el perfil `instrumentosManager` y lectura contra la conexión MySQL configurada para el alias `DA`. No se conservaron token, contraseña ni cadena de conexión.

Comando:

```powershell
$env:RUN_SCRUM412_LIVE_E2E='1'
npm.cmd --prefix Tools/e2e-agent run e2e:scrum412
```

Cobertura ejecutada:

| Caso | Resultado real |
|---|---|
| Instrumento `3`, serie `1` | HTTP 200, una subserie y `meta.Total=1` |
| Instrumento inválido `0` | HTTP 400, `INSTRUMENTO_ID_INVALID` |
| Serie ajena `7` para instrumento `3` | HTTP 404, `INSTRUMENTO_SERIE_NOT_FOUND` |
| Solicitud sin JWT | HTTP 401 |

El runner comparó la respuesta 200 contra `subseries_documentales`, incluyendo código fallback, seleccionabilidad y orden `Nombre_Subserie ASC, Id_SubSeries ASC`. También validó la estructura `AppResponses`, los seis campos públicos y los errores funcionales.

Los cuerpos HTTP sanitizados se conservan sin modificaciones en [E2E-Real-Subseries-2026-10-07.json](E2E-Real-Subseries-2026-10-07.json).

Hallazgo contractual: la respuesta real serializa `success`, `message`, `data`, `meta` y `errors` en camelCase, pero las propiedades internas de `meta` y de cada error mantienen PascalCase (`Total`, `Status`, `RequestId`, `Code`, `Field`).
