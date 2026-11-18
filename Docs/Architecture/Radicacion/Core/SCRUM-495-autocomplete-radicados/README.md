# SCRUM-495 — Autocomplete de radicados

Estado: implementación local con pruebas controladas aprobadas; aceptación real y publicación pendientes. Endpoint previsto: `POST /api/radicacion/radicados/autocomplete`.

- [Prompt BE-05 original](../AutocompleteRadicadosYDetalleDocumental/prompt/Backend/BE-05-autocomplete-radicados.md), [contrato v1](../AutocompleteRadicadosYDetalleDocumental/Exploracion/02-Contrato-Autocomplete-Radicados.md), [exploración](../AutocompleteRadicadosYDetalleDocumental/Exploracion/01-Exploracion-Consolidada.md) y [guía de consumo](../AutocompleteRadicadosYDetalleDocumental/Exploracion/03-Guia-Integracion-Frontend.md).
- Antecedentes: [resolver SCRUM-491](../SCRUM-491-resolucion-documental-compartida/Traspaso-BE02-BE05.md), SCRUM-496 selector operativo y SCRUM-492/493/494 para compatibilidad. Las evidencias anteriores no son PASS de este ticket.
- [Nombres propuestos y revisión manual](Convencion-Nombres.md), [plan de E2E](Plan-E2E.md) y [traspaso a repos hermanos](Traspaso-Implementacion.md).
- Evidencia de inspección actual: `Evidencias/inspeccion-fuentes-planificacion.json`; artefactos iniciales conservados en `Evidencias/Inicio/`.

OpenSpec: `openspec/changes/scrum-495-prompt-be-05-api-nueva-de-autocomplete-c/` en la raíz del coordinador. La carpeta propia conserva contratos/pruebas/evidencias del ticket sin acumularlos en la implementación original. Los documentos técnicos definitivos y diagramas se completan contra código implementado, no contra los nombres propuestos del plan.
