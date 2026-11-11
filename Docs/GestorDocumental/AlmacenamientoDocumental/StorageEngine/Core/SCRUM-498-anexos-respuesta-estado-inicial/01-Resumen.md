# SCRUM-498 — anexos de respuesta en estado inicial

El validador de StorageEngine acepta un padre existente con ID positivo y estado de respuesta 0 cuando no concurre una restricción independiente. El estado inicial permite preparar anexos sin formalizar la respuesta ni modificar su estado para superar el control.

Cambio productivo: `MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/Validation/StorageAnexoRespuestaValidator.cs`. La condición de estado pasa de `<= 0` a `< 0`; la aprobación negativa y los controles de existencia/identificador se conservan. El auxiliar privado ahora describe la restricción efectiva sin llamar anulado al estado inicial o desconocido.

Antecedentes: [implementación SCRUM-250](../../SCRUM-250-Implementacion-Detallada-AnexosRespuesta.md), [arquitectura SCRUM-250](../../SCRUM-250-Arquitectura-AnexosRespuesta.md) y [integración frontend SCRUM-250](../../../Arquitectura-Final/SCRUM-250-Integracion-Frontend-AnexosRespuesta.md). SCRUM-330, commit `29713b5a82ad9c07707b900118c1b1991a431e49` de Services, introdujo el detalle anterior sin corregir el límite; se registra como historia estática, no como ejecución de ese backend.

Trazabilidad: [ticket y refinamiento OpenSpec](../../../../../../openspec/changes/archive/2026-11-11-scrum-498-corregir-rechazo-de-anexos-de-respuesta/refinement.md); [diseño](../../../../../../openspec/changes/archive/2026-11-11-scrum-498-corregir-rechazo-de-anexos-de-respuesta/design.md); PR coordinador #768. Las evidencias de este cambio permanecen en esta carpeta, separadas de SCRUM-250/330.

La fase 7 corrigió las brechas de causa, sanitización y logs del recorrido de anexos. El resultado del motor conserva la excepción en memoria. HTTP y logs proyectan diagnósticos controlados y distinguen rollback y compensación. La revisión aprobó 495 pruebas de regresión, incluidas doce HTTP Production, y las cinco E2E con MySQL y disco aislados. [Hallazgos iniciales](Evidencias/09-Revision-Arquitectonica-Fase7.json), [cierre de revisión ERR](Evidencias/16-Cierre-Revision-ERR.json).

No se ha repetido la carga del incidente original ni se han modificado sus datos; se conservan la ruta, DTOs, catálogos, DI, React y transacción existentes.
