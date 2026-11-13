# SCRUM-492 — Corrección de consultas de Consulta Previa

Estado: diseño y plan de implementación. No es documentación as-built ni evidencia de aceptación runtime.

Plan vigente: openspec/changes/scrum-492-prompt-be-02-correcci-n-de-consultas-de/ (proposal, design, specs, tasks, refinement y reportes). Incluye 12 decisiones, 12 requisitos propios y 49 tareas verificables; sólo cuatro comprobaciones estáticas están completas.

Antecedentes: [BE-02](../AutocompleteRadicadosYDetalleDocumental/prompt/Backend/BE-02-consultas-consulta-previa.md), [exploración](../AutocompleteRadicadosYDetalleDocumental/Exploracion/01-Exploracion-Consolidada.md), [SCRUM-491](../SCRUM-491-resolucion-documental-compartida/01-Resumen.md) y [traspaso](../SCRUM-491-resolucion-documental-compartida/Traspaso-BE02-BE05.md). Sus evidencias históricas conservan alcance y no acreditan adopción en este ticket.

Alcance: query/COUNT, detalle y autocomplete de campos usando tabla/dirección/identidad acreditadas, con errores seguros compatibles y E2E real obligatoria. Sin endpoint nuevo de autocomplete de radicados, cambios React, escrituras de anexar/relacionar, identidades especiales de copia, reparación histórica o despliegue IIS.

Normas: [AGENTS](../../../../../AGENTS.md), [ERR-01..08](../../../Core/REGLA-DIAGNOSTICO-ERRORES-API.md), [LEG-01..08](../../../Core/REGLA-LEGIBILIDAD-METODOS.md) y [DOC-01..08](../../../Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md). Se transportan explícitamente en [Traspaso-Implementacion](Traspaso-Implementacion.md). Inventario ejecutado de candidatos, sin ejecución live: [evidencia](Evidencias/inventario-e2e.json).

Al implementar se completarán resumen/cambios/contratos, inventario de funciones reales, casos de uso, documentación frontend y cuatro diagramas canónicos, con contratos DOC y validación local vigente. Las firmas propuestas no se presentan como símbolos implementados ni se añaden jobs documentales a CI.
