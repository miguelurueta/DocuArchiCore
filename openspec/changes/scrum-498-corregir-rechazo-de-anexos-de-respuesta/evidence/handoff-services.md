# Traspaso Services — SCRUM-498

Base revisada: fd3883eeffffe0f238d001cb9a4360fbb9716487. Archivo: Service/GestorDocumental/AlmacenamientoDocumental/Validation/StorageAnexoRespuestaValidator.cs. Corregir solo estado inicial y detalle; preservar ValidateParent por contrato compatible y transacción/consumidores existentes. Ver design.md y refinement.md del coordinador.

Normas explícitas del coordinador (no se hereda AGENTS automáticamente):
- `D:/imagenesda/GestorDocumental/DocuArchiCore/DocuArchiCore/Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md`
- `D:/imagenesda/GestorDocumental/DocuArchiCore/DocuArchiCore/Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md`
- `D:/imagenesda/GestorDocumental/DocuArchiCore/DocuArchiCore/Docs/Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md`
- `D:/imagenesda/GestorDocumental/DocuArchiCore/DocuArchiCore/Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md`.

LEG: XML útil, nombres privados españoles y excepción por firma pública documentada por miembro/hash. ERR: inspeccionar consumidor/serializador, preservar causa y sanitización antes de truncar; pruebas HTTP serializadas, correlación y Production, sin cambio de status no aprobado. DOC: inventario/diagramas/casos y revisión local vigente. Evidencia propia en Docs/GestorDocumental/AlmacenamientoDocumental/StorageEngine/Core/SCRUM-498-anexos-respuesta-estado-inicial/Evidencias/ y architecture-review.json del cambio.

No tocar datos del incidente, React, catálogo/status global, DI ni interfaces intactas. No crear PR de contexto. Registrar commit real al implementar y hashes de código/prueba/resultado en apiErrorReview/codeReadabilityReview.
# Ampliación D-11

Services recibe el diagnóstico interno de Repository y emite causas conocidas mediante códigos y descripciones controladas. El coordinador y la compensación registran eventos correlacionados. Los resultados del host Production y del recorrido real se vinculan a los commits revisados por ERR y LEG. [Traspaso Repository](handoff-repository.md), [revisión del cambio](../architecture-review.json).
