# Modelo de requerimientos — SCRUM-426

La implementación mejora el diagnóstico del POST existente `/api/gestion-expedientes`.

| Requisito | Comportamiento implementado | Evidencia |
|---|---|---|
| Compatibilidad | Conservar `message`, códigos públicos, `errors[].UserMessage` y `meta.RequestId`; diagnóstico aditivo en `meta.Metadata`. | [Contrato](05-Contratos-Api.md), [consumidor](06-Documento-Tecnico-Frontend.md). |
| Causa y contexto | Preservar causa interna disponible y operación real; distinguir fallo principal de rollback, compensación y liberación. | [Cambios técnicos](03-Cambios-Tecnicos.md), [funciones](04-Funciones.md). |
| Diagnóstico seguro | Clasificar con vocabulario controlado; no serializar excepciones ni registrar texto libre sensible. | [Observabilidad](08-Observabilidad.md), [pruebas](07-Pruebas.md). |
| Comprobación real | Ejecutar API, JWT, MySQL y XML reales; comprobar persistencia y rollback, conservando límites de cada prueba. | [E2E](evidencias/scrum426/live-diagnostics.json). |

El diseño aprobado y los requisitos originales permanecen en el [OpenSpec archivado](../../../../../openspec/changes/archive/2026-10-22-scrum-426-expediente-corregir-control-error/design.md). La corrección SQL de subseries, React y el incidente histórico de IIS son alcances separados.
