# Cambios tecnicos

## Servicio

`AlmacenarDocumentoUseCase` agrega soporte para `ICabinetIndexResolutionPoint`.

Secuencia implementada:

1. Validacion basica del request.
2. Validacion de upload temporal si aplica.
3. Construccion de `StorageContext`.
4. Resolucion Cabinet Index cuando existe `CabinetIndexSeed` o `StorageCamposIndexacion`.
5. Ejecucion de `_orchestrator.ExecuteAsync(context)`.

## DI

Se agregaron overloads de constructor para que Microsoft DI seleccione el constructor que incluye `IStorageLargeUploadService` e `ICabinetIndexResolutionPoint` cuando ambos estan registrados. Los constructores previos se conservan para compatibilidad de tests y consumidores manuales.

## Compatibilidad

Requests sin seed y sin campos de indexacion no invocan el resolution point. Esto preserva el comportamiento existente de almacenamiento legacy que no participa en Cabinet Index Providers.

## No drift

No se tocaron controllers, endpoints, DTOs publicos, Swagger, transaction coordinator, physical executor, identity reservation ni metadata analyzer.

Excepcion read-only en repository: `StorageGabineteMetadataRepository.GetFieldsAsync` ya no filtra `DETALLE_GABIENETE` por `VISIBLE = 1`. `VISIBLE` controla si el campo se muestra al usuario; no define si el campo existe o si puede ser llenado por front oculto/backend/provider. La validacion de almacenamiento debe reconocer campos tecnicos como `ID_TIPODOCUMENTO` cuando existan en la metadata del gabinete.

La excepcion quedo formalizada en dos contratos internos:

- `GetIndexableFieldsAsync`: metadata backend/provider/almacenamiento, lista todos los campos reales del gabinete.
- `GetVisibleFieldsAsync`: metadata UI, filtra `VISIBLE = 1`.

`GetFieldsAsync` se conserva como alias de metadata indexable para compatibilidad de storage existente.

Las lecturas legacy RADICACION no usan `JSON_OBJECT`, porque la base local no soporta esa funcion. Las relaciones plantilla-gabinete y expediente-gabinete se leen con proyecciones aliased `F0..Fn` mediante `IDapperCrudEngine` y se procesan por lotes para evitar perdida silenciosa cuando hay mas de 40 campos.

Los errores tecnicos al leer campos de plantilla RADICACION ya no quedan silenciados dentro del repository: suben al service boundary y se registran como warning funcional, manteniendo fallback de radicado/ENLASE cuando aplica.

El `CabinetIndexResolutionPoint` filtra campos generados por provider contra la metadata real del gabinete destino antes del merge. Esto evita persistir campos heredados desde el documento/expediente origen que no pertenecen al gabinete destino, como `NOMBREAREA` en `CONTABIL`. El filtro aplica solo a campos provider-only; si el request envia un campo inexistente, `GabineteRequiredFieldsValidator` lo sigue rechazando.

El provider RADICACION puede resolver primero el documento origen y, si el indice contiene `ID_EXPEDIENTE`, consultar `expediente_archivo` como fuente primaria heredable. En la E2E SCRUM-282 el flujo uso `NombreGabineteOrigen=CONTABIL` e `IdDocumentoOrigen=15416`, localizo expediente y persistio como anexo de `IdRespuestaRadicado=640`.

## Documentacion tecnica relacionada

- Contratos frontend canonicos: `../Integracion-Frontend/README.md`.
- Diagramas de integracion con almacenamiento: `../Diagramas/Integracion-Almacenamiento/`.
- Diagramas internos del provider RADICACION: `../Diagramas/Provider-RADICACION/`.
- Prompts de referencia del provider: `../Prompts/`.
