# Cambios técnicos

| Repositorio | Implementación |
|---|---|
| MiApp.Models | `Models/Radicacion/Terminar/CloseRadicationModels.cs`: comando confiable, resultado, fallo tipado y matriz pura compartida. |
| MiApp.DTOs | `DTOs/Radicacion/Terminar/CloseRadicationDtos.cs`: request de dos campos y respuesta pública. JSON no declarado se rechaza. |
| MiApp.Repository | `Repositorio/Radicacion/Terminar/CloseRadicationRepository.cs` y `CloseRadicationTopologyGate.cs`: sesión MySQL, locks, replay y escrituras atómicas mediante QueryOptions y motor V2. |
| MiApp.Repository | `Repositorio/DataAccess/DapperCrudEngine.cs`: conserva excepción en `QueryResult.Cause` interno; no cambia campos públicos ni el mensaje existente. |
| MiApp.Services | `Service/Radicacion/Terminar/CloseRadicationService.cs`, `Errors/CloseRadicationErrors.cs`: validación, hash canónico, política, mapeo, diagnóstico y logs seguros. El GET utiliza la matriz pura y agrega CommandUri para cierre. |
| DocuArchi.Api | `Controllers/Radicacion/Terminar/CloseRadicationController.cs`: borde HTTP, claims y validación del modelo; composición en la extensión DI existente. |
| DocuArchiCore | Pruebas, runner real, evidencia, documentación y coordinación OpenSpec. |

El gate verifica InnoDB en estado, relación de usuario, tipo documental, idempotencia y auditoría; comprueba contrato de columnas nuevas, PK e índices, FK y privilegios efectivos de cuenta. Un proveedor distinto de MySQL falla cerrado. No se convierten motores ni se ejecutan migraciones desde la API.

La transacción ReadCommitted bloquea relación, estado e intención. Para una escritura nueva también bloquea tipo documental, evalúa la matriz y vuelve a comprobar topología antes de reservar. La actualización condicional exige propietario, clasificación y estado original. Reserva, UPDATE, auditoría y COMPLETED comparten conexión/transacción. El commit incierto se informa mediante código técnico controlado; el cliente debe reintentar con la misma llave.

La clave pública y el hash no se registran en logs. Canonicalización SHA256 con campos ordenados: estado, usuario Gestión, operación, policyVersion y confirmed. COMPLETED no expira. La auditoría se inserta una sola vez. Un fallo secundario de rollback se conserva separado de la causa original.

Traspaso satélite obligatorio: aplicar ERR-01..08, inspeccionar serialización y consumidor, conservar causas internas sin exponerlas, verificar Production y registrar evidencia ligada a los commits finales antes de publicar. No se ha aprobado todavía `architecture-review.json.apiErrorReview`.
