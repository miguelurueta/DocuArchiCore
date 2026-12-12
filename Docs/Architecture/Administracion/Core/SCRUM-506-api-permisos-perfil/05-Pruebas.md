# Pruebas y evidencia

Suite administrativa real: 258/258, cero omitidas, en dos bases sintéticas MySQL 5.1.37 del puerto 14351. Incluye 206 regresiones existentes, 36 contratos HTTP nuevos y 16 casos MySQL específicos de R10/R11. Compilación API y proyectos dependientes sin errores; advertencias previas de paquetes/referencias se conservan en el log privado y no se presentan como corregidas.

HTTP Production nuevo: seis transiciones/no-op, capacidades distintas, 401/403, key inválida, códigos/motivo/charset/estado, binding cerrado e inyección, causa conocida/desconocida/sin causa, diagnóstico/correlación y sanitización antes del truncado.

MySQL específico: autoria al asignar/reactivar/revocar; no-op sin renovar; mismo UUID/cuerpo y Trim replay; body/key divergentes; autorización viva tras revocar capacidad; perfil/permiso ausentes/inactivos/propios/reservados; dos claves/relación y misma key simultáneas; auditoría con FK real fallida después del DML y rollback; vías alternativas; dos bases/IDs distintos con misma key; otra identidad autorizada en conflicto; cancelación tras DML antes de commit; 126 miembros sin PageSize.

Las pruebas compartidas de regresión cubren resultado fallido del engine sin excepción, causa/rollback secundario, commit incierto, reglas de identidad/ámbito, login claims y compatibilidad de lectores. No se simula Dapper ni se provisiona el esquema desde el arranque de la API. Fixture SQL externo previo: copia del contrato de SCRUM-504 con nombres nonce en instancia físicamente independiente, datos sintéticos y dueño acreditado.

El inventario E2E inicial no encontró escenario específico para SCRUM-506. Se agrega runner TCP que reutiliza cliente, login y arranque aislado existentes; sus cinco controles rechazan base operativa, propietario ausente, puerto productivo, servidor remoto y código inyectado antes de login/arranque. El E2E de login real aprobó 22 solicitudes a las dos APIs en Production/TCP sin mocks ni reemplazo de DI. Verifica seis eventos del perfil objetivo y un evento adicional al revocar una relación ausente, replay, conflictos y autoridad revocada. El JWT se mantuvo en memoria. El host de comandos escribió únicamente en el fixture; no se suman estas solicitudes al conteo xUnit. Evidencia: [e2e-http-produccion.json](evidencias/e2e-http-produccion.json).

Límites: JWT sintéticos de contratos no certifican login real; los casos MySQL no acreditan React ni despliegue. La entrega local development prepara un checkpoint propio del orquestador. Los reportes y hashes finales vigentes se conservan en evidencias/ y architecture-review.json, sin marcar controles pendientes como PASS.

## Ejecuciones y límites

| Ejecución | Resultado | Evidencia |
|---|---|---|
| `dotnet build ../DocuArchi.Api/tests/DocuArchi.Api.Tests/DocuArchi.Api.Tests.csproj --no-restore -p:OutDir=<workspace>/.tmp/scrum506-build/` | 0 errores | compilación local; advertencias existentes |
| `powershell.exe -NoProfile -ExecutionPolicy Bypass -File .tmp/scrum506-ejecutar-mysql.ps1` | 258/258, 0 fallidas/omitidas | [mysql51-resultados.json](evidencias/mysql51-resultados.json) |
| `node --test Tools/e2e-agent/test/scrum506RbacHttp.test.js` | 5/5 | [runner-guardas.json](evidencias/runner-guardas.json) |
| `powershell.exe -NoProfile -ExecutionPolicy Bypass -File .tmp/scrum506-ejecutar-e2e.ps1` | 22 solicitudes aprobadas, login real | [e2e-http-produccion.json](evidencias/e2e-http-produccion.json) |

Los ayudantes `.tmp` son preparación local privada, no una dependencia del arranque de la API. La suite MySQL queda versionada en el repositorio API; consume `SCRUM504_FIXTURE_CONNECTION` y `SCRUM506_FIXTURE_SECOND_CONNECTION` de dos bases sintéticas. El runner E2E versionado es [run-scrum506-rbac-http.cjs](../../../../../Tools/e2e-agent/run-scrum506-rbac-http.cjs); su configuración privada se pasa por CLI y nunca se publica. La preparación reutiliza el schema-seed.sql de SCRUM-504; el propietario del fixture y el datadir de la instancia se verificaron antes de escribir.

La autenticación real puede ejecutar sus efectos normales de sesión/auditoría; la afirmación de cero escrituras en docuarchi se limita a las mutaciones RBAC de estas pruebas. El fixture y los logs privados se conservaron localmente; ambos hosts temporales y el motor 14351 fueron detenidos verificando su identidad. [Cierre de recursos](evidencias/recursos-cerrados.json).

## Matriz HTTP con login real

Las 22 solicitudes incluyen 21 POST de R10/R11 y una lectura GET R16 existente para contrastar auditoría. No se añade una tercera API.

| Caso | Método | HTTP observado |
|---|---|---|
| R10-cambio | POST | 200 |
| R10-replay | POST | 200 |
| R10-sin-capacidad | POST | 403 |
| R10-sin-token | POST | 401 |
| R10-noop | POST | 200 |
| R10-expectativa-divergente | POST | 409 |
| R10-key-divergente | POST | 409 |
| R11-cambio | POST | 200 |
| R11-replay | POST | 200 |
| R11-sin-capacidad | POST | 403 |
| R11-sin-token | POST | 401 |
| R11-noop | POST | 200 |
| R10-reactivar | POST | 200 |
| R11-revocar-reactivado | POST | 200 |
| R11-ausente | POST | 200 |
| R10-body-actor | POST | 400 |
| R10-query-alias | POST | 400 |
| R10-key-invalida | POST | 400 |
| R10-permiso-reservado | POST | 403 |
| R16-eventos | GET | 200 |
| R10-jwt-anterior-replay | POST | 403 |
| R11-jwt-anterior-replay | POST | 403 |

## Recorrido adicional autorizado en docuarchi

Se ejecutó después el ciclo autorizado revocar/reintentar/reactivar/reintentar sobre el vínculo existente E2E_RBAC_CONSULTA_A–ADM_MENU_VER de la base local real (3306). [Alcance, resultados y límites](07-E2E-Base-Real-Autorizada.md). Este recorrido se distingue de las 22 solicitudes previas en fixture aislado.
