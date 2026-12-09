# Revisión de E2E reutilizables para SCRUM-504

Se revisaron los runners, escenarios y utilidades existentes de `Tools/e2e-agent`. La infraestructura de login, HTTP, perfiles locales y reportes ya existe. La cobertura viva encontrada corresponde a SCRUM-362/364; no acredita las ocho rutas nuevas de SCRUM-504.

## Inventario observado

Comando: `npm.cmd --prefix Tools/e2e-agent run e2e:inventory -- --scope rbac --format json`.

Resultado de esta ejecución: 201 referencias, compuestas por 2 runners `live_e2e`, 1 escenario declarado, 1 prueba de contrato/esquema y 197 referencias documentales. No son 201 pruebas E2E. El inventario descubre archivos; no certifica ejecuciones ni cobertura de un contrato nuevo.

## Reutilización por componente

| Fuente existente | Función observada | Aplicación a SCRUM-504 |
|---|---|---|
| [SCRUM-362 claims](../../../../../Tools/e2e-agent/test/scrum362RbacClaims.live.e2e.test.js) | Login real, inspección de `perm`, ausencia de duplicados y permisos administrativos esperados. | Regresión de emisión ADM; configurar los permisos esperados de cada identidad. |
| [SCRUM-364 autorización](../../../../../Tools/e2e-agent/test/scrum364RbacContextHistory.live.e2e.test.js) | Login, menú, consulta permitida y operación denegada; segundo perfil sin ADM. | Reutilizar el patrón de perfiles y denegaciones; sus endpoints y permisos son de Contexto Histórico. |
| [Escenario SCRUM-364](../../../../../Tools/e2e-agent/scenarios/scrum-364-context-read-only.scenario.json) | Precondiciones de claims, pasos HTTP, parámetros, estados esperados y contrato. | Usarlo como referencia para declarar consultas RBAC con perfiles separados. No copiar el POST de backfill. |
| [auth.js](../../../../../Tools/e2e-agent/src/auth.js) | Login y extracción del token desde la ruta configurada; reintenta solo fallo de transporte del login. | Consumir el login existente, sin crear un emisor ni reutilizar JWT sintético. |
| [config.js](../../../../../Tools/e2e-agent/src/config.js) | Variables locales y `configForAuthProfile`: superpone credenciales por alias sin modificar la configuración base. | Mantener URL, credenciales e identidades de prueba fuera del escenario versionado. |
| [httpClient.js](../../../../../Tools/e2e-agent/src/httpClient.js) | Timeout, HTTP real y captura uniforme de estado/respuesta. | Reutilizar en las ocho consultas y negativas; no sustituirlo por otro cliente. |
| [scenarioSchema.js](../../../../../Tools/e2e-agent/src/scenarioSchema.js) / [scenarioRunner.js](../../../../../Tools/e2e-agent/src/scenarioRunner.js) | Validación de escenario, precondiciones, plantillas, `save`, expectativas y parada ante fallo. | Cubrir 200/400/403/404 y campos fijos con escenarios; complementar las invariantes de dominio mediante aserciones específicas. |
| [reporter.js](../../../../../Tools/e2e-agent/src/reporter.js) / [masking.js](../../../../../Tools/e2e-agent/src/masking.js) | Evidencias JSON/HTML y ocultación de datos sensibles. | Registrar estados, correlaciones, conteos y verificaciones; no copiar JWT, credenciales, SQL ni fichas de usuarios. |
| [scenarioLoadRunner.js](../../../../../Tools/e2e-agent/src/scenarioLoadRunner.js) | Autenticación por usuario virtual y reutilización de escenario. | Opcional después de la aceptación funcional; comprobar identidades distintas antes de afirmar aislamiento multiusuario. |

## Hallazgos que limitan la reutilización directa

1. Los runners RBAC encontrados no llaman `/api/administracion/seguridad/rbac`. Falta cobertura E2E específica de las ocho rutas nuevas, aunque existan 55 pruebas nuevas de backend y 10 regresiones .NET.
2. En SCRUM-362, `hasOnlyExpectedAdminPermissions` usa `every(...includes(...))`: verifica inclusión de los permisos esperados, pero permite permisos administrativos adicionales. Su nombre no demuestra igualdad de conjuntos. Tampoco comprueba `uid=usuarioid`, empresa, módulo, alias ni unicidad de esos claims.
3. Las precondiciones genéricas de `scenarioRunner` comprueban presencia de un claim o permiso. No comparan sus valores de contexto ni sustituyen las aserciones específicas de identidad/ámbito. `perm` se admite como valor único o array, conforme al emisor existente.
4. `expect.contract=true` depende de `config.contractValidation.enabled=true`. Además, el validador genérico acepta cuerpos no objeto sin error; por ello una prueba RBAC debe exigir explícitamente envelope, tipos de `data`, metadatos y errores. Un PASS genérico de contrato no prueba DTOs ni invariantes.
5. `scenario:run` hace login obligatorio e inyecta `Authorization: Bearer`. El esquema impide definir ese header en pasos. Para 401 sin token/token inválido, reutilizar `createHttpClient` desde una prueba viva específica, sin duplicar autenticación.
6. Las expectativas declarativas admiten estados, éxito, existencia e igualdad de campos; no calculan conteos entre páginas, unicidad de permisos ni unión de perfiles de origen. Las plantillas se resuelven en request y `save`, no en `expect.fields.equals`. Esas relaciones necesitan aserciones específicas sobre datos del entorno.
7. La muestra de datos del reporte genérico tiene una lista permitida de propiedades de otros dominios. Los DTOs RBAC tienen propiedades PascalCase propias; una muestra vacía no demuestra ausencia de resultados. Acreditar con conteos/booleanos controlados y aserciones del runner.
8. Los alias distintos de `authProfiles` no demuestran por sí solos personas distintas; pueden apuntar a las mismas credenciales. Para pruebas multiidentidad, contrastar `uid`/`usuarioid` y permisos de cada token sin publicarlos en el reporte.
9. El escenario de SCRUM-364 incluye un POST negativo de backfill y requiere autorización de mutaciones en su ejecución. No es necesario ejecutarlo para probar las ocho consultas GET ni corresponde trasladarlo al nuevo escenario.
10. Revocar autoridad durante una prueba exige fixtures y cambios controlados. SCRUM-504 no expone endpoints de escritura; el runner no debe fabricar dichas APIs ni modificar asignaciones reales como preparación automática. La integración MySQL aislada ya verifica revocación; falta acreditarla en el recorrido E2E real cuando se disponga del fixture correspondiente.

## Cobertura mínima pendiente

| Identidad o condición | Expectativa E2E |
|---|---|
| Perfil con `ADM_RBAC_CONSULTAR` y `ADM_RBAC_AUDITORIA_CONSULTAR` | Login real, ocho GET 200, identidad/ámbito coherentes, envelope y proyecciones correctos. |
| Perfil con consulta y sin auditoría | Siete GET permitidos y auditoría 403. |
| Perfil sin ambas capacidades | Ocho GET 403; enviar permisos por query/header no eleva autoridad. |
| Sin token o token inválido | 401 compatible en las rutas, usando el cliente HTTP existente. |
| Consulta válida con parámetros inválidos o recurso inexistente | 400/404 después de autorizar; códigos y correlación coherentes. |
| Usuario con varios perfiles y permisos coincidentes | Paginación y total reales, permisos efectivos únicos y todos los perfiles activos de origen. |
| Autoridad revocada con JWT previo, mediante fixture controlado | 403 con token previo; nuevo login refleja las concesiones actuales. |
| Menú existente | Regresión de visibilidad con la identidad correspondiente; la pantalla de gestión de SCRUM-507 aún no existe. |

Recomendación: reutilizar el agente actual, conservar SCRUM-362 como regresión de claims y declarar escenarios SCRUM-504 por perfil. Complementar con un runner específico de aserciones de dominio/401 que importe `login`, `loadConfig`, `configForAuthProfile` y `createHttpClient`. No construir otro framework de E2E ni llamar cobertura a la mera ejecución del inventario o un probe genérico.

## Verificación ejecutada en esta revisión

Se ejecutaron 30 pruebas existentes del soporte de inventario, esquema/runner de escenarios, configuración, reportes y contrato: 30 correctas, 0 fallidas y 0 omitidas. También pasó `scenario:dry` para `scrum-364-context-read-only`, que no hace login ni llama a la API. Estas ejecuciones verifican soporte reutilizable; no se suman a los 65 casos de aceptación funcional RBAC previamente reportados.

En esta revisión no se ejecutaron runners vivos ni se cambió código de producción o infraestructura E2E. La suite SCRUM-504 estaba pendiente al registrar esta instantánea; posteriormente se construyó reutilizando estos componentes, según [suite de consultas RBAC](09-E2E-Consultas-RBAC.md). Su ejecución con login real continúa pendiente. Fuentes y resultados de la revisión inicial: [evidencia de revisión](evidencias/revision-e2e-reutilizable.json).
