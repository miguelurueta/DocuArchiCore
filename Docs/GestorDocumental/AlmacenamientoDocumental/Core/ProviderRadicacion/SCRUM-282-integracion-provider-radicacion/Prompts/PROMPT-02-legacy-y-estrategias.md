# PROMPT-02 Legacy Y Estrategias

## Referencias legacy

Analizar quirurgicamente:

- `Gestion/ClassAlmacenamiento.vb`, funcion `AlmacenaDocumentosRadicacion`.
- `Gestion/ClassGaExpediente.vb`, funcion `SolicitaEstructuraExpedienteDocumentoVinculante`.
- Tablas dinamicas de gabinete registradas en `system1`.
- Relaciones de radicacion, expediente, plantilla y proveedores externos.

## Pregunta tecnica

El provider debe ubicar el expediente. No basta con copiar datos de la semilla ni exigir `Expediente.IdExpediente` al frontend.

## Estrategias aceptadas

| Prioridad conceptual | Estrategia | Uso |
|---|---|---|
| 1 | Expediente explicito | Si el contrato comun ya trae `Expediente.IdExpediente`. |
| 2 | `ProviderSpecificExternalStrategy` | Radicados externos o integraciones con proveedor, por ejemplo SII. |
| 3 | `InternalRadicadoPlantillaStrategy` | Radicado interno por plantilla legacy RADICACION. |
| 4 | Workflow/relaciones | Cuando el flujo trae tarea/ruta o relacion de respuesta. |
| 5 | Documento origen/gabinete | Fallback por indice del documento origen cuando aplique. |

## Reglas de implementacion

- Cada estrategia debe retornar expediente estructurado: `IdExpediente`, `IdTipoExpediente`, `Expediente`, unidad documental, TRD y trazabilidad de fuente.
- Las lecturas legacy no deben depender de `JSON_OBJECT`, porque no todas las bases locales lo soportan.
- Los campos heredados deben filtrarse contra la metadata real del gabinete destino antes de persistir.
- `ID_TIPODOCUMENTO` y `TIPODOCUMENTO` se conservan desde `Trd`, salvo regla explicita futura.

## Extension futura

Para radicados externos, cada proveedor puede requerir una estrategia propia. `ProviderSpecificExternalStrategy` es el punto de extension, no el almacenamiento base.
