# SCRUM-453 — Políticas y consulta autorizada

Esta carpeta documenta las once APIs de política, recuperación durable y consulta autorizada de texto de SCRUM-453. Extiende el almacenamiento/extracción de450..452 sin añadir otro worker ni activar OCR productivo.

La implementación está integrada y archivada; el cierre y las269 pruebas/once casos E2E son evidencia histórica. La revisión posterior encontró documentación insuficiente pese al PASS estructural y amplió contratos, guía frontend, funciones, persistencia y diagramas. [Hallazgos y corrección](Evidencias/Correccion-Documental.md). Esta corrección local no representa otro despliegue ni una nueva ejecución E2E.

| Necesidad | Documento |
|---|---|
| Entender objetivo, alcance y límites | [Resumen](01-Resumen.md) y [requisitos/casos](02-Modelo-De-Requerimientos.md) |
| Revisar repos, código, capas y DI | [Cambios técnicos](03-Cambios-Tecnicos.md) |
| Consultar firmas, parámetros, retornos y validaciones | [Inventario522 símbolos](04-Funciones.md) y [fichas126 miembros nuevos/modificados](Funciones/README.md) |
| Integrar un endpoint concreto | [Índice de11 documentos individuales](Integracion/README.md), uno por verbo/ruta con contrato y flujo completos |
| Consultar el contrato consolidado | [Contratos y ejemplos](05-Contratos-Api.md), [diccionario de campos](Contratos/Diccionario-De-Campos.md) |
| Implementar el consumidor frontend | [Guía de15 secciones](06-Documento-Tecnico-Frontend.md), [tipos/helper TypeScript](Contratos/cliente-storage.ts) |
| Revisar la pantalla propuesta | [Maqueta React navegable](Maqueta/administrador-ocr-almacenamiento.html) y [fuentes, reutilización y verificación](Maqueta/README.md) |
| Entender atomicidad, tablas, filtros e idempotencia | [Persistencia y transacciones](Implementacion/Persistencia-Y-Transacciones.md) |
| Desplegar, activar explícitamente o recuperar | [Guía operativa](Implementacion/Despliegue-Y-Recuperacion.md), [riesgos/compatibilidad](09-Riesgos-Y-Compatibilidad.md) |
| Ver casos, resultados y límites de pruebas | [Pruebas](07-Pruebas.md), [matriz E2E](Pruebas/Matriz-E2E.md), [observabilidad](08-Observabilidad.md) |
| Seguir el flujo visual | [Casos de uso](Diagramas/01-Casos-De-Uso.md), [lectura](Diagramas/02-Secuencia.md), [estados](Diagramas/03-Estados.md), [clases](Diagramas/04-Clases.md), [contratos/modelos](Diagramas/05-Contratos-Y-Modelos.md), [administración](Diagramas/06-Secuencia-Administrativa.md) |

- Plan y contratos: [OpenSpec](../../../../../openspec/changes/archive/2026-11-29-scrum-453-04-ocr-almacenamiento-politicas-y-consul/design.md), [requisitos](../../../../../openspec/changes/archive/2026-11-29-scrum-453-04-ocr-almacenamiento-politicas-y-consul/specs/jira-scrum-453/spec.md), [refinamiento](../../../../../openspec/changes/archive/2026-11-29-scrum-453-04-ocr-almacenamiento-politicas-y-consul/refinement.md).
- Fuentes previas: [contratos450](../SCRUM-450-politica-identidad-persistencia/04-Contratos.md), SCRUM-451 y [extracción452](../SCRUM-452-worker-extraccion-compartida/).
- Esta carpeta conserva únicamente los cambios/evidencias de453. No trasladar evidencias históricas ni usar baseline452 para certificar las APIs nuevas.
- Ejecución aprobada: [matriz E2E de 11 endpoints en tres flujos](Pruebas/Matriz-E2E.md). [Pruebas y resultados](07-Pruebas.md).
- Alcance documental local:26 archivos completos de cinco repos, declarados en documentation-local.json;522 símbolos, cuatro diagramas canónicos y dos ampliaciones. Pruebas/runners se documentan por separado; DLLs son contexto semántico. No se afirma cobertura de todo el sistema.
- Cada endpoint tiene además [cuatro diagramas propios](Integracion/Diagramas/README.md): caso de uso, secuencia, estados/decisiones y clases/contratos. Son44 diagramas individuales; junto a los seis generales se validan50. Cada guía de integración enlaza su conjunto en la sección16.
- Contexto de los diagramas: PolicyRepository y PolicyResolver previos se incluyen como dos fuentes de contexto adicionales en la configuración local. Sus bytes participan en el digest de revisión, pero no se presentan como archivos implementados por453 ni amplían el inventario de522 símbolos.
- Reglas de contraste: [DOC-01..08](../../../../Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md), [LEG-01..08](../../../../Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md), [ERR-01..08](../../../../Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md). architecture-review.json archivado conserva la revisión de implementación y sus commits; la corrección documental tiene evidencia propia.

No activar OCR productivo automáticamente. Sin nuevo worktree. Repos privados hasta ventana final de CI/merge y privados nuevamente al terminar.

La ampliación solicitada de integración por endpoint se valida separadamente en [integracion-por-endpoint.json](Evidencias/integracion-por-endpoint.json). Cada documento individual conserva enlace a su acción/DTOs y caso E2E histórico; crear la documentación no reejecuta pruebas runtime ni publica cambios.

La ampliación posterior de diagramas tiene evidencia propia en [diagramas-por-endpoint.json](Evidencias/diagramas-por-endpoint.json); conserva los resultados anteriores y contrasta firmas/relaciones Mermaid con el código actual.
