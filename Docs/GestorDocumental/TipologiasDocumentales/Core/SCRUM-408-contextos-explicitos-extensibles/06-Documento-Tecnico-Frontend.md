# Documento tecnico para consumidores

| Consumidor versionado | Request actual | Riesgo | Accion |
|---|---|---|---|
| `scrum393TipologiasObligatorias.live.e2e.test.js` | V2 Radicacion con contexto, tramite y direccion | Bajo | Extender negativos y coexistencia Workflow. |
| `tipologiasContextoResolver.live.e2e.test.js` | Workflow con tarea/ruta | Bajo | Conservar resolucion SCRUM-304/309. |
| `scrum303TipologiasDocumentales.live.e2e.test.js` | Contrato legacy por contexto | Bajo | Mantener regresion V1. |
| Frontend | No existe consumidor frontend versionado en este workspace | Integracion externa | Enviar contexto explicito y direccion canonica para Radicacion V2. |

No se debe inferir contexto por `idTareaWf`. Gestion Respuesta envia `contexto=GESTION_RESPUESTA` e `idTareaWf`, sin fabricar `idRespuestaRadicado`.

El inventario E2E de solo lectura encontro 42 referencias y 3 runners live especificos.
