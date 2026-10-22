# SCRUM-426 — discovery y plan de diagnóstico de creación

Fecha: 2026-10-21. Jira: [SCRUM-426](https://contasoftcompany.atlassian.net/browse/SCRUM-426). PR coordinadora: [#718](https://github.com/miguelurueta/DocuArchiCore/pull/718).

Estado: plan revisado por el usuario y continuación autorizada. Implementación local validada con 137 casos .NET distintos, integración MySQL 5.7/8.0, HTTP Production sin Console, consumidor React y E2E real con 84 solicitudes. Publicación/integración se completan mediante sus gates específicos. Los apartados de revisión inicial documentan la situación previa; no son el estado final. No se declara resuelto el incidente original de IIS.

## Contexto y código base

La [exploración original](../../../../Architecture/Expediente/Exploracion/DIAGNOSTICO-EXPEDIENTE-CREATE-FAILED.md) describe `EXPEDIENTE_CREATE_FAILED` y las limitaciones de correlación en IIS. El nuevo objetivo es observabilidad compatible del POST existente, no una atribución causal del incidente.

Snapshots inspeccionados mediante HEAD y diff local:

| Repo | HEAD | Estado |
|---|---|---|
| DocuArchiCore | b130e679b34846d0fc5029750cc279aeb10784af | artefactos iniciales de SCRUM-426; refinamiento local posterior |
| MiApp.Repository | 04286b33f26f200c4bc24457483e17a1a141e834 | base main anterior a los cambios locales adelantados |
| MiApp.Services | 25097a8fdcb182d774304420d61d977d3178c1e5 | base main anterior a los cambios locales adelantados |
| DocuArchi.Api | 5562b04e55d19645d8d3e8415682023a2201c6ca | base main anterior a los cambios locales adelantados; configuración .user ajena preservada |

## Hallazgos del código base

| Punto | Comportamiento inspeccionado | Decisión propuesta |
|---|---|---|
| `ExpedienteWriteRepository.OneAsync` | Convierte Success=false en EXPEDIENTE_LOOKUP_FAILED y pierde ErrorMessage/cause disponible. | Conservar causa interna y aportar lookup/resolve-lookup. |
| `CreateAsync` | Agrupa el fallo de resultado en códigos internos y omite detalles secundarios de rollback/compensación. Apertura/begin ocurren fuera del catch transaccional. | Contexto explícito de operación y causas secundarias separadas. |
| `DapperCrudEngine` | Insert/Update V2 ya conservan `QueryResult.Cause`, que es interno; las lecturas GetAll no lo asignan. | Reutilizar la propiedad en las dos lecturas necesarias, sin cambiar su contrato público. |
| Retención | `EnsureSuccess(bool)` descarta el resultado que causó el error. | Preservación puntual de la causa sin modificar reglas/códigos de retención. |
| `CrearExpedienteUseCase` | Loguea excepción y devuelve fallo genérico sin Metadata; catch global de UnauthorizedAccessException puede clasificar filesystem como scope. | Log seguro, respuesta diagnóstica aditiva y distinguir autorización real de XML. |
| Catálogo/fábrica | ErrorCatalog/ErrorDescriptor/ErrorResponseFactory ya existen; mensaje público es código estable. | Extenderlos opcionalmente, sin duplicar catálogo ni cambiar message. |
| `AppMeta` | Ya dispone de `Dictionary<string,object?>? Metadata`. | Sin cambio DTO ni esquema. |
| Controlador | Ruta POST canónica, Authorize, delegación a caso de uso; resuelve status por message. | Mantener resolución, actualizar OpenAPI y probar la respuesta serializada. |

La corrección SQL de subserie pertenece a SCRUM-427 y ya está separada. SCRUM-426 no modifica nombres de columnas, reglas de retención, relaciones de clasificación, endpoint de edición ni API de almacenamiento.

## Compatibilidad frontend: lectura estática

Referencia externa de solo lectura: `D:/imagenesda/React/DocuArchiCore.react/src`.

- `modules/gestionExpedientes/services/gestionExpedientes.service.ts`: POST y normalización de fallos; errores HTTP se convierten a error funcional/autorización según status y success.
- `modules/gestionExpedientes/utils/gestionExpedientesError.ts`: conserva código/requestId y prepara mensaje funcional.
- `shared/api/appResponseError.ts`: prioriza `errors[].UserMessage`; obtiene RequestId desde meta y no utiliza Metadata como mensaje visible.

Esto sustenta una extensión aditiva; no acredita recorrido visual ejecutado ni compatibilidad universal de otros consumidores. Se requiere prueba con una respuesta aditiva real. No se modificó React. La regla frontend previa de nombre obligatorio de 120 caracteres difiere de la política backend de 70/autogeneración; es una discrepancia independiente, fuera de este FIX.

## Arquitectura inicial

Aplican ERR-01..08 a una API existente. Se conservarán interfaces, DI modular, DapperCrudEngine y QueryOptions; no hacen falta nuevas tablas, DTOs, endpoints ni registros de servicios. La ruta canónica de los archivos está definida en el [refinamiento](../../../../../openspec/changes/archive/2026-10-22-scrum-426-expediente-corregir-control-error/refinement.md).

La alternativa de copiar directamente la sanitización regex de almacenamiento se descarta por no garantizar la eliminación de datos documentales arbitrarios. Se propone una proyección de vocabulario controlado, conservando clasificación estructurada del proveedor y causas originales solo en memoria. Debe verificarse también lo que recibe ILogger: mantener la causa no autoriza registrar sus secretos.

La revisión debe resolver expresamente contexto de apertura/begin, limpieza temporal XML, fallos de Dispose y outcome incierto de commit; no basta probar únicamente un fallo de inserción.

## Plan de pruebas reutilizable

Inventario ejecutado y conservado en [e2e-inventory.json](evidencias/scrum426/e2e-inventory.json): 483 hallazgos, 21 runners live. Seleccionados SCRUM-401 creación, SCRUM-402 edición como regresión y SCRUM-427 ciclo completo.

| Nivel | Infraestructura encontrada | Qué debe demostrar |
|---|---|---|
| Regresión focal | `CrearExpedienteTests`, tests existentes de edición/retención/catálogos | Conservación de comportamiento y cleanup. |
| HTTP Production | Patrón Kestrel de `CloseRadicationHttpTests`, ILogger capturable, sin consola | JSON/status reales, causa conocida/desconocida, UserMessage, correlación, sanitización. Persistencia con dobles se etiqueta. |
| MySQL real aislado | `ExpedienteCycleContextMySqlIntegrationTests`, Testcontainers/MySQL 5.7 y fábricas existentes | Fallos reales de proveedor, propagación y rollback verificable, sin tocar producción. |
| Live API y SQL | Runners SCRUM-401/SCRUM-427 | Regresión con fixtures autorizados; inventario no equivale a ejecución. |
| Consumidor | Normalizador React existente | Metadata no altera notificación ni rechaza contrato; recorrido visual pendiente hasta ejecutarlo. |

La reproducción del IIS histórico requiere entorno/contexto/despliegue propios. No se sustituye con IDs históricos ni se afirma corregida con la sola existencia de Metadata.

## Reconstrucción del workspace

Comando iniciado: `npm.cmd --prefix Tools/jira-open run opsxj:workspace:reconstruct -- -NonInteractive -SyncMode none`.

Resultado: **WARN, workspace FULL, 0 errores**, duración 391038 ms. Build PASS (exit 0, 38790 ms), API/Swagger PASS (exit 0, 107102 ms). Bootstrap realizó restore con exit 0; el paso restore separado del wrapper figura SKIPPED y no debe confundirse con una omisión de bootstrap. Evidencia sanitizada: [workspace-reconstruction.json](evidencias/scrum426/workspace-reconstruction.json).

Higiene, bootstrap, guard y doctor terminaron WARN. Los tres warnings generales son higiene, guard advisory y doctor; no son resultados de tests del ticket. Los repos sucios se preservaron sin pull/checkout. El warning de SDK no encontrado contradice `dotnet --list-sdks`, que enumera 10.0.101 y 10.0.302; `global.json` fija 10.0.302. No se modificó el tooling en este ticket para resolver esa discrepancia.

El árbol reconstruido incluye los cambios adelantados; cualquier resultado de build/Swagger debe atribuirse a ese árbol, no a una línea base limpia ni a una implementación aprobada. No se copiarán secretos de configuración a la evidencia versionada.

## Siguiente gate

El usuario revisó el diseño y el plan canónico de 56 tareas y autorizó continuar. Se alineó `sync.md`/`orchestration-state.json` mediante las funciones nativas `Resolve-DependencyResolution`, `New-OrchestrationStateFromPlan` y `Update-SyncFromOrchestrationState`, conservando flowRunId e identidad. Los SHA de base fueron consultados en GitHub; no representan PRs satélite publicados. Grafo: Repository → Services → API → Core; coordinador #718.

| Archivo revisado | Decisión | Revisión inicial del diff |
|---|---|---|
| DapperCrudEngine.cs | D-02 | Cause en ambas lecturas es puntual; requiere prueba MySQL real. |
| ExpedienteWriteException.cs | D-02/D-03/D-04 | Contexto interno aceptado; corregir etapa desconocida y conservar fallos de disposición. Clasificación MySQL en Repository. |
| ExpedienteWriteRepository.cs | D-03 | SQL/filtros/orden preservados; corregir rethrow y Dispose silencioso. |
| InstrumentoArchivisticoRetencionRepository.cs | D-02 | Causa anidada aceptada; probar contrato compartido de retención. |
| CrearExpedienteDiagnostic.cs | D-04 | Vocabulario controlado aceptado; retirar dependencia MySQL directa de Services y no fabricar transaction para contexto desconocido. |
| CrearExpedienteErrors.cs | D-01 | Contexto opcional y Metadata solo Infrastructure; pendiente comparación serializada con contrato previo. |
| CrearExpedienteUseCase.cs | D-05/D-06 | Scope 403/XML 500 aceptado; observar limpieza de recursos sin Exception cruda en logger. |
| GestionExpedientesCreateModelController.cs | D-07 | Ruta/status mapping preservados; verificar descripción en Swagger real. |

Las correcciones indicadas permanecen en sus tareas y no constituyen aprobación final. No se cambia SQL, DDL, reglas funcionales, interfaces de servicio/repositorio ni registros DI. Las clases de contexto/proyección son valores puros, sin interfaz ni sistema global de logging nuevo. La revisión final y `apiErrorReview` requieren pruebas ejecutadas y hashes del código final.

## Resultado de implementación y validación

Se conserva la causa disponible en las dos lecturas Dapper, lookup y retención. Cada operación transaccional conserva su contexto; rollback, compensación y Dispose no sustituyen la causa principal. Services proyecta códigos/tipos disponibles a vocabulario seguro antes de truncar. HTTP y logger comparten la misma proyección y RequestId; el logger no recibe Exception. La fábrica conserva códigos/UserMessage/message y añade Metadata exclusivamente para infraestructura. OpenAPI describe el POST existente.

El consumidor compartido de retención se ajustó de forma indispensable para no registrar la nueva cadena preservada: su respuesta serializada sigue idéntica. No hay cambio SQL/DDL, reglas de negocio, DI, endpoint de edición ni React. Acceso XML denegado pasa explícitamente a infraestructura 500; scope conserva 403. Commit fallido exige verificar estado; Dispose posterior a commit informa escritura confirmada y liberación fallida.

| Evidencia | Resultado / límite |
|---|---|
| [Pruebas .NET](evidencias/scrum426/executed-tests.json) | 137 casos distintos con último resultado passed; histórico de 12 fallos del helper y un fallo de regla documental conservado. |
| [HTTP conocido](evidencias/scrum426/http-known.json), [cleanup](evidencias/scrum426/http-cleanup.json) | MVC/Kestrel Production, sin Console, persistencia doblada explícita; correlación segura. |
| [MySQL 5.7](evidencias/scrum426/mysql57-lookup.json) | Proveedor/engine/repositorio/HTTP reales en fixture Docker aislado; rollback verificado por SQL en escenarios de escritura. |
| [Compatibilidad React](evidencias/scrum426/frontend-compatibility.json) | Cuatro respuestas procesadas por funciones reales existentes, con hashes; sin navegador ni edición React. |
| [Ciclo real](evidencias/scrum426/live-lifecycle.json) | LUZ.AGUILERA, registros 639–647, 84 requests y 11 escenarios passed; consulta SQL, auditoría y XML. Runner SCRUM-427 reutilizado. |

Los registros QA se conservaron para revisión. La causa histórica remota de IIS no se reprodujo. La prueba dual de fallo XML/limpieza usa una frontera privada; PATH_INVALID se verifica como código serializado, sin afirmar reproducción física de una ruta inválida. El E2E ejecutó el código funcional final de creación antes del último ajuste exclusivamente de logging compartido de retención; este último tiene regresión específica posterior.


## Validación final previa a publicación

Build de solución PASS, 0 errores y 298 advertencias; API/Swagger PASS sobre los bytes finales, proceso de validación detenido. [final-validation.json](evidencias/scrum426/final-validation.json) registra comandos, SHA256 de los nueve archivos y commits satélite. Doctor retorna exit 0 con WARN internos preexistentes; no se interpreta como prueba funcional. Revisión ERR-01..08 en `architecture-review.json`; publicación, CI y merge se reportan después de ejecutarse.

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

## Integración y unidad de validación final

Repository #209, Services #320 y API #247 fueron integrados con CI aprobado y revalidación por dependencia. Los PRs y SHA remotos verificados se conservan en `evidencias/scrum426/immutable-integration.json`.

Core #718 utiliza ahora un manifiesto propio SCRUM-426 con siete fuentes remotas verificadas; la selección anterior heredaba fix-scrum-391 y no acreditaba este cambio. No se modificó el workflow ni se omitió el gate. La validación CI de esta nueva unidad queda pendiente hasta su ejecución.

El E2E permitió alinear el ejemplo Swagger con `idExpediente`, `codigoUnico`, `codigoCorto` y `consecutivo`. El commit API 52428f1 solo cambia ese ejemplo, sin lógica ni contrato. Build aislado con restore locked y Swagger generado verifican que ejemplo/schema coinciden; evidencia `openapi-final.json`. La captura `openapi.json` anterior acredita presencia de descripción/status antes de este ajuste documental; no se usa como comprobación del casing final.

La orquestación se aisló en checkouts limpios para conservar los documentos que se editan en paralelo y la configuración .user en el workspace principal. Las credenciales existentes se usaron solo en memoria. Las ventanas públicas de los satélites terminaron con los cuatro repositorios en PRIVATE; Core abrirá una ventana separada únicamente para su CI final.

## Integración verificada — 2026-10-22

Repository #209, Services #320, API #247 y Core #718 están mergeados con CI aprobado. Core: merge 7c7e5e7aed98ea6dcb5bd10768deaf0008642730; workflow 39768297624, conclusión success. Evidencia: evidencias/scrum426/ci-final.json.

Validación: 137 casos .NET y E2E real de diagnóstico con siete escenarios, sin omisiones. El E2E usa API completa, JWT, MySQL y XML reales en entorno aislado; no constituye una prueba de navegador ni confirma la resolución del incidente histórico de IIS. Los registros empresariales originales permanecieron sin cambios.

La publicación e integración están completas. El archivo y el cierre de Jira se verifican por el flujo nativo después de aprobar el PR de archivo; este informe no anticipa su resultado.
