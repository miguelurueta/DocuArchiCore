# Cambios técnicos

| Repo | Ubicación | Pieza | Responsabilidad | Entradas | Salida | Alcance |
|---|---|---|---|---|---|---|
| Models | Models/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud | StorageProcessingAdmission y Options | contrato interno versionado | política y archivos esperados | snapshot v2 | sin cambios DTO |
| Models | Models/GestorDocumental/AlmacenamientoDocumental/Core | StorageContext | transportar admisión del request | admisión preparada | contexto compartido | solo memoria del recorrido |
| Repository | Repositorio/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud | Store.Enlist | usar recursos del caller | scope, conexión, transacción | sesión | sin commit/rollback/dispose propios |
| Repository | misma ruta | IntentRepository | admisión, páginas, cancelación y vínculo de job | identidad/revisión/cursor | filas afectadas | SQL parametrizado, motor existente |
| Services | Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud | AdmissionService | preparar/confirmar/recuperar/validar vigencia | contexto y políticas | intención/manifiesto/decisión | no ejecuta OCR |
| Services | Service/GestorDocumental/AlmacenamientoDocumental | coordinador, orchestrator y fase física | enganchar ciclo transaccional y compensación | contexto | respuesta existente | guarda causa primaria |
| Services | misma ruta Errors/Observability | factory/timer/use case | proyección segura y correlación | fallo interno | diagnóstico HTTP seguro | sin ex.Message al log en fronteras modificadas |
| Services | Service/DocumentProcessing/Ocr/Artifacts | lector OCR | rechazar texto de job no vinculado o contenido cambiado | job almacenado | disponible/indisponible | guardia compartida de sus modos de lectura |
| API | Infrastructure/DependencyInjection y HostedServices | extensión/host OCR existentes | scope y cursor por tick | opciones | página reconciliada | sin otro worker |
| Core | tests/TramiteDiasVencimiento.Tests | tests de admisión/HTTP | observar comportamiento | fixtures aislados/fallos inyectados | TRX | no certifica E2E vivo completo |

## Persistencia y esquema

No se añade tabla ni columna. Se reutiliza `ra_docproc_storage_intent.policy_snapshot` (LONGTEXT) como envelope v2 con contrato explícito. Los registros antiguos no se reinterpretan como planes recuperables. El manifiesto confirmado y sus archivos siguen en las tablas de SCRUM-450.

Envelope: `Version=2`, `Policy` (habilitación/pausa/perfil/versiones/límites/revisiones), `RelativeDirectory`, `RequiredXml`, `Files[]` (Ordinal, LogicalFileId, FileHash SHA256, SizeBytes). Nunca contiene raíz absoluta, credenciales, contenido documental, idSolicitud ni decisiones de autorización de lectura.

La raíz se vuelve a resolver desde metadatos del servidor. Los nombres relativos se validan; se rechazan traversal, ADS y reparse points. El plan esperado no acredita confirmación; solo la verificación completa permite registrar manifiesto/materializar.

El cursor se expresa con AdvancedFilters y su valor también en RawParameters: el motor actual no enlaza AdvancedFilter.Value automáticamente. La prueba DB real detectó esa diferencia y ahora verifica páginas cuyos miembros cambian de estado.

## Transacciones y fallos

Preparación/hashes fuera de la transacción documental; escritura de admisión inmediatamente antes de su commit. La reserva previa de identidad mantiene su compensación si falla preparación. Confirmación usa persistencia posterior idempotente y no convierte un documento guardado en fallo OCR. CancelAtomic bloquea la fila y excluye materialización; si no puede garantizar cancelación, no se destruyen bytes ni registro documental: queda recuperación pendiente, con el fallo principal preservado.
