# SCRUM-498 — anexos de respuesta en estado inicial

El validador de StorageEngine acepta un padre existente con ID positivo y estado de respuesta 0 cuando no concurre una restricción independiente. El estado inicial permite preparar anexos sin formalizar la respuesta ni modificar su estado para superar el control.

Cambio productivo: `MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/Validation/StorageAnexoRespuestaValidator.cs`. La condición de estado pasa de `<= 0` a `< 0`; la aprobación negativa y los controles de existencia/identificador se conservan. El auxiliar privado ahora describe la restricción efectiva sin llamar anulado al estado inicial o desconocido.

Antecedentes: [implementación SCRUM-250](../../SCRUM-250-Implementacion-Detallada-AnexosRespuesta.md), [arquitectura SCRUM-250](../../SCRUM-250-Arquitectura-AnexosRespuesta.md) y [integración frontend SCRUM-250](../../../Arquitectura-Final/SCRUM-250-Integracion-Frontend-AnexosRespuesta.md). SCRUM-330, commit `29713b5a82ad9c07707b900118c1b1991a431e49` de Services, introdujo el detalle anterior sin corregir el límite; se registra como historia estática, no como ejecución de ese backend.

Trazabilidad: [ticket y refinamiento OpenSpec](../../../../../../openspec/changes/scrum-498-corregir-rechazo-de-anexos-de-respuesta/refinement.md); [diseño](../../../../../../openspec/changes/scrum-498-corregir-rechazo-de-anexos-de-respuesta/design.md); PR coordinador #768. Las evidencias de este cambio permanecen en esta carpeta, separadas de SCRUM-250/330.

La fase 6 registró 60 pruebas focales, 483 regresiones, siete pruebas HTTP Production y cinco E2E reales con MySQL y disco aislados. DOC y LEG aprobaron la revisión de fase 7. La aprobación arquitectónica sigue pendiente por pérdida de causa, exposición de detalle del proveedor en el JSON y registro de la excepción completa durante el rollback. [Informe de fase 7](Evidencias/09-Revision-Arquitectonica-Fase7.json).

No se ha repetido la carga del incidente original ni se han modificado sus datos; se conservan la ruta, DTOs, catálogos, DI, React y transacción existentes.
