# Traspaso SCRUM-416

Norma obligatoria de API en cada satélite: D:/imagenesda/GestorDocumental/DocuArchiCore/DocuArchiCore/Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md (ERR-01..08). AGENTS del coordinador no se hereda; no se localizaron AGENTS en los cuatro satélites inspeccionados. Revalidar instrucciones locales antes de editar.

DTOs D05/RQ07. Repository D01/04/06, RQ01/06/09. Services D02/03/06/07, RQ02..06/09. API D05/07, RQ07..09. Core D08..10, RQ10/11 y pruebas de todos los anteriores. Rutas exactas y verificación por tarea en tasks.md.

Reutilizar interfaces, módulos DI y AppResponses existentes. No modificar motor DapperCRUD, Models, React, reglas de registro inicial, Enviar pendiente ni legacy. D-12 permite sólo transferencia diagnóstica aditiva en dependencias compartidas auditadas. Consulta real con módulo y update null preserva columna/reglas. No confiar en hint cliente. No afirmar exclusión global entre filas ni atomicidad DA/WF.

Documentación propia: Docs/Radicacion/Tramite/Core/SCRUM-416-tomar-pendiente-modulos-2-y-3. Evidencia inicial evidence/exploration-baseline.json y e2e-inventory.json. Antes de publicar agregar resultados reales, SHAs de cada satélite y architecture-review ERR01..08 con hashes vigentes; no reutilizar aprobación de otro SCRUM.

D-11/RQ-12 añade fábrica/diagnóstico local reutilizado por servicio/provisionador/controller y causa tipada del repository. Revisar evidence/error-treatment-review.json. No llamar fábricas de otros dominios ni modificar motor base; evidencias runtime siguen pendientes.

D-12/RQ-13: corrección diagnóstica limitada a métodos compartidos de consultas DA/WF, servicio de ruta y registro Workflow inventariados; firmas anteriores compatibles y SQL/reglas sin cambios. Preservar causa antes de conversión, distinguir ausencia de fallo y conservar secundarios reales. Ver evidence/database-error-chain-audit.json y documentación 11-Auditoria-Cadena-Base-Datos.md. La prueba de integración vacía/Skip no acredita aceptación. Implementación y E2E pendientes.

Implementación local en curso: D-13/RQ-14 exceptúa exclusivamente Cause=ex del update base, pérdida reproducida por trigger real. No es una migración del motor. Documentación técnica propia actualizada; publicación/merge/Jira pendientes.
