# SCRUM-393 - Obligatoriedad de tipologias documentales

> Evolucion vigente: SCRUM-408 conserva este contrato y reemplaza la seleccion centralizada por estrategias de contexto. El `contexto` declarado es autoritativo; los IDs Workflow no convierten una solicitud `RADICACION` en `WORKFLOW`. En V2, `RADICACION` exige `tipoPlantillaTramite` canonico.

Objetivo: ampliar el GET existente para informar politica global, obligatoriedad individual y unicidad, preservando el ID canonico y el contrato legado.

Repos impactados: `DocuArchi.Api`, `MiApp.DTOs`, `MiApp.Services`, `MiApp.Repository` y `DocuArchiCore` para pruebas/documentacion. `MiApp.Models` no cambia porque no se crea entidad persistente.

La compatibilidad es opt-in: sin `versionContrato` se conserva `data: []`; con `versionContrato=2`, `data` es `TipologiasDocumentalesResponseDto`. No se modifica almacenamiento ni la validacion de terminacion Workflow.

Fuentes: `RA_DIG_CONFIG_DIGITALIZACION.OBLIGA_LISTA_CHEQUEO`, `ra_dig_tipos_docum_lista_chequeo.OBLIGATORIO` y `UNICO`.

## Endpoint

`GET /api/gestor-documental/tipologias-documentales`; autenticado, misma ruta física y HTTP de SCRUM-303/304/309.
