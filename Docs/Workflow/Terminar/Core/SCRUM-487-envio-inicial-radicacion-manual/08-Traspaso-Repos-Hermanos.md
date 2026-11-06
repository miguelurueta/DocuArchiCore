# SCRUM-487 — Traspaso explícito a repos hermanos

Estas obligaciones se transportan expresamente a MiApp.Services, MiApp.Repository, MiApp.Models y DocuArchi.Api; AGENTS del coordinador no se hereda automáticamente.

Aplicar [AGENTS](../../../../../AGENTS.md), [ERR-01..08](../../../../Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md), [LEG-01..08](../../../../Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md), [DOC-01..08](../../../../Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md) y [reglas backend](../../../../../openspec/context/OPSXJ_BACKEND_RULES.md).

Contrato existente: POST manual Normal/Final, sin nuevas banderas HTTP. Reutilizar catálogo/factory y causa tipada; sanitizar antes de truncar y conservar correlación en Production. Evidencia ERR por requisito en openspec/changes/scrum-487-envio-inicial-radicacion-manual/architecture-review.json, con código/prueba/resultado, comando y hashes finales. No aceptar prompt-review o compilación como sustituto.

Métodos nuevos/modificados: español descriptivo, Async y XML útil con parámetros y retorno reales. Excepciones de nombre identificadas por miembro para interfaces y composición compatibles; no renombrar código histórico globalmente. Evidencia LEG por miembro con sourceHash final en el mismo archivo.

Documentación y diagramas propios de SCRUM-487; conservar antecedentes y evidencias previas. DOC local con Roslyn y cuatro diagramas requeridos, sin nueva tarea CI.

Bases revisadas:

- DocuArchiCore: `a4bc74e19270de538dc36f83acc273579d4b95c6`, rama `scrum-487-envio-inicial-radicacion-manual`.
- MiApp.Services: `ce728b92662ae86ba0ea8a4d3c93ee0cb49a3aa3`, rama `scrum-487-envio-inicial-radicacion-manual`.
- MiApp.Repository: `1133fe1b1959005ef0b91effaad7826e95618c14`, rama `scrum-487-envio-inicial-radicacion-manual`.
- DocuArchi.Api: `e4966c48ac128829115641b125c008ce0600d237`, rama `scrum-487-envio-inicial-radicacion-manual`.
- MiApp.DTOs: `53bc203679225026e41a078ccf72617923d12952`, rama `scrum-487-envio-inicial-radicacion-manual`.
- MiApp.Models: `e4cc4bc67790b2ffdcf56565e24dad64b10a78cf`, rama `scrum-487-envio-inicial-radicacion-manual`.
- DocuArchiCore.Abstractions: `d3208150e16bdebeeddbbb50b018fedd77f0fd65`, rama `scrum-487-envio-inicial-radicacion-manual`.

Sin commits de entrega, publicación ni merge aún; no presentar estas bases como commits finales del cambio. Los checkouts originales SCRUM-485 y cambios locales ajenos se conservan.
