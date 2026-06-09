# PROMPT ARQUITECTONICO - Ticket BE

# SCRUMCORE-[ID] - Worker de procesamiento documental y reintentos

# (ENTERPRISE FINAL - Background processing + retry + auditoria)

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## ROL ESPERADO

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Actua como Arquitecto de Software Senior Backend .NET, especialista en:

- workers en .NET
- procesamiento asincrono
- reintentos
- concurrencia
- idempotencia
- observabilidad
- consistencia operacional
- pruebas E2E

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## CONTEXTO

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Ya existen jobs documentales persistidos para:

- PDF/A
- metadata embebida
- validacion PDF/A

Se requiere implementar un worker que procese estos jobs sin bloquear el almacenamiento documental.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## OBJETIVO

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Implementar `StorageDocumentProcessingWorker` para:

- adquirir jobs pendientes
- marcar `RUNNING`
- ejecutar `IDocumentProcessingService`
- marcar `COMPLETED`
- registrar fallas
- programar reintentos
- marcar `FAILED` cuando agota intentos

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## UBICACION DE CAMBIOS

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Services:

- `MiApp.Services\Service\GestorDocumental\AlmacenamientoDocumental\Processing\StorageDocumentProcessingWorker.cs`

Repository:

- `MiApp.Repository\Repositorio\GestorDocumental\AlmacenamientoDocumental\Processing\`

API/Program:

- Registrar worker segun configuracion.

Tests:

- `tests\TramiteDiasVencimiento.Tests\`

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## REGLAS CRITICAS

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

PROHIBIDO:

- Procesar dos veces el mismo job simultaneamente.
- Borrar el documento original si falla.
- Reintentar infinitamente.
- Ocultar errores solo en logs.

OBLIGATORIO:

- Lease/concurrencia segura.
- `attempt_count`.
- `max_attempts`.
- `next_retry_at`.
- `last_error_code`.
- `last_error_message`.
- Observabilidad por intento.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## PRUEBAS OBLIGATORIAS

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Casos:

1. Worker procesa job pendiente.
2. Worker marca `COMPLETED`.
3. Falla transitoria marca `RETRY_PENDING`.
4. Falla definitiva marca `FAILED`.
5. No excede `max_attempts`.
6. Dos workers no toman el mismo job.
7. Job con lock vencido puede reprocesarse.
8. Error queda persistido.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## CRITERIOS DE ACEPTACION

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

✔ Worker registrado.
✔ Jobs se procesan asincronicamente.
✔ Reintentos controlados.
✔ Fallas auditadas.
✔ Documento original preservado.
✔ Pruebas de concurrencia.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## INSTRUCCION FINAL

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Implementar worker asincrono de procesamiento documental con control de concurrencia, reintentos, auditoria y no perdida del documento original.

