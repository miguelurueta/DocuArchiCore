# Revisión arquitectónica SCRUM-422

Revisión del POST `/api/radicacion/estados/{idEstadoRadicado}/cierre`, la extensión aditiva del GET y su persistencia. No se encontraron bloqueantes en el alcance backend inspeccionado.

| Área | Evidencia y decisión |
|---|---|
| Capas y rutas | Controller y DI en API; contratos en DTOs; matriz pura en Models; caso de uso y catálogo en Services; SQL y transacción en Repository. |
| Autorización | Claims validados y alias permitido; relación Gestión/Radicación y propietario leídos con bloqueo. El cliente no aporta identidad ni estado destino. |
| Política | GET y POST comparten matriz pura. Módulo 3 y plantilla/tipo consistentes; no se accede a tareas Workflow. |
| Atomicidad | Gate de cinco tablas InnoDB, columnas de las nuevas tablas, índices/FK y permisos; reserva, UPDATE condicional, auditoría y COMPLETED en una conexión/transacción. |
| Reintentos | Autorización antes de replay y replay antes de exigir estado 0; hash canónico vinculado a usuario, operación y parámetros. Dos solicitudes concurrentes dejan una sola auditoría. |
| Fallos | Causa de proveedor conservada internamente; fallo de rollback separado. Catálogo controlado para respuesta y log, también en Production. |
| Contrato y DI | OpenAPI real documenta ruta, cabecera obligatoria y respuestas; resolución completa desde Program. GET conserva códigos/mensajes/ramas previas y agrega CommandUri. |
| E2E real | LUZ.AGUILERA, Gestión 141 → Radicación 27, radicado 2600576700077/estado 252. Cierre 200, replay 200, nueva intención 409; estado final 2, AuditId 1 e intención COMPLETED únicos. Resto de columnas sin cambios. |

Excepción de ubicación documentada: el filtro `CloseRadicationModelValidationAttribute` permanece junto al único controlador que lo usa. Solo transforma errores de binding a AppResponses antes del filtro predeterminado; no contiene negocio ni persistencia y evita ampliar comportamiento global de APIs existentes.

ERR-01..08 se acreditan en architecture-review.json con rutas, hashes y resultados. Se inspeccionaron las aserciones HTTP, causa interna, rollback físico, secretos extensos y logs correlacionados; no se deduce cumplimiento de una compilación o prompt-review.

Validaciones: 27 pruebas focales aprobadas, E2E real 1/1, build completo 0 errores y 553 advertencias, OpenSpec estricto válido. Resultados en evidencias/implementation-tests.json, evidencias/live-e2e-radicado-2600576700077.json y evidencias/solution-build.json.

Límites: MySQL 5.7 desechable más esquema configurado real; no certificación de ejecución en MySQL 5.1. React fue inspeccionado para referencias al contrato, sin consumidor del nuevo comando localizado; no se modificó ni probó UI. El E2E real usó Development, complementado por pruebas HTTP de errores en Production. Las pruebas no constituyen despliegue ni merge.
