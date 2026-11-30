# Persistencia y transacciones

## Nueva tabla y diccionario de almacenamiento

Única tabla nueva: ra_docproc_storage_admin_operation. DDL exacto [01-up](../Sql/01-up-mysql51.sql), precondiciones [00-preflight](../Sql/00-preflight-mysql51.sql), controles [02-verificacion](../Sql/02-verificacion-mysql51.sql). MySQL5.1, InnoDB, utf8_bin; IDs/estados/digests ascii_bin donde declara el DDL. DDL no es transaccional: detener al primer error. No se ejecutó sobre base de negocio.

| Columna | Tipo/nulabilidad | Origen y propósito | Restricción/consumo |
|---|---|---|---|
| id | BIGINT UNSIGNED PK autoincrement | Identidad interna del comando | No es operationId público; target de resume privado |
| operation_id | CHAR(32) NOT NULL ascii_bin | Guid N del servidor | UNIQUE s453_admin_operation_id; lookup público |
| operation_key | CHAR(64) NOT NULL ascii_bin | Digest canónico de scope/cabinet/kind/target/clave cliente | UNIQUE s453_admin_operation_key; arbitra carreras |
| canonical_request | LONGTEXT NOT NULL | Representación canónica completa con revisión/payload | Se compara para replay; nunca HTTP ni log |
| scope_key / cabinet | VARCHAR120/80 NOT NULL | Identidad acreditada del servidor | Índice scope_key,cabinet,id; toda consulta acotada |
| kind | VARCHAR20 NOT NULL ascii_bin | retry/backfill/resume | Solo retry/backfill son recursos públicos |
| target_id | BIGINT UNSIGNED NULL | IntentId en retry; ID interno comando original en resume | No se interpreta como documento; backfill usa null |
| backfill_id | BIGINT UNSIGNED NULL | Backfill existente enlazado | FK RESTRICT → ra_docproc_storage_backfill.id + índice; no duplicar checkpoint |
| expected_revision | BIGINT UNSIGNED NOT NULL | Revisión solicitada |0 en alta backfill; positiva retry/resume |
| status | VARCHAR20 NOT NULL ascii_bin | accepted/paused al aceptar | Estado de aceptación; GET proyecta avance del recurso subyacente |
| actor_id / request_id | INT /VARCHAR120 NOT NULL | Actor administrativo/correlación servidor | Conservados en replay; no mutables por body |
| created_at / updated_at | DATETIME NOT NULL /NULL | Reloj UTC servidor DB | Salida UTC normalizada por servicio |

## Tablas existentes consultadas o modificadas

| Repository/pieza | Tablas/columnas relevantes | Filtros y acceso | Mutación de453 |
|---|---|---|---|
| AdministrativeReadRepository | ra_docproc_storage_intent: id,scope_key,cabinet,document_id,status,revision,versiones/fechas; ra_ocr_profile_config.profile_key y engine_config_id; ra_ocr_engine_config.id | StorageProcessingStore.Transaction, Rows parametrizadas; COUNT con scope explícito; lista ID DESC | Ninguna |
| AdministrativeOperationRepository | admin_operation; intent.status/revision/lease/content_version; dispatch.status/revision/jobs; policy.mode/paused; ra_docproc_job; ra_ocr_job/ra_office_job.status/error_code | Misma conexión/transacción, bloqueos de filas y CAS; replay por operation_key+payload | Comando + ready/paused + retry_requested; no crea jobs en HTTP |
| BackfillRepository | ra_docproc_storage_backfill: last_document_id,upper_document_id,contadores,revision,estado,lease; tabla gabinete ID | Sesión enlistada del comando; identidad scope/gabinete acreditada; lectura ordenada por ID | Alta o reanudación, preservando avance |
| ReadAuthorizationRepository | system1rut(gabinete,tipo_rut=1,est_rut=1), relacion_usu_grup, permisos_grupos_gabinetes/permisos_usuarios_gabinetes(CONSULTA_IMAGEN), tabla gabinete.ID | IDapperCrudEngine.GetAllAsync parametrizado; alias en catálogo servidor; table solo gabinete devuelto de metadatos | Ninguna; no cachear concesiones |
| TextQueryRepository | últimas intent; ra_ocr_text_chunk o ra_office_text_chunk(chunk_index,page_number,chunk_text,chunk_hash,artifact_id,job_id); dispatch/manifest_file/intent/docproc_job/artifact/job | NOT EXISTS newer con mismo scope/gabinete/documento; joins acreditan manifiesto/job/artefacto; job ready/low_quality; artifact plain_text; LIKE parametrizado ESCAPE ! | Ninguna |
| Store | Allowlist storage policy/audit/manifest/file/intent/link/retention/dispatch/attempt/backfill/admin_operation y tablas OCR/Office/docproc fijas | Provider mysql, alias conocido, ReadCommitted; transacción externa enlistada no se dispone ni confirma | Añade admin_operation a allowlist; causa primaria y rollback secundario |
| PolicyRepository existente (450) | ra_docproc_storage_policy y policy_audit | SaveAsync(expectedRevision,actor,requestId), misma transacción | Esquema previo; escritura y auditoría atómicas reutilizadas |
| DispatchRepository/ResultService | dispatch/jobs/artefactos/enlaces previos | Fencing de lease/revisión; publicación opcional en inspector | retry_requested se consume por worker; ProcessorErrorCode interno añadido |
| AgentContextRepository | Permisos/documento a través de autorizador compartido | Conserva constructor2 argumentos y wrapping read-evidence | Delegación compatible, sin cambio de tabla |

## Concurrencia, atomicidad y replay

Política: comprobar revisión en servicio y volver a compararla dentro de SaveAsync. Solo ganador guarda nueva revisión y auditoría; perdedor409 sin auditoría ficticia. No se altera contrato de almacenamiento anterior.

Comandos: derivar key con dominio storage-admin-command-key-v1 y scope/cabinet/kind/target/clave; derivar payload separado con revisión y payload funcional. Dentro de Store.Transaction buscar replay con bloqueo; si hay equivalente devolverlo sin transición. Si difiere cabinet o canonical_request rechazar409. Si falta, aplicar transición y después insertar comando, confirmando ambos juntos. Si el índice único detecta carrera, rollback y nueva transacción consulta/compara replay; no ignorar duplicate ni asumir mismo payload. La autorización administrativa sigue obligatoria en cada petición, incluido replay.

Retry nuevo requiere intención fallida recuperable, última versión, manifiesto y existencia, sin lease vigente, revisión exacta y fallo hijo de catálogo recuperable (timeouts OCR/Office) o fallo de despacho sin hijos. Hijos queued/processing/retry_pending bloquean. Marca dispatch.retry_requested y mueve intent a ready o paused; conserva todos los IDs de jobs y snapshots. Dispatcher efectúa el intento adicional y mantiene fences. Replay posterior no se invalida por otro cambio físico después de la aceptación original.

Backfill: comando y fila de recorrido se crean en una sesión; resume se enlista en esa misma transacción, conserva last_document_id/upper_document_id/contadores. El comando resume referencia original.Id internamente; statusUrl y operationId públicos permanecen originales. Si gates/política impiden despacho puede seguir paused. No se promete que una pausa interrumpa un proveedor que ya está ejecutándose.

Store captura fallo primario y rollback secundario en DatabaseOperationDiagnostics. result.Success=false conserva result.Cause aunque Dapper no haya lanzado. Un rollback fallido no reemplaza causa principal. Enlist usa recursos prestados y nunca abre otra transacción/commit/rollback para el trabajo enlistado. No existe transacción distribuida entre permisos, DB y archivos; revalidación acota la ventana pero no elimina carreras posteriores a la respuesta.

## Lectura y orden

Candidatos eligen última intención por ID, no la extracción histórica que todavía tenga texto. Consultar permisos y versión antes de reunir coincidencias; revalidar antes de publicarlas. COUNT de chunks es interno para presupuesto, no total público de documentos. Total público se calcula sobre fragmentos coincidentes acreditados, después se pagina. La semántica de acentos/mayúsculas depende del collation instalado; ESCAPE ! conserva %, _ y ! como caracteres literales. Referencia de fragmento deriva del dispatch/artefacto/chunk/hash, no de una ruta física.

Pruebas y hashes históricos en [07](../07-Pruebas.md); presupuesto no es benchmark productivo. No se propone SQL de mantenimiento destructivo ni DROP automático.
