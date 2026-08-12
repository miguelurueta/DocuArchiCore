# Pruebas integrales y evidencia

## Resultado local

| Comando | Resultado | Evidencia |
|---|---|---|
| `dotnet test --no-restore tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter FullyQualifiedName~AdministracionMenuRbacTests` | PASS, 3/3 | Ausencia de permiso, ancestro autorizado y fail closed. |
| `dotnet test --no-restore tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~RbacPermissionServiceTests|FullyQualifiedName~AdministracionClaimsProviderTests"` | PASS, 7/7 | Servicio, DI y claims administrativos. |
| `node --test Tools/e2e-agent/test/scrum362RbacClaims.live.e2e.test.js` | SKIPPED esperado | El runner reconoce la prueba; falta ambiente live para habilitarla. |

La ejecución compiló los repositorios enlazados. Se emitieron advertencias
preexistentes de nulabilidad, una consulta de vulnerabilidades de NuGet sin
conectividad y la alerta conocida de `Microsoft.OpenApi` 2.3.0; no hubo errores
de compilación ni de las pruebas filtradas.

## Matriz obligatoria live

| Caso | Estado actual | Evidencia requerida |
|---|---|---|
| SQL manual e idempotencia | Pendiente | Autorizador, ambiente, hash del script y verificaciones sanitizadas de FK, índices, charset y signedness. |
| Usuario sin perfil | Pendiente | Login nuevo sin `ADM_*`, menú sin Administrador, URL/API directa con `403`. |
| Consulta Contexto Histórico | Pendiente | Claim de consulta, ancestros y opción visibles, GET permitido y operación denegada. |
| Consulta Homonimia | Pendiente | Claim de consulta, navegación permitida y operación denegada. |
| Administrador activo | Pendiente | Claims, menú, rutas y APIs según el permiso asignado. |
| Perfil revocado | Pendiente | Nuevo login sin claims revocados, menú actualizado y `403` en el recurso. |
| Alias/tenant aislado | Pendiente | Usuario y perfil de un alias no conceden permisos en otro. |
| Tampering cliente | Pendiente | Body, query, header o local storage manipulados no conceden acceso. |
| Esquema ausente/incompatible | Pendiente | Cero `ADM_*`, cero DDL automático y observabilidad sanitizada. |
| React FE-01 | Bloqueado | Shell, rutas lazy, guard y pruebas E2E del repositorio React. |

## Cómo ejecutar la evidencia live

1. Arrancar la API en un ambiente de prueba aislado y confirmar su URL.
2. Crear configuraciones E2E ignoradas por Git para las cinco identidades de
   prueba, usando variables de entorno para sus credenciales.
3. Habilitar `RUN_SCRUM362_RBAC_CLAIMS_LIVE_E2E=1` y ejecutar la prueba de
   claims contra cada identidad aplicable.
4. Ejecutar los contratos de menú y APIs administrativas con `requestId`
   generado por prueba; conservar solo resultados sanitizados.
5. Adjuntar el informe React FE-01 y la evidencia de SQL antes de emitir el
   dictamen final.

No se debe registrar ni adjuntar el JWT, contraseña, SQL sensible, datos
personales, headers `Authorization` ni connection strings.
