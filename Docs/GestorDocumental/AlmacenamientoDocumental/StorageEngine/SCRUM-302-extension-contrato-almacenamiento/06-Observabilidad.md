# Observabilidad

## Alcance

SCRUM-302 no agrega nuevas etapas de observabilidad porque no introduce fases funcionales nuevas. La respuesta 1.1 reutiliza evidencia ya emitida por el flujo.

## Evidencia Disponible En Response

- `meta.RequestId`: correlacion principal del request.
- `meta.ResponseVersion`: version del contrato.
- `data.Documento.IdAlmacen`: identidad documental final.
- `data.AnexoRespuesta.IdAnexoRespuesta`: evidencia de relacion anexo-respuesta cuando aplica.
- `data.Indice.ProviderKey` y `data.Indice.SourceTrace`: trazabilidad de resolucion de indexacion.
- `data.Workflow.LogInserted`: evidencia de insercion de log workflow.

## Logs Existentes Reutilizados

- `usecase.total`
- `usecase.cabinetIndexResolution`
- `usecase.orchestrator`
- `orchestrator.transaction`
- `orchestrator.physical`
- logs de `anexo respuesta insert completado`
- logs de `CabinetIndex resuelto`

## Riesgo Residual

Si el frontend depende de campos planos (`data.IdAlmacen`, `data.RequestId`) debe migrar al contrato 1.1. La respuesta incluye `meta.ResponseVersion` para controlar esa transicion.
