# Requerimientos del servicio RADICACION Cabinet Index Providers

## Proposito

Definir el alcance funcional y tecnico del servicio RADICACION encargado de preparar indices de gabinete antes de invocar el flujo de almacenamiento existente.

Este servicio no almacena documentos por si mismo. Su responsabilidad es construir y validar:

```text
StorageContext.CabinetIndexResolution
StorageContext.EffectiveCamposIndexacion
```

para que el flujo de almacenamiento posterior consuma datos ya resueltos.

## Alcance

Incluye:

- recibir datos semilla del frontend;
- resolver politica de Cabinet Index Provider;
- seleccionar un unico provider para RADICACION;
- construir indices con `RadicacionCabinetIndexProvider`;
- aplicar merge por ownership de campos;
- validar campos efectivos contra metadata de gabinete;
- enriquecer `StorageContext`;
- invocar el flujo de almacenamiento existente con el contexto enriquecido;
- documentar warnings y diagnosticos.

Excluye:

- modificar controllers;
- modificar endpoints;
- modificar upload temporal;
- modificar persistencia fisica;
- orquestar transacciones;
- reconstruir indices en coordinadores posteriores;
- consultar SQL desde el provider;
- migrar codigo VB legacy literalmente.

## Requerimientos funcionales

| ID | Requerimiento | Prioridad | Criterio |
| --- | --- | --- | --- |
| RF-01 | El servicio debe aceptar seed de indices enviado por frontend. | Alta | `RequestIndexSeed` se construye desde request/DTO. |
| RF-02 | El frontend puede enviar todos los campos TRD como insumo. | Alta | Seed permite area, serie, subserie y tipo documental. |
| RF-03 | Si existe expediente relacionado, TRD heredable sale del expediente. | Alta | `ID_AREA`, `ID_SERIE`, `ID_SUB_SERIE` y nombres asociados usan fuente `EXPEDIENTE`. |
| RF-04 | Si no existe expediente, se consulta documento/radicado origen. | Alta | Fuente `DOCUMENTO_ORIGEN` se usa solo como fallback. |
| RF-05 | Si faltan campos permitidos, el seed frontend puede completar. | Media | Fuente `REQUEST_SEED` aparece solo cuando provider no resolvio. |
| RF-06 | `IdTipoDocumento` y `NombreTipoDocumento` siempre vienen del frontend. | Critica | Provider no los sobrescribe aunque el origen tenga valores distintos. |
| RF-07 | Diferencias de tipo documental en documento origen generan warning no bloqueante. | Alta | Warning `documento_origen_ignored_document_type`. |
| RF-08 | El servicio debe construir `StorageCabinetIndexResolution`. | Alta | Resolution contiene provider, version, cabinet, source module, fields y warnings. |
| RF-09 | El servicio debe construir `EffectiveCamposIndexacion`. | Alta | Campos efectivos se calculan por merge deterministico. |
| RF-10 | El servicio debe validar campos efectivos antes de invocar almacenamiento. | Critica | Si validation falla, no llama almacenamiento. |

## Requerimientos no funcionales

| ID | Requerimiento | Criterio |
| --- | --- | --- |
| RNF-01 | Fail-fast | Politica/provider/options invalidas detienen flujo con error catalogado. |
| RNF-02 | Observabilidad | Logs incluyen requestId, providerName, cabinetName, sourceModule, fieldsResolved, warningsCount y durationMs. |
| RNF-03 | Determinismo | Mismo seed y mismas fuentes producen mismos campos efectivos. |
| RNF-04 | No regression | Flujo request-only y upload temporal siguen intactos. |
| RNF-05 | Testabilidad | Provider, merge y servicio RADICACION se prueban con fakes/mocks. |
| RNF-06 | E2E | `Tools/e2e-agent` valida contrato HTTP y flujo integrado cuando hay ambiente. |

## Regla de autoridad de campos

```mermaid
flowchart TD
    A[Request frontend seed] --> B{Campo recibido}
    B -->|IdTipoDocumento / NombreTipoDocumento| C[FrontendOwned]
    C --> D[Conservar valor frontend]
    B -->|Area / Serie / SubSerie| E{Provider resolvio fuente?}
    E -->|Expediente| F[Usar EXPEDIENTE]
    E -->|Documento origen| G[Usar DOCUMENTO_ORIGEN]
    E -->|No| H[Usar REQUEST_SEED si permitido]
    F --> I[EffectiveCamposIndexacion]
    G --> I
    H --> I
    D --> I
```

## Reglas de negocio criticas

1. El provider RADICACION no gobierna tipo documental.
2. Expediente tiene prioridad sobre documento origen.
3. Documento origen solo se usa si no hay expediente.
4. Seed frontend es insumo y fallback, excepto tipo documental donde es autoridad.
5. Warnings no bloquean salvo que la politica lo marque como conflicto critico.
6. La validacion final ocurre sobre `EffectiveCamposIndexacion`.
7. El almacenamiento posterior no puede reconstruir ni resolver indices.

## Criterios de aceptacion

- El servicio RADICACION enriquece `StorageContext`.
- `CabinetIndexResolution` queda disponible antes de almacenamiento.
- `EffectiveCamposIndexacion` queda validado antes de almacenamiento.
- `IdTipoDocumento` y `NombreTipoDocumento` quedan desde frontend.
- Expediente prevalece sobre documento origen.
- Documento origen funciona como fallback.
- El flujo de almacenamiento recibe contexto enriquecido.
- No hay cambios en controller, endpoints ni upload temporal.

