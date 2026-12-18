# Observabilidad

La frontera usa TraceIdentifier del host, valida su tamaño/alfabeto y lo comparte en X-Request-Id, meta.RequestId y agentContext.requestId. No confía en un requestId libre del cliente.

La fábrica reutiliza DiagnosticoListadoDocumental: stage, operation, errorCode, metaStatus, durationMs, usuarioId y requestId. Para éxitos se publica documentsReturned. No se registra la excepción, SQL, contenido, credenciales ni alias/radicado en los nuevos eventos. Los resolutores heredados conservan sus eventos existentes y radicadoHash; no se certifica una auditoría global de todo el host.

Los diagnósticos técnicos se proyectan por tipo/código permitido. Scope/configuración común se comunica mediante códigos Storage explícitos. Detalle desconocido permanece null; no se usa un error genérico como causa supuestamente conocida. Causas secundarias disponibles no sustituyen la principal. Pruebas Production: regresion.trx de Evidencias/Continuacion-Final. E2E conserva solo intercambios públicos sanitizados; el log completo del host permanece en .tmp sin versionar.
