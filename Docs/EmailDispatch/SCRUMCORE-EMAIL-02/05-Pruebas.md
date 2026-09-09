# SCRUMCORE-EMAIL-02 - Pruebas

## Cierre local de inconsistencias (2026-09-07)

- Suite reejecutada: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File tests/EmailRepository.Tests/Run-LocalMySql.ps1 -MySqlBin "C:/Users/Melissa Urueta/AppData/Local/Temp/email-mysql-8.0.45/mysql-8.0.45-winx64/bin"`.
- Resultado: MySQL 8.0.45 temporal, 29 aprobadas, 0 fallidas, 0 omitidas; incluye concurrencia, rollback de primera/segunda insercion, reintentos, clave huerfana, rechazo por UNIQUE ausente, contratos y DI. El script termino con codigo 0 y apago su instancia en finally.
- TRX: `C:/Users/Melissa Urueta/AppData/Local/Temp/email-mysql-test-aa7606ab2bd14bc4a73af6991a55e8dd/results/email-mysql.trx`.
- `dotnet build ../DocuArchi.Api/DocuArchi.Api.csproj --no-restore --verbosity quiet`: compilacion incremental correcta, 0 errores, 0 advertencias. La suite recompilo sus referencias con advertencias previas de nulabilidad, NU1510 y NU1903 (SSH.NET transitivo de pruebas).
- Consumidores: busqueda `rg -n 'RegistrarOutboxAsync|RegistrarIdempotenciaAsync|RegistrarEnvioAsync' .. -g '*.cs' -g '!**/obj/**' -g '!**/bin/**'`: los metodos individuales se llaman desde tests; no se encontro flujo de produccion que deba migrarse. El servicio existente usa RegistrarEnvioAtomicoAsync.
- Alcance: validacion local de codigo y esquema desechable. No acredita validacion de base desplegada, envio externo, publicacion de cambios ni estado remoto de Jira/PR. No se modifico codigo funcional ni se agregaron nuevas pruebas en este cierre documental.
- Validacion documental: `openspec.cmd validate scrum-241-dapper-repositorio-email-service --strict` valido; `git diff --check` sin errores. Las cuatro tareas de cierre (11.1-11.4) quedan completadas.

Las secciones siguientes conservan resultados historicos de la implementacion.

## Comandos Ejecutados

| Repo | Comando | Resultado |
|---|---|---|
| MiApp.Models | `dotnet build MiApp.Models.csproj --no-restore` | 0 errores |
| MiApp.Repository | `dotnet build MiApp.Repository.csproj --no-restore` | 0 errores |
| DocuArchi.Api | `dotnet build DocuArchi.Api.csproj --no-restore` | 0 errores |
| MiApp.Repository | `rg "QueryAsync|ExecuteAsync|connection\\.Query|connection\\.Execute|conn\\.Query|conn\\.Execute|SqlConnection|IDbConnection|Dapper" Repositorio/Email -n` | Solo aparece `IDapperCrudEngine` |
| MiApp.Repository | `rg "SELECT|INSERT|UPDATE|DELETE| WHERE | FROM " Repositorio/Email -n` | Sin coincidencias |
| DocuArchi.Api | `rg "IRepositorioCorreo|RepositorioCorreo|RepositorioCorreoHealthCheck|AddEmailDispatchEngine" Program.cs Infrastructure/DependencyInjection -n` | `Program.cs` solo tiene `AddEmailDispatchEngine`; wiring granular esta en DI |

## Cobertura Focal

- Build de repos impactados.
- Validacion de rutas canonicas.
- Validacion de no SQL manual en repository nuevo.
- Validacion de no Dapper directo en repository nuevo.
- Validacion de DI modular.
- Validacion de `Program.cs` con llamada de alto nivel.

## Riesgo Residual

La brecha inicial de pruebas focales fue resuelta con `tests/EmailRepository.Tests`: incluye contratos, repositorio, servicio, DI e integracion MySQL. Las secciones fechadas conservan la evidencia historica; la mas reciente indica la validacion vigente. Sigue pendiente comprobar una base desplegada concreta y actualizar las dependencias de pruebas indicadas abajo.

## Correccion de idempotencia (2026-09-05)

Proyecto focal agregado: tests/EmailRepository.Tests/EmailRepository.Tests.csproj.

Comando: dotnet test tests/EmailRepository.Tests/EmailRepository.Tests.csproj --verbosity quiet.
Resultado: compilacion correcta; 22 pruebas aprobadas, 1 omitida, 0 fallidas (ejecucion final con --no-restore).

Cobertura: claves nulas/vacias/espacios/largas sin acceso al motor; consulta de claves activas e inactivas; normalizacion al insertar y limite de 180; entidad nula; conflicto 409 diferenciado de error tecnico 500.

La prueba MySQL con Testcontainers incluye schema.sql y seed.sql, verifica claves inactivas y ocho inserciones simultaneas con un solo ganador. Fue omitida porque Docker no esta instalado. No se afirma validacion de concurrencia contra una base real ni verificacion del indice en bases desplegadas.

El restore reporta NU1903 en SSH.NET 2023.0.0, dependencia transitiva de Testcontainers 3.10.0, version alineada con el proyecto de pruebas existente. No afecta la compilacion; queda pendiente actualizar la dependencia de pruebas.

Se incluyeron por enlace las pruebas existentes EmailContractsTests.cs en la suite focal. Se corrigio su inicializador SolicitudEnvioCorreoDto para proporcionar IdempotencyKey obligatorio.
OpenSpec: openspec.cmd validate scrum-241-dapper-repositorio-email-service --strict -> valido.
Revision de diff: sin errores de whitespace; no se modifico Database-ER-Diagram.md, archivo ajeno preexistente.

## Ejecucion real MySQL completada (2026-09-05)

La limitacion anterior por ausencia de Docker queda resuelta para esta prueba mediante MySQL 8.0.45 oficial, ejecutado como proceso temporal local. El servicio MySQL 5.1 existente no fue utilizado ni modificado.

Comando reproducible:
powershell.exe -NoProfile -ExecutionPolicy Bypass -File tests/EmailRepository.Tests/Run-LocalMySql.ps1 -MySqlBin "<carpeta-del-ZIP-oficial>/mysql-8.0.45-winx64/bin"

El script inicializa una carpeta de datos nueva, elige un puerto de loopback, crea una base vacia email_idempotency_test, ejecuta la suite y apaga el proceso en finally. Conserva logs, TRX y datos temporales para diagnostico; no instala un servicio.

Resultado final: 23 pruebas aprobadas, 0 fallidas, 0 omitidas. La prueba UniqueConstraintRejectsConcurrentAndInactiveKeys comprobo contra MySQL real:
- Una clave inactiva existe y su reinsercion devuelve EMAIL_IDEMPOTENCY_DUPLICATE.
- Ocho inserciones simultaneas de una misma clave normalizada producen un solo exito y siete conflictos EMAIL_IDEMPOTENCY_DUPLICATE.
- La tabla contiene exactamente una fila para la clave concurrente.

Evidencia TRX: C:/Users/Melissa Urueta/AppData/Local/Temp/email-mysql-test-42ef8587b3384a95b7a0b0f0d297f670/results/email-mysql.trx.

La prueba acepta EMAIL_TEST_MYSQL_CONNECTION para una base vacia y desechable; si no se proporciona, conserva el uso de Testcontainers. No configurar esa variable con una base de aplicacion. La corrida inicial detecto y corrigio SslMode=None por SslMode=Disabled, compatible con MySql.Data 9.5.0.

Esta evidencia valida la restriccion unica del esquema de prueba, no comprueba indices en bases desplegadas ni agrega atomicidad conjunta entre outbox e idempotencia.

Referencia para la instancia temporal: https://dev.mysql.com/doc/refman/8.0/en/windows-install-archive.html

## Validacion de registro atomico y servicio (2026-09-05)

Resultado final ampliado: 29 pruebas aprobadas, 0 fallidas, 0 omitidas en MySQL 8.0.45 temporal.
Comando: Run-LocalMySql.ps1 con el binario oficial descargado en la ejecucion anterior.
TRX: C:/Users/Melissa Urueta/AppData/Local/Temp/email-mysql-test-017db9f1b13240d58d58dc202d0a248c/results/email-mysql.trx.

El esquema de pruebas ahora reproduce las tablas canonicas de proveedor, tipo, proceso, outbox e idempotencia, incluidos FK e indices. La prueba real incluye Service -> Repository -> DapperCrudEngine -> MySQL, ademas de las comprobaciones previas de duplicados:
- Ocho registros concurrentes: un solo ganador, un outbox, una idempotencia vinculada y respuestas con el mismo ID/MessageId/correlacion.
- Reintento de registros inactivos: conserva envio y devuelve estado ENVIADO.
- Clave huerfana: error y ningun outbox nuevo.
- Trigger que rechaza la segunda insercion: revierte el outbox; al retirar el trigger, reintento exitoso.
- Trigger que rechaza la primera insercion: ninguna de las dos filas se guarda.
- Eliminacion controlada del UNIQUE en base temporal: EMAIL_SCHEMA_INVALID antes de insertar; indice restaurado al final.
- Pruebas unitarias: clave invalida sin acceso al repo, reintento sin catalogos/escrituras, cancelacion previa, resolucion DI y ausencia de registros duplicados.

dotnet build ../DocuArchi.Api/DocuArchi.Api.csproj --no-restore --verbosity quiet: 0 errores, 15 advertencias en archivos de API existentes. La suite compila Repository, Services, DTOs y Models. Persisten las advertencias de dependencias de pruebas ya documentadas.

La instancia temporal se apaga al finalizar. La prueba demuestra atomicidad de persistencia, no entrega de un mensaje a un proveedor externo ni verificacion de una base desplegada especifica.

## Validacion previa a publicacion (2026-09-08)
La suite MySQL se ejecuto nuevamente sobre las diez tablas Email extraidas del DDL canonico actualizado. Resultado: 29 pruebas aprobadas, cero fallidas y cero omitidas; se ampliaron las aserciones de integracion para las nueve FK de proveedor/tipo: rechazo de referencias inexistentes, ON DELETE RESTRICT y ON UPDATE CASCADE. Se mantienen las verificaciones de concurrencia, rollback y reintentos.
TRX: C:/Users/Melissa Urueta/AppData/Local/Temp/email-mysql-test-b4ef7410ca584eec82fbd85937d65aed/results/email-mysql.trx.
El cambio de DDL es documental y de fixtures desechables, no una migracion ejecutada sobre una base desplegada. El flujo Service -> Repository -> Engine -> MySQL se valida con integracion real; E2E HTTP/proveedor no aplica porque no existe endpoint ni envio externo en este alcance.

Integracion de main: SDK 10.0.302; suite 29/29 (TRX email-mysql-test-ab6d81226bc24735a4424efa2b2bc43a/results/email-mysql.trx). Reconstruccion: Build PASS, ApiValidation PASS, 0 errores; advertencias advisory de hygiene/guard/doctor. El perfil invalido inicial se resolvio al integrar main.
