# Cambios técnicos
## Funciones
| Función | Entrada | Retorno / efecto |
|---|---|---|
| ConvertTo-ErrorReviewText | Text string | Texto Unicode normalizado sin acentos/énfasis, minúsculas y LF |
| Get-ApiErrorPromptScope | Text string | applies, existing, ambiguous, evidence y text |
| Test-ApiErrorPromptRequirements | Scope | Hallazgos con severity, code, message, expected, evidence |
| Test-PromptReview | PromptText | Hallazgos históricos más los nuevos; consolida dos diagnósticos previos de sanitización |
La aplicabilidad se obtiene de secciones Markdown OBJETIVO, ALCANCE, APLICABILIDAD y CONTRATO DE ERRORES. Se admite Tipo explícito y verbos de creación/modificación, incluyendo corrección de una operación HTTP concreta.
La evaluación recoge párrafos/viñetas con instrucciones afirmativas; excluye negaciones de obligaciones. Una prohibición de exponer datos no se interpreta como exención. Admite requisitos distribuidos; el orden textual y las formas léxicas siguen importando.
Un contrato equivalente puede usar otros campos que Metadata. Debe identificarlo y exigir consumidores, serialización, estados HTTP, conservación de message y evidencia/pruebas.
## Errores y límites
No hay nuevas excepciones de negocio. Los errores de entrada siguen usando exit 2. BLOCKER produce exit 1; MAJOR sin BLOCKER conserva exit 0. Las evidencias de faltantes contienen patrones no acreditados, no copian payloads ni ejecutan código del prompt.
No se incorporan red, LLM, paquetes ni servicios runtime. Otros detectores históricos conservan sus límites. No puede asegurarse consistencia semántica completa ni detectar todas las negaciones mediante expresiones regulares.
