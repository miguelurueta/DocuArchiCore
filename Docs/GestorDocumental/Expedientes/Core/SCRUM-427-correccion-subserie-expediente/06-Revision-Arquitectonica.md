# Revisión arquitectónica SCRUM-427

Revisión por Codex del cambio backend D-09, con el estándar backend-architecture-review. El registro architecture-review.json fija los commits revisados. Sin hallazgos bloqueantes en el alcance implementado.

- Contratos en DTOs; validaciones y combinación de campos omitidos en Services; SQL y transacción en Repository. Se extienden componentes e interfaces existentes, sin nuevos controllers ni registros DI.
- DapperCrudEngine/QueryOptions conservados, filtros parametrizados, actualización por ID y versión con auditoría transaccional. No se cambia esquema, autorización, clasificación ni retenciones.
- Nombre máximo 70; solicitante máximo 60 para identificación. Las nuevas propiedades desconocidas se rechazan: clientes deben construir explícitamente el payload. Esta decisión funcional está documentada en D-09 y PROMPT-18.
- Presencia JSON distingue omisión y null. Los textos históricos omitidos conservan sus espacios. Validación de fechas efectivas y desbordamiento antes de escribir.
- Identidad por ID: once referencias SQL entrantes apuntan a ID_EXPEDIENTE; XML y consumidores backend revisados también usan ID.
- 137 pruebas .NET aprobadas, incluyendo MySQL aislado; 13 pruebas del oráculo; E2E real LUZ.AGUILERA aprobado con nueve registros 630–638, 68 columnas, auditoría, XML y concurrencia. Ver 05-Validaciones-Y-E2E-Backend.md.
- Riesgos residuales explícitos: adaptación y validación visual React fuera de alcance; despliegue coordinado DTOs/Repository/Services; deuda de observabilidad preexistente de OneAsync y logger de edición separada en PROMPT-16. No se atribuye esa mejora a este cambio.

La revisión local no sustituye los gates de publicación ni la validación final de integración.
