# Diagnostico y correlacion

El repositorio no escribe logs de contenido ni devuelve HTTP. EjecutarTransaccionAsync usa DatabaseOperationDiagnostics con operacion solicitud-contexto.transaccion, causa principal, CommitAttempted/CommitConfirmed y causas secundarias bajo solicitud-contexto.rollback. DatabaseOperationDiagnosticException tiene mensaje controlado y mantiene InnerException privado. Un resultado fallido sin causa sigue sin causa: no se fabrica informacion del proveedor.

Cancelacion durante la transaccion revierte y propaga OperationCanceledException con token y diagnostico interno; no se traduce a exito ni a HTTP 499. La comprobacion previa puede lanzar antes de abrir conexion. La apertura de conexion ocurre antes del try transaccional: si falla conserva excepcion del proveedor, no hay transaccion que revertir. Una futura frontera debe sanitizarla sin serializarla.

EventoOrigen y claves canonicas aportan idempotencia interna, no sustituyen RequestId HTTP. El indexador debe enlazar su correlacion/actor con sus logs seguros. Esta fase no promete logs de correlacion HTTP de nuevas escrituras ni inventa identidad de usuario en la base. La respuesta existente sigue correlacionada segun SCRUM-431.

Las pruebas conservan entradas/salidas y metadatos de tablas de su scope, sin credenciales ni texto de CORRESPO/OCR. Las causas tecnicas originales solo se inspeccionan en servidor/tests de diagnostico, nunca se serializan como evidencia de errores del proveedor.
