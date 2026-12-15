# Pruebas y evidencia — SCRUM-509

Estado al 2026-12-15: regresión focal y SQL aislado aprobados. E2E reutilizados y pruebas sobre datos existentes pendientes; no hay publicación, despliegue de permisos compartidos ni aprobación arquitectónica final.

| Ejecución real | Resultado | Alcance y límite |
|---|---|---|
| Regresión integrada .NET | 439 Passed, 0 Failed, 0 NotExecuted | Services/API/contratos/Swagger/claims y suites MySQL existentes con conexión local suministrada. Mezcla pruebas unitarias, HTTP con dobles de datos e integración SQL aislada; no equivale a E2E de datos existentes. |
| Guarda administrativa por HTTP Production | 36 intercambios dentro de las 439 | JWT validado, CurrentUserService y StorageProcessingAdministrationService reales; controlador, filtro, serializador y logs reales. Dependencias de datos estrictas: no hay lecturas/escrituras de negocio en las denegaciones. |
| HTTP de administración y diagnóstico | 71 pruebas dentro de las 439 | Incluye las once rutas sin JWT, nueve acciones con capacidad ausente/incorrecta/histórica y compatibilidad de errores/correlación. Los escenarios heredados de diagnóstico usan dobles de casos de uso. |
| Matriz de capacidades | 81 casos dentro de las 87 pruebas del servicio | Nueve acciones por ocho combinaciones, más nueve sesiones con solo permiso histórico. El caso permitido usa una sonda antes del acceso a datos; verifica elección de capacidad, no ejecución completa de negocio. |
| Admisión y avance de backfill | 14 dentro de las 439 | Start/Resume con OPERAR y rechazo previo a identidad; actor/requestId y correlación. Incluye avance persistido en MySQL de tres documentos sintéticos en dos páginas hasta completed, sin sesión HTTP; preparación doble devuelve Skip. No acredita extracción nativa ni E2E. |
| Incremental SQL en MySQL 5.1.37 | 19 casos aprobados | Base propia con tablas compatibles y filas sintéticas. COMMIT visible en segunda conexión; ROLLBACK; idempotencia y rechazo preciso al primer error. La base temporal se eliminó. |
| Primer ensayo del ejecutor SQL | Fallido, conservado | El conector rechazaba variables de usuario antes de la guarda. Se corrigió y se fortalecieron aserciones; sus rechazos iniciales no acreditan validaciones SQL. |

Resultados por prueba, comando, tiempos, hashes de 35 fuentes y siete binarios: [resultado de regresión](Evidencias/Regresion/resultado.json). Resultado original: [TRX](Evidencias/Regresion/regresion-integrada.trx). Entradas JSON/cuerpos HTTP y salidas realmente observados de las 36 denegaciones: [intercambios HTTP](Evidencias/Regresion/intercambios-http.json). No son ejemplos redactados ni se almacenan JWT.

SQL efectivos, salidas por sentencia y tablas antes/después: [ensayos SQL](Evidencias/Sql/README.md), [ejecución aprobada](Evidencias/Sql/2026-12-15T20-08-11-742Z-bc28f412/resultado.json). Esos snapshots pertenecen a la base aislada identificada en el resultado. El [preflight de la base existente](Evidencias/Preflight/resultado.json) fue solo lectura y no sustituyó ese ensayo.

Comando de regresión efectivamente ejecutado:

```powershell
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --no-restore --filter "FullyQualifiedName~StorageProcessing|FullyQualifiedName~AdministracionClaimsProviderTests|FullyQualifiedName~RbacPermissionServiceTests|FullyQualifiedName~CurrentUserServiceTests" --artifacts-path .tmp/scrum509-artifacts --logger "trx;LogFileName=regresion-integrada.trx" --results-directory .tmp/scrum509-results -v quiet
```

Se suministró `SCRUM450_TEST_ADMIN_CONNECTION` únicamente al entorno del proceso mediante `node .tmp/run-scrum509-regression.cjs`; su valor se omite. Los fixtures existentes crean y eliminan sus propias bases locales. La compilación aprobó con avisos del código histórico; no se declara ausencia de avisos ni ejecución de toda la solución.

La evidencia conserva los commits padre de los worktrees ejecutados y hashes de sus bytes, no inventa commits finales. Los commits locales posteriores de Services/API contienen esos cambios: `176877f353dc478750f35cb213b90ca859b10f37` y `63429a2030f8311455fb74122f11fa2d19b06c0b`. Antes de publicar se deben comprobar nuevamente los hashes y completar los E2E, DOC, LEG, ERR y entrega local vigentes.

La suite `AdministracionClaimsProviderTests` aporta siete casos. Uno consulta MySQL mediante DapperCrudEngine → RbacPermissionRepository → RbacPermissionService → AdministracionClaimsProvider: observa tres claims canónicos y su desaparición al desactivar membresía, perfil, relación o catálogo, y fuente no disponible si falta adm_permiso. Son filas sintéticas en una base propia; falta demostrar login real, JWT emitido y consumo HTTP en E2E-A.

Se preservan las ejecuciones previas de [437 casos](Evidencias/Regresion/Historica-437/preservacion.json) y [438 casos](Evidencias/Regresion/Historica-438/preservacion.json) con sus bytes y procedencia. No se presentan como resultados de las fuentes actuales. La ejecución Node sin `--live` solo registra un caso omitido expresamente y no accede a MySQL; los 19 casos aprobados corresponden a la invocación explícita `--live`.

El [plan sobre datos existentes](Pruebas/Plan-Datos-Existentes.md) identifica los hallazgos de solo lectura y las condiciones aún pendientes antes de modificar datos compartidos.

Validación documental local aprobada sobre 611 símbolos, 50 diagramas y once casos; [reporte vigente](../../../../../openspec/changes/scrum-509-migrar-nueve-apis-administrativas-de-sto/Evidencias/Documentacion/validacion-local.json). Comando: `npm.cmd --prefix Tools/jira-open run opsxj:docs-validate-local -- -ConfigPath Docs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-509-autorizacion-administrativa-rbac/documentation-local.json -ReportPath openspec/changes/scrum-509-migrar-nueve-apis-administrativas-de-sto/Evidencias/Documentacion/validacion-local.json -Refresh`. Este control no certifica E2E ni fidelidad completa del comportamiento.
