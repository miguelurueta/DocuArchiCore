# Pruebas y evidencia — SCRUM-509

Estado al 2026-12-17: regresión focal, SQL aislado, once E2E-R y seis escenarios E2E-A aprobados. Los dos SQL están aplicados en docuarchi; asignación/revocación API, diez logins normales y consumo de las tres capacidades comprobados. E2E-D positivo y aprobación final pendientes; no hay publicación.

| Ejecución real | Resultado | Alcance y límite |
|---|---|---|
| Regresión integrada .NET | 439 Passed, 0 Failed, 0 NotExecuted | Services/API/contratos/Swagger/claims y suites MySQL existentes con conexión local suministrada. Mezcla pruebas unitarias, HTTP con dobles de datos e integración SQL aislada; no equivale a E2E de datos existentes. |
| Guarda administrativa por HTTP Production | 36 intercambios dentro de las 439 | JWT validado, CurrentUserService y StorageProcessingAdministrationService reales; controlador, filtro, serializador y logs reales. Dependencias de datos estrictas: no hay lecturas/escrituras de negocio en las denegaciones. |
| HTTP de administración y diagnóstico | 71 pruebas dentro de las 439 | Incluye las once rutas sin JWT, nueve acciones con capacidad ausente/incorrecta/histórica y compatibilidad de errores/correlación. Los escenarios heredados de diagnóstico usan dobles de casos de uso. |
| Matriz de capacidades | 81 casos dentro de las 87 pruebas del servicio | Nueve acciones por ocho combinaciones, más nueve sesiones con solo permiso histórico. El caso permitido usa una sonda antes del acceso a datos; verifica elección de capacidad, no ejecución completa de negocio. |
| Admisión y avance de backfill | 14 dentro de las 439 | Start/Resume con OPERAR y rechazo previo a identidad; actor/requestId y correlación. Incluye avance persistido en MySQL de tres documentos sintéticos en dos páginas hasta completed, sin sesión HTTP; preparación doble devuelve Skip. No acredita extracción nativa ni E2E. |
| Incremental SQL en MySQL 5.1.37 | 21 casos aprobados | Base propia con tablas compatibles y filas sintéticas. COMMIT visible en segunda conexión; ROLLBACK; idempotencia y rechazo preciso al primer error. La base temporal se eliminó. |
| Primer ensayo del ejecutor SQL | Fallido, conservado | El conector rechazaba variables de usuario antes de la guarda. Se corrigió y se fortalecieron aserciones; sus rechazos iniciales no acreditan validaciones SQL. |

Resultados por prueba, comando, tiempos, hashes de 35 fuentes y siete binarios: [resultado de regresión](Evidencias/Regresion/resultado.json). Resultado original: [TRX](Evidencias/Regresion/regresion-integrada.trx). Entradas JSON/cuerpos HTTP y salidas realmente observados de las 36 denegaciones: [intercambios HTTP](Evidencias/Regresion/intercambios-http.json). No son ejemplos redactados ni se almacenan JWT.

SQL efectivos, salidas por sentencia y tablas antes/después: [ensayos SQL](Evidencias/Sql/README.md), [ejecución aprobada](Evidencias/Sql/2026-12-16T21-33-36-748Z-363ced20/resultado.json). Esos snapshots pertenecen a la base aislada identificada en el resultado. El [preflight de la base existente](Evidencias/Preflight/resultado.json) fue solo lectura y no sustituyó ese ensayo.

Comando de regresión efectivamente ejecutado:

```powershell
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --no-restore --filter "FullyQualifiedName~StorageProcessing|FullyQualifiedName~AdministracionClaimsProviderTests|FullyQualifiedName~RbacPermissionServiceTests|FullyQualifiedName~CurrentUserServiceTests" --artifacts-path .tmp/scrum509-artifacts --logger "trx;LogFileName=regresion-integrada.trx" --results-directory .tmp/scrum509-results -v quiet
```

Se suministró `SCRUM450_TEST_ADMIN_CONNECTION` únicamente al entorno del proceso mediante `node .tmp/run-scrum509-regression.cjs`; su valor se omite. Los fixtures existentes crean y eliminan sus propias bases locales. La compilación aprobó con avisos del código histórico; no se declara ausencia de avisos ni ejecución de toda la solución.

La evidencia conserva los commits padre de los worktrees ejecutados y hashes de sus bytes, no inventa commits finales. Los commits locales posteriores de Services/API contienen esos cambios: `176877f353dc478750f35cb213b90ca859b10f37` y `63429a2030f8311455fb74122f11fa2d19b06c0b`. Antes de publicar se deben comprobar nuevamente los hashes y completar los E2E, DOC, LEG, ERR y entrega local vigentes.

La suite `AdministracionClaimsProviderTests` aporta siete casos. Uno consulta MySQL mediante DapperCrudEngine → RbacPermissionRepository → RbacPermissionService → AdministracionClaimsProvider: observa tres claims canónicos y su desaparición al desactivar membresía, perfil, relación o catálogo, y fuente no disponible si falta adm_permiso. Son filas sintéticas en una base propia; falta demostrar login real, JWT emitido y consumo HTTP en E2E-A.

Se preservan las ejecuciones previas de [437 casos](Evidencias/Regresion/Historica-437/preservacion.json) y [438 casos](Evidencias/Regresion/Historica-438/preservacion.json) con sus bytes y procedencia. No se presentan como resultados de las fuentes actuales. La ejecución Node sin `--live` solo registra un caso omitido expresamente y no accede a MySQL; la ejecución vigente de 21 casos corresponde a la invocación explícita `--live`; se conserva la anterior de 19 como histórica.

El [plan sobre datos existentes](Pruebas/Plan-Datos-Existentes.md) identifica los hallazgos de solo lectura y las condiciones aún pendientes antes de modificar datos compartidos.

Validación documental local aprobada sobre 611 símbolos, 50 diagramas y once casos; [reporte vigente](../../../../../openspec/changes/archive/2026-12-17-scrum-509-migrar-nueve-apis-administrativas-de-sto/Evidencias/Documentacion/validacion-local.json). Comando: `npm.cmd --prefix Tools/jira-open run opsxj:docs-validate-local -- -ConfigPath Docs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-509-autorizacion-administrativa-rbac/documentation-local.json -ReportPath openspec/changes/archive/2026-12-17-scrum-509-migrar-nueve-apis-administrativas-de-sto/Evidencias/Documentacion/validacion-local.json -Refresh`. Este control no certifica E2E ni fidelidad completa del comportamiento.

E2E-R real aprobado: once casos, 175 intercambios, tres flujos, capacidades individuales y OCR/Office nativos. [Comandos, entradas, salidas y tablas modificadas](Evidencias/E2E/README.md). El ensayo de recuperación suspendió un proceso proveedor propio para producir timeout real; retry recuperó los mismos jobs y snapshot. La primera ejecución fallida se conserva por separado. Son JWT/documentos sintéticos en bases propias; no se declara emisión normal ni datos de negocio por este PASS.

El diagnóstico sobre la base existente ejecutó dos logins normales y 35 intercambios: 18 respuestas administrativas 403, cuatro consultas documentales 500/STORAGE_PROCESSING_SCOPE_MISSING y once 401 sin sesión. Las filas seleccionadas permanecieron iguales. No se aplicaron catálogo, concesiones ni DDL compartidos.

Ese diagnóstico es anterior a la instalación SQL. Después de los dos COMMIT, la [comprobación de emisión y lectura](Evidencias/E2E/Diagnostico-Existente/scrum509-post-sql-login-01eb71dd-55f6-4f7d-98ee-c51710cc5329/resultado.json) ejecutó otros 25 intercambios con dos logins normales: 141 recibió CONSULTAR/CONFIGURAR/OPERAR y 136 ninguna capacidad nueva. Las lecturas administrativas de 141 devolvieron 500/STORAGE_PROCESSING_SCOPE_MISSING y las de 136, 403; no se presentan los 500 como éxito de negocio. Las filas de procesamiento no cambiaron y el host propio quedó detenido. Se conserva un intento anterior fallido antes de enviar HTTP por acceso al registro de eventos de Windows; tampoco alteró las filas comparadas.

Entrega development verificada con siete fuentes/binarios: [checkpoint actual](Evidencias/EntregaLocal/development-af303a49-92ef-4067-8797-252bde8e5204.json). No es la entrega final ni el manifiesto de siete commits fusionados. Las tres pruebas de protección del inyector son adicionales a las 439 .NET; no se suman como si pertenecieran al mismo ejecutor.

La regresión completa se repitió el 2026-12-16: 439 aprobadas, cero fallos/omisiones, 3 m 12 s; los hashes actuales identifican el checkout ejecutado. Se preservó la [ejecución anterior de 439](Evidencias/Regresion/Historica-439-20261215/preservacion.json) antes de actualizar el TRX. Un [intento de compilación previo](Evidencias/Regresion/intento-compilacion-historico.json) no ejecutó pruebas por una copia histórica guardada accidentalmente como .cs; se corrigió a .cs.txt. El contenido normalizado de la prueba original no cambió.

La [comprobaci?n adicional con scope propio](Evidencias/E2E/Diagnostico-Existente/scrum509-scope-readonly-2026b097-d82b-4f86-abf4-808dc11c2943/resultado.json) complet? 14 intercambios, sin escrituras de procesamiento: login real de 141 y GET policy/GET intents respondieron 200; la sesi?n 136 recibi? 403 en las cuatro lecturas administrativas. GET intent devolvi? 404 esperado en el scope vac?o y GET operation devolvi? 500/STORAGE_PROCESSING_DATABASE_FAILED, pendiente de su prerrequisito estructural. BaseScopes/DA se configur? solo en el entorno del host propio, ya detenido; no se modificaron appsettings ni la API de Visual Studio. No se leyeron documentos en esta comprobaci?n y no constituye E2E-A completo ni E2E-D de negocio.

E2E-A aprobado: [6 escenarios, 98 intercambios y 10 logins normales](Evidencias/E2E/A/scrum509-e2ea-a3698b57483d4b7c/README.md), con asignación/revocación API y consumo en la misma fuente docuarchi. Las tres capacidades individuales y combinadas, denegación con nuevo JWT, vigencia del JWT anterior y conflicto de reversión quedaron probados. Limpieza y 17 eventos RBAC/8 de política comprobados; E2E-D sigue pendiente y no se acredita por este resultado.

## Lecturas verificadas el 2026-12-17

Se ejecutaron dos recorridos de solo lectura con las cuentas existentes 141/136/140: CORRESPO 10077/10078/10079 y PROTOCOLO 5006/5007/5009. Total: 54 intercambios, seis logins normales, doce GET anónimos 401, treinta GET autorizados 200 y seis GET denegados 404. En PROTOCOLO, IdUsuarioDa 3 (actor 140) carece de relación de lectura; IdUsuarioDa 4/8 (141/136) tienen permiso de usuario. La consulta SQL independiente predijo cada resultado. Esto completa 6.11 para lectura de estado e invisibilidad, con y sin capacidades administrativas. Todos los documentos autorizados devolvieron excluded y las búsquedas total=0: no acredita extracción ni texto indexado.

[Resultados, entradas/salidas, SQL y hashes](Evidencias/E2E/lecturas-existentes-20261217.json). Las filas comparadas y los metadatos documentales no cambiaron; ambos hosts propios se detuvieron. Swagger real verificó once operaciones y nueve permisos. Se mantiene pendiente el plan de escrituras, política/pausa y comandos durables de E2E-D; no hay ampliación funcional de backfill.

## Verificación de la tabla creada por el usuario

[Siete comprobaciones de esquema y catorce HTTP reales](Evidencias/tabla453-verificada-20261217.json): estructura operativa compatible, TABLE_COMMENT vacío documentado, cero operaciones existentes; GET operation con 141 devuelve 404/STORAGE_PROCESSING_OPERATION_NOT_FOUND y con 136 conserva 403. Dos logins normales; sin escrituras de procesamiento ni DDL del agente, filas comparadas iguales y host detenido. Se conserva la primera comparación estricta del comentario como antecedente. El [plan PROTOCOLO](Pruebas/Plan-E2ED-PROTOCOLO.md) está propuesto para la fase durable; no ejecutado ni aprobado por esta comprobación.

## E2E-D ejecutado — 2026-12-17

[Resultado real de PROTOCOLO](Evidencias/E2E/D/scrum509-e2ed-751992b03c8c47d08336f555411d89f5/README.md): siete escenarios/106 HTTP/tres logins normales. Backfill/replay/reinicio/checkpoint/resume y timeout nativo/retry completados; jobs 230/130 conservados, intentos 1→2, mismo snapshot de configuración. Texto 5009 ready y búsqueda positiva con 141/136; 140 recibe 404 por ACL. Backfill completed con uno procesado y tres fallos de formato ya identificados en los conjuntos .00000; no se afirma extracción de los cuatro documentos ni se amplía el contrato. Política propia restaurada a inherit/sin pausa/revisión 5; cinco eventos auditados, huellas de filas previas y originales iguales, host detenido y derivados conservados. Los dos intentos previos de preflight se conservan separados, con cero HTTP y ninguna escritura.

Los E2E-R/A/D ya tienen ejecución; aprobación OpenSpec, publicación, integración y full_reconstruct final permanecen pendientes.

## Reconstrucción de integración posterior a merges — 2026-12-17

[Reporte nativo y smoke Release](Evidencias/Integracion/Reconstruccion-20261217/README.md): siete SHA inmutables, restore --locked-mode y build Release aprobados; Services/API fusionados y cuatro dependencias intactas. Smoke adicional de catorce HTTP/dos logins normales: Swagger once operaciones/nueve permisos, lecturas/denegaciones controladas, filas comparadas iguales y host detenido. Se conserva el primer intento con falta de configuración JWT privada en el clon; el intento aprobado suministró la configuración existente únicamente al entorno del host. No se ejecutó CI ni se suman estos catorce intercambios a los 106 del E2E-D.
