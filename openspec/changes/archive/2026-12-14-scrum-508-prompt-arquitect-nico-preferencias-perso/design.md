## Context

SCRUM-508 incorpora la capacidad de proposal.md. El usuario canónico es remit_dest_interno y los módulos lo relacionan mediante Relacion_Gestion. TokenService emite uid/usuarioid según la identidad del módulo. La exploración halló vínculos ausentes/inexistentes, propietarios inactivos y relaciones inversas duplicadas.

La base local observada usa MySQL 5.1.37-community/InnoDB y sesión UTC−5. La inspección empleó MySql.Data 6.9.12; el proyecto actual declara 9.5.0. La compatibilidad del runtime efectivo debe probarse antes de depender del proveedor; no se declara incompatibilidad ni se cambia globalmente de paquete como solución implícita.

Program.cs usa PropertyNamingPolicy=null. Existe ResultadoAutorizacionActualizacionTipologia como IAuthorizationMiddlewareResultHandler para una ruta histórica concreta. Sus respuestas deben conservarse al integrar el sidebar.

## Context Reference

- [Contexto multi-repo actual](../../context/multi-repo-context.md), regenerado con repositorios del catálogo y ProjectReference.
- [Prompt publicado](../../../Docs/Architecture/PreferenciasUsuario/Prompts/PROMPT-BE-01-PREFERENCIAS-USUARIO-SIDEBAR.md), SHA256 75e84bb44f805fb478e7581b44784e540aac08a0d1cae90d42393d7b1c9b4222, conservado intacto.
- [Exploración](../../../Docs/Architecture/PreferenciasUsuario/Exploracion/2026-12-12-sidebar/README.md).
- [Contexto local de refinamiento](../../../Docs/Account/Preferencias/Sidebar/Core/SCRUM-508-preferencias-personales-sidebar/Evidencias/contexto-inicial-repos.json).
- [Contrato observable](specs/account-sidebar-preferences/spec.md).

Dependencias: DTOs → Models → Repository → Services → API → Core. Models ya referencia DTOs. Abstractions permanece en su commit base y forma parte de la unidad final de siete SHA. La topología será explícita, sin superponer otra plantilla.

## Goals / Non-Goals

Goals: propiedad canónica, durabilidad del par, revisión optimista, aislamiento de cuentas/módulos y diagnóstico HTTP verificable.

Non-goals: véase proposal.md. No modificar globalmente JWT/JSON ni reparar identidades. La autorización se acredita al resolver cada petición; no se promete una transacción distribuida de estados de usuarios entre servidores distintos.

## Decisions

### D-01 — Contrato y fronteras

GET y PUT /api/account/me/preferencias/sidebar; Swagger Cuenta.Preferencias en v1 y transversal según reglas actuales. [ApiController], [Authorize], AppResponses<T> y Cache-Control: no-store, también en errores controlados.

Rutas homólogas Account/Preferencias/Sidebar en Controllers, DTOs, Models, Service y Repositorio. Core contiene pruebas, OpenSpec, documentación y migración versionada. Controller delega al caso de uso; no SQL ni repository directo. Descartar /api/accout y migraciones de rutas históricas.

Las rutas y la estructura de tabla ya fueron definidas en la exploración por delegación del usuario; no requieren volver a solicitarlas por la regla genérica del baseline. Services y Repository mantienen contratos de interfaz testeables y el patrón de archivos vigente. La DI modular del prompt prevalece sobre las instrucciones históricas de agregar registros directos a Program.cs.

### D-02 — Binding y catálogo

PUT acepta solo sidebarColor, sidebarPattern y expectedRevision, todos presentes y con el tipo JSON correcto. Distinguir omisión de revisión y cero explícito; rechazar campos extra/duplicados y selectores de usuario/empresa/conexión en body/query. Nombres JSON explícitos sin alterar opciones globales. La frontera del controlador convierte también errores de binding automático a AppResponses.

Catálogos ordinales y sensibles a mayúsculas: blue, violet, lightBlue, sky, white, gray; none, school, technology, documents, geometry, nature. Los 36 pares son válidos, con máximo 16 caracteres por identificador. No recortar ni normalizar silenciosamente. GET no tiene parámetros ni cuerpo funcionales.

Descartar coerción desde strings, int inicializado en cero como prueba de presencia, collation general insensible a mayúsculas y cambios de política JSON para todas las rutas.

### D-03 — Propietario acreditado

Gestión resuelve su PK. Workflow y Workflow extendido leen su usuario_workflow y siguen Relacion_Gestion; DocuArchi hace lo mismo desde usuarios_da y Radicación desde usuario_radicador. El contexto de empresa/módulo y las conexiones proceden del catálogo/configuración autorizados del servidor.

Reutilizar ICurrentUserService y mecanismos actuales cuando conservan garantías; añadir proyecciones mínimas sin credenciales. Contrastar claims únicos/coherentes y descartar alias vacío con fallback a DA. Rechazar pur=RECOVERY y propósitos no permitidos. Verificar origen, propietario, estado y vigencia aplicables. DocuArchi usa EstadoUsuario; Radicación no recibe campos de estado inventados.

El vínculo directo acreditado es la referencia. No buscar inversas con LIMIT 1. Una inversa discrepante o varias cuentas con mismo propietario no prueban por sí solas un error: rechazar cuando la pertenencia no se acredita o contradice el contexto autorizado. Fallos técnicos no son usuario ausente ni falta de permisos.

La FK física y el nuevo modelo respetan INT UNSIGNED; las conversiones a int histórico deben comprobarse sin truncar ni desbordar. No ampliar el contrato global de identidad del emisor para este cambio.

### D-04 — Almacenamiento y ciclo de vida

Una tabla InnoDB ra_usuario_preferencia_sidebar:

| Columna | Tipo | Regla |
|---|---|---|
| usuario_gestion_id | INT UNSIGNED NOT NULL | PK/FK a remit_dest_interno.id_Remit_Dest_Int |
| sidebar_color | VARCHAR(16) NOT NULL | catálogo, comparación binaria |
| sidebar_pattern | VARCHAR(16) NOT NULL | catálogo, comparación binaria |
| revision | INT NOT NULL | 1..2147483647 |
| created_at | DATETIME NOT NULL | UTC de primera persistencia |
| updated_at | DATETIME NOT NULL | UTC del último cambio confirmado |

Sin id adicional, índice único redundante, backfill ni tablas de catálogo. Usar ascii_bin en códigos y validar en aplicación, sin depender solo de CHECK en el servidor observado. Revisión cero solo representa ausencia en API.

FK ON DELETE RESTRICT/ON UPDATE RESTRICT: desactivar conserva la fila. Revisar en pruebas el impacto sobre borrado físico; cualquier tratamiento de preferencias al eliminar una cuenta debe ser explícito. La cuenta es local a la base de Gestión autorizada, no una identidad global entre instalaciones.

### D-05 — Transacción y revisión

DapperCrudEngine + QueryOptions y métodos transaccionales actuales. PUT usa una conexión/transacción InnoDB a Gestión, bloquea la fila del propietario con FOR UPDATE, revisa su estado relevante, lee la preferencia, compara revisión y escribe el par. Mantener orden de bloqueo y transacciones cortas; GET no inserta ni toma bloqueo de escritura.

| Estado protegido | Resultado |
|---|---|
| Sin fila y revisión 0 | insertar versión 1 |
| Sin fila y revisión positiva | 409 sin escribir |
| Revisión distinta, incluso con par idéntico | 409 sin escribir |
| Revisión vigente y par idéntico | 200; conservar revisión y fechas |
| Revisión vigente y cambio real | actualizar el par; incrementar revisión y reasignar updated_at |
| Revisión máxima y cambio real | 409 SIDEBAR_PREFERENCE_CONFLICT, sin escritura ni overflow |

En el límite, UserMessage indica que se alcanzó el máximo de versiones y no propone repetir automáticamente. Con revisión máxima y par idéntico se mantiene el éxito sin cambio.

Comparación, incremento y filas afectadas son el protocolo de persistencia; catálogos/autorización/traducción funcional pertenecen a Services. Repository devuelve resultados internos. Success con cero filas no acredita escritura; QueryResult fallido con Data vacío no significa ausencia. Conservar Cause.

El bloqueo del padre cubre también dos primeras escrituras sin fila hija; la PK es la última defensa. Conflictos identificados de creación/revisión son 409. Deadlock, timeout y otros fallos no se convierten por texto del proveedor en conflictos funcionales ni generan reintentos ciegos.

### D-06 — Fechas y confirmación

Generar un único instante UTC de backend con precisión compatible con DATETIME. En creación ambas fechas coinciden; cambios reales conservan created_at; un PUT sin cambio conserva ambas. No usar NOW() como UTC implícito ni fechas del cliente.

updatedAt se deriva del valor persistido y se serializa ISO 8601 UTC. Dos cambios en el mismo segundo pueden compartir fecha; la revisión los distingue. No inventar timestamps futuros para forzar crecimiento. Las fechas DATE de vigencia mantienen su semántica de negocio.

HTTP 200 solo tras commit confirmado. Rollback confirmado conserva estado. Commit incierto o respuesta perdida requieren GET de reconciliación y diagnóstico veraz; no afirmar que nada persistió ni prometer éxito repetido para una revisión obsoleta.

### D-07 — Errores de la capacidad

| HTTP | Code |
|---|---|
| 400 | SIDEBAR_PREFERENCE_INVALID |
| 401 | SIDEBAR_PREFERENCE_UNAUTHORIZED |
| 403 | SIDEBAR_PREFERENCE_FORBIDDEN |
| 409 | SIDEBAR_PREFERENCE_CONFLICT |
| 500 | SIDEBAR_PREFERENCE_ERROR |
| 503 | SIDEBAR_PREFERENCE_UNAVAILABLE |

401: autenticación ausente/inválida/expirada. Principal autenticado con propósito incompatible, claims/contexto contradictorios o cuenta/propietario no autorizables: 403. Dependencia temporalmente indisponible identificada: 503; inesperado: 500. No usar códigos RBAC ni mensajes administrativos para preferencias.

Reutilizar ErrorCatalog/ErrorDescriptor/ErrorResponseFactory y AppResponses. Conservar Code/UserMessage/message y meta.RequestId; publicar Stage/Operation/TechnicalCode/TechnicalDetail disponibles en meta.Metadata. Preservar causa/cadena aun con resultado fallido sin excepción y separar fallo secundario de rollback.

Sanitizar antes de truncar; no ex.Message/ex.ToString crudos, SQL, rutas, secretos ni datos personales/documentales. Correlacionar HTTP/logs con requestId, stage, operation, errorCode, metaStatus, durationMs y usuario resuelto. Production debe exponer diagnóstico seguro sin depender de Development/stdout.

### D-08 — Autenticación, binding y composición

El control de binding/400 pertenece a la frontera del nuevo controlador. Challenge/forbid debe integrarse con la cadena real de IAuthorizationMiddlewareResultHandler y preservar ResultadoAutorizacionActualizacionTipologia y la delegación estándar fuera del nuevo endpoint. No reemplazar excluyentemente el handler existente ni cambiar eventos JWT globales. Probar 401/403 de ambas rutas en un host.

DI modular en Infrastructure/DependencyInjection/PreferenciasUsuarioSidebarServiceCollectionExtensions.cs, con método propio español como AgregarPreferenciasUsuarioSidebar. Program.cs agrega solo la llamada de alto nivel y la clasificación Swagger necesaria. Preservar lifetimes y mapas actuales; registrar las proyecciones con el mecanismo AutoMapper vigente cuando corresponda.

### D-09 — Integración compatible

Cambios aditivos con dependencias explícitas según PR Plan. Cada satélite valida su repo y las dependencias exactas utilizadas. Core #813 integra siete SHA con full_reconstruct. Antes de APIs gestionadas, completar local-delivery development; antes del cierre, local-delivery final. Los resultados del PR documental #812 no acreditan esta implementación.

### D-10 — Normas y evidencia

Documentación propia: Docs/Account/Preferencias/Sidebar/Core/SCRUM-508-preferencias-personales-sidebar/. Enlazar exploración, commits y resultados.

Aplicar en código nuevo/modificado y transportar a satélites [ERR-01..08](../../../Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md), [LEG-01..08](../../../Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md), [DOC-01..08](../../../Docs/Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md) y [OPSXJ_BACKEND_RULES](../../context/OPSXJ_BACKEND_RULES.md).

Métodos con acción/objeto en español, Async y XML útil en métodos públicos/privados, interfaces y constructores; parámetros y retornos reales. Justificar por miembro nombres impuestos como Read/Write/HandleAsync, sin dispensa XML ni renombrado histórico general. Revisar semántica con hashes vigentes.

Adoptar documentation-local-policy: v1 y code-readability-policy: v1 al implementar. Generar contratos locales, cuatro diagramas, inventario Roslyn y casos sobre símbolos reales; validar localmente sin nuevas tareas en CI. La correspondencia estructural no prueba comportamiento completo.

ERR exige HTTP serializado, correlación, causas y sanitización en Production. Registrar architecture-review.json.apiErrorReview con scope new_api y evidencia por requisito: código, prueba, resultado, comando y SHA256 reales. No reutilizar PASS de otro SCRUM ni aprobación textual.

## Risks / Trade-offs

- [Conector actual frente a MySQL 5.1] → probar ruta efectiva y bloquear trabajo dependiente ante incompatibilidad real; sin degradación global implícita.
- [Vínculos históricos] → resolución directa acreditada, rechazo controlado y ninguna reparación automática.
- [Espera por bloqueo del propietario] → transacción breve, orden consistente y pruebas con conexiones independientes.
- [Precisión de segundos] → UTC explícito, respuesta igual a persistencia y revisión como control de concurrencia.
- [Handler de autorización existente] → composición preservada y regresión HTTP de tipologías.
- [RESTRICT en borrado físico] → prueba de impacto y tratamiento explícito de eliminación.
- [Datos operativos] → fixtures y entorno de prueba autorizado; el permiso SELECT de exploración no autoriza escrituras.

## Migration Plan

1. Validar conector, configuración y esquema, preservando cambios ajenos y secretos.
2. Crear la tabla en pruebas mediante script versionado y verificar integridad.
3. Construir satélites en orden del PR Plan con pruebas focales.
4. Ejecutar host Production, persistencia, aislamiento, carreras y fallos; entregar local-delivery de desarrollo.
5. Fijar siete SHA finales y full_reconstruct antes de integrar.
6. Publicar backend antes del formulario conectado. Revertir aplicación conserva tabla/filas; borrarlas es una operación destructiva separada y autorizada.

## Operational Preconditions

El destino de integración utiliza credenciales fuera de Git y fixtures propios. Su dirección/disponibilidad se verifica al implementar; no cambia el contrato. Si no existe entorno compatible/autorizado, preparar pruebas y registrar el bloqueo sin inventar resultados. Este refinamiento no ejecuta migraciones ni escrituras a bases.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

Topology template: none

Final integration PR: https://github.com/miguelurueta/DocuArchiCore/pull/813

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.DTOs | implementation | repo_build | none | contratos aditivos y serialización estricta verificada |
| 2 | MiApp.Models | implementation | repo_build | MiApp.DTOs | DTOs disponibles y modelo físico revisado |
| 3 | MiApp.Repository | implementation | repo_build | MiApp.DTOs, MiApp.Models | dependencias verificadas e integración transaccional aprobada |
| 4 | MiApp.Services | implementation | repo_build | MiApp.DTOs, MiApp.Models, MiApp.Repository | identidad, validación y diagnóstico focal aprobados |
| 5 | DocuArchi.Api | implementation | repo_build | MiApp.DTOs, MiApp.Models, MiApp.Repository, MiApp.Services | HTTP Production, DI y regresión de autorización aprobados |
| 6 | DocuArchiCore | final_integration | full_reconstruct | MiApp.DTOs, MiApp.Models, MiApp.Repository, MiApp.Services, DocuArchi.Api | siete SHA finales, satélites fusionados y revisiones ERR/LEG/DOC vigentes |

## Adopción de calidad documental

<!-- documentation-radiography-policy: v1 -->
Se adopta radiografia-v1 al cierre con resumen, secuencias por API y frontera HTTP, clases con miembros, visor y evidencia E2E/SQL real existente. Cada requisito se contrasta en qualityReview y en la validación local vigente.
