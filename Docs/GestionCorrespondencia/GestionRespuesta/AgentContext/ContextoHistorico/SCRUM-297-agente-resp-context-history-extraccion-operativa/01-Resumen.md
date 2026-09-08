# SCRUM-297 - Extraccion documental operativa de contexto historico

## Objetivo

Implementar una operacion administrativa acotada para ejecutar la extraccion documental de documentos historicos ya descubiertos en `ra_context_history_document_index`, persistir estados terminales y fragmentos consumibles por el agente, y permitir pruebas E2E reales por respuesta, rango o `stableSourceIds`.

## Alcance

- Nuevo endpoint administrativo:
  - `POST /api/GestionCorrespondencia/respuestas/contexto-historico/indexacion/extraer-documentos`
- Extension de estado operativo:
  - `GET /api/GestionCorrespondencia/respuestas/contexto-historico/indexacion/estado`
  - Acepta filtros opcionales por `idRespuestaRadicado`, rango, `stableSourceIds`, estados y limite.
- Extension de reintentos:
  - `POST /api/GestionCorrespondencia/respuestas/contexto-historico/indexacion/reintentar-fallidos`
  - `scope=document_extraction` delega a la misma logica de extraccion.
- E2E full pipeline:
  - `Tools/e2e-agent/test/scrum293ContextHistoryIndexacion.live.e2e.test.js`
  - Alias de compatibilidad: `Tools/e2e-agent/test/scrum293ContextHistoryFullPipeline.live.e2e.test.js`

## Fuera De Alcance

- OCR.
- Embeddings o busqueda vectorial.
- Exponer paths fisicos, bytes, URLs o texto documental completo.
- Cambiar la consulta publica del agente.
- Procesamiento masivo sin worker o cola.

## Permiso

La operacion usa el permiso productivo:

```text
gcor.ctxhist.index.operar
```

Claims obligatorios:

- `defaulalias`
- `usuarioid`
- `perm=gcor.ctxhist.index.operar`

## Repos Impactados

- `DocuArchi.Api`
- `MiApp.DTOs`
- `MiApp.Models`
- `MiApp.Repository`
- `MiApp.Services`
- `DocuArchiCore`

