# Pruebas y evidencia — SCRUM-508

El E2E sobre cuentas y tablas existentes **pasó 9/9 pasos y 21 intercambios HTTP** el 14-12-2026, de 13:39:15.484 a 13:39:24.473 UTC. El usuario creó la tabla requerida y se verificó con `SHOW CREATE TABLE`: InnoDB, PK unsigned y FK hacia `remit_dest_interno`. Al comenzar había cero filas; al terminar quedaron las preferencias de LUZ.AGUILERA (141) y carolina.cruz (136), empresa 2/módulo 12. La prueba no clonó bases ni creó usuarios/perfiles. [Entradas, salidas y tablas completas](Evidencias/E2E-Datos-Existentes/Ejecuciones/2026-12-14T13-39-15.480Z/entradas-salidas-y-tablas.md), [resultado](Evidencias/E2E-Datos-Existentes/Ejecuciones/2026-12-14T13-39-15.480Z/resultado.json) e [índice de evidencia vigente](Evidencias/E2E-Datos-Existentes/resultado.json).

Se modificó `docuarchi.ra_usuario_preferencia_sidebar` mediante PUT de la API real en Production, con conexiones DA/WF existentes y login HTTP de ambas cuentas. Se leyeron las filas después del primer guardado, del 400, de la actualización, del 409, de la concurrencia 200/409, del guardado del segundo usuario y del reinicio con nuevo login. Después se restablecieron ambos pares a `blue/none` mediante PUT con revisión esperada y comprobación SQL. Quedaron conservadas dos filas reales: usuario 141, revisión 4; usuario 136, revisión 2. El proceso propio fue detenido. No hubo DML directo del helper ni DDL ejecutado por el runner en esta prueba. El informe conserva los valores de negocio observados y oculta credenciales, tokens, correo y nombre completo devueltos por login.

Los dos intentos inmediatamente anteriores fallaron al escribir en Windows EventLog desde el sandbox: [primer intento](Evidencias/E2E-Datos-Existentes/Ejecuciones/2026-12-14T13-34-25.178Z/resultado.json) y [segundo intento](Evidencias/E2E-Datos-Existentes/Ejecuciones/2026-12-14T13-35-18.180Z/resultado.json). Ambos se detuvieron durante login, sin guardados ni filas de preferencias. El intento completo se ejecutó fuera de esa restricción y conservó el logger de Production. Los recorridos históricos sobre cuentas/tablas sintéticas siguen siendo evidencia independiente. La [inspección histórica anterior a la creación](Evidencias/E2E-Datos-Existentes/estado-previo.json) documenta la ausencia inicial de la tabla; no describe su estado actual.

Reproducción sobre la tabla ya instalada y las cuentas existentes autorizadas: `node Tools/e2e-agent/run-scrum508-existing-data.cjs --live --existing-data-authorized`. Exportación sanitizada de una ejecución: `node Tools/e2e-agent/export-scrum508-existing-data.cjs <directorio-de-ejecucion>`. El runner falla si falta la tabla, salvo que se autorice expresamente la instalación con su flag separado. El helper se compila con `dotnet build Tools/e2e-agent/helpers/Scrum508ExistingData/Scrum508ExistingData.csproj "-p:ApiRuntimeDir=<binario-api-absoluto>" -p:NuGetAudit=false`. Las pruebas sobre cuentas existentes pueden aumentar revisiones aunque restablezcan sus pares visibles; no eliminan sus filas.

[Comandos, contadores y SHA256](Evidencias/resumen-pruebas.json). Los fallos históricos se conservan y no se cuentan como PASS.

| Evidencia | Pasadas/total | Resultado | Alcance |
|---|---|---|---|
| [contrato-dto.trx](Evidencias/Pruebas/contrato-dto.trx) | 28/28 | passed | 28 casos del contrato JSON estricto. |
| [servicios-sidebar.trx](Evidencias/Pruebas/servicios-sidebar.trx) | 74/74 | passed | 74 casos de propietario, catálogos, mapping y errores. |
| [persistencia-mysql51.trx](Evidencias/Pruebas/persistencia-mysql51.trx) | 0/9 | failed | Intento histórico fallido: CREATE de la primera tabla fixture devuelve errno 150. No acredita persistencia del motor objetivo. |
| [persistencia-mysql57-continuacion.trx](Evidencias/Pruebas/persistencia-mysql57-continuacion.trx) | 9/9 | passed | Nueve casos reales con MySQL 5.7 en contenedores desechables, fábrica actual y conexiones independientes. |
| [persistencia-fallos.trx](Evidencias/Pruebas/persistencia-fallos.trx) | 5/5 | passed | Cinco pruebas de resultados fallidos con/sin causa, rollback y dispose secundarios, commit incierto y fallo después de commit. |
| [http-production-sidebar-continuacion.trx](Evidencias/Pruebas/http-production-sidebar-continuacion.trx) | 29/29 | passed | 29 pruebas por HTTP con Kestrel/JWT en Production, binding, estados 200/400/401/403/409/500/503, no-store, causas, sanitización y logs correlacionados. |
| [composicion-openapi-sidebar.trx](Evidencias/Pruebas/composicion-openapi-sidebar.trx) | 3/3 | passed | Tres pruebas de lifetimes DI y comparación de todas las operaciones/esquemas históricos en documentos v1 y cross-cutting. |
| [http-production-persistencia.trx](Evidencias/Pruebas/http-production-persistencia.trx) | 4/4 | passed | Cuatro pruebas HTTP con persistencia MySQL 5.7: módulos/propietarios, carreras de creación/edición, transiciones, UTC, reset y reinicio de host/sesión. |
| [http-production-causa-mysql.trx](Evidencias/Pruebas/http-production-causa-mysql.trx) | 1/1 | passed | Una prueba con error real del motor: resultado fallido/cadena MySqlException alcanza HTTP como SCHEMA_UNAVAILABLE sin SQL ni defaults. |
| [persistencia-mysql51-autorizada.trx](Evidencias/Pruebas/persistencia-mysql51-autorizada.trx) | 9/9 | passed | Nueve casos reales de persistencia y concurrencia en MySQL local 5.1.37 con datos propios y limpieza. |
| [http-production-mysql51-autorizada.trx](Evidencias/Pruebas/http-production-mysql51-autorizada.trx) | 5/5 | passed | Cinco pruebas HTTP Production con motor local 5.1.37: aislamiento, carreras, UTC/reinicio y causa real hasta HTTP. |

## Entorno autorizado y limpieza

El usuario autorizó explícitamente esquemas scrum508_fixture_<UUID> en localhost:3306, MySQL 5.1.37-community. Se usaron datos sintéticos, con proveedor actual MySql.Data 9.5.0 y fábrica efectiva; no se aplicó la migración a docuarchi ni se usaron cuentas operativas. Las nueve pruebas Repository y cinco HTTP finalizaron con limpieza de sus esquemas. Se reconciliaron diez esquemas propios identificados en los TRX fallidos y quedaron cero esquemas del prefijo: [registro de limpieza](Evidencias/limpieza-fixtures-mysql51.json), [autorización/entorno](Evidencias/entorno-aislado-mysql51.json).

El error 150 se reprodujo y resolvió separando los CREATE del fixture. Coincide con [MySQL #41635](https://bugs.mysql.com/bug.php?id=41635): el batch DDL antiguo puede atribuir a la primera tabla una FK posterior. No se degradó el conector ni se cambió el SQL de instalación. El fixture ya no inicializa Docker al seleccionar modo local y limpia también si falla la preparación.

Docker MySQL 5.7 conserva evidencia adicional independiente. El host HTTP usa Kestrel/JWT/Production, extensión DI y servicios reales; la suite de persistencia usa conexión, motores y repositories reales. Se prueban propietarios/módulos, dos carreras con conexiones independientes, transiciones, límite, UTC, restablecimiento y recuperación tras reconstruir host/sesión. La falta de tabla mantiene la causa hasta HTTP y no devuelve defaults. No existe endpoint logout nuevo ni se acredita navegador.

## Compatibilidad, diagnóstico e inventario E2E

La comparación OpenAPI verifica igualdad de todas las operaciones/esquemas históricos en v1 y cross-cutting, con únicamente GET/PUT nuevos. Se inspeccionó Program.cs y solo agrega una llamada DI. La autorización de tipologías conserva sus 401/403.

Las pruebas HTTP contractuales verifican código/mensaje, estados, no-store, requestId, causas conocidas/desconocidas, resultado fallido, rollback, commit incierto y sanitización de HTTP/logs antes de truncar. Las pruebas de repositorio distinguen principal/secundarios y confirmación. Revisiones ERR/LEG en architecture-review.json y validación DOC local de 157 símbolos, cuatro diagramas canónicos y seis vistas adicionales, con política radiografia-v1.

Inventario inicial: npm.cmd --prefix Tools/e2e-agent run e2e:inventory -- --scope "preferencias sidebar SCRUM-508" --format json. El [resultado histórico](Evidencias/inventario-e2e.json) encontró cero runners específicos; ese inventario no constituye una prueba E2E. A petición del usuario se incorporó y ejecutó el recorrido backend real descrito a continuación. UI, siete SHA integrados, reconstrucción remota final y publicación/cierre siguen pendientes.

## E2E backend real con login — 14-12-2026

[Informe HTML](Evidencias/E2E/resultado.html), [resultado JSON con pasos y hashes](Evidencias/E2E/resultado.json), [filas SQL finales](Evidencias/E2E/db-final.json) y [limpieza](Evidencias/E2E/cleanup.json). Pasaron los 15 pasos del runner: arranque del ejecutable real en Production, GET anónimo 401, contraseña incorrecta rechazada, login real de dos cuentas, defaults sin fila, creación y consulta confirmada, aislamiento, rechazo de selector de propietario/catálogo inválido, actualización, revisión obsoleta 409, dos PUT concurrentes con un 200 y un 409, guardado independiente de B, reinicio completo/nuevo login y verificación SQL independiente. Las revisiones finales son A=3 y B=1, con exactamente dos filas.

El proceso ejecuta `DocuArchi.Api.dll` y su `Program.cs`, controladores, DI, autenticación, servicios, motores y repositories reales. Los JWT se obtienen de `POST /api/accout/ValidaUserAplicacion`; no se fabrican tokens ni se sustituyen componentes de la API. El helper crea dos cuentas sintéticas y sus perfiles legacy mínimos, deshabilita segundo factor únicamente en sus módulos sintéticos y ejecuta el DDL productivo de preferencias sin modificarlo. Todas las conexiones MySQL del proceso apuntan al esquema propio `scrum508_fixture_<UUID>`; los workers opcionales y el broker externo quedan deshabilitados y el almacenamiento se aísla bajo `.tmp/scrum508-e2e`.

A petición del usuario se repitió el recorrido con captura HTTP el 14-12-2026, de 12:54:15.848 a 12:54:22.373 UTC: 15/15 pasos y 23 intercambios reales. [Entradas y salidas completas](Evidencias/E2E-Entradas-Salidas/entradas-salidas.md), [JSON de solicitudes/respuestas](Evidencias/E2E-Entradas-Salidas/intercambios-http.json), [resultado](Evidencias/E2E-Entradas-Salidas/resultado.json) y [limpieza](Evidencias/E2E-Entradas-Salidas/cleanup.json). Se conservan cuerpos y encabezados seleccionados observados mediante `Response.clone()`; se ocultan credenciales y tokens. El wrapper de captura no sustituye HTTP ni altera las aserciones del runner original. Reproducción: `node Tools/e2e-agent/trace-scrum508-sidebar.cjs --live`.

Se cierran los procesos propios y se elimina el esquema en `finally`. Los informes no contienen contraseñas, tokens ni cadenas de conexión. La primera ejecución falló en la detección del cierre por señal del proceso de prueba: [intento conservado](Evidencias/E2E/Intento-01/resultado.json). Se corrigió el runner y se repitió el recorrido completo. Esto acredita E2E de backend; el navegador y React no forman parte de este alcance.

Reproducción desde la raíz, con la misma autorización local de esquemas temporales y los binarios de la candidata entregada:

```powershell
$apiRuntime = (Resolve-Path ../DocuArchi.Api/bin/Debug/net10.0).Path
dotnet build Tools/e2e-agent/helpers/Scrum508Fixture/Scrum508Fixture.csproj "-p:ApiRuntimeDir=$apiRuntime" -p:NuGetAudit=false -v quiet
npm.cmd --prefix Tools/e2e-agent run e2e:scrum508:isolated
```

Requiere .NET 10, Node con `fetch`, MySQL local 5.1.37-community y el archivo privado `../DocuArchi.Api/appsettings.Production.json` con la conexión autorizada. El helper rechaza otro host, puerto o versión y nunca escribe en la base operativa. Los hashes del ejecutable, dependencias, runner y migración, y los SHA de los checkouts fuente, quedan en el resultado. No se añadieron trabajos a CI.

## Comandos y resultado

Los comandos dotnet test y resultados están registrados por suite en Evidencias/resumen-pruebas.json. Las compilaciones dotnet build de los proyectos satélite precedieron esas ejecuciones; la reconstrucción final de siete commits se registra separadamente al ejecutarla. No se equipara un build aislado a validación de integración.

## Intento de entrega local de desarrollo

El checkpoint aplicó los siete snapshots a los checkouts primarios y conservó respaldos/configuración; su compilación falló por MSB3027/MSB3021: DocuArchi.Api PID 30292 mantiene abiertas las DLL. [Resultado propio](Evidencias/entrega-local-desarrollo.json). Este resultado no es PASS ni full_reconstruct. El proceso preexistente no se detuvo sin autorización.

## Entrega y arranque reales del 14-12-2026

La entrega development aprobó la compilación de los siete checkouts con la API previa detenida: [PASS](Evidencias/entrega-local-desarrollo-aprobada.json). Se conservó configuración y respaldos. El arranque real Program.cs aprobó Swagger v1/cross-cutting y GET anónimo 401/no-store/correlación en Production usando únicamente un esquema temporal autorizado: [resultado](Evidencias/api-gestionada-validacion.json). El proceso de prueba se cerró y el esquema se eliminó: [limpieza](Evidencias/limpieza-fixture-api-gestionada.json). El diagnóstico general opcional fue omitido en esta prueba; las comprobaciones de proyecto, referencias, entrega y Swagger de api-run se ejecutaron.

## Reconstrucción de la candidata local

Se materializaron siete commits Git exactos en un directorio temporal separado, sin configuración privada ni archivos no versionados. Restore de solución con locked-mode y NuGet.config, build Release de los siete proyectos y 153 pruebas focales aprobadas: dto 28/28, services 74/74, repository 14/14, api 37/37. [Informe](Evidencias/Reconstruccion-Local/resultado.json) y [contadores/hash](Evidencias/Reconstruccion-Local/resumen.json). Los cuatro proyectos de prueba cubren DTOs, servicios, persistencia, modelos consumidos y API; Core/Abstractions participan en build. Esta evidencia es local y no sustituye el full_reconstruct remoto de los siete SHA integrados antes del merge de Core.
