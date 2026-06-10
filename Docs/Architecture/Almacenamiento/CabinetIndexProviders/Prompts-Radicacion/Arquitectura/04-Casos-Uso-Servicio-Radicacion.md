# Casos de uso del servicio RADICACION Cabinet Index Providers

## Actores

| Actor | Descripcion |
| --- | --- |
| Usuario frontend | Radica o almacena documento desde interfaz. |
| Frontend RADICACION | Envia request con seed de indices y tipo documental. |
| Servicio RADICACION | Prepara `StorageContext` enriquecido. |
| Cabinet Index Provider | Resuelve TRD heredable. |
| Flujo de almacenamiento | Almacena documento usando el contexto enriquecido. |

## Diagrama general de casos de uso

```mermaid
flowchart LR
    User[Usuario] --> UC1[Radicar documento]
    Front[Frontend RADICACION] --> UC2[Enviar seed TRD]
    Front --> UC3[Enviar tipo documental]
    UC1 --> Svc[Servicio RADICACION]
    UC2 --> Svc
    UC3 --> Svc
    Svc --> UC4[Resolver TRD desde expediente]
    Svc --> UC5[Resolver TRD desde documento origen]
    Svc --> UC6[Aplicar merge por ownership]
    Svc --> UC7[Validar campos efectivos]
    Svc --> UC8[Invocar almacenamiento existente]
```

## UC-01 Radicar documento con expediente relacionado

| Campo | Descripcion |
| --- | --- |
| Objetivo | Heredar TRD desde expediente y conservar tipo documental del frontend. |
| Precondiciones | Request tiene gabinete destino, seed y tipo documental valido. Existe expediente relacionado. |
| Flujo principal | Construir context, resolver provider, consultar expediente, construir resolution, merge, validar, invocar almacenamiento. |
| Resultado | Area/serie/subserie desde expediente; tipo documental desde frontend. |
| Warnings | Ninguno obligatorio. |

```mermaid
flowchart TD
    A[Inicio UC-01] --> B[Frontend envia seed + tipo documental]
    B --> C[Servicio construye StorageContext]
    C --> D[Provider consulta expediente]
    D --> E{Expediente encontrado?}
    E -->|Si| F[Usar TRD expediente]
    E -->|No| G[No aplica UC-01]
    F --> H[Merge conserva tipo frontend]
    H --> I[Validar campos efectivos]
    I --> J[Invocar almacenamiento]
    J --> K[Fin exitoso]
```

## UC-02 Radicar documento sin expediente y con documento origen

| Campo | Descripcion |
| --- | --- |
| Objetivo | Resolver TRD desde documento/radicado origen cuando no existe expediente. |
| Precondiciones | No hay expediente relacionado. Existe referencia a documento origen. |
| Flujo principal | Consultar expediente, no encontrado, consultar documento origen, construir resolution, merge, validar. |
| Resultado | Area/serie/subserie desde documento origen; tipo documental desde frontend. |
| Warnings | Si tipo origen difiere del frontend, warning no bloqueante. |

```mermaid
flowchart TD
    A[Inicio UC-02] --> B[Consultar expediente]
    B --> C{Hay expediente?}
    C -->|No| D[Consultar documento origen]
    D --> E{Documento origen encontrado?}
    E -->|Si| F[Usar TRD documento origen]
    F --> G{Tipo documental origen difiere?}
    G -->|Si| H[Registrar warning y conservar frontend]
    G -->|No| I[Continuar]
    H --> J[Merge final]
    I --> J
    J --> K[Validar]
    K --> L[Invocar almacenamiento]
```

## UC-03 Radicar documento sin fuentes heredables

| Campo | Descripcion |
| --- | --- |
| Objetivo | Usar seed permitido cuando expediente y documento origen no tienen datos. |
| Precondiciones | No hay expediente, no hay documento origen o no trae TRD. |
| Flujo principal | Provider retorna warnings, merge usa seed permitido, validation decide si hay campos obligatorios faltantes. |
| Resultado | Exito si seed completa requeridos; fail-fast si falta campo obligatorio. |

```mermaid
flowchart TD
    A[Inicio UC-03] --> B[Expediente no encontrado]
    B --> C[Documento origen no encontrado]
    C --> D[Registrar warnings opcionales]
    D --> E[Merge usa seed permitido]
    E --> F{Campos obligatorios completos?}
    F -->|Si| G[Invocar almacenamiento]
    F -->|No| H[Fail-fast validation]
```

## UC-04 Proteger tipo documental del frontend

| Campo | Descripcion |
| --- | --- |
| Objetivo | Garantizar que `IdTipoDocumento` y `NombreTipoDocumento` enviados por frontend no sean sobrescritos. |
| Precondiciones | Provider o documento origen trae tipo documental distinto. |
| Flujo principal | Detectar conflicto, aplicar `FrontendOwned`, registrar warning. |
| Resultado | Tipo documental final es el del frontend. |

```mermaid
flowchart TD
    A[Provider trae tipo documental] --> B[Seed trae tipo documental frontend]
    B --> C{Valores difieren?}
    C -->|Si| D[Aplicar FrontendOwned]
    D --> E[Ignorar valor provider]
    E --> F[Registrar warning]
    F --> G[EffectiveCamposIndexacion conserva frontend]
    C -->|No| G
```

## UC-05 Validacion E2E del flujo

| Campo | Descripcion |
| --- | --- |
| Objetivo | Validar contrato HTTP y flujo integrado con `Tools/e2e-agent`. |
| Precondiciones | API levantada, Swagger disponible, token valido, fixture de almacenamiento. |
| Flujo principal | `list:apis`, `flow:dry`, `flow:auto` con fixture controlado. |
| Resultado | Reporte JSON/HTML en `Tools/e2e-agent/reports`. |

```mermaid
flowchart TD
    A[API local/publicada] --> B[list:apis target almacenamiento]
    B --> C[flow:dry]
    C --> D{Ambiente tiene datos?}
    D -->|Si| E[flow:auto allow-mutations con fixture]
    D -->|No| F[Documentar blocked_by_environment]
    E --> G[Reporte HTML/JSON]
    F --> G
```

