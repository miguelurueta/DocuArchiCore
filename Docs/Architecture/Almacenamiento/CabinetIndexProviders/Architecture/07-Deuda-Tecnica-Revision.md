# Deuda tecnica - revision Cabinet Index Providers

## Alcance revisado

Revision minuciosa de arquitectura base, prompts genericos y prompts especificos de RADICACION para evitar acoplamientos incorrectos antes de implementar el primer servicio.

## Hallazgos corregidos

| Hallazgo | Riesgo | Correccion aplicada |
| --- | --- | --- |
| Prompts RADICACION acoplaban la integracion a `DocumentStorageOrchestrator`. | El agente podia implementar resolucion RADICACION dentro del storage engine. | Se renombro el ticket a integracion del servicio RADICACION y se limito el alcance a enriquecer `StorageContext` antes de invocar almacenamiento. |
| La regla de prevalencia global del proveedor aparecia como decision global. | Podia sobrescribir `IdTipoDocumento` y `NombreTipoDocumento` enviados por frontend. | Se reemplazo por `FieldOwnershipPolicy`, con campos `FrontendOwned` y `ProviderOwnedWhenSourceExists`. |
| El diagrama de clases mostraba dependencia directa de `CabinetIndexResolutionPoint` hacia `StorageTransactionCoordinator`. | Sugeria que el punto de resolucion orquesta persistencia. | Se cambio a `ExistingStorageFlow` consumiendo `StorageContext`. |
| Los diagramas Mermaid no siempre eran visibles desde el visor Markdown. | Revision arquitectonica incompleta por falta de representacion grafica. | Se agrego `Diagramas-Graficos.html` como visor HTML de diagramas principales. |
| La documentacion de RADICACION no dejaba claro el fallback sin expediente. | El agente podia omitir busqueda por documento origen. | Se reforzo la prioridad: expediente, documento origen, seed frontend. |
| Los prompts no acotaban suficiente la propiedad del tipo documental. | Riesgo de heredar tipo documental incorrecto desde legacy. | Se declaro que `IdTipoDocumento` y `NombreTipoDocumento` son siempre `FrontendOwned`. |

## Reglas de arquitectura resultantes

1. RADICACION resuelve indices en su servicio o punto de entrada funcional.
2. El flujo de almacenamiento existente solo recibe `StorageContext` enriquecido.
3. La persistencia sigue dentro del flujo transaccional existente.
4. `StorageTransactionCoordinator` no resuelve providers ni recalcula indices.
5. `IdTipoDocumento` y `NombreTipoDocumento` conservan la fuente frontend.
6. Area, serie y subserie usan `ProviderOwnedWhenSourceExists`.
7. Si hay expediente relacionado, la TRD heredable sale del expediente.
8. Si no hay expediente, se busca documento/radicado origen.
9. Si tampoco hay documento origen, se usa seed frontend permitido.
10. Diferencias de tipo documental heredado generan warning, no overwrite.

## Deuda aceptada

| Punto | Motivo |
| --- | --- |
| Prompts genericos conservan nombres historicos como `orchestrator` en algunos archivos. | Son prompts base de StorageEngine; no representan el alcance especifico de RADICACION. |
| Algunas menciones a `StorageTransactionCoordinator` permanecen en arquitectura base. | Son consumidores posteriores del contexto, no punto de resolucion. |
| El visor HTML usa CDN de Mermaid. | Es una ayuda de lectura local; no afecta runtime ni build. |

## Validaciones realizadas

Se revisaron residuos textuales criticos asociados a reglas obsoletas de prevalencia global del proveedor, nombres antiguos de archivos de integracion y dependencias directas indebidas hacia el coordinador transaccional.

Resultado esperado: sin coincidencias activas en arquitectura ni prompts.

## Recomendacion para implementacion

Antes de codificar, validar con datos reales:

- nombre real del servicio RADICACION que construye `StorageContext`;
- repositorios modernos existentes para expediente y documento origen;
- tablas/columnas oficiales para TRD heredable;
- descriptor de gabinete donde se validan campos efectivos;
- fixtures E2E disponibles en `Tools/e2e-agent`.
