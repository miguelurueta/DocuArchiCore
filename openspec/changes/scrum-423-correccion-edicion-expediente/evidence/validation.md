# Validación local SCRUM-423

Fecha: 2026-10-11 (America/Bogota)

| Repositorio | Build | Pruebas | Resultado |
|---|---|---|---|
| MiApp.DTOs | 0 errores; warnings legacy de nullability | 2 aprobadas | PASS |
| MiApp.Repository | Compilación exitosa; warnings legacy | 2 integración MySQL aprobadas | PASS |
| MiApp.Services | 0 errores; warnings legacy de nullability/plataforma | 21 aprobadas | PASS |
| DocuArchi.Api | 0 errores; NU1903 preexistente | 11 aprobadas | PASS con riesgo de dependencia preexistente |
| DocuArchiCore | 0 errores; 8 warnings preexistentes | focal baseline no ejecutó por referencia de testing faltante | BUILD PASS / TEST BLOQUEADO |

La dependencia nueva `Testcontainers.MySql` se actualizó de 3.10.0 a 4.15.0. En la puerta final del 2026-10-12 se inició temporalmente Docker Desktop y las dos pruebas MySQL/Testcontainers finalizaron PASS: concurrencia con exactamente una mutación/un log y rollback conjunto ante fallo del log. El contenedor fue desechable y no usó la base local de la API.

Un primer intento no expuso `dockerDesktopLinuxEngine`. En el intento final, Docker Desktop respondió, Testcontainers ejecutó MySQL aislado y las 2 pruebas aprobaron. Después se ejecutó `DockerCli.exe -Shutdown` y se verificaron 0 procesos Docker y `com.docker.service` en estado `Stopped`, restaurando el estado inicial del equipo. No se eliminaron imágenes ni contenedores ajenos.

Validaciones adicionales:

- `openspec validate ... --strict`: PASS, 1 cambio válido, 0 issues.
- `opsxj:docs-review SCRUM-402`: PASS después de completar requisitos, contrato, frontend, observabilidad y rollback.
- `node --check` del runner E2E: PASS.
- inventario E2E SCRUM-423: cobertura específica encontrada.
- E2E vivo focal: PASS, 1 prueba, 15 escenarios y 0 fallos; estado/autorregistro restaurados y API temporal detenida.
- `git diff --check`: PASS en los siete repositorios inspeccionados.

No se ejecutó CI, workflow, publicación ni merge. Las mutaciones E2E se limitaron a fixtures creados por el runner en la base local autorizada; no se modificaron expedientes preexistentes ni una base QA/tenant compartida.
