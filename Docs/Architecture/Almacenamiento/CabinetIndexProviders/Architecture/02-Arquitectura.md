# Arquitectura - Cabinet Index Providers

## 1. Ubicacion en el flujo real

La construccion de indices debe ocurrir en un punto de resolucion previo al almacenamiento transaccional.

Para flujos genericos del StorageEngine, ese punto puede estar dentro de `DocumentStorageOrchestrator`.

Para flujos funcionales con contexto propio, como RADICACION, ese punto puede estar en el servicio/aplicacion del modulo antes de invocar el flujo de almacenamiento existente. En ambos casos la regla es la misma:

```text
resolver y validar indices antes de almacenamiento;
transportar el resultado en StorageContext;
no reconstruir indices en coordinadores posteriores.
```

```text
AlmacenarDocumentoUseCase
  -> BuildStorageContext
  -> CabinetIndexResolutionPoint
      -> StorageValidationPipeline / validacion base
      -> Resolver fuente de indices
          -> Frontend/request: Command.CamposIndexacion
          -> Provider: RequestIndexSeed + PolicyResolver + ProviderResolver + BuildAsync
      -> Merge/precedencia
          -> OwnershipPolicy para campos gobernados por provider o frontend
          -> FieldOwnershipPolicy puede declarar excepciones FrontendOwned
          -> Request seed conserva valores no resueltos por provider si la politica lo permite
      -> Normalizar indices efectivos
          -> StorageContext.EffectiveCamposIndexacion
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

Nota de compatibilidad: si la fuente es frontend/request, no se debe ejecutar un provider artificial solo para replicar el comportamiento actual. El flujo debe tomar `Command.CamposIndexacion`, normalizarlo como campos efectivos y continuar por la misma validacion final, `StorageDocumentMetadataAnalyzer` y transaccion.

Nota de request seed: si la fuente es provider, `Command.CamposIndexacion` y bloques adicionales del request como `Trd` pueden viajar en el contexto como valores semilla. Esos valores son insumos del provider, no una segunda fuente final. El provider puede completar o sobrescribir los campos que gobierna, salvo campos declarados como `FrontendOwned` por la politica de ownership. El resultado consolidado debe pasar por la misma normalizacion a `StorageContext.EffectiveCamposIndexacion`.

Nota de orden: la validacion final de gabinete debe ocurrir despues de tener los indices efectivos. Si `StorageValidationPipeline` conserva validadores de gabinete antes de la resolucion de provider, `CabinetIndexValidationService` debe reutilizar `IStorageGabineteMetadataProvider` y validar nuevamente la salida final para evitar que los indices generados por provider queden sin validar.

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
| `RequestIndexSeed` | Valores enviados por frontend disponibles para que un provider resuelva, complete o normalice indices. |
| `CabinetIndexMergeService` | Consolida request seed y salida de provider aplicando precedencia, ownership y politica de conflicto. |
| `StorageTransactionCoordinator` | Persiste los indices ya resueltos dentro de la transaccion. |
| `StorageContext.EffectiveCamposIndexacion` | Contrato interno efectivo consumido por validacion, metadata, XML, inventario, workflow log e insercion dinamica. |
| `CampoIndexacionDto` | DTO vigente para transportar nombre/valor/obligatoriedad del campo de indexacion. |
| `IStorageGabineteMetadataProvider` | Fuente existente de estructura real del gabinete. |

## 4. Seleccion de provider

La seleccion debe venir de politica/configuracion, no de un `switch` quemado en el punto de resolucion.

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
    "allowRequestSeed": true,
    "providerPrecedence": true,
    "criticalConflictPolicy": "Fail"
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

## 5.1. Request seed y ownership por campo

Cuando la politica seleccione provider, el request puede enviar todos los campos de indexacion y bloques funcionales como `Trd`:

```json
{
  "Trd": {
    "IdArea": 0,
    "IdSerie": 0,
    "IdSubSerie": 0,
    "IdTipoDocumento": 15,
    "NombreArea": "",
    "NombreSerie": "",
    "NombreSubSerie": "",
    "NombreTipoDocumento": "Contrato"
  }
}
```

Reglas:

```text
Frontend/request = seed o valores propuestos.
Provider = autoridad final para los campos que gobierna.
FieldOwnershipPolicy = define excepciones como FrontendOwned.
EffectiveCamposIndexacion = resultado final persistible.
```

Merge recomendado:

| Caso | Resultado |
| --- | --- |
| Provider retorna valor para un campo gobernado | Prevalece provider. |
| Provider no retorna valor y request seed trae valor permitido | Se conserva request seed. |
| Campo declarado FrontendOwned | Prevalece frontend/request aunque provider traiga valor. |
| Campo obligatorio queda vacio despues del merge | Falla validacion. |
| Nombre descriptivo difiere | Provider normaliza al nombre oficial. |
| Identificador critico difiere | Falla si `criticalConflictPolicy = Fail`. |

Ejemplo:

```text
Front.NombreTipoDocumento = "Contrato"
Provider.NombreTipoDocumento = "Contrato de prestacion de servicios"
Resultado = "Contrato de prestacion de servicios"

Front.IdTipoDocumento = 15
Provider.IdTipoDocumento = 18
Resultado default si no existe excepcion de ownership = FAIL por conflicto critico
```

Excepcion RADICACION:

```text
IdTipoDocumento y NombreTipoDocumento son FrontendOwned.
El provider RADICACION no debe sobrescribirlos.
Si una fuente heredada trae otro tipo documental, se registra warning y se conserva frontend.
```

## 5.2. Contrato unico de indices efectivos

El StorageEngine debe reconocer dos fuentes de indices:

| Fuente | Entrada | Normalizacion | Consumidores posteriores |
| --- | --- | --- | --- |
| Frontend/request actual | `Command.CamposIndexacion` | `StorageContext.EffectiveCamposIndexacion` | Validacion gabinete, `StorageDocumentMetadataAnalyzer`, XML, inventario, workflow log, `StorageTransactionCoordinator`. |
| Provider | `RequestIndexSeed` + `StorageCabinetIndexResolution.Fields` | merge con `FieldOwnershipPolicy`, mapper a `CampoIndexacionDto` y `StorageContext.EffectiveCamposIndexacion` | Validacion gabinete, `StorageDocumentMetadataAnalyzer`, XML, inventario, workflow log, `StorageTransactionCoordinator`. |

Regla:

```text
La fuente cambia, el contrato interno no.
```

`StorageTransactionCoordinator` no debe decidir si los indices vinieron del frontend o de un provider. Debe consumir campos efectivos ya normalizados y validados.

`StorageDocumentMetadataAnalyzer` tambien debe operar despues de la normalizacion para que ambos caminos mantengan el mismo comportamiento documental.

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

Cuando esta salida venga de un provider, debe mapearse al contrato efectivo vigente:

```text
StorageCabinetIndexResolution.Fields
  -> CampoIndexacionDto
  -> StorageContext.EffectiveCamposIndexacion
```

`StorageCabinetIndexResolution` queda como trazabilidad tecnica de provider, warnings, version y origen. Los consumidores actuales del StorageEngine deben continuar leyendo `EffectiveCamposIndexacion`.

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
