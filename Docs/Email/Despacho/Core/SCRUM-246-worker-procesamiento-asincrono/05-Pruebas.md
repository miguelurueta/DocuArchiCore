# Pruebas de adjuntos SCRUM-246

> Estado documental 2026-11-18: este documento conserva la evidencia y condiciones de su etapa. Arquitectura vigente: [43-Revision-Arquitectura-Email.md](43-Revision-Arquitectura-Email.md); prueba documental actual: [44-Prueba-Automatica-Documentacion.md](44-Prueba-Automatica-Documentacion.md). La operaci?n local manual y sus l?mites se documentan en [40-Worker-DA-Manual-Verificado.md](40-Worker-DA-Manual-Verificado.md). Las cifras hist?ricas no se suman con las pruebas actuales.


> Continuación 2026-11-05: resultado observado entonces: 204 aprobadas, 0 fallidas y 2 omitidas con MySQL temporal; Node 23 aprobadas. Véase [endurecimiento del Worker](09-Endurecimiento-Worker.md). Los resultados de 178 y 164 descritos después son históricos y no se suman.

> Actualización 2026-11-05: código integrado al proyecto principal; resultado observado entonces: 164 pruebas aprobadas, 0 fallidas y 2 omitidas. Véase [integración y límites](08-Integracion-Proyecto-Principal.md). Las referencias al workspace y pruebas previas que siguen son históricas.

Validación adicional en el servidor histórico MySQL 5.1.37 y API local: [07-Pruebas-Entorno-DA.md](07-Pruebas-Entorno-DA.md). Se conserva separada de la suite xUnit/MySQL 8 descrita aquí; no se suman ambas coberturas como si fueran casos independientes.

Evidencia local de la ampliación de adjuntos; no certifica el cierre de todas las tareas originales W01..W10 del Worker.

## Resultado final

Suite Email con MySQL 8.0.45 en instancia temporal desechable, incluida la preparación de habilitación y scanner: **178 aprobadas, 0 fallidas, 2 omitidas, 180 total**. Las dos omitidas son `Scrum244ApiE2eTests.EnviarCorreo_EndpointReal_PropagaTrazabilidad` y `Scrum245LiveDatabaseTests.VerifyPersistedSenderAndNoDuplicateOutbox`, que requieren entorno externo. No se cuentan como aprobadas.

Resultado preservado en [Evidencias/email-mysql-final.trx](Evidencias/email-mysql-final.trx). Baselines locales, hashes de archivos, cobertura y bloqueos: [Evidencias/implementation-manifest.json](Evidencias/implementation-manifest.json). Los cambios están en worktrees locales y no se representan como commits publicados.

## Cobertura nueva

| Prueba | Resultado observado |
|---|---|
| EmailAttachmentStoreTests | Copia independiente que sobrevive a cambio del origen y nueva instancia del store; detección de eliminación/alteración; contexto de empresa/usuario/alias/proceso/entidad; nombres y referencias peligrosas; permiso insuficiente; rechazo del scanner; límite durante copia. |
| EmailAttachmentDispatchTests | Manifiesto y filas se entregan a la operación atómica antes de cola; conflicto con otra versión bajo la misma clave; denegación sin persistir; fallo atómico sin publicar; flag deshabilitado sin leer copias. |
| ProductionHttpPreservesSanitizedCauseAndCorrelation | Tres llamadas HTTP reales a Kestrel en Production, controlador y servicio reales, dependencias simuladas: 403 por contexto rechazado, 500 por timeout y 503 por scanner no disponible. Se comprueban Code, Stage, TechnicalCode, requestId visible y correlacionado en logs, sin canarios de secretos/rutas. No es una prueba contra el host desplegado. |
| EmailAttachmentWorkerTests | Conjunto incompleto/alterado sin proveedor; fallo permanente frente a transitorio; escritura durable antes de confirmación; bytes reales en EmailMessage.Attachments del SDK Azure simulado; ruta legacy no omite adjuntos; idempotencia en modo no estricto. |
| EmailAttachmentMySqlAssertions | DDL real, cuarto INSERT fallido con rollback de todas las tablas, consulta de hash/cantidad, FK restrictiva, UNIQUE de orden y recorrido prepare → DB → Worker → rechazo confirmado → reintento con los mismos bytes después de cambiar/quitar el origen. Proveedor simulado; DB, store y Worker reales. |

Se agregaron 36 casos unitarios/HTTP/SDK/protocolo al conjunto y aserciones de integración dentro del fixture MySQL existente. El scanner se probó con un daemon TCP sintético: bytes exactos, respuesta limpia, detección, MIME falso y prohibición de un daemon remoto no autenticado. No se afirma análisis antivirus real. No se simula Dapper en las comprobaciones MySQL.

## Comandos ejecutados

Desde `.tmp/scrum246-workspace/DocuArchiCore`:

```powershell
dotnet test tests/EmailRepository.Tests/EmailRepository.Tests.csproj --filter 'FullyQualifiedName~EmailAttachment'

& tests/EmailRepository.Tests/Run-LocalMySql.ps1 `
 -MySqlBin "$env:TEMP/email-mysql-8.0.45/mysql-8.0.45-winx64/bin"

dotnet build ../DocuArchi.Api/DocuArchi.Api.csproj

node Tools/documentation-tests/validate-attachment-diagrams.mjs

openspec validate scrum-246-envio-correo-decide-llama-proveedor-emai --strict
```

La exportación de símbolos con `SCRUM244_EXPORT_SYMBOLS`/`SCRUM245_EXPORT_SYMBOLS` se usó solo para generación. La suite final se ejecutó sin esas banderas y validó los inventarios y diagramas de los componentes compartidos. El validador nuevo comprobó sintaxis Mermaid de cuatro diagramas; no certifica fidelidad completa de comportamiento ni completa por sí solo W10.

## Límites y hallazgos de seguridad

- No se envió correo remoto real ni se activó un consumidor productivo.
- Certimail sigue bloqueado; no se declara probado ni implementado su protocolo.
- No se aplicó la migración a la base de negocio. Solo se ejecutó sobre MySQL desechable.
- Los adaptadores autorizados de los trámites y el scanner real siguen como dependencias; los defaults deniegan. Falta validación de permisos de envío y selección documental en cada trámite concreto.
- La persistencia física compartida, restauración tras pérdida del host, ACL/cifrado y política de retención/limpieza requieren validación operativa antes de habilitar.
- La compilación reporta vulnerabilidades en dependencias existentes: `System.Security.Cryptography.Pkcs` 9.0.4 y `SSH.NET` 2023.0.0. No se introdujeron paquetes en este cambio. No se declara el sistema libre de vulnerabilidades; su actualización requiere revisar los consumidores correspondientes.
- El gabinete no tiene cambios en ninguno de sus servicios/repositorios. El diff runtime está limitado a Email, su composición y el motor Dapper que ejecuta la transacción Email.

## Reconstruccion local aislada — 2026-11-16

Tarea 1.5 completada: siete HEAD baseline archivados, 600 archivos superpuestos con hashes y dependencias SDK/engine verificadas. Infraestructura existente: test-reconstructed-workspace.ps1 y Run-LocalMySql.ps1. Node 23/23, contratos compilados 13/13, Core/API Release sin errores, MySQL temporal 247 aprobadas / cero fallidas / dos omitidas. Suites superpuestas no sumadas. Inventario E2E: 31 referencias documentales, specificCoverageFound=false; transporte Azure se acredita con su evidencia separada. No equivale a reconstruccion de commits remotos finales. Detalle y resultados: 22-Reconstruccion-Aislada.md y Evidencias/reconstruction-local/.
