# Arquitectura - Cabinet Index Providers

## 1. Ubicacion en el flujo real

La construccion de indices debe quedar dentro de `DocumentStorageOrchestrator`, pero antes de abrir la transaccion documental.

```text
AlmacenarDocumentoUseCase
  -> BuildStorageContext
  -> DocumentStorageOrchestrator.ExecuteAsync
      -> StorageValidationPipeline
      -> StorageCabinetIndexPolicyResolver
      -> StorageCabinetIndexProviderResolver
      -> IStorageCabinetIndexProvider.BuildAsync
      -> CabinetIndexValidationService
      -> StorageDocumentMetadataAnalyzer
      -> StorageIdentityReservationCoordinator
      -> StorageTransactionCoordinator.ExecuteAsync
          -> open connection
          -> begin transaction
          -> insert gabinete usando indices resueltos
          -> commit
      -> StoragePhysicalPhaseExecutor
```

## 2. Regla de transaccion

```text
Construccion de indices: fuera de begin transaction.
Persistencia de indices: dentro de begin transaction.
```

Motivos:

- Un provider puede consultar radicacion, workflow, staging o API externa.
- Esas consultas no deben mantener locks transaccionales.
- La validacion de obligatorios/tipos debe fallar temprano.
- `StorageTransactionCoordinator` debe recibir datos listos para persistir.

## 3. Componentes

| Componente | Responsabilidad |
| --- | --- |
| `StorageCabinetIndexPolicyResolver` | Decide que provider debe usarse segun configuracion y contexto. |
| `StorageCabinetIndexProviderResolver` | Resuelve el provider registrado en DI por nombre. |
| `IStorageCabinetIndexProvider` | Construye todos los indices del gabinete para una operacion. |
| `StorageCabinetIndexProviderOptionsValidator` | Valida parametros propios del provider. |
| `CabinetIndexValidationService` | Valida salida contra descriptor del gabinete. |
| `StorageCabinetIndexResolution` | Resultado estandar de indices resueltos. |
| `StorageTransactionCoordinator` | Persiste los indices ya resueltos dentro de la transaccion. |

## 4. Seleccion de provider

La seleccion debe venir de politica/configuracion, no de un `switch` en el orchestrator.

Fuentes posibles de politica:

- Tabla de configuracion.
- Catalogo funcional.
- `appsettings` en primera version controlada.

Ejemplo conceptual:

```json
{
  "gabinete": "CONTABIL",
  "sourceModule": "WORKFLOW",
  "provider": "WorkflowCabinetIndexProvider",
  "parameters": {
    "includeRadicado": true,
    "includeExpediente": true,
    "fallbackToRequest": false
  }
}
```

## 5. Parametros por provider

Cada provider puede tener parametros propios.

Ejemplos:

| Provider | Parametros posibles |
| --- | --- |
| `RequestPayloadCabinetIndexProvider` | campos permitidos, reglas de fallback, normalizacion. |
| `RadicacionCabinetIndexProvider` | incluir tercero, asunto, numero radicado, fecha radicacion. |
| `WorkflowCabinetIndexProvider` | id tarea, estado, expediente, radicado asociado. |
| `IntegrationCabinetIndexProvider` | integrationCode, externalReference, source staging/api, timeout. |

La salida, sin embargo, debe ser estandar.

## 6. Salida estandar

```json
{
  "provider": "WorkflowCabinetIndexProvider",
  "gabinete": "CONTABIL",
  "fields": [
    {
      "logicalName": "numeroRadicado",
      "physicalColumn": "NUMERORADICA",
      "value": "RAD-2026-001",
      "source": "WORKFLOW",
      "isRequired": true
    }
  ],
  "missingRequiredFields": [],
  "warnings": []
}
```

## 7. Integraciones externas

La responsabilidad de consultar API externa pertenece al provider, pero debe ser una excepcion controlada.

Recomendacion:

```text
Integracion externa
  -> ingestion/staging local
  -> IntegrationCabinetIndexProvider consulta staging
  -> construye indices
```

Si se permite API directa:

- Debe estar habilitada por politica.
- Debe tener timeout.
- Debe tener auditoria.
- Debe registrar fuente usada.
- Nunca debe ejecutarse dentro de la transaccion.

## 8. Regla de ambiguedad

```text
0 providers aplicables -> FAIL.
1 provider aplicable -> OK.
2 o mas providers aplicables -> FAIL por configuracion ambigua.
```

## 9. Responsabilidades excluidas

El provider no debe:

- Insertar en gabinete.
- Abrir transacciones.
- Copiar archivos.
- Decidir respuesta HTTP.
- Modificar controller.
- Mutar tablas dinamicas directamente.

