# Observabilidad — SCRUM-508

El error HTTP y el log comparten requestId; X-Request-Id coincide con meta.RequestId. Cada fase se expresa con stage: auth/request/identity/read/transaction, y operation describe la actividad controlada. Se registran errorCode, metaStatus, durationMs y usuarioId solo cuando se acreditó el propietario.

PreferenciaSidebarErrorResponseFactory registra una plantilla estructurada sin pasar la excepción al logger. La causa permanece en memoria mediante Cause/InnerException/DatabaseOperationDiagnostics; rollback y liberación son secundarios cuando ya existe causa principal. CommitAttempted/CommitConfirmed permiten distinguir el resultado incierto.

HTTP Production publica Stage/Operation/TechnicalDetail y clasificación conocida disponible; se omite TechnicalCode cuando se desconoce la causa. Resultado fallido puede conservar EngineErrorCode/AffectedRows. La lista permitida precede al truncado. No registrar SQL, body, token, conexión, ex.Message, stack, rutas ni datos personales.

Pruebas: FallosProductionPublicanDiagnosticoSeguroYCausaCorrelacionada verifica la correlación y ausencia de valores privados; PreferenciaSidebarFallosTests separa causas; FalloRealDelMotorConservaCausaHastaHttpSinConfundirAusencia acredita propagación real en MySQL 5.1.37. Véase [resultados](07-Pruebas.md).
