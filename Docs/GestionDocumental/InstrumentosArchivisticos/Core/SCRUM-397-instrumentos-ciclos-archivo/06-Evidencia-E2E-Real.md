# Evidencia E2E real — 2026-09-12

Resultado: `APROBADO`. Duración: `93.911782 s`. API aislada: `http://localhost:5003`.

| Caso | Instrumento | Tipo | Resultado real |
|---|---:|---|---|
| Ciclos TRD | 3 | `1 / TRD` | `200`; 1 fila: ciclo 4, `Archivo Gestión` |
| Ciclos TVD | 5 | `2 / TVD` | `200`; 1 fila: ciclo 5, `Archivo Central` |
| Tipo sin ciclos | 10 | fixture temporal `999999` | `200`; colección vacía |
| ID inválido | 0 | No aplica | `400` |
| Instrumento inexistente | generado sobre máximo real | No aplica | `404` |
| Sin autenticación | 3 | TRD | `401` |

La prueba comparó los cinco campos recibidos con consultas MySQL reales. El instrumento 10 fue modificado temporalmente solo para la precondición de lista vacía y el contrato confirmó `restored: true`. La API se detuvo y las credenciales se retiraron del proceso.

Fuente local generada: `Tools/e2e-agent/reports/scrum-397-ciclos-live/summary.json` (ignorada por Git por contener reportes de ejecución). Runner versionado: `Tools/e2e-agent/test/scrum397Ciclos.live.e2e.test.js`.
