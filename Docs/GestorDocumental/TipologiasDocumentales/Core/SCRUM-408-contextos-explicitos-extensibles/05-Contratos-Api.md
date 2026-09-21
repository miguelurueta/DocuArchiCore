# Contratos API

Las rutas y respuestas de SCRUM-393 no cambian.

| Contexto | Campos requeridos | Condicion |
|---|---|---|
| `RADICACION` | `idTipoTramite`; en V2 `tipoPlantillaTramite` | Direccion canonica entrante o saliente. |
| `WORKFLOW` | `idTipoTramite` o `idTareaWf` | `idRutaWf` opcional debe corresponder a la tarea. |
| `GESTION_RESPUESTA` | `idTareaWf` | No requiere `idRespuestaRadicado`; ruta opcional verificable. |
| `PRODUCCION` | `idExpediente` | Positivo. |
| `TRD_SERIE` | `idSerie` | Positivo. |
| `TRD_SUBSERIE` | `idSubSerie` | Positivo. |
| `MIGRACION` | `idSerie` o `idSubSerie` | Subserie tiene precedencia. |

Los errores mantienen codigo funcional, mensaje sanitizado y `meta.requestId`. V1 retorna arreglo; V2 retorna objeto con politica, contextos, fuente y tipologias.
