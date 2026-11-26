# SCRUM-503 — Actualización de la documentación del componente SCRUM-405

El usuario solicitó actualizar la documentación original con la ampliación del listado. Se revisó la carpeta SCRUM-405 y se corrigió su documentación de entrada para que un consumidor encuentre el contrato vigente; la implementación, contratos completos, pruebas y evidencias nuevas siguen perteneciendo a esta carpeta SCRUM-503.

Se conservó una [copia íntegra previa de 22 archivos con hashes](Refinamiento-Historico/2026-11-26-antes-actualizar-documentacion-405/manifest.json), incluyendo las seis figuras y su contrato documental histórico. No se sobrescribieron resultados antiguos como si fueran corridas nuevas.

## Documentación actualizada

| Página SCRUM-405 | Actualización |
|---|---|
| [Resumen](../SCRUM-405-lista-documentos-radicado-operacional/01-Resumen.md) y METADATA | Estado vigente, impacto en cinco repos satélite, cinco orígenes y resultados propios SCRUM-503; ficha original identificada como histórica. |
| [Requerimientos](../SCRUM-405-lista-documentos-radicado-operacional/02-Modelo-De-Requerimientos.md) | Diferenciar condiciones WF/RA de las referencias PR/DA/MIG; menú sin políticas nuevas de ejecutores. |
| [Cambios técnicos](../SCRUM-405-lista-documentos-radicado-operacional/03-Cambios-Tecnicos.md) y [flujo](../SCRUM-405-lista-documentos-radicado-operacional/03-Flujo-Tecnico-Detallado.md) | Recorrido actual, helpers/resolutores y referencias a firmas/diagramas vigentes; detalle base conservado con su alcance explícito. |
| [Funciones](../SCRUM-405-lista-documentos-radicado-operacional/04-Funciones.md) e [inventario](../SCRUM-405-lista-documentos-radicado-operacional/04-Inventario-Tecnico.md) | Localizar inventario actual 19; corregir afirmaciones sobre pérdida de metadata con CanDelete=false y ausencia de diagnóstico técnico público. |
| [Contrato HTTP](../SCRUM-405-lista-documentos-radicado-operacional/05-Contratos-Api.md) | Cinco orígenes, negociación del menú, referencias/contexto, errores compatibles y límites de ejecutores. |
| [Guía frontend](../SCRUM-405-lista-documentos-radicado-operacional/06-Documento-Tecnico-Frontend.md) | Entrada/salida actuales, orden y payloads del menú, handlers, adaptación estricta de tipología, correlación y reconciliación por contexto. |
| [Seguridad](../SCRUM-405-lista-documentos-radicado-operacional/06-Seguridad.md) y [observabilidad](../SCRUM-405-lista-documentos-radicado-operacional/08-Observabilidad.md) | Predicados confiables, separación de autoridad, causa interna y diagnóstico seguro ERR-01..08. |
| [Pruebas](../SCRUM-405-lista-documentos-radicado-operacional/07-Pruebas.md) | 158 pruebas aisladas/55 comprobaciones reales enlazadas como SCRUM-503, con límites; corridas SCRUM-405/SCRUM-407 conservadas. |
| [Compatibilidad](../SCRUM-405-lista-documentos-radicado-operacional/09-Riesgos-Y-Compatibilidad.md) y [SQL/rollback](../SCRUM-405-lista-documentos-radicado-operacional/10-SQL-Y-Rollback.md) | Opt-in v2 y menú compatible; lectores nuevos sin DML, sin repetir SQL aplicado ni retirar el controller original para desactivar el menú. |
| Seis diagramas originales | Identificar alcance base y enlazar figuras actuales de SCRUM-503, sin inventar una nueva certificación funcional del dibujo original. |

## Verificación y límites

Se ejecutaron las cuatro pruebas existentes `Scrum405DocumentationContractTests`: cuatro correctas, cero fallos y cero omitidas, usando los ensamblados ya compilados de la implementación revisada. Verifican documentos/fuentes, sintaxis de seis diagramas y símbolos/firmas por reflexión; no sustituyen la revisión funcional. No se modificaron sus aserciones ni se añadieron pruebas que reproduzcan el texto editado.

La evidencia [032](Evidencias/032-reconciliacion-documental-405.json) registra hashes anteriores/actuales, enlaces locales, bloques JSON y TRX. El validador DOC-01..08 de SCRUM-503 contrasta su alcance productivo/diagramas/inventario/casos vigentes; el alcance base de SCRUM-405 se verifica mediante las pruebas documentales existentes y la revisión de continuidad anterior. No se declara que un único validador cubra todos los documentos o pruebe todo el comportamiento.

Esta actualización es documental. No modifica código productivo, React, API, permisos, datos, almacenamiento o escritores. Las E2E funcionales siguen siendo las ejecutadas en 025/029; no se volvieron a ejecutar operaciones reales para revisar documentación. `GESTION_CORRESPONDENCIA` independiente y navegador siguen sin acreditación propia en esta entrega. No se publicaron, mergearon o cerraron tickets como efecto de esta revisión.
