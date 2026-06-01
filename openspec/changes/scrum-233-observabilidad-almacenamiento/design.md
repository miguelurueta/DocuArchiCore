## Context

- Jira issue key: `SCRUM-233`
- Jira summary: `OBSERVABILIDAD-ALMACENAMIENTO`
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-233
- Context references:
  - `openspec/context/multi-repo-context.md`
  - `openspec/context/OPSXJ_BACKEND_RULES.md`

## Problem Statement

El endpoint `POST /api/gestor-documental/almacenamiento` es funcionalmente estable bajo la prueba real ejecutada con el agente E2E, pero presenta latencia p95 alta en concurrencia. El objetivo de SCRUM-233 es instrumentar el flujo para identificar la etapa responsable del p95, no optimizar a ciegas.

Evidencia base:

- Comando usado: `npm.cmd --prefix Tools/e2e-agent run flow:load -- --target almacenamiento --input-file reports\...\inputs.json --users 20 --iterations 3 --allow-mutations`
- Resultado funcional: `300/300` requests exitosos.
- Errores: `0`.
- HTTP 500: `0`.
- Timeouts: `0`.
- Rate limit: `0`.
- Endpoint critico: `POST /api/gestor-documental/almacenamiento`.
- p95 observado: entre `10s` y `12.8s`.
- promedio observado del POST final: entre `6.8s` y `8.6s`.

Interpretacion inicial:

- La API no parece fallar funcionalmente.
- La degradacion parece aparecer bajo concurrencia sobre recursos compartidos.
- Las sospechas principales son locks, transaccion, expediente, filesystem o XML.

## Design Principles

- Primero medir, luego optimizar.
- No cambiar reglas de negocio.
- No cambiar contrato API ni `AppResponses`.
- No incluir datos de performance en el response salvo decision explicita posterior.
- No agregar dependencias externas sin aprobacion.
- No exponer secretos, rutas fisicas completas, JWT, passwords, connection strings ni stacktrace en responses.
- Mantener la observabilidad en logs estructurados controlados.

## Target Flow

Instrumentar el flujo completo:

```text
Controller -> UseCase -> Orchestrator -> Validation -> Metadata -> Transaction -> Physical -> XML expediente
```

Rutas relevantes:

- `../DocuArchi.Api/Controllers/GestorDocumental/AlmacenamientoDocumental/AlmacenamientoDocumentalController.cs`
- `../MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/AlmacenarDocumentoUseCase.cs`
- `../MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/DocumentStorageOrchestrator.cs`
- `../MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/Validation/StorageValidationPipeline.cs`
- `../MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/Metadata/IStorageDocumentMetadataAnalyzer.cs`
- `../MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/Transaction/StorageTransactionCoordinator.cs`
- `../MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/Identity/StorageIdentityAllocator.cs`
- `../MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/Physical/StoragePhysicalPhaseExecutor.cs`
- `../MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/ExpedienteXml/ExpedienteIndiceXmlService.cs`
- `../MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/ExpedienteXml/ExpedienteIndiceXmlWriter.cs`

## Instrumentation Model

Crear una utilidad pequena para evitar duplicacion de `Stopwatch`. Nombre sugerido:

- `StoragePerfContext`
- `StorageStageTimer`

Contrato conceptual:

```csharp
public sealed class StoragePerfContext
{
    public string? RequestId { get; init; }
    public string? NombreGabinete { get; init; }
    public int? UsuarioId { get; init; }
    public long? IdAlmacen { get; init; }
    public long? IdExpediente { get; init; }
    public string? Disco { get; init; }
    public string? Carpeta { get; init; }
}

public static class StorageStageTimer
{
    public static async Task<T> MeasureAsync<T>(
        ILogger logger,
        string stage,
        StoragePerfContext context,
        Func<Task<T>> action);

    public static async Task MeasureAsync(
        ILogger logger,
        string stage,
        StoragePerfContext context,
        Func<Task> action);
}
```

Reglas de la utilidad:

- Debe medir con `Stopwatch`.
- Debe loguear `durationMs` en `finally`.
- Debe relanzar excepciones sin consumirlas.
- Debe preservar resultados y excepciones del flujo original.
- Debe permitir enriquecer el contexto cuando se conoce `idAlmacen` o `idExpediente`.
- Debe tener pruebas unitarias para exito y excepcion.

## Log Contract

Formato base:

```csharp
_logger.LogInformation(
    "StoragePerf requestId={RequestId} stage={Stage} durationMs={DurationMs} nombreGabinete={NombreGabinete} usuarioId={UsuarioId} idAlmacen={IdAlmacen} idExpediente={IdExpediente} disco={Disco} carpeta={Carpeta}",
    context.RequestId,
    stage,
    sw.ElapsedMilliseconds,
    context.NombreGabinete,
    context.UsuarioId,
    context.IdAlmacen,
    context.IdExpediente,
    context.Disco,
    context.Carpeta);
```

Formato de error:

```csharp
_logger.LogError(
    ex,
    "StoragePerfError requestId={RequestId} stage={Stage} durationMs={DurationMs} nombreGabinete={NombreGabinete} usuarioId={UsuarioId} idAlmacen={IdAlmacen} idExpediente={IdExpediente}",
    context.RequestId,
    stage,
    sw.ElapsedMilliseconds,
    context.NombreGabinete,
    context.UsuarioId,
    context.IdAlmacen,
    context.IdExpediente);
```

Campos obligatorios cuando existan en el punto de ejecucion:

- `requestId`
- `stage`
- `durationMs`
- `nombreGabinete`
- `usuarioId`
- `idAlmacen`
- `idExpediente`
- `disco`
- `carpeta`

## Required Stages

### Controller

- `api.total`
- `api.claims`
- `api.featureFlag`
- `api.useCase`

### UseCase

- `usecase.total`
- `usecase.basicValidation`
- `usecase.ensureUploadCompleted`
- `usecase.contextBuild`
- `usecase.orchestrator`

### Orchestrator

- `orchestrator.total`
- `orchestrator.validation`
- `orchestrator.metadata`
- `orchestrator.transaction`
- `orchestrator.physical`
- `orchestrator.compensation`

### Validation Pipeline

Medir el total y cada validator individual con el patron `validation.{ValidatorName}`:

- `validation.total`
- `validation.RequestStructureValidator`
- `validation.DocumentoValidator`
- `validation.CamposValidator`
- `validation.TipoAlmacenamientoValidator`
- `validation.ReglasBasicasValidator`
- `validation.PreindexValidator`
- `validation.GabineteRequiredFieldsValidator`
- `validation.StorageOptionsValidator`
- `validation.TrdRulesValidator`
- `validation.ExpedienteUnidadRulesValidator`

### Metadata Analyzer

- `metadata.total`
- `metadata.fileExists`
- `metadata.fileSize`
- `metadata.pageCount`
- `metadata.pageFallback`

### Transaction Coordinator

- `transaction.total`
- `transaction.openConnection`
- `transaction.begin`
- `transaction.identityReserve`
- `transaction.lockSystem1`
- `transaction.lockDiskQuota`
- `transaction.updateSystem1`
- `transaction.updateDiskQuota`
- `transaction.resolveDescriptors`
- `transaction.insertGabinete`
- `transaction.insertInventario`
- `transaction.expedienteUnidad`
- `transaction.updateGabineteMetadata`
- `transaction.ensureTipoDocumento`
- `transaction.indiceElectronico`
- `transaction.workflowLog`
- `transaction.commit`
- `transaction.rollback`

Locks que deben tener medicion antes/despues o una medicion dedicada que capture la espera completa:

- `LockByGabineteAsync`
- `LockDiskStatusAsync`
- `LockByIdAsync` expediente legacy
- `LockExpedienteAsync`

### Physical Phase

- `physical.total`
- `physical.buildFilePlan`
- `physical.copyFile`
- `physical.buildXml`
- `physical.writeXml`
- `physical.updateExpedienteXml`
- `physical.compensation`

### XML Indice Expediente

- `xmlIndice.total`
- `xmlIndice.getRoute`
- `xmlIndice.buildModel`
- `xmlIndice.loadXml`
- `xmlIndice.findParent`
- `xmlIndice.nextOrder`
- `xmlIndice.appendNode`
- `xmlIndice.writeTemp`
- `xmlIndice.replaceFile`
- `xmlIndice.deleteBackup`

## Testing Strategy

Agregar o ajustar pruebas para validar:

- El response sigue usando el contrato actual `success`, `message`, `data`, `errors`, `meta`.
- El mapping de errores existente no cambia.
- No se exponen rutas fisicas en responses.
- `StorageStageTimer` loguea `durationMs` en exito.
- `StorageStageTimer` loguea `StoragePerfError` y relanza excepciones.
- Las etapas principales producen logs estructurados con `requestId` y `stage`.
- DI/build no se rompe.

Ejecutar:

```powershell
dotnet build
dotnet test
```

Si una suite completa conserva fallos preexistentes, reportar exactamente cuales son y ejecutar pruebas focalizadas del cambio.

## Performance Evidence

Despues de implementar, repetir la prueba de carga:

```powershell
npm.cmd --prefix Tools/e2e-agent run flow:load -- --target almacenamiento --input-file reports\...\inputs.json --users 20 --iterations 3 --allow-mutations
```

Con los logs recolectados, construir una tabla de analisis:

| Stage | avgMs | p95Ms | maxMs | Interpretacion |
|---|---:|---:|---:|---|
| api.total | | | | |
| usecase.ensureUploadCompleted | | | | |
| orchestrator.validation | | | | |
| orchestrator.metadata | | | | |
| orchestrator.transaction | | | | |
| transaction.identityReserve | | | | |
| transaction.lockSystem1 | | | | |
| transaction.lockDiskQuota | | | | |
| transaction.expedienteUnidad | | | | |
| transaction.indiceElectronico | | | | |
| orchestrator.physical | | | | |
| physical.updateExpedienteXml | | | | |
| xmlIndice.replaceFile | | | | |

## Acceptance Criteria

- El endpoint mantiene el contrato actual.
- No se eliminan ni relajan reglas de negocio.
- No cambia el comportamiento funcional.
- Cada etapa critica tiene `durationMs`.
- Los locks principales quedan medidos.
- La fase transaccional tiene desglose suficiente para explicar esperas.
- La fase fisica/XML tiene desglose suficiente para explicar filesystem/XML.
- Los logs incluyen correlacion obligatoria.
- No se exponen secretos ni rutas sensibles en responses.
- Build/tests pasan o quedan fallos preexistentes documentados.
- Se deja evidencia de una corrida `flow:load` posterior.

## Follow-Up Decision

SCRUM-233 debe terminar con evidencia para decidir un ticket posterior de optimizacion. Ese ticket posterior podria atacar DB, locks, XML, filesystem o paralelismo, pero solo despues de identificar el stage dominante.
