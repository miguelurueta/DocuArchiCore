# Pruebas y comprobaciones — SCRUM-500

Estado vigente: E2E reales de la matriz acordada completas, tareas 6.14/6.15 cerradas. Ver [38](38-Cobertura-E2E-Real-Acordada.md) para ejecución/verificación por caso, vigencia de fuentes y límites; [37](37-Caso-Real-Workflow-Cambio-Serie-15398.md) acredita el cambio entre series/subseries y [36](36-Preparacion-E2E-Radicacion-Sin-Permiso-Carolina.md) el negativo RA. Las cifras y pendientes de las secciones siguientes conservan su contexto histórico. La integración de commits y publicación siguen pendientes.


Resultado posterior a la revisión ERR: [277](Evidencias/277-resultados-http/) pasa 345/345 pruebas del módulo y [276](Evidencias/276-resultados-http/) pasa 97/97 de compatibilidad, sin omitidas. [275](Evidencias/275-resultados-http/) pasa 25 casos focales incluidos en la suite completa. Se conservaron 271 y 273 fallidos para la pérdida de causa JSON y la primera corrección insuficiente. La solución final y los seis casos nuevos respecto de 339 se explican en [32](32-Revision-ERR-Y-Causa-JSON.md). Fuentes actuales en 278; no se ejecutó una nueva E2E real ni se modificaron datos del usuario.

Actualización al cierre documental: [18](18-Caso-Real-Workflow-19263-Con-Expediente.md) acredita el cambio WF; [19](19-Caso-Real-Workflow-Misma-Tipologia-19263.md) y [20](20-Caso-Real-Radicacion-Misma-Tipologia-16281.md), las mismas asignaciones; [21](21-Caso-Real-Workflow-Sin-Permiso-19263.md), [22](22-Caso-Real-Documento-Inexistente-Contabil.md), [23](23-Caso-Real-Retirada-Prohibida-16281.md) y [24](24-E2E-Estados-Temporales-Cierre-Y-Firma-19263.md), los rechazos reales observados. Los estados temporales se restauraron y se comprobaron independientemente en 247. No se ha probado una firma criptográfica real ni la retirada real permitida, y el positivo WF no cubrió cambio entre series. Las matrices 6.14/6.15 siguen abiertas.

[25](25-Ventanas-Fallo-Reinicio-Y-Concurrencia.md) y [252](Evidencias/252-checkpoint-aceptacion-ventanas-protocolo.json) registran 69 pruebas automatizadas correctas con MySQL/archivos desechables, incluida la prueba de reinicio de 13 ventanas y dos casos nuevos de concurrencia física. Es una suite focalizada con solapamiento con las anteriores, no 69 pruebas únicas adicionales ni E2E reales. Las secciones siguientes conservan la evolución histórica; sus límites se interpretan en la fecha de cada ejecución.

Segundo caso positivo real: Contabil/19263, inventario 26393, expediente 575. HTTP 200, Factura 44 a Cuenta De Cobro 45 y clasificación 49/5/sin subserie según regla 371. Índice 7986 y solo Tipologia_Documental del nodo 26393 actualizados; XML de 700 documentos, otros 699 preservados. Auditorías 12710/57369, log correlacionado y host temporal detenido. [Caso y resultados](16-Caso-Real-RA-19263-Con-Expediente.md), evidencias 162/165..169. No se extiende el PASS a los casos pendientes.

## Caso real supervisado de Radicación — resultado vigente

El usuario seleccionó Contabil/16281 e indicó cambiar de Certificacion Bancaria a Factura; luego confirmó la activación del permiso. La API completa, con login y base reales en modo Production, ejecutó **un único PATCH**: HTTP **200 OK**, CambioAplicado=true, tipología **46 → 44** en documento e inventario 23411. [157](Evidencias/157-e2e-real-ra-16281-resultado.json) conserva petición/respuesta y SQL antes/después; [158](Evidencias/158-e2e-real-ra-16281-verificacion-independiente.json) acredita auditorías **12709 / 57366**, mismo IdOperacion, RequestId correlacionado, 12 campos documentales conservados y 20 fuentes de almacenamiento intactas. No se creó expediente/índice/XML. La API temporal se detuvo sin revertir Factura, según [159](Evidencias/159-host-real-detenido-tras-verificacion.json).

Resultado técnico de este caso real: **PASS**. Solo acredita ese caso; los recorridos posteriores tienen sus evidencias propias enlazadas al inicio y 6.14/6.15 conservan casos pendientes. Detalle y límites en [15](15-Caso-Real-RA-16281.md).

## Ejecución automatizada: HTTP y SQL/XML / alcance rectificado por 140

Preparación automatizada histórica: [150](Evidencias/150-resultados-http/) pasa **337/337** sobre las fuentes corregidas tras inspeccionar Contabil/16281. [15](15-Caso-Real-RA-16281.md) detalla compatibilidad con NOMBREAREA ausente y catálogo operativo. En 151 el caso real esperaba el permiso; después se ejecutó y comprobó según 154..159. La cantidad coincide con 133, pero la composición y los hashes son nuevos; no se reutiliza su PASS. Fuentes productivas comprobadas en [151](Evidencias/151-checkpoint-preflight-caso-real-ra.json), sin cambios posteriores para ejecutar el caso real.

[133](Evidencias/133-resultados-http/) pasa **337/337**, cero fallos y cero omitidas; incluye 42 contratos HTTP Production y dos integraciones Kestrel con DI/coordinación/repositorios productivos y datos desechables. Son 24 hechos de integración MySQL aislados contando los componentes anteriores. [134](Evidencias/134-resultados-http/) comprueba el runner de integración con fixtures con **2/2**; [135](Evidencias/135-resultados-http/) pasa **97/97** de compatibilidad GET V1/V2, contratos, mapping y composición de almacenamiento. Los hashes de las 60 fuentes y las 20 fuentes de almacenamiento intactas se registran en [136](Evidencias/136-checkpoint-http-e2e.json).

El caso RA provoca en su fixture un fallo MySQL 1054 real y comprueba su propagación por el resultado fallido de Dapper, Repository, Service y HTTP. Stage/Operation/TechnicalCode y RequestId sobreviven sin publicar el SQL ni la columna. Además comprueba retirada sin expediente y repetición no-op. WF cambia a otra serie, rechaza acceso/tarea ajenos y restaura tras impedir el segundo reemplazo XML. Detalles, comandos, escenarios y límites en [13](13-Integracion-HTTP-Y-E2E.md).

Las secciones siguientes conservan las ejecuciones históricas. E2E reales WF/RA permanecen pendientes: los nombres históricos E2E de tests/logs no acreditan supervisión ni ejecución sobre datos reales. La revisión final ERR/LEG/DOC y las ventanas restantes de recuperación no se declaran aprobadas por este resultado. Ver [14](14-E2E-Real-Supervisado.md).

## Registro durable: ejecución histórica 103 / checkpoint 104

**264/264 correctas**, sin fallos ni omisiones. Incluye 21 casos de `TipologiasDocumentalesActualizacionDurableTests`: respaldo/temporal exactos, XML original conservado, protección de acceso y denegación explícita, corrupción y tercer hash, identidad/PK/rutas/JSON inválidos, publicación parcial, pending y cancelación, exclusión entre procesos y liberación de handles parciales. Un escritor hijo se termina sin Dispose; después se inicia otro proceso que relee el pendiente y verifica su material. Las referencias de auditoría son sintéticas y no acreditan commit SQL.

El resto mantiene las 19 integraciones MySQL previas en contenedores desechables. No se usan bases, credenciales ni XML de negocio. La prueba física no certifica pérdida de energía, filesystem de red ni cambios de escritores externos. Reemplazos, recuperación SQL/XML e integración HTTP final conservan sus tareas pendientes. Fuentes/resultados por SHA256 en [104](Evidencias/104-checkpoint-preparacion-durable.json); comando y TRX de [103](Evidencias/103-resultados-fundamentos/). Se conservan los fallos de 96/97 y la ejecución satisfactoria 98; el detalle de cambios está en [10](10-Avance-Implementacion.md).


Estado histórico: checkpoint [94](Evidencias/94-checkpoint-autorizacion-wf-ra.json), con 243 pruebas correctas sin fallos ni omisiones; incluye 19 integraciones MySQL aisladas y 45 unidades nuevas de autorización. Los pendientes descritos en ese momento se contrastan con el estado vigente 136.

## Ejecución vigente de componentes

La batería usa el proyecto habitual de pruebas con referencias reales a los satélites. Incluye contrato JSON, permisos, planificación, XML en memoria y lectores SQL. Docker Desktop se inició para ejecutar fixtures desechables MySQL 8.0.36; no se escribieron bases de negocio. La ejecución 53 detectó un error de sintaxis en la consulta nueva de metadatos; se corrigió solo ese lector y se verificó en 56. Se conservan resultados anteriores como historial.

[10-Avance-Implementacion.md](10-Avance-Implementacion.md) distingue componentes implementados y aceptación pendiente. Las fuentes de almacenamiento cotejadas con 24 permanecen intactas. Las anotaciones de descubrimiento/refinamiento siguientes describen su momento histórico y no reemplazan este estado vigente.

| Comando o comprobación | Resultado | Evidencia y límite |
|---|---|---|
| openspec.cmd status --change scrum-500-prompt-04-api-workflow-radicaci-n-y-comp --json | Artefactos presentes; schema spec-driven | Esqueleto inicial con 38 tareas sin completar; presencia no equivale a diseño funcional final. |
| openspec.cmd instructions apply --change scrum-500-prompt-04-api-workflow-radicaci-n-y-comp --json | ready | Autoriza recorrer las tareas, no certifica comportamiento. |
| npm.cmd --prefix Tools/e2e-agent run e2e:inventory -- --scope tipologias-documentales --format json | Exit 0; 50 referencias, 5 live_e2e, 45 documentation | [Inventario local](Evidencias/02-inventario-e2e.json). No autentica ni llama una API. |
| Inspección de fuentes y commits locales | Completada para los archivos inventariados | [Fuentes con SHA256](Evidencias/01-fuentes-previas.json); no son evidencia de ejecución runtime. |
| openspec.cmd validate scrum-500-prompt-04-api-workflow-radicaci-n-y-comp --strict | Exit 0 | Requisitos de descubrimiento válidos; no certifica implementación. |
| git diff --check, enlaces locales y sentencias del SQL | Correctos | [Validación de descubrimiento](Evidencias/03-validacion-descubrimiento.json); script SQL no ejecutado contra una base. |
| dotnet restore DocuArchiCore.sln fuera del sandbox | Exit 0 | Dependencias restauradas con advertencias existentes. No acredita una prueba funcional. |
| Primera reconstrucción del workspace | Exit 1 | [Resumen sanitizado](Evidencias/04-reconstruccion-inicial.json): acceso denegado en compilación y local_delivery_pending en validación API. Se reejecuta fuera del sandbox; conservar su resultado por separado. |

Decisión de reutilización: revisar/extender los runners `scrum303TipologiasDocumentales.live.e2e.test.js`, `scrum393TipologiasObligatorias.live.e2e.test.js` y `tipologiasContextoResolver.live.e2e.test.js` para regresión del catálogo y contexto, aprovechando los mecanismos del agente existente. Los runners encontrados cubren lectura; no prueban la futura escritura. Preparar los escenarios nuevos de permisos, persistencia, XML y fallos dentro de Tools/e2e-agent con fixtures aislados cuando el contrato esté cerrado.

La segunda reconstrucción terminó fuera del sandbox: Build=PASS, Bootstrap=WARN y ApiValidation=FAIL por local_delivery_pending; resultado global FAIL. Consultar [06-reconstruccion-fuera-sandbox.json](Evidencias/06-reconstruccion-fuera-sandbox.json). El build verifica la base previa a implementación; no cubre el endpoint nuevo. No se repite la reconstrucción durante el refinamiento para sustituir la aprobación del diseño.

Para ejecución futura se requieren metadatos/DDL verificados, host y cuentas expresamente autorizados, fixtures propios, lectura posterior independiente y restauración de datos de prueba. No ejecutar E2E autenticadas ni carga solo porque existe config.local.json. La autorización de publicar prompts en Jira no constituye autorización para mutar documentos reales.

## Preparación del SQL de permisos

El usuario ejecutará el SQL preparado en [Sql/01-agregar-permisos-tipologia-mysql51.sql](Sql/01-agregar-permisos-tipologia-mysql51.sql), siguiendo [Sql/README.md](Sql/README.md). A petición suya se redujo a tres ALTER TABLE directos, revisados estáticamente por tabla, columna y definición; evidencia vigente en [07-revision-estatica-sql-permisos.json](Evidencias/07-revision-estatica-sql-permisos.json).

El agente no ejecutó el script en MySQL. La revisión estática no valida el esquema desplegado ni sustituye una ejecución real. Cada ALTER se ejecuta una sola vez; si la columna ya existe se omite esa sentencia. La versión simple sustituye las guardas y sentencias preparadas del borrador anterior.

El usuario informó posteriormente que aplicó el cambio en la base. Se conserva ese registro histórico en [08-aplicacion-permisos-reportada.json](Evidencias/08-aplicacion-permisos-reportada.json). La lectura posterior de [14-esquema-politica-firmas-expediente.json](Evidencias/14-esquema-politica-firmas-expediente.json) verificó independientemente las tres columnas int(11), NOT NULL, DEFAULT 0. No se repite la migración. Estas comprobaciones no acreditan emisión de claims, autorización HTTP o persistencia documental.

La revisión del ID público frente a la regla conserva fuentes y hashes en [09-traza-identidad-regla.json](Evidencias/09-traza-identidad-regla.json). Es una traza de código; no una consulta de cardinalidad sobre la base.

## Consultas reales de reglas y catálogo

El usuario autorizó al agente a usar las credenciales del repositorio para ejecutar las consultas por él. La configuración se encontró en appsettings.Development.json del coordinador; no se imprimieron ni copiaron credenciales a las evidencias. Se reutilizó Tools/e2e-agent/src/mysqlQuery.ps1 con MySql.Data 6.9.12 y alias DA. No hubo escrituras de datos ni esquema, login HTTP ni ejecución del legado.

| Comando ejecutado | Resultado observado | Evidencia |
|---|---|---|
| powershell.exe -NoProfile -ExecutionPolicy Bypass -File .tmp/scrum500-reglas-readonly.ps1 | Cuatro consultas completadas: dos DDL, recuento de 195 reglas con subserie sin referencias de tipo distintas, cero combinaciones repetidas por trámite/dirección/ID | [11-reglas-tipologia-readonly.json](Evidencias/11-reglas-tipologia-readonly.json) |
| powershell.exe -NoProfile -ExecutionPolicy Bypass -File .tmp/scrum500-reglas-readonly.ps1 -CatalogIdentityOnly | Consulta complementaria sin IDs de catálogo repetidos | [12-identidad-catalogo-readonly.json](Evidencias/12-identidad-catalogo-readonly.json) |
| powershell.exe -NoProfile -ExecutionPolicy Bypass -File .tmp/scrum500-reglas-readonly.ps1 -CatalogIntegrityOnly | 277 reglas; cero sin ID/catálogo/serie o referencia de subserie; cero diferencias de serie y 63 diferencias de subserie entre regla y catálogo | [13-integridad-reglas-readonly.json](Evidencias/13-integridad-reglas-readonly.json) |

Las diferencias de subserie no se califican automáticamente como errores ni se corrigen: D-03 establece la regla como fuente de la clasificación de destino. El DDL no garantiza unicidad futura por trámite/tipología; la API deberá comprobar cardinalidad y referencias. Estos resultados verifican datos/configuración observados, no la ejecución de la nueva API ni su concurrencia/consistencia SQL/XML.

## Consultas reales de esquema, restricciones y relaciones

Se reutilizó el lector existente Tools/e2e-agent/src/scrum426ReadCatalog.ps1 mediante un adaptador temporal. Cada plan contiene exclusivamente SELECT/SHOW sin mutaciones. La conexión se suministró por entorno desde la configuración local; no se incluyó en argumentos ni evidencias. No se ejecutó HTTP autenticado ni se leyeron contenido de archivos, llaves privadas o datos de personas.

| Comando ejecutado | Resultado observado | Evidencia |
|---|---|---|
| node .tmp/scrum500-metadata-readonly.cjs .tmp/scrum500-schema-plan.json | Metadatos de 16 tablas DA y 6 tablas WF; tres columnas de permiso verificadas | [14-esquema-politica-firmas-expediente.json](Evidencias/14-esquema-politica-firmas-expediente.json) |
| node .tmp/scrum500-metadata-readonly.cjs .tmp/scrum500-politicas-plan.json | Política 18 con 0/31 con 1; 516 expedientes disponibles; auditoría y 40 gabinetes InnoDB | [15-politicas-estados-relaciones-readonly.json](Evidencias/15-politicas-estados-relaciones-readonly.json) |
| node .tmp/scrum500-metadata-readonly.cjs .tmp/scrum500-relaciones-plan.json | 3.209 inventarios sin expediente directo ni por índice; 6.030 índices sin referencias rotas; metadatos de versiones y apoyo Workflow | [16-relaciones-ausencia-expediente-readonly.json](Evidencias/16-relaciones-ausencia-expediente-readonly.json) |
| node .tmp/scrum500-metadata-readonly.cjs .tmp/scrum500-firmas-version-plan.json | 54 certificados ligados a versión, 12 activos/42 históricos, sin referencias rotas; no se observaron versiones activas múltiples | [17-firmas-versiones-readonly.json](Evidencias/17-firmas-versiones-readonly.json) |
| node .tmp/scrum500-metadata-readonly.cjs .tmp/scrum500-indices-plan.json | 10 entradas de índices de auditoría/versiones, 119 de gabinetes y 16 relaciones Workflow | [19-indices-auditoria-gabinetes-readonly.json](Evidencias/19-indices-auditoria-gabinetes-readonly.json) |

Las fuentes C#/VB y sus hashes están en [18-fuentes-acceso-restricciones.json](Evidencias/18-fuentes-acceso-restricciones.json); las matrices y el alcance están en [02-Acceso-Restricciones-Y-Relaciones.md](02-Acceso-Restricciones-Y-Relaciones.md). R.2/R.4/R.5 quedan completas como entregables de refinamiento. P-05 quedó confirmada posteriormente mediante D-14/D-15; estas lecturas no emiten PASS runtime, LEG, DOC completo ni ERR.

## Comprobación de continuidad del flujo

Se ejecutó npm.cmd --silent --prefix Tools/jira-open run opsxj:orchestrate:status -- SCRUM-500 -Output json. Resultado: BLOCKED para avanzar al cierre/publicación, con PR Composition Strategy pendiente, revisión no confirmada, 29 tareas pendientes y local_delivery_pending. Es consistente con el refinamiento en curso; no se forzaron aprobaciones ni se editaron identidades del estado. El reporte menciona una caché de validación de SCRUM-495: no se adopta como evidencia de SCRUM-500.

La revisión de las fuentes de persistencia está en [20-fuentes-persistencia-refinamiento.json](Evidencias/20-fuentes-persistencia-refinamiento.json); design.md recoge las ventanas de fallo SQL/XML pendientes. La compilación previa y los helpers de compensación de almacenamiento no prueban recuperación de una actualización de tipología.

## D-14: presencia obligatoria de inventario y documento

El usuario indicó expresamente que, si falta el inventario o el registro del documento, no puede cambiarse la tipología. Se incorporó a diseño, refinamiento y RQ-06 con escenarios de documento sin inventario, inventario sin documento y desaparición concurrente. La implementación deberá comprobar selección positiva, null y misma asignación, sin altas implícitas, escrituras parciales ni auditoría de éxito. Son escenarios especificados; aún no son pruebas ejecutadas de la nueva API.

La validación 21 pertenece a la versión anterior de estos documentos y se conserva como histórica; su resultado no se reutiliza para certificar esta edición. La validación 22 registró D-14 antes de la confirmación posterior D-15.

## D-15: ausencia de expediente permitida

El usuario confirmó expresamente que no debe bloquearse el cambio por no tener expediente relacionado. Se incorporó a RQ-05/RQ-06 y al diseño: con documento/inventario válidos y demás restricciones cumplidas, actualizar gabinete/inventario con auditoría, sin crear expediente/índice ni escribir XML de expediente. Especificar pruebas para selección positiva, null y misma asignación, y para asociación detectada al revalidar. Una referencia rota o consulta fallida no se interpreta como ausencia legítima. Estos escenarios están especificados; aún no son pruebas ejecutadas de la API.

## Revisión focal del almacenamiento existente

Se ejecutó dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --no-restore -p:BuildProjectReferences=false --filter 'FullyQualifiedName~StoragePhysicalPhaseExecutorTests|FullyQualifiedName~ExpedienteIndiceXmlWriterTests|FullyQualifiedName~ExpedienteIndiceXmlServiceTests|FullyQualifiedName~ExpedienteIndiceXmlBuilderTests' --logger 'trx;LogFileName=scrum500-almacenamiento-expediente.trx' --results-directory .tmp/scrum500-almacenamiento-expediente-tests --verbosity quiet.

Resultado: exit 0, 10 correctas, 0 fallidas, 0 omitidas. Dependencias locales ya compiladas; se compiló el proyecto de pruebas sin reconstruir sus referencias. Hubo advertencias de compilación/paquetes y NU1900 sobre datos de vulnerabilidad; no impidieron la ejecución. No se ejecutó HTTP autenticado ni se mutaron bases/documentos reales. El writer se ejercitó con archivos temporales propios.

La prueba ExecuteAsync_ShouldKeepCompleted_WhenExpedienteIndiceXmlFailsPostCommit confirma el comportamiento tolerante actual; su PASS no es aceptación del contrato nuevo. Alcance, hallazgos y límites en [03-Revision-Almacenamiento-Expediente.md](03-Revision-Almacenamiento-Expediente.md); fuentes en [24-fuentes-revision-almacenamiento.json](Evidencias/24-fuentes-revision-almacenamiento.json) y resultados sanitizados en [25-pruebas-revision-almacenamiento.json](Evidencias/25-pruebas-revision-almacenamiento.json). Los reportes anteriores conservan sus hashes históricos; validar de nuevo los artefactos modificados.

## Soporte de auditoría y recuperación

Se ejecutó node .tmp/scrum500-metadata-readonly.cjs .tmp/scrum500-recuperacion-plan.json: tres SELECT de metadatos, sin mutaciones, con 6 tablas encontradas por los nombres buscados, 39 columnas de auditoría/compensación y 12 entradas de índices. Evidencia [27-soporte-recuperacion-readonly.json](Evidencias/27-soporte-recuperacion-readonly.json). La búsqueda por nombre no certifica ausencia de otros mecanismos con nombres diferentes.

La comparación estática con los escritores identificó columnas incompatibles y campos obligatorios omitidos en la auditoría de compensación; no se ejecutó una escritura para reproducirlo. La capacidad de auditoría transaccional y sus límites y recuperación candidata están en [04-Contrato-Http-Y-Recuperacion-Propuesta.md](04-Contrato-Http-Y-Recuperacion-Propuesta.md). P-06 sigue pendiente; P-04 se definió posteriormente en 06-Contrato-HTTP.md. No se repitieron pruebas del almacenamiento para certificar una propuesta documental nueva.

## Contrato técnico definido conforme a las tareas

El usuario encargó definir el contrato aplicando las normas de tasks.md. Se inspeccionaron AppResponses/AppMeta/AppError, serialización de Program.cs, catálogo/factoría y GET de tipologías, resolutores de contexto y ambos consumidores React. [06-Contrato-HTTP.md](06-Contrato-HTTP.md) fija campos y tipos por contexto, presencia/null, respuesta, catálogo HTTP, diagnóstico ERR-01..08, compatibilidad y oráculos de las pruebas posteriores.

P-04/R.6 quedan completas como entrega de diseño; refinamiento 6/9. Las pruebas de JSON/HTTP serializado, permisos, Production, correlación, GET y persistencia se mantienen pendientes de implementación. La comprobación de ejemplos JSON y validación OpenSpec solo verifica artefactos de diseño. Se conserva D-16: ninguna edición de almacenamiento ni sus opciones globales para normalizar la API nueva.

## Plan de composición y recuperación propia

Se contrastaron ProjectReference de DTOs/Models/Repository/Services/API y se completó PR Composition Strategy: secuencia compatible DTOs -> Models -> Repository -> Services -> API -> integración Core, con repo_build por satélite y full_reconstruct final. Una ejecución posterior de opsxj:orchestrate:status informó pr_composition_strategy=PASS y Next action=Completar tasks.md. Su estado global sigue BLOCKED por trabajo/gates pendientes; no se ejecutó publicación ni se modificó orchestration-state.json.

El motor existente admite inserción transaccional con retorno de PK y consultas bloqueadas. Con esa fuente y los metadatos previos se concretó [07-Recuperacion-Propia-Tipologia.md](07-Recuperacion-Propia-Tipologia.md), sin tabla nueva ni cambios de almacenamiento. Es un candidato de diseño; no se ejecutaron sus pruebas de fallo/reinicio y está pendiente confirmar coexistencia de escritores. El mapa propuesto está en tasks-proposed.md del cambio; no sustituye ni completa tareas de implementación en tasks.md.

## Aplicación del desglose al continuar el flujo

Se incorporó el mapa a tasks.md conservando los nueve checks ya completados y acreditando 1.3 mediante los metadatos reales previos. Lista operativa: 10 completas, 42 pendientes. Dos pendientes conservan el marcador opsxj:post-publish requerido por Assert-TasksCompletedForFlow; no se omiten los gates de implementación/revisión. [tasks-previo-desglose.md](Evidencias/tasks-previo-desglose.md) conserva el estado anterior. No se ejecutó producción, publicación, autenticación ni una migración por esta edición del plan.

La investigación del CLI no identificó un comando de replanificación: un rerun conserva el estado y Resume es de lectura. 3.10 continúa pendiente; no se escribió orchestration-state.json ni se cambió tooling. 3.11 sigue pendiente de confirmar coexistencia de escritores XML. Se mantuvo la pregunta de contexto abierta, sin interpretar «continúa» como respuesta.

## Coordinación 4.52: ejecución vigente 114 / checkpoint 115

288/288 correctas, sin fallos ni omisiones; 21 integraciones MySQL. Incluye 17 casos del coordinador, cinco físicos y dos integraciones nuevas descritas en [115](Evidencias/115-checkpoint-coordinacion-sql-xml.json) y [10](10-Avance-Implementacion.md). RA sin expediente y WF de otra serie recorren autorización/controles/escritor/commit/comprobación reales con datos sintéticos. El fallo físico del segundo XML comprueba rollback, restauración y bloqueos SQL retenidos. La recuperación tras reinicio y HTTP/E2E conservan sus tareas pendientes.

## Recuperación 4.53: ejecución vigente 122 / checkpoint 123

293/293 correctas, sin fallos ni omisiones; 22 hechos de integración MySQL. El nuevo arnés ejecuta once ventanas con procesos distintos y verifica que una transacción viva no se interprete como rollback. Tres unidades comprueban arranque propio, rutas no acreditadas y ausencia de expediente; la sonda normal comprueba aliases vacíos. Datos y credenciales de MySQL son efímeros del fixture; no se usan bases/XML de negocio. Fuentes, comandos, resultados y límites en [123](Evidencias/123-checkpoint-recuperacion-reinicio.json) y [07](07-Recuperacion-Propia-Tipologia.md). HTTP/E2E, registro DI final y aceptación integral conservan sus tareas.
