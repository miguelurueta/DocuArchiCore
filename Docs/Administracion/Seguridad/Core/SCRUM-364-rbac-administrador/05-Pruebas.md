# Pruebas integrales y evidencia

## Resultado local

| Comando | Resultado | Evidencia |
|---|---|---|
| `dotnet test --no-restore tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter FullyQualifiedName~AdministracionMenuRbacTests` | PASS, 3/3 | Ausencia de permiso, ancestro autorizado y fail closed. |
| `dotnet test --no-restore tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~RbacPermissionServiceTests|FullyQualifiedName~AdministracionClaimsProviderTests"` | PASS, 7/7 | Servicio, DI y claims administrativos. |
| `dotnet build --no-restore DocuArchiCore.sln` | PASS, 0 errores | Reconstrucción completa del coordinador y proyectos enlazados; permanecen 9 advertencias preexistentes de nulabilidad, dependencia redundante y `Microsoft.OpenApi` 2.3.0. |
| `GET http://localhost:5000/swagger/v1/swagger.json` | PASS, `200` | OpenAPI `3.0.4`, 120 rutas; confirma que los switches locales de hosting no alteran la publicación de Swagger. |
| `node --test Tools/e2e-agent/test/contractValidator.test.js` | PASS, 5/5 | El validador detecta formas inválidas, metadatos faltantes y errores incompletos de `AppResponses`; acepta el formato PascalCase compatible. SCRUM-364 no modificó DTO, ruta, método ni JSON público. |
| `node --test Tools/e2e-agent/test/scrum362RbacClaims.live.e2e.test.js` | SKIPPED esperado | El runner reconoce la prueba; falta ambiente live para habilitarla. |
| `node --test Tools/e2e-agent/test/scrum364RbacContextHistory.live.e2e.test.js` | SKIPPED esperado, 2 casos | Valida la definición de los runners live sin crear doubles ni enviar solicitudes. |
| `$env:RUN_SCRUM364_RBAC_CONTEXT_LIVE_E2E='1'; node --test Tools/e2e-agent/test/scrum364RbacContextHistory.live.e2e.test.js` | PASS, 1/1; segundo caso omitido | Ejecutado el 2026-08-12 15:44 UTC contra la API local levantada: login real `200` (190 ms), alias `DA`, rango SCRUM-293 `1-14`, menú `200`, `GET estado` `200` y `POST backfill` `403`. El JWT nuevo tiene consulta y no `gcor.ctxhist.index.operar`; no se efectuó operación. El segundo caso requiere una identidad separada sin Administrador. |
| `$env:RUN_SCRUM364_RBAC_CONTEXT_LIVE_E2E='1'; $env:SCRUM364_NO_ADMIN_CONFIG=<config-local>; node --test --test-name-pattern "usuario sin Administrador" Tools/e2e-agent/test/scrum364RbacContextHistory.live.e2e.test.js` | PASS, 1/1 | Ejecutado el 2026-08-12 15:52 UTC con login real `200` (164 ms), 0 claims `ADM_*`, menú `200` sin Administrador y `POST backfill` `403`, incluso declarando el permiso operativo en body, query y header. |

El runner SCRUM-364 reutiliza los datos anónimos y el contrato de la E2E
`scrum293ContextHistoryIndexacion.live.e2e.test.js`: `E2E_DEFAULT_ALIAS`,
`SCRUM293_FROM_ID` y `SCRUM293_TO_ID` (por defecto `DA`, `1` y `14`). Para
la prueba negativa envía el mismo rango de `backfill` con `dryRun`, pero solo
después de comprobar que el JWT no tiene `gcor.ctxhist.index.operar`; por eso
la solicitud real debe terminar en `403` antes de cualquier operación.

## Verificación de datos local

La consulta de sólo lectura realizada el 2026-08-12 sobre
`remit_dest_interno_perfil_produccion` confirma que el esquema contiene
`UTIL_GCOR_CTX_HIST_INDEX_ESTADO`,
`UTIL_GCOR_CTX_HIST_INDEX_REINDEXAR` y
`UTIL_GCOR_CTX_HIST_INDEX_OPERAR` como `INT NOT NULL DEFAULT 0`.

- Antes del ajuste manual había 78 perfiles de producción: 1 con consulta y
  operación, y 0 con sólo consulta (`ESTADO=1` y `OPERAR=0`).
- El administrador ajustó el perfil interno `141` de la configuración E2E a
  consulta solamente. Un nuevo login confirmó `ESTADO=1`,
  `REINDEXAR=0` y `OPERAR=0` mediante sus claims, y la E2E real pasó con
  `GET estado` `200` y `POST backfill` `403`.
- Los insumos locales sólo contienen esa configuración E2E. No se consultaron
  ni registraron contraseñas, hashes, logins, JWTs ni cadenas de conexión.

La E2E de sólo lectura quedó completada con los datos SCRUM-293 (`DA`, rango
`1-14`) sin que el runner modificara perfiles ni aprovisionara cuentas. Para
el segundo escenario, el administrador revocó de forma lógica el único perfil
`ADMINISTRADOR` activo de esa misma identidad; un login posterior emitió cero
claims `ADM_*` y el caso se ejecutó de forma aislada. La misma cuenta no puede
ejecutar ambos escenarios simultáneamente porque el menú de Contexto Histórico
está protegido por el perfil administrativo; la evidencia los registra como
ejecuciones independientes y no como una matriz concurrente.

## Host local utilizado por la E2E

Se corrigió el host de `DocuArchi.Api` para que dos opciones sólo de entorno
permitan ejecutar E2E HTTP cuando la cuenta local no puede usar Windows Event
Log ni un certificado de desarrollo. Ambas opciones conservan el valor seguro
por defecto en producción:

- `Hosting__EnableHttpsRedirection=false` desactiva la redirección sólo en el
  proceso E2E local; por defecto HTTPS sigue activo.
- `Hosting__DisableDefaultLoggingProviders=true` sustituye los proveedores
  predeterminados por consola para evitar que un aviso de AutoMapper falle al
  escribir en Windows Event Log.

La API quedó escuchando en `http://localhost:5000`; la compilación de
`DocuArchi.Api` terminó con 0 errores. La comprobación de salud y la E2E
confirmaron que no hubo excepciones no controladas del host. Persisten las
advertencias existentes de nulabilidad y `Microsoft.OpenApi` 2.3.0.

La ejecución compiló los repositorios enlazados. Se emitieron advertencias
preexistentes de nulabilidad, una consulta de vulnerabilidades de NuGet sin
conectividad y la alerta conocida de `Microsoft.OpenApi` 2.3.0; no hubo errores
de compilación ni de las pruebas filtradas.

## Matriz obligatoria live

| Caso | Estado actual | Evidencia requerida |
|---|---|---|
| SQL manual e idempotencia | Pendiente | Autorizador, ambiente, hash del script y verificaciones sanitizadas de FK, índices, charset y signedness. |
| Usuario sin perfil | PASS | Nuevo login después de la revocación lógica: 0 `ADM_*`, menú `200` sin Administrador y `POST backfill` `403` frente a la declaración de permisos enviada por el cliente. |
| Consulta Contexto Histórico | PASS | Login real `200`, menú `200`, `GET estado` `200` y `POST backfill` `403` con JWT que conserva la consulta y no contiene el permiso operativo. |
| Consulta Homonimia | Pendiente | Claim de consulta, navegación permitida y operación denegada. |
| Administrador activo | Pendiente | Claims, menú, rutas y APIs según el permiso asignado. |
| Perfil revocado | Pendiente | Nuevo login sin claims revocados, menú actualizado y `403` en el recurso. |
| Alias/tenant aislado | Pendiente | Usuario y perfil de un alias no conceden permisos en otro. |
| Tampering cliente | PASS | El intento live de `backfill` declara `gcor.ctxhist.index.operar` en body, query y header; el JWT sin ese permiso recibió `403`. |
| Esquema ausente/incompatible | Pendiente | Cero `ADM_*`, cero DDL automático y observabilidad sanitizada. |
| React FE-01 | Bloqueado | Shell, rutas lazy, guard y pruebas E2E del repositorio React. |

## Cómo ejecutar la evidencia live

1. Arrancar la API en un ambiente de prueba aislado y confirmar su URL.
2. Crear configuraciones E2E ignoradas por Git para las cinco identidades de
   prueba, usando variables de entorno para sus credenciales.
3. Para Contexto Histórico de solo lectura, configurar una identidad con
   `gcor.ctxhist.index.estado` y sin `gcor.ctxhist.index.operar`; habilitar
   `RUN_SCRUM364_RBAC_CONTEXT_LIVE_E2E=1` y ejecutar
   `node --test Tools/e2e-agent/test/scrum364RbacContextHistory.live.e2e.test.js`.
4. Para usuario sin Administrador, indicar una configuración con
   `SCRUM364_NO_ADMIN_CONFIG=<ruta-config-ignorada-por-git>` y ejecutar sólo
   ese caso con `--test-name-pattern "usuario sin Administrador"`. El runner
   se detiene antes de cualquier `POST` operativo si el JWT contiene el
   permiso operativo.
5. Ejecutar los contratos de menú y APIs administrativas con `requestId`
   generado por prueba; conservar solo resultados sanitizados.
6. Adjuntar el informe React FE-01 y la evidencia de SQL antes de emitir el
   dictamen final.

No se debe registrar ni adjuntar el JWT, contraseña, SQL sensible, datos
personales, headers `Authorization` ni connection strings.
