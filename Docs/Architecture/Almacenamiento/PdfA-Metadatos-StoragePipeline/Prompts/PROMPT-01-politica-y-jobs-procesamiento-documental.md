# PROMPT ARQUITECTONICO - Ticket BE

# SCRUMCORE-[ID] - Politica y jobs de procesamiento documental

# (ENTERPRISE FINAL - StorageEngine + PDF/A + Metadata + Jobs auditables)

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## ROL ESPERADO

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Actua como Arquitecto de Software Senior Backend .NET, especialista en:

- Clean Architecture
- Controller -> UseCase -> Orchestrator -> Repository
- almacenamiento documental
- jobs asincronos
- trazabilidad y reintentos
- consistencia archivo/base de datos
- pruebas unitarias, integracion y regresion
- documentacion tecnica enterprise

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## CONTEXTO

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

El almacenamiento documental actual inicia con upload temporal:

```text
upload-temporal/init
upload-temporal/{ruta}/{archivo}/chunk/{index}
upload-temporal/{ruta}/{archivo}/complete
POST api/gestor-documental/almacenamiento
```

El flujo de almacenamiento ya existe y debe conservarse:

```text
AlmacenarDocumentoUseCase
DocumentStorageOrchestrator
StorageValidationPipeline
StorageDocumentMetadataAnalyzer
StorageIdentityReservationCoordinator
StorageTransactionCoordinator
StoragePhysicalPhaseExecutor
```

Se aprobo la estrategia:

```text
almacenar primero con el flujo actual
crear jobs documentales despues del almacenamiento
procesar PDF/A y metadata embebida por worker
registrar fallas y permitir reintentos
```

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## OBJETIVO

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Implementar la base de politicas y jobs documentales para que el almacenamiento pueda crear trabajos pendientes de:

- conversion PDF/A
- escritura de metadata embebida
- validacion PDF/A

sin ejecutar todavia la conversion real.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## UBICACION DE CAMBIOS

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Services:

- `MiApp.Services\Service\GestorDocumental\AlmacenamientoDocumental\Processing\`
- `MiApp.Services\Service\GestorDocumental\AlmacenamientoDocumental\DocumentStorageOrchestrator.cs`

Repository:

- `MiApp.Repository\Repositorio\GestorDocumental\AlmacenamientoDocumental\Processing\`

Models:

- `MiApp.Models\Models\GestorDocumental\AlmacenamientoDocumental\Processing\`

Docs:

- `Docs/Architecture/Almacenamiento/PdfA-Metadatos-StoragePipeline/`

Tests:

- `tests\TramiteDiasVencimiento.Tests\`

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## CAMBIOS OBLIGATORIOS

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Crear:

- `StorageProcessingPolicy`
- `StorageProcessingJob`
- `StorageProcessingJobStatus`
- `StorageProcessingJobType`
- `IStorageProcessingPolicyResolver`
- `IStorageProcessingJobEnqueuer`
- `IStorageProcessingJobRepository`

Integrar en:

```text
DocumentStorageOrchestrator
  despues de StoragePhysicalPhaseExecutor.ExecuteAsync
```

Regla:

```text
Si el almacenamiento falla, no se crean jobs.
Si el almacenamiento termina OK, se resuelve politica y se crean jobs pendientes.
```

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## REGLAS CRITICAS

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

PROHIBIDO:

- Convertir PDF/A en este ticket.
- Escribir metadata embebida en este ticket.
- Meter logica en el controller.
- Crear jobs antes de confirmar almacenamiento.
- Perder el documento original por falla de job.

OBLIGATORIO:

- Jobs auditables.
- Estados claros.
- IdAlmacen obligatorio.
- RequestId obligatorio.
- Error tecnico persistible.
- Pruebas de no regresion del almacenamiento actual.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## PRUEBAS OBLIGATORIAS

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Casos:

1. Politica sin procesamiento no crea jobs.
2. Politica PDF/A crea job `PDF_A_CONVERSION`.
3. Politica metadata crea job `EMBED_METADATA`.
4. Politica PDF/A + metadata crea dos jobs.
5. Falla almacenamiento no crea jobs.
6. Jobs incluyen `idAlmacen`, `requestId`, `processType`, `status`.
7. Orchestrator conserva respuesta actual.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## DOCUMENTACION OBLIGATORIA

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Actualizar:

- Arquitectura.
- Diagrama de secuencia.
- Modelo de datos.
- Estados.
- Changelog del ticket.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## CRITERIOS DE ACEPTACION

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

✔ Almacenamiento actual sigue funcionando.
✔ Jobs se crean solo post almacenamiento exitoso.
✔ No hay procesamiento pesado en request.
✔ No se modifica el controller.
✔ Existen pruebas unitarias e integracion.
✔ Documentacion actualizada.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## INSTRUCCION FINAL

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Implementar la base de politica y jobs de procesamiento documental respetando el flujo actual de almacenamiento, Clean Architecture y el principio de no regresion.

