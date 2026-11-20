# Revision local final de SCRUM-246

Revision del arbol de trabajo del 16 de noviembre de 2026. Completa 8.1: alcance Email, compatibilidad, matriz W01..W10 y limitaciones enumeradas. No equivale a aprobar arquitectura de un commit publicado ni a completar 8.2/8.3. [Manifiesto, HEAD locales y hashes](Evidencias/final-local-review/manifest.json).

## Hallazgos corregidos

1. El plan de PRs original excluia cambios de Models/DTOs/Repository, pese a la ampliacion autorizada de adjuntos. design.md ahora incluye la secuencia Models/DTOs, Repository, Services, API y coordinador; Abstractions queda como dependencia sin cambios. Los identificadores publicados pendientes se conservan pendientes.
2. ControladorCorreo devolvia HTTP 403 para EMAIL_ATTACHMENT_ACCESS_DENIED pero no declaraba esa respuesta en ProducesResponseType. Se agrega exclusivamente la declaracion, sin modificar el resultado ni crear endpoints. Las ocho pruebas EmailAttachmentDispatchTests pasan, incluidos HTTP real en Production, correlacion y mensajes sanitizados.
3. El inventario E2E general devuelve 31 referencias documentales y specificCoverageFound=false. Se registra el resultado; no acredita por si solo pruebas de broker ni reemplaza la evidencia real independiente de 20-Worker-Azure-Aislado.md.

## Matriz de revision

| Requisito | Codigo y evidencia revisados | Resultado local |
|---|---|---|
| W01 | ProcesadorMensajeCorreo, RepositorioCorreo.OutboxRecovery; CAS con MySQL real y presupuestos persistidos | Version previa cotejada antes de enviar; adquirente unico |
| W02 | Envelope V1, referencias y cotejo de MessageId/CorrelationId/proveedor con Outbox | Alias viene de configuracion; contenido persistido |
| W03 | ProcesadorMensajeCorreo y settlement del consumidor | ENVIADO/FALLIDO durables; un solo settlement |
| W04 | EmailOutboxRecoveryService, EmailUncertainOutcomeTests, prueba Azure de lock perdido | ENVIANDO vencido pasa a incierto; no se republica para reenviar |
| W05 | EmailProviderResult, clasificacion y diagnostico controlado | Constructor/Deconstruct compatibles; Certimail bloqueado |
| W06 | EffectiveMaxProcessingAttempts/EffectiveMaxDeliveries y MaxDeliveryCount real | Presupuesto no se reinicia al republicar; DLQ comprobada |
| W07 | CreateAsyncScope por callback, token enlazado y cierre acotado | Dependencias scoped por mensaje y opciones validadas |
| W08 | Health checks pasivos, ActivitySource/Meter y diagnostico | Salud local no se presenta como conectividad remota |
| W09 | EmailServiceCollectionExtensions y pruebas de DI repetida | Sin segundo hosted consumer; flags controlados |
| W10 | Contratos documentales compilados, Mermaid y OpenSpec | Documentacion comprobada por la regresion completa |

La preparacion de adjuntos exige contexto y fuente autorizada, scanner, limites, hash y referencia opaca. El manifiesto y las filas se insertan atomicamente mediante el engine existente. El Worker verifica los bytes antes del proveedor; el almacenamiento Email no modifica el gabinete. Lectura de archivos faltantes/corruptos, denegacion, cuarentena y compatibilidad sin adjuntos estan cubiertas por las suites de la regresion. Los adaptadores documentales por tramite permanecen diferidos por decision del usuario.

## Verificacion ejecutada

- Runner tests/EmailRepository.Tests/Run-LocalMySql.ps1, MySQL 8.0.45 en puerto temporal nuevo: **243 aprobadas, 0 fallidas, 2 omitidas, 245 total**. Servidor temporal detenido por el runner; fixture del envio conservado. [TRX](Evidencias/final-local-review/email-mysql.trx).
- Se omiten explicitamente el E2E de host externo de SCRUM-244 y la inspeccion de base desplegada de SCRUM-245. No se cuentan como aprobadas.
- API compilada: 0 errores, 6 advertencias. Esta compilacion precede a la declaracion aditiva HTTP 403; la compilacion posterior del controlador enlazado y sus 8 pruebas paso. [Build](Evidencias/final-local-review/api-build.log), [prueba focal posterior](Evidencias/final-local-review/attachment-http.log). Las ocho se superponen con la suite general y no se suman.
- [Inventario E2E](Evidencias/final-local-review/e2e-inventory.json) ejecutado con npm.cmd --prefix Tools/e2e-agent run e2e:inventory -- --scope SCRUM-246 --format json.

## Limites y gates que permanecen

La ampliacion de adjuntos afecta errores de una API existente: **apiErrorReview.scope debe ser existing_api_errors**, no not_applicable. La tarea 8.2 queda abierta para evidencia ERR-01..08 vinculada al commit definitivo. La ruta Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md citada por el design no existe en este checkout; no se inventa su contenido ni se certifica ese gate sin la fuente normativa. Las reglas backend generales disponibles y los resultados HTTP no reemplazan esa certificacion.

Los HEAD locales no contienen por si solos la implementacion sin commit. Faltan referencias remotas de implementacion, PRs finales, reconstruccion desde esas referencias y CI. Un build de los proyectos principales y el MySQL temporal no equivalen a full_reconstruct aislado. 1.4/1.5/8.2/8.3 permanecen abiertas aunque se haya avanzado su preparacion.

Antes de habilitar adjuntos en general siguen pendientes inventario de todos los consumidores, esquema Email en el destino efectivo, permisos/montaje compartido y despliegue. El ensayo de un solo equipo no certifica almacenamiento entre servidores. Se preservan los envios/DLQ anteriores y la conservacion temporal sin borrado automatico. Certimail pertenece a SCRUM-248, confirmado por lectura de Jira en la conversacion.

Persisten advertencias NU1902/NU1903 de System.Security.Cryptography.Pkcs 9.0.4; no se declara solucionada la deuda de dependencias por pasar las pruebas. Esta revision no modifica credenciales, configura productores de tramites, publica cambios ni cierra Jira.

Estado: **54 completas y 9 pendientes**.
