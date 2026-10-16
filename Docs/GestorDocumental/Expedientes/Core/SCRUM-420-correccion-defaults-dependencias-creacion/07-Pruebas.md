# Pruebas y evidencia

| Suite | Resultado |
|---|---:|
| DTOs | 16/16 |
| Repository focal | 3/3 |
| Services | 23/23 |
| API | 15/15 |
| E2E manager | 1/1, ocho APIs, MySQL real, limpieza aprobada |
| E2E restringido | 1/1, alcance exacto, 403 sin persistencia, limpieza aprobada |

Resultados destacados: instrumentos `[3,9]`; series `[23,1,2]` y serie de otra área excluida; subserie `3+1+1`, tupla ajena 404; TRD/TVD correctos; autocomplete p95 15 ms; POST 201/400/403/404/422, consecutivos `623→624→625`, 2 logs y 2 XML.

Pendiente estricto: no existe en los datos reales un instrumento cuya única causa de exclusión sea tener exclusivamente series no públicas.

## Comandos y datos

- Build por capa: `dotnet build <proyecto>.csproj --no-restore --nologo`; también queda implícito en cada ejecución `dotnet test` registrada.
- Focales: `dotnet test` sobre proyectos DTOs, Repository, Services y API con filtros SCRUM-424.
- E2E manager: `powershell -File Tools/e2e-agent/run-scrum424-real.ps1`.
- E2E restringido: `powershell -File Tools/e2e-agent/run-scrum424-restricted-real.ps1`, credenciales solo en proceso TTY.
- OpenSpec: `openspec.cmd validate scrum-424-expediente-correcion-default-dependencia --strict`.

Los IDs técnicos se descubren desde MySQL; no se fijan como comportamiento. Los expedientes E2E, logs e XML se eliminan al finalizar. No se versionan credenciales ni PII. Advertencias observadas: `NU1900` por consulta de vulnerabilidades no disponible y advertencias heredadas; cero errores funcionales en suites aprobadas.

## Evidencias

- `Tools/e2e-agent/reports/scrum-424-expediente-dependencies-live/summary.json`
- `Tools/e2e-agent/reports/scrum-424-restricted-scope-live/summary.json`
- `openspec/changes/scrum-424-expediente-correcion-default-dependencia/evidence/e2e-real-2026-10-16.md`

Prueba no ejecutable con datos actuales: exclusión E2E de un instrumento activo con exclusivamente series no públicas. La consulta global read-only devolvió `NO_REAL_CANDIDATE`; no se alteraron catálogos. Cobertura alternativa: query contractual de Repository y comparación exacta API↔MySQL para los candidatos existentes.
