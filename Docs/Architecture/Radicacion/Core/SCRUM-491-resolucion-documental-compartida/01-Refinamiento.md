# SCRUM-491 — Resolución documental compartida

Estado: refinamiento de planificación del 2026-11-13. No hay implementación ni pruebas runtime acreditadas por este documento.

El cambio OpenSpec scrum-491-prompt-be-01-resoluci-n-documental-compa contiene propuesta, decisiones D-01..12, requisitos RQ-01..12, tareas y hashes de 18 fuentes inspeccionadas.

Antecedentes: [fuente BE-01](../AutocompleteRadicadosYDetalleDocumental/prompt/Backend/BE-01-resolucion-documental-compartida.md), [exploración](../AutocompleteRadicadosYDetalleDocumental/Exploracion/01-Exploracion-Consolidada.md) y [traspaso SCRUM-496](../SCRUM-496-correccion-plantilla-predeterminada/Traspaso-BE01.md). Sus resultados históricos no se atribuyen a este ticket.

Alcance: modelos internos, repositorio independiente de resolución, orquestación y DI modular. Sin endpoint nuevo, cambios React, migración de BE-02..05, reparación de datos o corrección del PDF grande.

El plan exige las normas [LEG](../../../Core/REGLA-LEGIBILIDAD-METODOS.md), [ERR](../../../Core/REGLA-DIAGNOSTICO-ERRORES-API.md) y [DOC](../../../Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md), transportadas explícitamente a los repos hermanos. El cierre documental requiere inventario/diagramas de código realmente implementado, contrato documentation-local.json y prueba local vigente; aquí permanecen pendientes.

Preferencia de validación: MySQL local, datos reales de lectura y fixtures aislados autorizados, sin Docker. Un inventario E2E o pruebas con dobles no se presenta como ejecución E2E.
