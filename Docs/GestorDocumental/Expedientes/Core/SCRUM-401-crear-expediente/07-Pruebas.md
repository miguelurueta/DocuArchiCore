# Pruebas y evidencia

Seguimiento de observabilidad: [SCRUM-426: discovery y plan](SCRUM-426-Discovery-Y-Plan.md). El inventario y la preparación de pruebas allí registrados no modifican los resultados históricos de esta página ni acreditan una nueva corrida.

Seguimiento del lookup de subserie: [SCRUM-427: corrección y evidencia](../SCRUM-427-correccion-subserie-expediente/01-Diagnostico-Y-Validacion.md). Distingue la regresión SQL aislada de los nuevos E2E pendientes; no modifica los resultados históricos de esta página.

## dotnet build

`dotnet build DocuArchi.Api.csproj --no-restore -p:OutDir=.tmp\scrum401-build\out\`

Resultado: PASS, cero errores. Advertencia basal `NU1903` de `Microsoft.OpenApi 2.3.0`, fuera del alcance funcional.

## dotnet test

`dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --no-restore --filter "FullyQualifiedName~Scrum401DocumentationContractTests|FullyQualifiedName~CrearExpedienteTests|FullyQualifiedName~InstrumentoArchivisticoRetencionTests" --verbosity:minimal -p:OutDir=.tmp\scrum401-tests\out\`

Resultado 2026-09-18: 24 superadas, 0 fallidas, 0 omitidas. Incluye Controller, DI, contratos, permiso, retención, `FOR UPDATE`, commit, rollback, compensación, log, XML y documentación estructural.

## E2E live

`powershell -ExecutionPolicy Bypass -File Tools/e2e-agent/run-scrum401-real.ps1 -Port 5010 -TimeoutSeconds 300`

Resultado: 1 escenario live superado; creación real `idExpediente=586`, `codigoUnico=2600000604`, consecutivo `604`; 56 validaciones reales rechazadas sin insertar filas (`rejectedRows=0`); log e XML comprobados.

## Evidencia

`Tools/e2e-agent/reports/scrum-401-crear-expediente-live/summary.json`. Contiene request/response sanitizados, matriz de validaciones y verificación persistida.

La prueba documental valida existencia y correspondencia estructural, pero no demuestra por sí sola fidelidad conductual completa ni cobertura universal de casos de uso.

## SCRUM-426 — diagnóstico seguro

Se ejecutaron **137 casos .NET distintos con resultado final passed, cero pendientes y cero omitidos**. El [resumen por ejecución](evidencias/scrum426/executed-tests.json) conserva comandos, contadores, hashes TRX y resultado más reciente por caso. La primera corrida tuvo 12 fallos del helper de construcción de MySqlException; se corrigió el constructor de prueba y se ejecutó de nuevo el grupo afectado. Una comprobación documental antigua prohibía Mermaid: se adaptó al requisito actual manteniendo reflexión de firmas y CODE-REF; la última corrida pasó. No se ocultan esas ejecuciones fallidas ni se suman repeticiones como pruebas nuevas.

| Nivel | Ejecución y alcance |
|---|---|
| Unidad/regresión | Matriz de operaciones, causas y resultados vacíos; rollback/compensación/Dispose; stack; XML; 13 entradas hostiles; 12 números MySQL; siete fronteras del caso de uso; edición, retención y almacenamiento existentes. |
| HTTP Production | Kestrel/MVC/serialización reales, sin Console; autenticación/persistencia dobladas explícitamente. Status, diagnóstico conocido/desconocido, resultado fallido, XML access denied 500 y correlación. |
| MySQL 5.7 real aislado | Docker/Testcontainers, motor Dapper/repositorio reales. Lookup y lectura transaccional 1054, insert rechazado, auditoría rechazada, XML bloqueado y éxito posterior; SQL comprueba contador, expediente y auditoría tras rollback. |
| MySQL 8.0 real aislado | Dos escenarios existentes de subseries y registro/edición, sin reducir sus aserciones de nombres, descripciones, secuencia y XML. |
| Consumidor React | Cuatro respuestas reales procesadas por funciones existentes, sin editar React ni ejecutar navegador. |
| Live HTTP + SQL | Runner SCRUM-427 reutilizado bajo SCRUM-426, LUZ.AGUILERA, 84 requests, 11 escenarios passed, registros propios 639–647; consulta SQL, auditoría y XML del ciclo real. |

[live-lifecycle.json](evidencias/scrum426/live-lifecycle.json) conserva IDs, requestIds, escenarios, auditoría y ruta del informe local; los registros se conservaron para revisión. [frontend-compatibility.json](evidencias/scrum426/frontend-compatibility.json) distingue ejecución de funciones y recorrido visual pendiente. No se indujeron fallos destructivos en la base real.

La doble falla de XML temporal/limpieza se fuerza en una frontera privada reutilizable; no se presenta como doble falla real del filesystem. PATH_INVALID se comprueba como código serializado; no se afirma haber alcanzado esa guarda con los componentes numéricos confiables actuales. El incidente IIS histórico permanece sin reproducción causal. Los resultados previos de SCRUM-401/424 en este documento son históricos.

## SCRUM-426 — E2E específico del diagnóstico con contexto real

Se completó la cobertura 6.7 solicitada en revisión QA. Comando ejecutado: `node Tools/e2e-agent/run-scrum426-real.cjs --live` (también disponible como `npm.cmd --prefix Tools/e2e-agent run e2e:scrum426 -- --live`). Resultado: **un test Node, siete escenarios passed, cero fallos y cero skips**.

| Escenario | Resultado real observado |
|---|---|
| Control anterior | POST 201; expediente, autor/empresa, retención, auditoría, consecutivo y XML comprobados por SQL/filesystem. |
| Lookup | MySQL 1054 real; 500 con lookup/resolve-lookup/EXPEDIENTE_LOOKUP_FAILED y causa segura de columna no disponible. |
| Consecutivo | MySQL 1054 real; 500 con transaction/read-sequence/EXPEDIENTE_SEQUENCE_UNAVAILABLE. |
| Inserción | El proveedor rechaza INSERT mediante trigger exclusivo del contenedor; 500 insert-expediente/EXPEDIENTE_INSERT_FAILED. |
| Auditoría | El proveedor rechaza auditoría después de insertar; 500 insert-audit/EXPEDIENTE_LOG_FAILED y rollback real comprobado. |
| XML | Ruta base temporal ausente después de escrituras SQL; 500 initialize-xml/EXPEDIENTE_XML_BASE_PATH_NOT_FOUND, sin persistencia parcial ni cambios del XML previo. |
| Control posterior | POST 201 y comprobaciones SQL/XML nuevamente satisfactorias tras todos los fallos. |

El login real de LUZ.AGUILERA emite el JWT; una segunda instancia de la API completa en Production valida firma/issuer/audience y ejecuta servicios originales. Se comprobaron además 401 sin token y con firma inválida. **No hay dobles de identidad, permisos, scope, retención, Dapper ni XML.** Se copiaron esquemas reales y campos necesarios de catálogos, sin credenciales de usuarios ni expedientes históricos, a un MySQL 5.7 desechable. No equivale a clonar todos los datos del origen.

Cada fallo conserva message/Code/UserMessage, agrega Metadata de la operación y comparte RequestId/campos con un evento ILogger del proceso real. El evento no contiene Exception ni los marcadores de contraseña, SQL, documentos o rutas del proveedor. Se verifican contadores SQL antes/después y hashes XML. El origen mantuvo **468 expedientes, 971 auditorías y consecutivo 665**; sus operaciones de negocio desde el runner fueron SELECT/SHOW CREATE TABLE. El login conserva su comportamiento normal de sesión.

La [evidencia sanitizada](evidencias/scrum426/live-diagnostics.json) contiene respuestas, requestIds, eventos, SQL antes/después, hashes XML, hashes de los tres scripts y los intentos previos fallidos. Esos intentos no se contabilizan como éxitos: se corrigieron preparación del batch PowerShell, enum SSL temporal, casing idExpediente y longitud de la ruta temporal. No se modificó código funcional por estos ajustes de prueba.

Este E2E captura el proveedor JSON Console existente; la prueba Production sin Console se mantiene separada en CrearExpedienteDiagnosticHttpTests. No se ejecutó navegador ni se reproduce el incidente histórico de IIS. Los procesos propios y el contenedor fueron cerrados; los informes y XML propios quedan en `.tmp` para revisión. Los registros 639–647 del ciclo live anterior permanecen en la base original.

Validacion documental posterior al E2E: restore locked + build de API aislada (0 errores), Swagger servido por esa API y comprobacion de ejemplo/schema idExpediente/codigoUnico/codigoCorto/consecutivo, PASS. JWT dummy y conexion de negocio inhabilitada solo en esta inspeccion documental; no sustituye el login real del E2E. Evidencia: openapi-final.json.
