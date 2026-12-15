## Context

- Jira issue key: SCRUM-509
- Jira summary: Migrar nueve APIs administrativas de StorageProcessing a permisos ADM específicos conservando autorización documental y contratos
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-509

## Context Reference

<!-- code-readability-policy: v1 -->
<!-- documentation-local-policy: v1 -->
<!-- documentation-radiography-policy: v1 -->
- Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md (LEG-01..08)
- Docs/Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md (DOC-01..08): validacion local al cierre, sin tareas nuevas en CI.
- Calidad documental obligatoria radiografia-v1 de esa norma: secuencia propia por API, clases con atributos/operaciones reales, filtros/helpers HTTP y visor con SVG/PNG. Declarar qualityPolicy en cada documentation-local.json y qualityReview en diagram-contract.json; publish bloquea omisiones.
- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

OPSXJ-MANAGED-BEGIN:opsxj-prompt-7227808459f6c5390baaeb0527ae30ce Fuente: Docs/Architecture/ServicioDocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/07-autorizacion-administrativa-rbac-storage.md # 07 — Adaptar la administración de StorageProcessing al RBAC administrativo

<!-- opsxj: {"id":"storage-processing-autorizacion-administrativa-rbac","summary":"Migrar nueve APIs administrativas de StorageProcessing a permisos ADM específicos conservando autorización documental y contratos"} -->

Preparado: 2026-12-15 mediante exploración estática; SCRUM propio pendiente. No acredita implementación, SQL aplicado, pruebas ni despliegue. Los permisos son códigos objetivo propuestos, no registros comprobados en DB.

## ROL ESPERADO

Actúa como arquitecto backend senior .NET y responsable de implementación/validación. Coordina el cambio entre repositorios con regresión, aceptación y E2E verificables; revalida fuentes y discrepancias contra el checkout real antes de editar.

## OBJETIVO

Modificar métodos C# de producción de las nueve APIs administrativas existentes de StorageProcessing para reemplazar su dependencia de `gd.manager.configuracion` por capacidades específicas del RBAC administrativo. Conservar las dos APIs de lectura documental, el procesamiento asíncrono y los contratos HTTP existentes, salvo el cambio de autorización expresamente descrito.

Crear SCRUM/OpenSpec propio mediante `opsxj:orchestrate:new`, con diseño, tareas atómicas, documentación y evidencias. No reabrir/acumular trabajo en SCRUM-453/362/505/508, inventar un ticket ni ejecutar las fases históricas 01–06.

El componente sigue en `DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud`; Administración gestiona permisos, sin trasladar workers/almacenamiento. Excluir React, nuevas rutas, motores/colas adicionales, migración general de permisos y revocación universal de JWT.

## CONTEXTO COMPROBADO Y FUENTES

Rutas del código desde la raíz del coordinador, con repos hermanos como `../MiApp.Services/`:

| Fuente | Qué inspeccionar |
|---|---|
| `../DocuArchi.Api/Controllers/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingController.cs` | Once acciones; `[Authorize]`, rutas y frontera HTTP |
| `../DocuArchi.Api/Controllers/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingHttpBoundaryAttribute.cs` | Traducción de fallos, correlación y serialización observable |
| `../MiApp.Services/Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingAdministrationService.cs` | Nueve llamadas a `AcreditarAdministrador()`, permiso histórico y ámbito confiable |
| `../MiApp.Services/Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingBackfillService.cs` | Comprobación adicional del permiso histórico; revisar llamadas y consumidores |
| `../MiApp.Services/Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingTextQueryService.cs` | Identidad `IdUsuarioDa`, gabinete, documento y filtrado antes del conteo |
| `../MiApp.Repository/Repositorio/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingReadAuthorizationRepository.cs` | `CONSULTA_IMAGEN`, prioridad grupo/usuario y documento visible |
| `../MiApp.Services/Service/Seguridad/Autorizacion/Constructoras/AdministracionClaimsProvider.cs` | Emisión de valores `ADM_*` dentro de `perm` desde permisos efectivos |
| `../MiApp.Services/Service/Seguridad/Autorizacion/Constructoras/PermissionClaimsOrchestrator.cs` | Composición compatible de claims históricos y administrativos |
| `../MiApp.Services/Service/Seguridad/Autorizacion/CurrentClaim/CurrentUserService.cs` | Lectura de permisos e identidades de sesión |
| `../MiApp.Services/Service/Administracion/Seguridad/Rbac/` y `../MiApp.Repository/Repositorio/Administracion/Seguridad/Rbac/` | Capacidades, delegación, ámbitos y consultas efectivas existentes |
| `../DocuArchi.Api/Infrastructure/DependencyInjection/AdministracionServiceCollectionExtensions.cs` | Registro modular y políticas actuales; aceptar un prefijo no registra una política nueva |

Antecedentes documentales del coordinador:

- `Docs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-453-politicas-consulta-autorizada/`: contratos, funciones, once E2E, flujos, SQL y errores existentes. La dependencia de `gd.manager.configuracion` está documentada; su reemplazo es una migración explícita.
- `Docs/Administracion/Seguridad/Core/SCRUM-362-permisos-claim-base-administracion/`: permisos administrativos efectivos emitidos al login y vigencia del JWT.
- `Docs/Administracion/Seguridad/Core/SCRUM-505-gestion-perfiles-usuarios-rbac/`: asignación/revocación y exclusión de permisos reservados `ADM_RBAC_*`.

Registrar commits, diffs y hashes reales de fuentes/binarios al implementar y ejecutar; la exploración estática no acredita despliegue.

## DECISIONES DE AUTORIZACIÓN Y MATRIZ POR API

Reutilizar el claim canónico `perm`. Definir constantes de dominio para estos códigos; no dispersar literales por los servicios ni cambiar el comparador global de permisos sin justificación y pruebas propias.

Prefijo completo de los tres permisos: `ADM_PROCESAMIENTO_ALMACENAMIENTO_`. Los sufijos de la tabla completan ese prefijo. Cada capacidad es independiente; CONFIGURAR y OPERAR no conceden CONSULTAR implícitamente.

Prefijo HTTP real: `/api/document-processing/storage`.

| ID | Verbo y ruta relativa | Capacidad exigida |
|---|---|---|
| A01 | `GET /policy` | `CONSULTAR` |
| A02 | `PUT /policy` | `CONFIGURAR` |
| A03 | `PUT /pause` | `OPERAR` |
| A04 | `GET /intents` | `CONSULTAR` |
| A05 | `GET /intents/{intentId}` | `CONSULTAR` |
| A06 | `POST /intents/{intentId}/retry` | `OPERAR` |
| A07 | `POST /backfills` | `OPERAR` |
| A08 | `GET /operations/{operationId}` | `CONSULTAR` |
| A09 | `POST /operations/{operationId}/resume` | `OPERAR` |
| D10 | `GET /documents/{documentId}/text` | Autorización documental existente |
| D11 | `GET /search` | Autorización documental existente |

1. Reemplazar la guarda común por autorización reutilizable de la capacidad requerida en servicios, antes de consultas/mutaciones, incluyendo consumidores no HTTP. Menú y nombre del perfil no autorizan.
2. Adaptar `StorageProcessingBackfillService` a OPERAR, acreditando protección de todas sus entradas. Preservar el modelo durable; workers sin HttpContext no dependen de sesión HTTP. Diferenciar actor de admisión y ejecución de fondo.
3. Resolver permisos desde `adm_usuario_perfil`, `adm_perfil`, `adm_perfil_permiso`, `adm_permiso` y servicios existentes, conservando estados activos, identidad, empresa/módulo/base y ámbitos confiables. Actor/permiso/empresa/alias del body nunca son autoridad.
4. Conservar `AdministracionClaimsProvider` y `perm`. No convertir históricos a ADM, admitir `gd.*` en el delegador, relajar guardas ni usar capacidades reservadas `ADM_RBAC_*`. `RbacUnidadTrabajo` gestiona RBAC; no ampliar su prefijo ni reutilizarla sin cambios como transacción de procesamiento.
5. D10/D11 mantienen `IdUsuarioDa`, gabinete/documento persistidos, prioridad grupo/usuario, aislamiento, versión y filtros antes de total/paginación. ADM no concede contenido; un lector sin ADM conserva su lectura autorizada.
6. Mantener actor administrativo de auditoría separado de `IdUsuarioDa`, CAS/revisión, idempotencia, leases, checkpoint, jobs/snapshots y asincronía. 202 acredita admisión, no finalización.
7. Preferir guarda de servicio y frontera actual. Si se incorporan `[Authorize(Policy=...)]`, registrar políticas en DI modular y proteger también servicios. El middleware rechaza antes del filtro: demostrar conservación del contrato 403 y correlación.

## TRANSICIÓN, VIGENCIA Y COMPATIBILIDAD

Estado objetivo: `gd.manager.configuracion` solo no habilita A01–A09. ADM habilita exclusivamente su matriz; los demás permisos históricos conservan su comportamiento.

Inventariar consumidores/perfiles; preparar catálogo, asignaciones explícitas, despliegue y nuevo login. No migrar automáticamente titulares del permiso histórico ni mantener `permisoAntiguo || permisoNuevo` indefinidamente.

Conservar SCRUM-362: revocar una asignación se refleja en nuevo login; el JWT previo conserva claims hasta expirar. Probar ambos. No prometer revocación administrativa inmediata: si se exige revalidación vigente, resolver antes de programar su diseño, costo, contrato y pruebas sin migración global.

La revocación documental de D10/D11 sí se consulta en persistencia y debe seguir bloqueando con el mismo token aún válido. No confundir ambos modelos.

Conservar URLs, verbos, DTOs, casing, headers, Location/statusUrl, estados/códigos/mensajes salvo el permiso declarado. OPERAR no exige CONSULTAR para admitir comandos; consultar statusUrl sí exige CONSULTAR.

## SQL Y DESPLIEGUE

Entregar en la documentación del nuevo SCRUM `Sql/00-preflight.sql`, `01-registrar-permisos.sql`, `02-asignaciones-explicitas.sql`, `03-verificacion.sql` y un procedimiento de rollback. Los nombres pueden ajustarse a la convención vigente conservando su correspondencia.

- Verificar esquema, tipos/índices/longitudes, MySQL y motores. Justificar ausencia de DDL si bastan tablas existentes; si falta alguna, entregar creación compatible y dependencias, sin suponerla creada.
- Registrar solo los tres permisos, con nombre/descripción/módulo y actor trazable; sin IDs fijos, concesiones implícitas, duplicados ni reactivación silenciosa de filas incompatibles. Probar reejecución idempotente.
- Separar catálogo/asignaciones revisables. Preferir APIs existentes para delegación/auditoría; no ampliar bootstrap `ADM_RBAC_*`.
- Rollback solo de cambios propios, condicionado al estado vigente, sin borrar historia/permisos ajenos ni pisar concurrencia. Coordinar aplicación/permisos.
- Preparar base/gabinete/actores/operaciones/límites/restauración antes de escribir datos compartidos y comprobar autorización de ese alcance. SCRUM-508 no autoriza procesamiento; avanzar pruebas aisladas propias mientras tanto.

## ESTRUCTURA AFECTADA Y RESTRICCIONES CRÍTICAS

Controller -> Service/UseCase -> Repository. No SQL en controller, no acceso directo a repositories desde controller, no reglas de autorización basadas exclusivamente en frontend. Conservar `[ApiController]`, `[Authorize]`, AppResponses<T> y Swagger/OpenAPI de request, response success/error y códigos HTTP. Actualizar descripciones de permisos sin inventar campos ni rutas.

Reutilizar IDapperCrudEngine, DapperCrudEngine y QueryOptions cuando haya persistencia nueva/modificada. No introducir Entity Framework ni SQL concatenado con entradas. Mantener consultas parametrizadas y validación de identificadores existente.

Rutas canónicas, sin obligar cambios en capas intactas. El patrón de controller es `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`, concretado aquí como DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud:

- `DocuArchi.Api/Controllers/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/`.
- `MiApp.Services/Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/` y autorización existente.
- `MiApp.Repository/Repositorio/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/` o RBAC existente solo si el diseño justifica cambios.
- `MiApp.DTOs/DTOs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/` y `MiApp.Models/Models/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/`: contratos/modelos de contexto, conservarlos si no requieren cambios.
- DI en extensión modular existente `DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs` o equivalente real; Program.cs conserva composición `builder.Services.Add<Modulo>(builder.Configuration)`. No capturar servicios scoped en singletons/workers.
- Tests y tooling en DocuArchiCore; producción funcional en los repos responsables.

## APLICABILIDAD / CONTRATO DE ERRORES

Tipo: API existente. Alcance: autorización y rechazos de A01–A09; compatibilidad de D10/D11 y de la frontera compartida. Aplicar ERR-01 a ERR-08 de `Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md` durante diseño, implementación y pruebas.

- ERR-01/02: separar errors[].Code público estable y errors[].UserMessage funcional del diagnóstico técnico sanitizado; conservar el significado de message y meta.RequestId. Publicar en respuesta HTTP meta.Metadata.Stage, Operation, TechnicalCode y TechnicalDetail disponibles, sin inventar causas desconocidas. Preservar 403 `STORAGE_PROCESSING_ADMIN_REQUIRED` y el 404 anti-enumeración documental vigente. Identificar el contrato real del 401 sin imponerle el envelope del 403.
- ERR-03: preservar causa y cadena entre repositorio, servicio y frontera HTTP, incluso resultados fallidos sin excepción o Success=false. Distinguir causa principal y fallos secundarios de rollback/compensación cuando existan; no sustituir la causa primaria.
- ERR-04: exigir sanitización antes de truncar. No exponer ex.Message crudo, ex.ToString(), SQL, secretos, rutas absolutas, stack traces ni datos personales/documentales. Usar códigos y descripciones controladas cuando no se pueda garantizar limpieza del proveedor. Reutilizar Sanitizacion, ErrorCatalog, ErrorDescriptor y ErrorResponseFactory o equivalentes existentes del componente; no duplicar infraestructura.
- ERR-05: correlacionar respuesta y logs por requestId; registrar stage, operation, errorCode, metaStatus, durationMs y usuarioId cuando resuelto y pertinente. No registrar tokens, passwords, connection strings, contenido documental ni SQL sensible, tampoco desde el runner o mensajes de aserción.
- ERR-06: mantener diagnóstico público seguro en Production, visible en Network, sin depender de stdout ni Development. No prometer Console del navegador sin implementación frontend.
- ERR-07: inspeccionar consumidores, serializadores y resolución de HTTP status antes de editar; conservar significado de message, Code, estados y comportamiento del consumidor con evidencia comparativa. Un contrato alternativo equivalente requiere evidencia de equivalencia, sin migración general de APIs existentes.
- ERR-08: ejecutar pruebas de contrato, sanitización, propagación, compatibilidad y correlación observable. Inspeccionar respuestas HTTP serializadas y logs en Production para causas conocidas/desconocidas, resultado fallido sin excepción, fallo secundario de compensación cuando exista y limpieza antes del truncado. Mantener tests de catálogo y controller. No trasladar toda inyección de fallos a los E2E reales.

Registrar en `architecture-review.json.apiErrorReview` scope `existing_api_errors`, reason y exactamente ocho requirements ERR-01..08 con explicación del comportamiento observado, código/prueba/resultado con path y SHA256 vigente, testCommand realmente ejecutado y testOutcome. Inspeccionar aserciones y resultados; compilación o PASS de prompt-review no acreditan comportamiento. Incluir norma, obligaciones, rutas de evidencia y commits revisados en cada traspaso a repos hermanos.

## LEGIBILIDAD DE FUNCIONES

Aplicar LEG-01 a LEG-08 de `Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md` a funciones C# de producción nuevas y modificadas, incluidas interfaces y constructores explícitos/primarios. Exigir nombres descriptivos en español con verbo y objeto/finalidad coherentes con el comportamiento real; mantener Async cuando corresponde, sin renombrado general del histórico intacto.

Documentar con XML útil encima de métodos públicos y privados, firmas de interfaz y constructores incluidos primarios: summary del propósito/efectos reales, param no vacíos para todos los parámetros reales y returns significativo cuando aplica. Justificar por miembro excepciones de nombre impuestas por framework, dependencia o contrato compatible, manteniendo XML obligatorio. Inspeccionar código e inventario, ejecutar code-readability y registrar revisión semántica por miembro y sourceHash SHA256 vigente en `architecture-review.json.codeReadabilityReview`; el PASS textual no acredita significado.

## PRUEBAS OBLIGATORIAS — REGRESIÓN

Inventariar primero con `npm.cmd --prefix Tools/e2e-agent run e2e:inventory -- --format json` y registrar evidencia de la exploración E2E antes de crear una prueba nueva. Inspeccionar estos activos existentes y ampliar/reutilizar los pertinentes:

- `Tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationServiceTests.cs`, `StorageProcessingAdministrativeReadTests.cs`, `StorageProcessingAdministrativeRetryTests.cs` y `StorageProcessingAdministrativeBackfillTests.cs`.
- `StorageProcessingAdministrationHttpTests.cs` y `StorageProcessingAdministrationContractTests.cs`: HTTP serializado/Production; el host existente tiene dobles de casos de uso y no acredita E2E.
- `StorageProcessingReadAuthorizationTests.cs`, `StorageProcessingTextQueryServiceTests.cs`, `StorageProcessingTextQueryRepositoryTests.cs` y `StorageProcessingTextVersionServiceTests.cs`.
- `StorageProcessingAdministrationMigrationTests.cs`, `StorageProcessingMySqlTests.cs`, `StorageProcessingRecoveryMySqlTests.cs` y repositorios/dispatch/worker afectados.
- `AdministracionClaimsProviderTests.cs`, `RbacPermissionServiceTests.cs` y pruebas de asignación/revocación existentes ubicadas mediante inventario.

Ejecutar build, unit, focal, contract, DI y repository pertinentes. Conservar CAS concurrente, replay idempotente sin duplicación, conflictos de payload/revisión, pausa/herencia, recuperación/checkpoint, snapshots de motores, OCR/Office, originales intactos y GET sin mutaciones de negocio. Actualizar expectativas del permiso que cambia; no debilitar aserciones de seguridad ni editar resultados históricos para obtener verde.

Punto de partida ajustable a los checkouts reales:

```powershell
dotnet test Tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~StorageProcessing|FullyQualifiedName~AdministracionClaimsProvider|FullyQualifiedName~RbacPermissionService" --logger "trx;LogFileName=regresion-storage-rbac.trx"
```

Este filtro no sustituye pruebas nuevas o del RBAC que queden fuera. Registrar comando final y pruebas efectivamente ejecutadas. Las pruebas MySQL condicionadas por `SCRUM450_TEST_ADMIN_CONNECTION` deben disponer de conexión de prueba autorizada; no tratar un skip por configuración como PASS de integración.

## CRITERIOS DE ACEPTACIÓN

Construir una matriz parametrizada con solicitudes válidas para evitar confundir rechazo de binding con autorización. Para cada A01–A09 ejecutar perfiles de sesión independientes: sin permisos, solo permiso histórico, solo CONSULTAR, solo CONFIGURAR, solo OPERAR y los tres nuevos permisos. Para D10/D11 cruzar permisos ADM presentes/ausentes con lectura documental permitida/denegada.

| ID | Criterio observable |
|---|---|
| AC01 | Las once rutas sin credencial válida rechazan con el contrato 401 vigente |
| AC02 | Sin permiso ADM aplicable o con solo `gd.manager.configuracion`, cada A01–A09 rechaza con 403 y código vigente, sin mutación de negocio |
| AC03 | Cada capacidad individual permite solo sus rutas; capacidades combinadas permiten su unión, sin concesiones implícitas |
| AC04 | Un lector documental sin ADM obtiene únicamente contenido visible; un administrador sin lectura documental no obtiene contenido, coincidencias ni conteos protegidos |
| AC05 | Se conservan base/gabinete, identidad administrativa frente a DA, prioridad grupo/usuario y rechazo de objetos ajenos |
| AC06 | Login real emite los tres códigos asignados; desactivar permiso/perfil/relación excluye la capacidad en nuevo login; fuente indisponible no genera permisos administrativos |
| AC07 | Tras revocación administrativa, nuevo login pierde acceso y JWT previo conserva la vigencia documentada; tras revocación documental el mismo token válido deja de leer |
| AC08 | El SQL es repetible; cambios de asignación y comandos conservan auditoría con actor correcto; no se modifican otros perfiles/permisos |
| AC09 | Contratos success/error, correlación, sanitización y diagnósticos Production conservan compatibilidad; no se aceptan 403 vacíos introducidos por una política nueva |
| AC10 | Los comandos aceptados conservan revisión, idempotencia y ejecución durable; permisos insuficientes impiden efectos, incluidos los recorridos internos de backfill |

Asignar IDs estables a cada combinación y enlazar prueba/evidencia. En fallos de dependencia usar el código/estado existente comprobado; no inventar un 403 para ocultar un fallo técnico. Logs/auditoría de seguridad pertinentes no constituyen una mutación de negocio prohibida.

## PRUEBAS OBLIGATORIAS — E2E REUTILIZANDO LO EXISTENTE

### Activos y límites comprobados

1. `Tools/e2e-agent/run-scrum453-live.cjs`: HTTP externo Production/MySQL aislado/motores OCR-Office reales, archivos sintéticos, once casos E2E-01..11 y flujos F-01 política/pausa, F-02 recuperación, F-03 almacenar/extraer/consultar. Fabrica JWT (`jwt()`, `gd.manager.configuracion`) y no guarda todos los cuerpos. Reutilizar preparación, recorridos/aserciones/limpieza; cambiar solo el claim no prueba emisión RBAC ni datos existentes.
2. `Tools/e2e-agent/test/scrum362RbacClaims.live.e2e.test.js`: login real/claims, flag `RUN_SCRUM362_RBAC_CLAIMS_LIVE_E2E=1`; reutilizar `src/auth.js`, `src/config.js`, `src/httpClient.js`. No prueba por sí solo APIs/revocación ni correspondencia entre base emisora/consumidora.
3. `Tools/e2e-agent/run-scrum505-rbac-http.cjs` y `run-scrum505-rbac-mysql.ps1`: gestión RBAC HTTP/persistencia/auditoría. Login actual en host configurado y gestión en fixture independiente: reutilizar helpers/aserciones sin presentarlo como cadena única de emisión/consumo.
4. `Tools/e2e-agent/run-scrum508-existing-data.cjs`: referencia de login, saneamiento, intercambios, snapshots y hashes con datos existentes. No trasladar cuentas, IDs, tabla ni autorización de Sidebar a procesamiento.

### Ejecuciones exigidas

E2E-R — Regresión aislada: ampliar el runner SCRUM-453 conservando once casos/tres flujos, procesos/motores reales y limpieza de datos propios. Parametrizar autenticación/capacidades sin duplicarlo. Etiquetar tokens fabricados como modo focal, sin acreditar emisión administrativa. Conservar IDs históricos E2E-01..11 y generar evidencia propia del nuevo SCRUM.

E2E-A — Cadena completa: asignación -> login real -> JWT emitido -> llamada -> persistencia/auditoría -> revocación -> nuevo login -> rechazo. Fuente emisora/contexto consumidor deben corresponder al mismo ámbito comprobado; no usar tokens de otra base para aparentarlo. JWT solo en memoria. Probar tres capacidades, negativos y D10/D11. Asignar/revocar mediante APIs RBAC existentes; un UPDATE no prueba esas APIs.

E2E-D — Datos existentes: cuentas autorizadas/login normal, gabinete/documentos existentes identificados con consultas reales. Separar sus casos de fixtures: clones/documentos generados no los sustituyen. Verificar lectura/aislamiento/permisos contra filas reales. Para pausa/política/retry/backfill/resume acordar datos existentes de prueba, límites, estados iniciales aptos y efectos reales. No fabricar fallos/recuperación editando jobs ni lanzar backfill masivo. Si falta un caso apto/autorizado, dejarlo pendiente con requisito preciso; nunca sustituirlo por supuestos o permisos de otro SCRUM.

Reutilizar helpers/parámetros preservando entradas públicas; admitir un orquestador propio que los componga. No copiar runners completos ni sobrescribir resultados anteriores. Justificar cada E2E nuevo con gap del inventario e infraestructura reutilizada.

Ejecutar los once endpoints y sus negativos con API/DB reales. Verificar F-01..03, seguimiento hasta estados durables terminales, timeout acotado, reinicio solo de host propio, checkpoint/replay y archivos originales sin cambios. No invocar workers manualmente, sustituir DI por mocks ni convertir un 202 en prueba de extracción terminada. Los fallos focales inyectados pertenecen a pruebas HTTP/integración y se identifican como tales.

Comandos existentes de referencia, pendientes de configuración y adaptación; no son resultados ejecutados:

```powershell
node Tools/e2e-agent/run-scrum453-live.cjs --live
$env:RUN_SCRUM362_RBAC_CLAIMS_LIVE_E2E='1'
$env:SCRUM362_EXPECTED_ADM_PERMISSIONS='ADM_PROCESAMIENTO_ALMACENAMIENTO_CONSULTAR,ADM_PROCESAMIENTO_ALMACENAMIENTO_CONFIGURAR,ADM_PROCESAMIENTO_ALMACENAMIENTO_OPERAR'
node --test Tools/e2e-agent/test/scrum362RbacClaims.live.e2e.test.js
```

Antes del primer comando, preparar binario actual y `SCRUM453_E2E_API_BINARY` según el runner; no ejecutar un artefacto histórico accidentalmente. El segundo requiere E2E_CONFIG y credenciales privadas de la cuenta/ámbito efectivamente preparado. No imprimirlas. Publicar comandos reproducibles definitivos del nuevo runner; desactivar flags opcionales no convierte skips en ejecuciones.

### Evidencia obligatoria de cada ejecución

Conservar en `Evidencias/E2E/<runId>/` comandos realmente ejecutados, fecha/hora/zona, entorno, commits y hashes de fuentes/binarios/runners, identidad técnica sanitizada, ámbito, tipo de datos, precondiciones, IDs de casos y resultado. Para cada request registrar método, URL/query, JSON entrante efectivo y headers permitidos, status, headers de correlación/Location y JSON saliente efectivo. GET sin body debe constar como sin cuerpo, no como JSON inventado.

Guardar entradas/salidas observadas sanitizadas, no ejemplos reconstruidos ni solo un resumen de códigos. En login reemplazar password/JWT/secretos con marcadores y explicar esa redacción; no alterar los restantes campos para hacer coincidir lo esperado. Proteger datos personales/documentales y no almacenar texto privado en los artefactos.

Identificar tablas y filas mediante claves seguras; conservar consultas de verificación y resultados antes/después: `adm_permiso`, `adm_perfil`, `adm_usuario_perfil`, `adm_perfil_permiso`, auditoría RBAC aplicable, `ra_docproc_storage_policy`, `ra_docproc_storage_policy_audit`, operaciones administrativas y tablas de intención/dispatch/jobs realmente tocadas, permisos documentales y gabinete. Obtener nombres exactos de operación y jobs del esquema real; no inventar una tabla a partir del nombre del DTO. Para GET o rechazo mostrar ausencia de cambios de negocio; aislar ruido de workers mediante procesos propios/observaciones identificadas.

Registrar expected/observed, aserciones, passed/failed/skipped/blocked, duración, requestId, verificación durable y limpieza/restauración aun ante fallo. Restaurar exclusivamente cambios propios cuando sea seguro, conservando eventos de auditoría; no pisar cambios concurrentes ni borrar bases compartidas. Capturar snapshots antes de limpiar bases propias. Hashes acreditan integridad, no procedencia ni ejecución por sí solos.

## DOCUMENTACIÓN TÉCNICA

Leer AGENTS.md y aplicar DOC-01 a DOC-08 y `radiografia-v1` de `Docs/Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md`. Ubicar documentación existente y actualizar documentación existente afectada mediante enlaces al nuevo cambio; conservar resultados históricos de los SCRUM antecedentes.

Aplicar el patrón `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/`; 000 representa la plantilla, no un ticket real. Crear `Docs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-<ID-real>-autorizacion-administrativa-rbac/` con README, 01-Resumen.md, 02-Modelo-De-Requerimientos.md, 03-Cambios-Tecnicos.md, 04-Funciones.md, 04-Funciones-Resumen.md, 05-Contratos-Api.md, 06-Documento-Tecnico-Frontend.md, 07-Pruebas.md, 08-Observabilidad.md y 09-Riesgos-Y-Compatibilidad.md. La estructura ampliada sustituye los nombres internos 02-Cambios-Tecnicos.md y 05-Pruebas.md por 03-Cambios-Tecnicos.md y 07-Pruebas.md respectivamente; documentar esta equivalencia en README, sin crear ambas numeraciones ni implementar frontend por documentar su consumo.

Documentar funciones, rutas reales, firmas, parámetros, retornos, dependencias, errores y puntos de origen/traducción. Tabla resumen con Repo/Ruta/Función/Responsabilidad; inventario completo contrastado con código. Matriz API–permiso, contratos JSON entrantes/salientes, consumidores, SQL, rollout/rollback y límites de revocación.

Incluir Mermaid canónico en Diagramas/01-Casos-De-Uso.md, Diagramas/02-Secuencia.md, Diagramas/03-Estados.md y Diagramas/04-Clases.md; clases con atributos/campos/propiedades, constructores y operaciones reales. Añadir una secuencia independiente por cada una de las once APIs, con filtro HTTP, autorización, helpers y colaboradores reales, orden, ramas de rechazo y firmas exactas. Exportar SVG/PNG y entregar Diagramas/Visor.html con zoom y selección de vistas; revisar visualmente textos/recortes/flechas/miembros.

Configurar `documentation-local.json` con qualityPolicy `radiografia-v1`, `diagram-contract.json` y el scope del cambio. Exigir marcadores `documentation-local-policy: v1`, `documentation-radiography-policy: v1` y `code-readability-policy: v1` del flujo vigente. Ejecutar validación documental local y legibilidad; conservar revisión semántica/visual y hashes vigentes, sin agregar tareas documentales a CI.

Declarar E2E `executionKind: live` solo con ejecución real y artefactos commands/inputs/outputs/database-before/database-after; identificar datos existentes frente a fixtures. SQL debe enlazar scripts efectivos y justificación del esquema. Un ejemplo o un PASS documental no certifica comportamiento. Los traspasos a repos hermanos deben incluir enlaces explícitos a AGENTS.md, normas DOC/LEG/ERR, decisiones de este prompt, rutas de evidencia y commits revisados; no se heredan automáticamente.

## CRITERIOS DE CIERRE Y ENTREGABLE FINAL

Entregar mapa de archivos/repos y commits, matriz A01–A09/D10–D11 implementada, SQL revisado, plan de transición, resultados de regresión, aceptación AC01..10 y E2E-R/A/D con comandos/entradas/salidas/tablas reales. Informar conteos reales de ejecutadas/aprobadas/fallidas/omitidas; nunca reciclar los conteos históricos de SCRUM-453 como resultado actual.

Exigir sin blockers y evidencia vigente de build, unit/integración/contrato/DI, SQL, once endpoints y tres flujos E2E, permisos granulares, aislamiento y lectura documental independiente. No aprobar ni cerrar con un E2E requerido skipped, blocked, sintético presentado como datos existentes, JWT fabricado presentado como emisión real, artefactos desactualizados o pruebas pendientes. Si falta entorno, credencial, dato apto o autorización concreta, entregar lo implementado y la limitación precisa; conservar el caso pendiente y no emitir PASS completo ni publicar afirmando cumplimiento.

Revisar código y evidencia antes de solicitar publicación conforme al flujo vigente. Un PASS de prompt-review solo valida instrucciones textuales y no autoriza despliegue ni acredita estas pruebas. OPSXJ-MANAGED-END:opsxj-prompt-7227808459f6c5390baaeb0527ae30ce

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Nombrar metodos C# nuevos/modificados con verbo en espanol y objeto/finalidad; XML util encima de metodos, interfaces y constructores incluidos primarios: summary, param reales no vacios y returns cuando aplica. Conservar Async y justificar nombres impuestos por framework/dependencia/contrato compatible. Sin renombrado general historico.
- Validar codigo afectado y registrar revision semantica por miembro/hash en architecture-review.json.codeReadabilityReview; incluir norma LEG-01..08 y AGENTS.md explicitamente en traspasos a repos hermanos.
- Al construir APIs, implementar y probar ERR-01..08 de Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md; incluir estas obligaciones en traspasos a repos hermanos.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-509-migrar-nueve-apis-administrativas-de-sto.

## PR Composition Strategy

Strategy: pending

Topology template: none

Allowed topology templates:
- none
- dto-service-api-core

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Final integration PR: pending

Full reconstruct policy: pending

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | pending | pending | pending | pending | pending |