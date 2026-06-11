# Diagrama de casos de uso - Cabinet Index Providers

## Casos de uso

| ID | Caso de uso | Actor principal |
| --- | --- | --- |
| CU-001 | Construir indices desde request API | Cliente API |
| CU-002 | Construir indices desde radicacion | Modulo radicacion |
| CU-003 | Construir indices desde workflow | Modulo workflow |
| CU-004 | Construir indices desde staging de integracion | Integracion externa |
| CU-005 | Construir indices desde API externa controlada | Integration provider |
| CU-006 | Fallar por provider no configurado | StorageEngine |
| CU-007 | Fallar por configuracion ambigua | StorageEngine |
| CU-008 | Validar indices contra descriptor del gabinete | StorageEngine |
| CU-009 | Normalizar indices efectivos desde frontend o provider | StorageEngine |
| CU-010 | Ejecutar MetadataAnalyzer con indices efectivos | StorageEngine |
| CU-011 | Usar campos del request como semilla para provider | StorageEngine |
| CU-012 | Aplicar ownership por campo y politica de conflicto | StorageEngine |

## Diagrama

```mermaid
flowchart LR
    A[Cliente API] --> CU1[CU-001 Construir indices desde request]
    R[Radicacion] --> CU2[CU-002 Construir indices desde radicacion]
    W[Workflow] --> CU3[CU-003 Construir indices desde workflow]
    I[Integracion externa] --> CU4[CU-004 Construir indices desde staging]
    I --> CU5[CU-005 Construir indices desde API externa controlada]

    CU1 --> N[CU-009 Normalizar a EffectiveCamposIndexacion]
    A --> SEED[CU-011 Request seed para provider]
    SEED --> MERGE[CU-012 Ownership y conflicto]
    CU2 --> MERGE
    CU3 --> MERGE
    CU4 --> MERGE
    CU5 --> MERGE
    MERGE --> N

    N --> V[CU-008 Validar contra descriptor]
    V --> M[CU-010 MetadataAnalyzer comun]

    S[StorageEngine] --> CU6[CU-006 Fallar provider no configurado]
    S --> CU7[CU-007 Fallar configuracion ambigua]

    M --> T[StorageTransactionCoordinator persiste indices]
```

## Detalle de casos

### CU-001 - Construir indices desde request API

El request trae campos logicos que deben mapearse al descriptor del gabinete.

En el flujo actual, estos campos llegan como `Command.CamposIndexacion`. La arquitectura debe conservar ese comportamiento y normalizarlo a `StorageContext.EffectiveCamposIndexacion`.

Cuando la politica seleccione provider, los mismos campos del request pueden usarse como semilla de resolucion. En ese caso no son fuente final directa; el provider decide, completa o normaliza los campos que gobierna.

Regla:

```text
El payload no puede definir columnas fisicas arbitrarias.
```

### CU-009 - Normalizar indices efectivos

El StorageEngine debe aceptar dos fuentes:

```text
Command.CamposIndexacion
StorageCabinetIndexResolution.Fields
```

Ambas deben terminar como:

```text
StorageContext.EffectiveCamposIndexacion
```

Si se ejecuta provider, antes de normalizar debe aplicarse merge entre `RequestIndexSeed` y `StorageCabinetIndexResolution.Fields`, usando `FieldOwnershipPolicy`.

### CU-011 - Usar campos del request como semilla para provider

El frontend puede enviar todos los campos de indexacion, incluyendo estructuras como `Trd`. El provider recibe esos valores como insumo para resolver los indices finales.

### CU-012 - Aplicar ownership por campo y politica de conflicto

La politica de ownership define la fuente ganadora por campo. Si hay conflicto en identificadores criticos, la politica debe definir si falla, conserva frontend o conserva provider.

RADICACION declara `IdTipoDocumento` y `NombreTipoDocumento` como `FrontendOwned`, por lo que el provider no los sobrescribe.

### CU-010 - Ejecutar MetadataAnalyzer con indices efectivos

`StorageDocumentMetadataAnalyzer` debe ejecutarse despues de la normalizacion de indices efectivos para que el flujo frontend y el flujo provider compartan la misma ruta documental.

### CU-002 - Construir indices desde radicacion

El provider obtiene datos del proceso de radicacion y construye indices como numero radicado, tercero, asunto o fecha.

### CU-003 - Construir indices desde workflow

El provider usa contexto de workflow como tarea, proceso, expediente o usuario responsable.

### CU-004 - Construir indices desde staging de integracion

El provider busca datos previamente aterrizados por una integracion externa.

Recomendado para indices obligatorios.

### CU-005 - Construir indices desde API externa controlada

El provider llama una API externa solo si la politica lo permite.

Debe aplicar:

- timeout.
- auditoria.
- error controlado.
- no transaction.
