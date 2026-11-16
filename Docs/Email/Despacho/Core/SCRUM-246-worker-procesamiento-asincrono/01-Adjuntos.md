# Adjuntos opcionales — ampliación SCRUM-246

> Actualización 2026-11-05: código integrado al proyecto principal; resultado actual: 164 pruebas aprobadas, 0 fallidas y 2 omitidas. Véase [integración y límites](08-Integracion-Proyecto-Principal.md). Las referencias al workspace y pruebas previas que siguen son históricas.

Se implementa una capacidad común de copias independientes para correo. El gabinete y sus procesos permanecen sin cambios. El alcance original del Worker W01..W10 se conserva en OpenSpec y no se considera completado por esta ampliación.

## Comportamiento

1. Un productor confiable selecciona los documentos y llama `IEmailAttachmentStore.PrepareAsync` con identidad autenticada, empresa, alias y operación de negocio.
2. `IEmailAttachmentSource.OpenAuthorizedAsync` debe acreditar permiso para enviar el documento y abrir la versión seleccionada. La existencia del documento, permiso general de lectura o un usuario positivo no sustituyen esta autorización.
3. Se copia el contenido con un límite durante la lectura, SHA-256 y escritura nueva sin sobrescritura. El scanner debe validar contenido, MIME y seguridad. Solo después se devuelve una referencia opaca.
4. El despacho recibe `Adjuntos: [referencias]`; coteja contexto y verifica las copias. Registra Outbox, reserva, estado, manifiesto y filas de adjuntos en una transacción. La cola V1 conserva únicamente el identificador del Outbox.
5. El Worker adquiere el CAS existente y verifica cantidad, manifiesto, tamaño y hash de todos los archivos. Azure recibe los bytes ya verificados mediante `IEmailAttachmentProvider` y los agrega a `EmailMessage.Attachments`.
6. La aceptación se persiste antes del ACK. Reintentos recuperan las mismas referencias. Cambiar el conjunto requiere otra operación; la misma clave con otra huella produce conflicto.

Sin adjuntos se conserva la ruta antigua de registro y envío, sin consultar la tabla nueva. Se mantiene la huella de idempotencia de correos antiguos. Las nuevas columnas de Outbox tienen defaults 0/null.

## Estado de habilitación

**Alcance ajustado por el usuario:** la conexión de los documentos y permisos de cada trámite queda diferida hasta definir su arquitectura. La entrega actual conserva el motor común y la opción de conectarlo posteriormente mediante `IEmailAttachmentSource`. No se requiere implementar ahora esas asociaciones para entregar esta capacidad base.

Su habilitación futura sí exige un adaptador autorizado. Mientras no exista, el origen permanece denegado y el flujo sin adjuntos continúa disponible. La conexión posterior puede requerir implementar el adaptador además de configurar y habilitar el flujo; no es una pantalla ni una regla documental ya construida.

La opción `EmailDispatch:Attachments:Enabled` es false por defecto. Se entrega código y DDL de Email, no una activación productiva ni una migración ejecutada sobre la base habitual.

`DeniedEmailAttachmentSource` y `DeniedEmailAttachmentScanner` son defaults cerrados: no permiten preparar archivos. Se deben registrar adaptadores autorizados y scanner aprobado antes de habilitar productores. No existe endpoint nuevo de preparación ni se acepta una ruta suministrada por HTTP.

| Trámite | Integración futura fuera del alcance actual |
|---|---|
| RESPUESTA_CORRESPONDENCIA | Selección del documento definitivo y anexos, permiso de envío y correspondencia entre usuario de aplicación e identidad documental. `ra_anexos_respuesta` permite localizar anexos, pero no acredita permiso por sí sola. |
| RADICACION_SALIDA | Confirmar almacenamiento y asociación documental de ese flujo; proveer adaptador autorizado. |
| ENVIO_DOCUMENTO_OFICIAL | Confirmar origen documental, versión definitiva y autorización de envío; proveer adaptador. |

La revisión acotada encontró `IAgentContextEvidenceRepository.CanReadAsync` para lectura del gabinete, con identidad `IdUsuarioDa`. No se equipara automáticamente con `usuarioid`/`uid` ni se usa como permiso para envío externo. `VisualizacionDocumentoService` produce referencias temporales en memoria: no se usan para el Worker.

## Dependencias y despliegue

1. Revisar el DDL de [Database/001-adjuntos-correo.sql](Database/001-adjuntos-correo.sql) contra el esquema destino y aplicar una sola vez con consumidores detenidos. Solo toca tablas Email. Los CHECK requieren MySQL >= 8.0.16.
2. Desplegar Models, DTOs, Repository, Services y API coordinadamente. Actualizar **todos** los consumidores pertinentes antes de crear correos con adjuntos. V1 no protege frente a Workers antiguos que omitan las filas nuevas.
3. Provisionar una carpeta persistente exclusiva de Email, existente y accesible desde API y todos los Workers con la misma ruta y contenido. Fuera de gabinete, temp y webroot. No se crea automáticamente si desaparece. Verificar reinicio de host, montaje compartido, backup, restauración y capacidad.
4. Restringir ACL: preparación crea archivos nuevos; lectura del Worker no debe tener permisos para sobrescribir ni borrar copias. El store rechaza referencias con rutas/URL y reparse points observados. Las ACL deben impedir cambios concurrentes de directorios; estas comprobaciones no reemplazan la seguridad del volumen.
5. Registrar origen autorizado y scanner; probar el recorrido de cada trámite. Confirmar límites/formatos reales del proveedor y ajustar la política local.
6. Definir retención y limpieza controlada; solo entonces habilitar productores/flag. No hay activación automática por crear la tabla.

## Conservación y limpieza

Las copias no tienen TTL ni se borran automáticamente al enviar o fallar. Una preparación fallida limpia únicamente sus archivos nuevos. Un fallo o timeout de base de datos no permite borrar copias: pudo haberse confirmado la transacción.

La política operativa de retención, reconciliación de huérfanos y eliminación posterior sigue pendiente. Debe verificar estado, referencias en todos los correos, operaciones concurrentes y retención antes de borrar. La ausencia de borrado prioriza disponibilidad, pero requiere vigilancia de capacidad y no constituye una solución de limpieza terminada.

## Riesgos y límites

- SHA-256 detecta discrepancias; no protege si un actor puede modificar tanto el archivo como los metadatos en DB. Se requieren permisos mínimos, auditoría y protección del volumen.
- Las claves foráneas impiden huérfanos de correo y restringen borrado del padre; no impiden DELETE directo del adjunto. El manifiesto detecta la desaparición; la cuenta de runtime no debe poder modificar relaciones comprometidas.
- `MaxEncodedMessageBytes` es un presupuesto local conservador con Base64 y margen de sobre, no una certificación del límite remoto. No se sustituyen archivos por enlaces.
- El DDL conserva `utf8` por la convención solicitada; se rechazan nombres con caracteres suplementarios UTF-16 para evitar fallos de inserción. Una ampliación a utf8mb4 se evaluaría separadamente.
- Certimail sigue sin contrato oficial y permanece bloqueado. No se declara soporte funcional ni evidencia certificada de adjuntos para ese proveedor.
- El SDK devuelve aceptación inicial (`WaitUntil.Started`), no entrega al buzón. No se afirma exactly-once.

## Documentación previa

Se amplían componentes descritos en [SCRUM-242](../SCRUM-242-servicio-despacho-correo/01-Resumen.md), [SCRUM-244](../SCRUM-244-controlador-correo/01-Resumen.md) y [SCRUM-245](../SCRUM-245-mensaje-cola/01-Resumen.md). Sus inventarios compartidos se actualizan por firmas; las evidencias históricas se conservan.
