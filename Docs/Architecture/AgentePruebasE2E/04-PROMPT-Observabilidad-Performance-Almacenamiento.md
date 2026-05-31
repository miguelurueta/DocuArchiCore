# Prompt 4: Observabilidad y performance del almacenamiento documental

## Objetivo

Implementar instrumentacion tecnica de performance para el endpoint:

```text
POST /api/gestor-documental/almacenamiento
```

Controller:

```text
D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api\Controllers\GestorDocumental\AlmacenamientoDocumental\AlmacenamientoDocumentalController.cs
```

El objetivo NO es quitar reglas de negocio ni simplificar el flujo funcional.

El objetivo es medir con precision cada etapa interna para explicar y mejorar la latencia observada en pruebas reales de concurrencia.

## Contexto de prueba real

El agente E2E ejecuto pruebas reales de carga ligera sobre almacenamiento documental:

```powershell
npm.cmd --prefix Tools/e2e-agent run flow:load -- --target almacenamiento --input-file reports\...\inputs.json --users 20 --iterations 3 --allow-mutations
```

Resultados observados:

- `300/300` requests exitosos.
- `0` errores.
- `0` HTTP 500.
- `0` timeouts.
- `0` rate limit.
- El endpoint critico fue `POST /api/gestor-documental/almacenamiento`.
- p95 observado entre `10s` y `12.8s`.
- promedio observado entre `6.8s` y `8.6s` para el POST final.

Interpretacion inicial:

- La API es funcionalmente estable.
- Existe degradacion/cola bajo concurrencia sobre el mismo gabinete y expediente.
- Se sospecha contencion por locks/transaccion/expediente/XML.

## Alcance

Implementar observabilidad por etapa en el flujo:

```text
Controller -> UseCase -> Orchestrator -> Validation -> Metadata -> Transaction -> Physical -> XML expediente
```

Repositorios/rutas relevantes:

```text
DocuArchi.Api\Controllers\GestorDocumental\AlmacenamientoDocumental\AlmacenamientoDocumentalController.cs
MiApp.Services\Service\GestorDocumental\AlmacenamientoDocumental\AlmacenarDocumentoUseCase.cs
MiApp.Services\Service\GestorDocumental\AlmacenamientoDocumental\DocumentStorageOrchestrator.cs
MiApp.Services\Service\GestorDocumental\AlmacenamientoDocumental\Validation\StorageValidationPipeline.cs
MiApp.Services\Service\GestorDocumental\AlmacenamientoDocumental\Metadata\IStorageDocumentMetadataAnalyzer.cs
MiApp.Services\Service\GestorDocumental\AlmacenamientoDocumental\Transaction\StorageTransactionCoordinator.cs
MiApp.Services\Service\GestorDocumental\AlmacenamientoDocumental\Identity\StorageIdentityAllocator.cs
MiApp.Services\Service\GestorDocumental\AlmacenamientoDocumental\Physical\StoragePhysicalPhaseExecutor.cs
MiApp.Services\Service\GestorDocumental\AlmacenamientoDocumental\ExpedienteXml\ExpedienteIndiceXmlService.cs
MiApp.Services\Service\GestorDocumental\AlmacenamientoDocumental\ExpedienteXml\ExpedienteIndiceXmlWriter.cs
```

## Fuera de alcance

NO implementar todavia:

- cambio funcional de reglas de negocio.
- eliminacion de pasos obligatorios.
- cambio de contrato del frontend.
- cambio de response API.
- colas/background jobs.
- OpenTelemetry obligatorio.
- Application Insights obligatorio.
- cambios de indices DB sin evidencia.
- reduccion de aislamiento transaccional sin analisis.
- optimizacion XML sin medicion previa.

## Principio obligatorio

Primero medir. Luego optimizar.

No aplicar optimizaciones a ciegas.

El primer entregable debe permitir responder:

- cuanto tarda cada etapa;
- que etapa explica el p95;
- si la espera ocurre antes, durante o despues de la transaccion;
- si el cuello esta en DB, filesystem, XML o validacion;
- si hay contencion por gabinete, disco o expediente.

## Reglas tecnicas

Usar inicialmente:

- `ILogger<T>`.
- `Stopwatch`.
- logs estructurados.

No agregar dependencias externas salvo aprobacion explicita.

No exponer:

- rutas fisicas completas en logs funcionales;
- JWT;
- password;
- connection strings;
- stacktrace en response;
- datos sensibles de documentos.

Los detalles tecnicos completos deben quedar solo en logs internos controlados.

## Correlation obligatoria

Todo log de performance debe incluir:

- `requestId`
- `stage`
- `durationMs`
- `nombreGabinete`
- `usuarioId`
- `idAlmacen` cuando exista
- `idExpediente` cuando exista
- `disco` cuando exista
- `carpeta` cuando exista

Ejemplo:

```text
StoragePerf requestId={RequestId} stage={Stage} durationMs={DurationMs} nombreGabinete={NombreGabinete} usuarioId={UsuarioId} idAlmacen={IdAlmacen} idExpediente={IdExpediente}
```

## Etapas obligatorias a medir

### Controller

Medir:

- duracion total del endpoint `POST /almacenamiento`.
- validacion claims.
- feature flag `StorageEngineV2`.
- llamada a use case.

Stage sugeridos:

```text
api.total
api.claims
api.featureFlag
api.useCase
```

### UseCase

Medir:

- validaciones iniciales.
- `EnsureCompletedAsync`.
- construccion de command/context.
- llamada a orchestrator.

Stage sugeridos:

```text
usecase.total
usecase.basicValidation
usecase.ensureUploadCompleted
usecase.contextBuild
usecase.orchestrator
```

### Orchestrator

Medir:

- validation pipeline.
- metadata analyzer.
- transaction coordinator.
- physical phase executor.
- compensation si aplica.

Stage sugeridos:

```text
orchestrator.total
orchestrator.validation
orchestrator.metadata
orchestrator.transaction
orchestrator.physical
orchestrator.compensation
```

### Validation Pipeline

Ya existe medicion total. Extender para medir cada validator individual:

- `RequestStructureValidator`
- `DocumentoValidator`
- `CamposValidator`
- `TipoAlmacenamientoValidator`
- `ReglasBasicasValidator`
- `PreindexValidator`
- `GabineteRequiredFieldsValidator`
- `StorageOptionsValidator`
- `TrdRulesValidator`
- `ExpedienteUnidadRulesValidator`

Stage sugerido:

```text
validation.{ValidatorName}
```

### Metadata Analyzer

Medir:

- verificacion de existencia de archivo.
- calculo de tamanio.
- lectura de paginas PDF.
- fallback de paginas declaradas.

Stage sugeridos:

```text
metadata.total
metadata.fileExists
metadata.fileSize
metadata.pageCount
metadata.pageFallback
```

### Transaction Coordinator

Medir cada bloque interno:

```text
transaction.total
transaction.openConnection
transaction.begin
transaction.identityReserve
transaction.lockSystem1
transaction.lockDiskQuota
transaction.updateSystem1
transaction.updateDiskQuota
transaction.resolveDescriptors
transaction.insertGabinete
transaction.insertInventario
transaction.expedienteUnidad
transaction.updateGabineteMetadata
transaction.ensureTipoDocumento
transaction.indiceElectronico
transaction.workflowLog
transaction.commit
transaction.rollback
```

Especialmente medir antes/despues de locks:

- `LockByGabineteAsync`
- `LockDiskStatusAsync`
- `LockByIdAsync` expediente legacy
- `LockExpedienteAsync`

### Physical Phase

Medir:

```text
physical.total
physical.buildFilePlan
physical.copyFile
physical.buildXml
physical.writeXml
physical.updateExpedienteXml
physical.compensation
```

### XML indice expediente

Medir:

```text
xmlIndice.total
xmlIndice.getRoute
xmlIndice.buildModel
xmlIndice.loadXml
xmlIndice.findParent
xmlIndice.nextOrder
xmlIndice.appendNode
xmlIndice.writeTemp
xmlIndice.replaceFile
xmlIndice.deleteBackup
```

## Utilidad recomendada

Crear una utilidad pequena para evitar duplicacion de `Stopwatch`.

Ejemplo conceptual:

```csharp
public sealed class StorageStageTimer
{
    public static async Task<T> MeasureAsync<T>(
        ILogger logger,
        string stage,
        StoragePerfContext context,
        Func<Task<T>> action)
}
```

Tambien puede hacerse con metodos privados por clase si se prefiere menor abstraccion.

Requisitos:

- no ocultar excepciones;
- siempre loguear duration en `finally`;
- no cambiar resultado funcional;
- no cambiar contrato API;
- no tragar errores.

## Formato de logs

Usar logs estructurados:

```csharp
_logger.LogInformation(
    "StoragePerf requestId={RequestId} stage={Stage} durationMs={DurationMs} nombreGabinete={NombreGabinete} usuarioId={UsuarioId} idAlmacen={IdAlmacen} idExpediente={IdExpediente}",
    context.RequestId,
    "transaction.identityReserve",
    sw.ElapsedMilliseconds,
    context.NombreGabinete,
    context.UsuarioId,
    idAlmacen,
    idExpediente);
```

Para errores:

```csharp
_logger.LogError(
    ex,
    "StoragePerfError requestId={RequestId} stage={Stage} durationMs={DurationMs}",
    requestId,
    stage,
    sw.ElapsedMilliseconds);
```

## No cambiar contrato frontend

El response actual debe mantenerse:

- `success`
- `message`
- `data`
- `errors`
- `meta` si ya aplica

No agregar informacion de performance al response salvo que exista una decision explicita.

La observabilidad debe ir por logs.

## Pruebas obligatorias

Agregar o ajustar pruebas para validar:

- el flujo sigue retornando `AppResponses` compatible;
- errores siguen mapeando igual;
- no se exponen rutas fisicas en responses;
- los wrappers de medicion no consumen excepciones;
- las etapas loguean `durationMs`;
- no se rompe DI;
- no se rompe build.

Ejecutar:

```powershell
dotnet build
dotnet test
```

Si no existe suite aplicable, documentar:

- build ejecutado;
- tests no ejecutados y motivo;
- validacion manual recomendada.

## Prueba de performance posterior

Despues de implementar instrumentacion, repetir:

```powershell
npm.cmd --prefix Tools/e2e-agent run flow:load -- --target almacenamiento --input-file reports\...\inputs.json --users 20 --iterations 3 --allow-mutations
```

Recolectar logs por `requestId` y construir una tabla:

```text
stage                              avgMs   p95Ms   maxMs
api.total
usecase.ensureUploadCompleted
orchestrator.validation
orchestrator.metadata
orchestrator.transaction
transaction.identityReserve
transaction.expedienteUnidad
transaction.indiceElectronico
orchestrator.physical
physical.updateExpedienteXml
xmlIndice.replaceFile
```

## Criterios de aceptacion

- El endpoint mantiene contrato actual.
- No se eliminan reglas de negocio.
- No se cambia comportamiento funcional.
- Cada etapa critica tiene `durationMs`.
- Locks principales tienen medicion antes/despues.
- Fase transaccional tiene desglose suficiente.
- Fase fisica/XML tiene desglose suficiente.
- Logs incluyen correlation obligatoria.
- No se exponen secretos ni rutas sensibles en response.
- Build/test pasan.
- Se deja evidencia de una corrida `flow:load` posterior.

## Resultado esperado

Al finalizar, debe poder responderse con evidencia:

- si el p95 alto viene de `transaction`.
- si el p95 alto viene de `physical`.
- si el p95 alto viene de XML expediente.
- si el cuello es lock por `system1`, `disco_detalle` o `expediente_archivo`.
- que etapa debe optimizarse en un ticket posterior.

## Instruccion final

Implementar observabilidad de performance para almacenamiento documental con logs estructurados por etapa, sin modificar reglas de negocio ni contrato API, dejando evidencia suficiente para decidir una optimizacion posterior basada en datos.
