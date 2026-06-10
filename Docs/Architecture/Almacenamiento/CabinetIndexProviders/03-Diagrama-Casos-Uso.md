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

## Diagrama

```mermaid
flowchart LR
    A[Cliente API] --> CU1[CU-001 Construir indices desde request]
    R[Radicacion] --> CU2[CU-002 Construir indices desde radicacion]
    W[Workflow] --> CU3[CU-003 Construir indices desde workflow]
    I[Integracion externa] --> CU4[CU-004 Construir indices desde staging]
    I --> CU5[CU-005 Construir indices desde API externa controlada]

    CU1 --> N[CU-009 Normalizar a EffectiveCamposIndexacion]
    CU2 --> N
    CU3 --> N
    CU4 --> N
    CU5 --> N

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
