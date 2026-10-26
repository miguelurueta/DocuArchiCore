# Observabilidad y diagnóstico

Servicio registra stage, operation, errorCode, metaStatus, durationMs, usuarioId pertinente y requestId. Nunca registrar response.data, correo, nombres, radicado, HTML, tokens, connection strings o excepción cruda. El model binding inválido del nuevo controller conserva envelope y correlación sin modificar otros controllers.

Respuesta HTTP de error contiene Code público estable y UserMessage funcional; message conserva el código de este contrato nuevo. meta.Metadata aporta Stage, Operation y TechnicalDetail controlados, más TechnicalCode cuando la causa está disponible. Reutiliza clasificador existente de proveedores y conserva la cadena interna desde QueryResult/DatabaseOperationDiagnostics sin serializarla. No hay rollback/compensación porque no hay transacción de escritura; no se inventan fallos secundarios.

Las pruebas ejecutan el pipeline MVC/autorización/serializador en configuración Production con identidad de prueba; observan correlación de cuerpo/header/logs y ausencia de sentinels sensibles. Una prueba adicional combina HTTP Production del harness con servicio/repositorios/datos reales de Development, sin login/JWT real. Esto no certifica configuración ni comportamiento de la base productiva.

No depender de stdout ni páginas Development para que el consumidor vea diagnóstico seguro en Network. No se promete salida de Console del navegador porque React no se modifica.

También se ejecutó un E2E independiente contra API local y login/JWT reales en Development: 200 autorizado, recarga, 409 y 401. Su reporte solo registra escenario/estado y no conserva token, correo, nombre o radicado. La instancia temporal fue detenida al finalizar.
