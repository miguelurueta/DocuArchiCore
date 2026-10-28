# Revision previa a publicacion SCRUM-245

Fecha: 2026-10-27. Estado: BLOCKED. Revision del arbol de trabajo actual, no aprobacion de un commit final.

## Validacion ejecutada

- OpenSpec: `openspec validate scrum-245-mensaje-envio-a-cola-servicio-email-serv --strict`: aprobado.
- API: `dotnet build ../DocuArchi.Api/DocuArchi.Api.csproj --no-restore --verbosity quiet /clp:ErrorsOnly`: 0 errores, 6 advertencias.
- Suite: `dotnet test tests/EmailRepository.Tests/EmailRepository.Tests.csproj --no-restore --verbosity quiet --logger 'trx;LogFileName=scrum245-prepublish.trx' --results-directory .tmp/scrum245-prepublish-results`: 84 aprobadas, 0 fallidas, 3 omitidas. TRX local en `.tmp/scrum245-prepublish-results/scrum245-prepublish.trx`.
- Las omisiones corresponden a MySQL real, HTTP autenticado y verificacion DB posterior al reporte HTTP. Esta ejecucion no acredita Azure real.
- Reejecucion con MySQL 8.0.45 desechable mediante `tests/EmailRepository.Tests/Run-LocalMySql.ps1`: 85 aprobadas, 0 fallidas, 2 omitidas (HTTP autenticado y verificacion DB posterior). Evidencia conservada en `Docs/Email/Despacho/Core/SCRUM-245-mensaje-cola/Evidencias/scrum245-prepublish-mysql-2026-10-27.trx`. El servidor temporal se detuvo al finalizar.

## Hallazgos que impiden aprobar la publicacion actual

1. **Recuperacion sin reserva exclusiva ni vencimiento.** `MiApp.Repository/Repositorio/Email/RepositorioCorreo.OutboxRecovery.cs` selecciona EN_COLA, REINTENTO y ENVIANDO sin antiguedad ni lease. `MiApp.Services/Service/Email/Queue/EmailOutboxRecoveryService.cs` actualiza por ID y vuelve a publicar. Varias instancias pueden recuperar el mismo registro; incluso una instancia puede republicar un mensaje que sigue en proceso. Se requiere distinguir publicacion pendiente de procesamiento, reclamar atomicamente y recuperar solo reservas vencidas. Validar concurrencia y recuperacion post-commit.
2. **ACK sin verificar persistencia.** `MiApp.Services/Service/Email/Queue/AzureServiceBusEmailConsumer.cs` ignora el resultado de `ActualizarEstadoOutboxAsync` antes de `CompleteMessageAsync`. Se requiere impedir ACK cuando falla la persistencia y definir idempotencia del proveedor ante reentregas para no reenviar un correo ya enviado. Validar fallo de persistencia y mensaje duplicado.
3. **Registro incompleto de proveedores.** `DocuArchi.Api/Infrastructure/DependencyInjection/EmailServiceCollectionExtensions.cs` usa dos `TryAddScoped<IEmailProvider, ...>`; el segundo no se agrega cuando ya existe el tipo de servicio. Se requiere registro enumerable de ambos adaptadores y prueba de resolucion por codigo. El adapter Certimail debe mantener su bloqueo explicito mientras no exista contrato oficial.
4. **Plan de publicacion incompleto.** `design.md` mantiene Strategy, Final integration PR, Full reconstruct policy y PR Plan en pending. `sync.md` marca satelites con diff funcional como traceability_only. Corregir con diffs y dependencias reales antes de publicar.
5. **Revision historica insuficiente.** `architecture-review.json` describe la revision FROM_EMAIL del 2026-09-17, declara que no es aprobacion para publicacion y describe broker en memoria. El arbol actual incluye Azure, Workers y recuperacion. Renovar revision sobre los commits finales y resolver o justificar E2E autenticado/Azure.

## Estado de los repositorios observado

Models y DTOs estan en main con cambios locales. Repository, Services y API estan en scrum-242-despacho-correo con cambios locales. Core esta en la rama SCRUM-245 con cambios de SCRUM-242/244/245. Separar la entrega mediante commits/rutas revisados; no publicar indiscriminadamente todo el arbol de trabajo ni generar PRs vacios.

No se ejecutaron publicacion, push, merge, despliegue ni cierre Jira durante esta revision. La tarea 8.1 permanece pendiente.


## Seguimiento posterior: correcciones locales verificadas

Los hallazgos originales se conservan arriba como registro historico. Se implementaron actualizacion condicional por estado/intento, plazo de recuperacion y PUBLICADO, control de ACK tras persistencia, reconocimiento de ENVIADO/ENVIANDO, estados de resultado incierto y registro enumerable de proveedores. La suite final con MySQL real aprueba 103 pruebas (0 fallidas, 2 omitidas), incluida reserva entre ocho competidores y proteccion frente a publicador tardio. Consultar architecture-review.json para hallazgos actuales y evidencia. Sigue BLOCKED para publicacion: faltan consumidor Azure corregido, HTTP/DB autenticado, recuperacion MySQL/Azure combinada, tratamiento formal de resultados inciertos/heartbeat y revision del SHA final con plan de PR/CI.
