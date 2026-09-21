# Cambios tecnicos

- `ITipologiasDocumentalesContextStrategy` reune validacion, resolucion y consulta.
- `TipologiasDocumentalesContextCoordinator` indexa por nombre y rechaza registros duplicados.
- Siete estrategias concretas encapsulan reglas y providers.
- `ServiceSolicitaListaTipologiasDocumentales` ya no contiene un `switch` de contextos.
- El resolver solo usa Workflow para `WORKFLOW` y `GESTION_RESPUESTA`.
- La extension DI registra coordinador y estrategias con alcance `scoped`.
- No hay cambios en DTO, Repository, Models ni esquema de base de datos.
