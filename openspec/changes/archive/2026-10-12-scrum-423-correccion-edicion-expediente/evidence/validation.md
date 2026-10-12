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

Las mutaciones E2E se limitaron a fixtures creados por el runner en la base local autorizada; no se modificaron expedientes preexistentes ni una base QA/tenant compartida.

## Validación de integración secuencial

El 2026-10-12 se abrió una ventana pública temporal, debido al límite de Actions aplicable a repositorios privados, usando exclusivamente `Tools/jira-open/repo-visibility.ps1`. Cada satélite se revalidó y fusionó en el orden arquitectónico; ante los dos primeros fallos de compatibilidad la ventana se cerró antes de corregir y volver a validar.

| Repositorio | Ejecución | Resultado | Merge |
|---|---:|---|---|
| MiApp.DTOs | `38311047588` | PASS; reconstrucción multi-repo | `4ac9701255f65d2c13b3055454a7e55bd573dc89` |
| MiApp.Repository | `38312536419` | PASS; reconstrucción multi-repo | `642acbfdfab76f4ca499a435c0eae02e590027b4` |
| MiApp.Services | `38312543697` | PASS; reconstrucción multi-repo | `92453c292ff6f95fe9729027a2695d4e2f4fe7ca` |
| DocuArchi.Api | `38308843527` | PASS; reconstrucción multi-repo | `d787ad8025baf00da0479623d6460b1d4818d058` |

Correcciones de compatibilidad detectadas por la secuencia:

- DTOs mantiene conversión implícita desde `ExpedienteDetalleDto` para que el Services anterior compile durante el despliegue escalonado.
- Repository conserva el orden posicional anterior de `ExpedienteEditCommand` y agrega `CodigoUnico` como argumento opcional final; el Services nuevo lo suministra explícitamente y evita la lectura posterior al commit.

La reconstrucción integral final de DocuArchiCore permanece pendiente y la ventana pública se cerrará únicamente después de completar o abortar de forma segura esa validación.

El primer intento final de Core (`38314540693`) no validó el snapshot de SCRUM-423: al faltar un manifiesto propio, el selector tomó por fallback `openspec/changes/fix-scrum-391-referencias-copiar-datos/build-manifest.json` y materializó una API anterior a `Radicacion.Terminar`. El fallo de compilación resultante no corresponde al código integrado de este ticket. Se cerró inmediatamente la ventana pública y se agregó `build-manifest.json` al cambio, sin modificar el CLI ni los workflows. El manifiesto fija los cuatro merges de SCRUM-423, las bases vigentes de Models/Abstractions y el commit Core revisado; `multirepo-manifest.ps1 validate -VerifyRemote` aprobó 7 repositorios con digest `sha256:61181a9af62f43e8df60f03d5cf16c50121f99b2292bc7c6046230a4e94ed40f`.

La reconstrucción final corregida (`38315729662`) terminó PASS: materialización del manifiesto, preflight, build backend, E2E Node, estructura documental, diagramas contra código compilado, publicación de atestación inmutable y `Immutable validation gate`. DocuArchiCore PR #688 se fusionó en `4d3ca4212531d7c24999ba1f90ada33da5355db1`; después se restauraron los cinco repositorios a visibilidad privada.
