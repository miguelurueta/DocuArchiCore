# Plantillas portables de menús administrativos

Estado: **implementado y verificado localmente; 26/26 tareas completas**. Sin publicación ni archivo OpenSpec. La API productiva BE-04 se ejecutará después en otro ticket; no se implementa en este cambio.

La entrada del asistente es Plantillas de menús reutilizables. Incluye catálogo OCR por datos, constructor acumulable, importación/exportación JSON sin personas, preparación por destino, perfiles opcionales y asignación únicamente de prueba habilitada. Los IDs nuevos se reservan por DBA del destino. No se escriben bases desde HTTP.

| Artefacto | Contenido |
|---|---|
| [proposal.md](proposal.md) | Motivación y alcance confirmado |
| [design.md](design.md) | Contrato por colecciones, decisiones y límites |
| [tasks.md](tasks.md) | 26 tareas verificadas |
| [Plantillas](specs/plantillas-portables-rbac/spec.md) | RQ-01..05 y RQ-15 |
| [Preparación](specs/preparacion-rbac-destino/spec.md) | RQ-06..14 |
| [Manual e índice técnico](../../../Docs/Administracion/AsistenteLocal/Core/SCRUM-PENDIENTE-plantillas-portables-rbac/README.md) | Operación, contratos por endpoint, diagramas, inventario y pruebas |
| [architecture-review.json](architecture-review.json) | Evidencia ERR de rutas locales y revisión de alcance |

Antecedente: [cambio original](../asistente-local-administracion-html-powershell/README.md). Sus evidencias históricas se conservan; los hashes previos no acreditan las fuentes modificadas. La regresión actual se liga en esta carpeta documental propia.

Límites: snapshot completo con máximo 20.000 filas/tabla; comparación conservadora y reservas DBA. El módulo versionado identifica una definición; no instala un ledger ni aplica upgrades sobre discrepancias. El límite de catálogo no equivale a una plataforma central de despliegues.
