# storage-processing-administration-rbac Specification

## Purpose
TBD - created by archiving change scrum-509-migrar-nueve-apis-administrativas-de-sto. Update Purpose after archive.
## Requirements
### Requirement: RQ-01 — Capacidades por operación

El backend MUST exigir las tres capacidades independientes de D-02 en A01..A09: CONSULTAR para cuatro lecturas administrativas, CONFIGURAR para PUT policy y OPERAR para pausa/retry/backfill/resume. OPERAR no requiere CONSULTAR para admitir comandos; leer statusUrl sí lo requiere.

#### Scenario: Capacidad individual
- **WHEN** una sesión válida presenta solo una de las tres capacidades y una solicitud válida
- **THEN** solo se autorizan sus rutas de la matriz y las demás rechazan sin efectos de negocio

### Requirement: RQ-02 — Corte del permiso histórico

A01..A09 MUST denegar acceso sin la capacidad aplicable, incluso si el JWT contiene gd.manager.configuracion. No se permite conversión automática ni OR permanente con ese permiso. Los demás usos históricos quedan intactos.

#### Scenario: Solo permiso histórico
- **WHEN** se invoca cualquiera de A01..A09 con solo gd.manager.configuracion
- **THEN** se devuelve 403 STORAGE_PROCESSING_ADMIN_REQUIRED y no cambia el estado de negocio

### Requirement: RQ-03 — Admisión interna y worker

StartAsync/ResumeAsync de StorageProcessingBackfillService MUST exigir OPERAR antes de resolver base/gabinete, conservar requestId/actor y su tipo de excepción vigente. El worker RunPageAsync MUST mantener ejecución durable sin HttpContext.

#### Scenario: Consumidor interno no autorizado
- **WHEN** se intenta admitir un backfill interno sin OPERAR
- **THEN** la guarda falla antes de acceder a identidad o repositorios y los workers no reciben una dependencia de sesión HTTP

### Requirement: RQ-04 — Lectura documental independiente

D10/D11 MUST conservar IdUsuarioDa, permisos persistidos, prioridad de grupo sobre usuario, versión vigente y filtros antes de conteo/paginación. ADM no concede contenido y su ausencia no revoca una lectura documental válida.

#### Scenario: Administrador sin ACL
- **WHEN** un administrador con las tres capacidades carece de lectura de gabinete/documento
- **THEN** no obtiene texto, snippets ni conteos protegidos; el lector con ACL válida y sin ADM conserva su acceso

### Requirement: RQ-05 — Ámbito e identidad confiables

El sistema MUST resolver ámbito/base/actor desde sesión y configuración existente, diferenciando usuario administrativo e IdUsuarioDa. No aceptar identidades/tenant/alias del body como autoridad ni revelar objetos de otro ámbito.

#### Scenario: Identificadores cruzados
- **WHEN** se solicita una intención/operación/documento de otra base o gabinete
- **THEN** se conserva el rechazo controlado existente y no se mezclan datos, aun con IDs locales coincidentes

### Requirement: RQ-06 — Emisión desde RBAC activo

El login MUST emitir los códigos ADM asignados efectivamente mediante AdministracionClaimsProvider y perm, respetando estados activos y source unavailable cerrado. No modificar guardas globales ADM_ ni delegar capacidades reservadas ADM_RBAC_*.

#### Scenario: Asignación activa e inactiva
- **WHEN** se inicia sesión con relaciones activas y después con permiso/perfil/relación desactivado o fuente indisponible
- **THEN** solo se emiten capacidades activas resueltas; sin fuente no aparecen capacidades administrativas

### Requirement: RQ-07 — Vigencia y revocación diferenciadas

El sistema MUST conservar vigencia actual del JWT: revocación administrativa afecta nuevo login y el token previo conserva claims hasta expirar. La revocación documental MUST actuar con el mismo token aún válido.

#### Scenario: Revocación administrativa
- **WHEN** se revoca una asignación y se comparan el JWT previo y el obtenido con un nuevo login
- **THEN** el token nuevo pierde la capacidad y el previo sigue la política de expiración documentada

### Requirement: RQ-08 — Preflight y registro SQL

La entrega MUST adoptar el incremental organizado de D-05: Sql/00-prevalidacion.sql, seguridad/01-registrar-permisos.sql, perfiles/02-asignaciones-explicitas.sql, verificaciones/03-verificacion.sql, rollback/04-rollback.md y README/manifiesto/inventario con dependencias/propiedad/SHA256. Contrastar esquema InnoDB/latin1, tipos, índices/FK y código único VARCHAR(120) de la referencia contra el destino. Declarar instaladores base externos faltantes sin asumirlos aplicados ni duplicar la instalación. Registrar solo los tres códigos con modulo PROCESAMIENTO_DOCUMENTAL, sin IDs fijos ni concesión automática.

#### Scenario: Dependencia ausente
- **WHEN** preflight detecta tabla/campo/índice incompatible o faltante
- **THEN** se identifica el requisito real y se bloquea su uso hasta disponer del SQL compatible; nunca se supone creada

### Requirement: RQ-09 — Asignaciones explícitas

La entrega MUST crear Sql/perfiles/02-asignaciones-explicitas.sql para conceder capacidades solo a perfiles existentes explícitos, con ámbito/actor activos y confirmación sin predeterminar usuarios; no escribir adm_usuario_perfil ni conceder por tener el permiso de menú. Preferir las APIs de asignación/revocación existentes cuando corresponda, con auditoría; no ampliar bootstrap ni conceder permisos por poseer el histórico.

#### Scenario: Asignación revisable
- **WHEN** se prepara o ejecuta una asignación para un perfil autorizado
- **THEN** el alcance y actor son trazables y ningún perfil ajeno recibe acceso implícito

### Requirement: RQ-10 — SQL idempotente y verificación

La entrega MUST crear Sql/verificaciones/03-verificacion.sql y demostrar idempotencia/conflictos en MySQL real. Precondiciones de base/actor/perfil y metadatos BINARY se ejecutan antes de escribir; seguridad solo modifica adm_permiso y perfiles solo adm_perfil_permiso. DML de aplicación termina en COMMIT explícito, con ensayo ROLLBACK separado y persistencia contrastada desde otra conexión. El cliente para al primer error sin --force; no prometer atomicidad global ni duplicar/reactivar incompatibles. Verificar antes/después y auditoría.

#### Scenario: Segunda ejecución
- **WHEN** se repiten los scripts sobre el mismo estado controlado
- **THEN** los registros equivalentes permanecen únicos y una incompatibilidad se informa sin sobrescribirla

### Requirement: RQ-11 — Rollback condicionado

La entrega MUST crear Sql/rollback/04-rollback.md con reversión coordinada de aplicación y cambios propios, precondiciones de estado y tratamiento de concurrencia. Preservar auditoría/historia y datos ajenos.

#### Scenario: Cambio concurrente
- **WHEN** una fila modificada por el despliegue recibe después un cambio ajeno
- **THEN** rollback detecta el conflicto y no restaura un snapshot completo ni borra eventos

### Requirement: RQ-12 — Compatibilidad HTTP y OpenAPI

La API MUST conservar rutas/verbos, DTOs/casing, status/message/Code/UserMessage, headers, Location/statusUrl, 401 vigente, 403 administrativo y 404 anti-enumeración. Documentar la capacidad exacta en las nueve acciones OpenAPI manteniendo la frontera actual.

#### Scenario: Rechazo serializado
- **WHEN** una solicitud autenticada carece de la capacidad de una ruta administrativa
- **THEN** se obtiene el 403/cuerpo/correlación compatible, sin introducir un forbid vacío de middleware

### Requirement: RQ-13 — Diagnóstico ERR-01 a ERR-08

La implementación MUST aplicar ERR-01..08 de Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md. Separar código/mensaje público de diagnóstico seguro disponible, preservar causa/cadena y resultados fallidos, distinguir fallos secundarios, sanitizar antes de truncar y correlacionar HTTP/logs en Production. Conservar consumidores y registrar ocho requisitos con código/prueba/resultado/comando/hashes reales.

#### Scenario: Fallo con datos sensibles
- **WHEN** una dependencia falla con causa conocida/desconocida, resultado fallido o compensación secundaria cuando exista
- **THEN** respuesta y logs conservan causa segura/correlación sin SQL, secretos, rutas, stack traces ni datos privados, también en Production

### Requirement: RQ-14 — Semántica durable conservada

Cambiar permisos MUST conservar CAS/revisión, idempotencia, conflictos de payload, leases, checkpoint, snapshots, jobs y ejecución de fondo. 202 no certifica finalización; GET no inicia extracción ni muta negocio.

#### Scenario: Replay y recuperación
- **WHEN** se repite un comando equivalente y se reinicia un host propio durante recuperación
- **THEN** se conserva operación/checkpoint sin duplicar jobs; el worker completa conforme al estado durable observado

### Requirement: RQ-15 — Regresión sobre infraestructura existente

Las pruebas MUST ampliar suites existentes de StorageProcessing, claims/RBAC, HTTP/contrato, MySQL y DI, sin debilitar aserciones. Registrar ejecutadas/fallidas/skipped y distinguir dobles HTTP de E2E. Un flag DB ausente no acredita integración.

#### Scenario: Suite DB omitida
- **WHEN** falta conexión/flag de prueba real y una prueba se omite
- **THEN** el resultado se declara skipped y no se presenta como integración aprobada

### Requirement: RQ-16 — Matriz de aceptación

La entrega MUST cubrir AC01..AC10 del prompt con solicitudes válidas y sesiones sin permisos/solo histórico/solo CONSULTAR/solo CONFIGURAR/solo OPERAR/tres capacidades. Cruzar D10/D11 con ADM y ACL independientes y enlazar cada caso con requisitos/evidencia.

#### Scenario: Binding válido y permiso incorrecto
- **WHEN** una petición válida contiene el permiso equivocado
- **THEN** la aceptación demuestra denegación por autorización, no un 400 de binding que enmascare el caso

### Requirement: RQ-17 — E2E de regresión reutilizado

E2E-R MUST reutilizar run-scrum453-live.cjs y conservar E2E-01..11 y F-01..03 con HTTP/DB/proveedores reales, sin invocar manualmente workers. Parametrizar autenticación/salida mediante helpers mínimos; no copiar runners completos ni sobrescribir resultados históricos.

#### Scenario: Recorrido completo
- **WHEN** se ejecutan configuración/pausa, recuperación y almacenamiento/extracción/lectura
- **THEN** cada endpoint conserva aserciones y resultado propio, y los tres flujos verifican efectos durables y originales intactos

### Requirement: RQ-18 — E2E de cadena administrativa

E2E-A MUST reutilizar auth/config/httpClient, la prueba de claims SCRUM-362 y helpers RBAC SCRUM-505 para asignación API -> login real -> llamada StorageProcessing -> persistencia/auditoría -> revocación -> nuevo login -> rechazo en un mismo ámbito/fuente. JWT fabricado u host/base no correspondientes no acreditan la cadena.

#### Scenario: Emisión y consumo efectivos
- **WHEN** una asignación se realiza mediante API RBAC y la cuenta inicia sesión en su ámbito real
- **THEN** el JWT emitido permite solo las operaciones concedidas y un nuevo login tras revocar las rechaza

### Requirement: RQ-19 — E2E con datos existentes

E2E-D MUST utilizar cuentas/gabinete/documentos existentes y login real, diferenciándolos de fixtures/clones. Los comandos sobre datos compartidos requieren plan concreto autorizado, límites/estados aptos y restauración propia. No fabricar fallos modificando jobs ni lanzar backfill masivo.

#### Scenario: Caso existente no apto
- **WHEN** no existe dato, credencial o autorización concreta para ejecutar un comando requerido
- **THEN** el caso y el cierre permanecen bloqueados con motivo preciso; no se sustituyen por un ejemplo sintético

### Requirement: RQ-20 — Evidencia observable y saneada

Cada E2E MUST conservar comandos, entradas/salidas efectivas HTTP, headers permitidos, requestId, actor/ámbito/tipo de datos, expected/observed, tiempos, commits/hashes, consultas y tablas/filas antes/después. Redactar secretos/texto privado, capturar antes de limpiar y no borrar auditoría.

#### Scenario: GET o rechazo sin mutación
- **WHEN** se ejecuta una lectura o un rechazo de autorización con procesos de prueba controlados
- **THEN** se registra el cuerpo real o su ausencia y se acredita ausencia de mutaciones de negocio sin confundir ruido de workers

### Requirement: RQ-21 — Documentación propia y radiografía

La entrega MUST usar Docs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-509-autorizacion-administrativa-rbac/ y DOC-01..08/radiografia-v1. Entregar inventario/resumen con rutas, clases con miembros reales, once secuencias con frontera/helpers/ramas, visor y SVG/PNG revisados; contratos locales/evidencia/hash vigentes y SQL enlazado. Sin nuevas tareas documentales en CI.

#### Scenario: Revisión documental previa a publicación
- **WHEN** se documentan las once APIs y sus colaboradores
- **THEN** cada secuencia y firma corresponde al código, las vistas se inspeccionan visualmente y ningún PASS estructural se presenta como prueba de runtime

### Requirement: RQ-22 — Legibilidad y traspasos

Los miembros C# nuevos/modificados MUST aplicar LEG-01..08: nombres descriptivos en español, Async, XML útil y parámetros/retornos reales en métodos/interfaces/constructores. Excepciones por miembro justificadas; revisión semántica/hash vigente. Incluir explícitamente AGENTS y normas DOC/LEG/ERR en traspasos a satélites; sin renombrado histórico general.

#### Scenario: Miembro afectado y contrato compatible
- **WHEN** se cambia una guarda o se conserva una firma pública impuesta por compatibilidad
- **THEN** se documenta comportamiento real y la excepción concreta de nombre, con consumidores/revisión semántica; no basta una etiqueta XML

### Requirement: RQ-23 — Integración coordinada y entrega local

La entrega MUST seguir PR Composition Strategy: Services -> API -> Core final, sin PR vacíos de dependencias intactas. Completar local-delivery development antes de APIs gestionadas y final antes del cierre, fijar siete SHA finales y full_reconstruct con satélites fusionados. No emitir aprobaciones OpenSpec/arquitectónicas por el usuario.

#### Scenario: Candidata final
- **WHEN** se preparan publicación e integración después de implementar
- **THEN** revisiones vigentes y pruebas reales respaldan la candidata; no se reutiliza evidencia de otro SCRUM ni se confunde el refinamiento con backend terminado

### Requirement: RQ-24 — Trazabilidad y reglas backend

Los artefactos MUST identificar SCRUM-509, PR coordinador 815 y las decisiones D-01..D-12, con tareas de origen D/RQ y verificación. Aplicar openspec/context/OPSXJ_BACKEND_RULES.md, interfaces propias y DI modular existente, AppResponses, tratamiento seguro de errores y separación por capas; no SQL en controller ni EF.

#### Scenario: Refinamiento revisable
- **WHEN** se revisan diseño, requisitos y tareas
- **THEN** cada requisito y decisión tiene cobertura verificable, el alcance/repos está definido y no hay filas placeholder ni tareas genéricas por capa

