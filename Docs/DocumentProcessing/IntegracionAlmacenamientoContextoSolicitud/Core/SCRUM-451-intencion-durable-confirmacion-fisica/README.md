# SCRUM-451 — Intención durable y confirmación física

Estado: implementación funcional verificada en commits propios de Models, Repository, Services, API y coordinador. Publicación secuencial iniciada con Models PR 137; CI remoto bloqueado por facturación/límite de Actions y consumidores pendientes; sin activación productiva. Reconstrucción: build/API PASS, resultado global WARN por advertencias advisory del workspace.

Antecedente independiente: [SCRUM-450](../SCRUM-450-politica-identidad-persistencia/README.md). No se modifican sus evidencias históricas.

- [Diseño y decisiones D-01..D-08](../../../../../openspec/changes/archive/2026-10-27-scrum-451-02-ocr-almacenamiento-intencion-durable/refinement.md).
- [Especificación RQ-01..RQ-10](../../../../../openspec/changes/archive/2026-10-27-scrum-451-02-ocr-almacenamiento-intencion-durable/specs/jira-scrum-451/spec.md).
- [Propuesta de tareas atómicas](../../../../../openspec/changes/archive/2026-10-27-scrum-451-02-ocr-almacenamiento-intencion-durable/tasks-proposed.md).
- [Traspaso multi-repo](Traspaso-MultiRepo.md).
- [Avance y hashes del código/pruebas](Evidencias/implementation-progress.json). La revisión y evidencia por ERR-01..08 están en architecture-review.json del change y Revision-Arquitectonica.md.
- [E2E real reutilizado de almacenamiento](E2E-Almacenamiento-Real.md): login, carga por chunks, almacenamiento HTTP, intención/manifiesto y archivos físicos.
- [Revisión manual de almacenamiento y OCR real](Revision-Manual-Almacenamiento-OCR.md): documentos 10043/10047 y prueba OCR explícita del documento 10050, jobs 229/129, rutas y SQL.
- [Revisión arquitectónica](Revision-Arquitectonica.md).
- [Revisión arquitectónica](Revision-Arquitectonica.md).
- [Matriz de mutaciones y recuperación](Mutaciones-Y-Recuperacion.md): hooks de reemplazo/borrado, editor y pruebas con persistencia y archivos reales.

Documentación ampliada (reemplaza la numeración interna 01..06):

- [Resumen](01-Resumen.md), [requisitos](02-Modelo-De-Requerimientos.md), [cambios](03-Cambios-Tecnicos.md), [funciones](04-Funciones.md).
- [Contrato HTTP](05-Contratos-Api.md), [consumidor](06-Documento-Tecnico-Frontend.md), [pruebas](07-Pruebas.md), [observabilidad](08-Observabilidad.md), [operación y límites](09-Riesgos-Y-Compatibilidad.md).
- Diagramas: [casos](Diagramas/01-Casos-De-Uso.md), [secuencia](Diagramas/02-Secuencia.md), [estados](Diagramas/03-Estados.md), [clases](Diagramas/04-Clases.md).

La reconstrucción previa del baseline terminó WARN con build y API PASS; no demuestra intención atómica, recuperación, mutaciones ni cumplimiento HTTP Production. No reutilizar evidencia en caché vinculada a otros tickets.

[Estado de publicación y CI](Estado-Publicacion-CI.md): 30/30 tareas, cinco PRs integrados con CI aprobado y archivo [#749](https://github.com/miguelurueta/DocuArchiCore/pull/749) integrado; sin activación productiva.

## Cierre e integración

Los cinco PRs de implementación están integrados; sus commits y checks reales se conservan en [Estado-Publicacion-CI.md](Estado-Publicacion-CI.md) y [publication-status.json](Evidencias/publication-status.json). El snapshot implementation-progress.json conserva su fecha y hashes de revisión anteriores al merge final.

La especificación normativa queda en [jira-scrum-451](../../../../../openspec/specs/jira-scrum-451/spec.md). El [PR de archivo #749](https://github.com/miguelurueta/DocuArchiCore/pull/749) conserva el cambio completo y sincroniza los diez requisitos.
