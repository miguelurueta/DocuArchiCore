# Inventario de reutilización E2E — SCRUM-509

Inventario de código inspeccionado al 2026-12-15. Encontrar un runner no acredita su ejecución actual. No se usan evidencias históricas de otros SCRUM como resultados de SCRUM-509.

| Recurso existente desde raíz Core | Reutilización | Brecha a verificar |
|---|---|---|
| `Tools/e2e-agent/run-scrum453-live.cjs` | Once casos agrupados F-01 política/pausa, F-02 retry/backfill/resume, F-03 almacenamiento/OCR/Office/lecturas. Host API Production, MySQL y workers reales; fixture propio. | El JWT histórico está firmado por el runner y solo contiene el permiso antiguo. El modo `--scrum509` usa las tres capacidades y registra contratos/snapshots. No prueba emisión mediante login normal ni datos existentes. Ejecución SCRUM-509 aprobada: once casos y 175 intercambios; autenticación de fixture identificada explícitamente. |
| `Tools/e2e-agent/test/scrum362RbacClaims.live.e2e.test.js` | `loadConfig`, `login`, extracción de `perm`, assertions de capacidad administrativa y fuente no disponible. | Componer asignación/revocación y login sobre la misma base/host que consumen los permisos. No combinar token de una base con concesiones aplicadas a otra. |
| `Tools/e2e-agent/run-scrum505-rbac-http.cjs` | Operaciones RBAC por API, auditoría, perfiles explícitos y restauración del fixture. | El fixture aislado y sus JWT iniciales no demuestran por sí solos la emisión posterior de las tres capacidades. Respetar guardas ADM_RBAC y registrar nuevo login tras concesión/revocación. |
| `Tools/e2e-agent/run-scrum508-existing-data.cjs` y `export-scrum508-existing-data.cjs` | Patrón de configuración privada, login real, capturas saneadas y comparación antes/después sobre datos existentes. | Adaptar selección de gabinete/documentos/política a StorageProcessing; no copiar casos de sidebar ni interpretar autorización anterior de SCRUM-508 como permiso de escritura para SCRUM-509. |
| `Tools/e2e-agent/src/auth.js`, `config.js`, `httpClient.js` | Sesión normal y manejo del contrato real de autenticación. | Tokens/passwords solo en memoria o configuración privada; omitirlos de intercambios y evidencias. |

Tipos de evidencia previstos:

- E2E-R: regresión sobre fixture propio con procesos y motores reales. El origen sintético de JWT/documentos debe quedar visible.
- E2E-A: asignación por API, login normal, consumo por capacidad y revocación. Un JWT anterior conserva sus claims; el nuevo login debe reflejar la revocación.
- E2E-D: cuentas, gabinete y documentos existentes identificados; lecturas reales y mutaciones limitadas de política/pausa solo con plan concreto autorizado, snapshots y restauración condicionada. No se sustituye con fixtures.

El inventario documental genérico vacío no implica ausencia de runners: los recursos anteriores existen. Ninguno se marca como aprobado por este archivo. El [registro de pruebas](../07-Pruebas.md) distingue los ensayos actuales de los E2E pendientes.
