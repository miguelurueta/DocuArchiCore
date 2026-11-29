# Cambios técnicos

| Capa | Implementación |
|---|---|
| MiApp.DTOs | Contratos explícitos camelCase de política/pausa, intención/operación y texto/búsqueda. Rechazo de campos JSON desconocidos y validaciones de presencia/rango. Sin alias, scope, SQL, rutas ni actor elegidos por cliente |
| MiApp.Models | Comando administrativo interno, candidatos/fragmentos internos, página administrativa y presupuestos de consulta. FileResult conserva su constructor posicional y añade ProcessorErrorCode interno |
| MiApp.Repository | Registro de comando y transición comparten transacción. Backfill reutiliza alta/reanudación existentes mediante sesión enlistada. Consulta parametrizada de fragmentos OCR/Office y autorización común persistida |
| MiApp.Services | Administración con actor servidor, comprobación pura de versión y consulta autorizada antes de contar/paginar. Catálogo storage reutiliza la factory y sanitización de errores existentes |
| DocuArchi.Api | StorageProcessingController con once rutas autenticadas; filtro local de binding/errores/correlación y DI modular en AddDocumentProcessing |

Las interfaces se mantienen junto a su implementación dentro de `DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud`. No se crea otro repositorio Git. El adaptador histórico AgentContext delega lectura al autorizador común y conserva explícitamente su constructor público de dos argumentos y su envoltura `read-evidence` con causa.

El retry manual marca `retry_requested` y conserva jobs e intentos anteriores. Solo el worker existente consume esa marca para permitir un intento manual adicional aun si se agotó el presupuesto automático. HTTP no ejecuta extracción. Los comandos equivalentes se consultan antes de comprobar una versión física que pudo cambiar después de aceptar la solicitud original; la transacción vuelve a resolver idempotencia y revisión para cubrir carreras.

Al adquirir trabajo recuperado que ya tiene jobs confirmados, el dispatcher restablece `dispatched` mediante las transiciones existentes antes de enlazarlos. Esta condición conserva el fence de lease/revisión de los enlaces y evita que un retry aceptado quede esperando en `ready` pese a tener un job previo. No se relajan los checks de enlaces ni se reescriben snapshots.

El backfill conserva su checkpoint existente. El comando privado `resume` referencia el registro original; la respuesta y Location conservan el operationId público original. No se expone el payload canónico ni la clave privada del registro.

La consulta acepta los tipos de procesador persistidos `ocr`/`office` y los normaliza exclusivamente al seleccionar las dos tablas fijas permitidas. No se interpola una tabla elegida por el usuario. La lectura usa `InspectFileAsync(..., publishLinks:false)` y verificación del conjunto, sin `Admission.IsCurrentAsync`.

Migración aditiva: [preflight](Sql/00-preflight-mysql51.sql), [alta](Sql/01-up-mysql51.sql), [verificación](Sql/02-verificacion-mysql51.sql) y [rollback de aplicación](Sql/03-rollback-aplicacion.md). Las pruebas solo aplican SQL sobre bases propias de fixture.
