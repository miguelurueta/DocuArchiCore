# SCRUM-509 — Autorización administrativa RBAC de StorageProcessing

Estado: implementación en curso. El refinamiento está publicado en PR 815; el código, SQL y pruebas de esta implementación aún deben acreditarse con sus resultados propios.

Se sustituyen nueve guardas administrativas por capacidades CONSULTAR/CONFIGURAR/OPERAR independientes. Las dos lecturas documentales conservan IdUsuarioDa y ACL persistida. No se modifica el esquema ni el flujo de procesamiento.

Antecedentes: [SCRUM-453](../SCRUM-453-politicas-consulta-autorizada/README.md), [diseño vigente](../../../../../openspec/changes/scrum-509-migrar-nueve-apis-administrativas-de-sto/design.md), [referencia SQL revisada](../../../../../openspec/changes/scrum-509-migrar-nueve-apis-administrativas-de-sto/Evidencias/Refinamiento/Referencia-SQL-Administracion.md).

La estructura ampliada 01..09 se completará contra código implementado; 03-Cambios-Tecnicos.md/07-Pruebas.md reemplazan la numeración interna 02-Cambios-Tecnicos.md/05-Pruebas.md. No se declara PASS documental, E2E ni migración aplicada por este README.

Prevalidación real de solo lectura: [resultado](Evidencias/Preflight/resultado.json). Traspaso y normas: [Services/API](Implementacion/Traspaso-Services-Api.md).
