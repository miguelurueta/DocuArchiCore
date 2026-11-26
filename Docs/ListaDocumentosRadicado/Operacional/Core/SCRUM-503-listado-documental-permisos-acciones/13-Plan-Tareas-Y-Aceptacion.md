# SCRUM-503 — Plan vigente del listado y su menú

Estado: planificación corregida por instrucción explícita del usuario. [Decisión 14](14-Ajuste-Menu-Cinco-Opciones.md) sustituye las capacidades/permisos adicionales del contrato anterior. [Tareas activas](../../../../../openspec/changes/scrum-503-p-be-actualizar-listado-documental-permi/tasks.md), [diseño](../../../../../openspec/changes/scrum-503-p-be-actualizar-listado-documental-permi/design.md), [especificación](../../../../../openspec/changes/scrum-503-p-be-actualizar-listado-documental-permi/specs/jira-scrum-503/spec.md), [contrato](05-Contratos-Api.md) y [frontend separado](06-Documento-Tecnico-Frontend.md).

La versión previa de este plan y su relación con 019 están preservadas en Refinamiento-Historico/2026-11-25-antes-ajuste-menu/manifest.json. 020 documenta el ajuste actual. Primer bloque productivo aplicado: negociación, cinco opciones, contexto, protección de filtros y rechazo del alta simulada. Compilación y 64 pruebas focales correctas en 021; un test MySQL preexistente omitido no acredita integración. HTTP/E2E y resolutores nuevos pendientes.

Actualización: 023 conserva el segundo bloque y sus pruebas HTTP/MySQL; [17](17-Aclaracion-Produccion-Expediente-Y-Limites-Del-Listado.md)/024 precisan que Producción requiere expediente y valida sus reglas en su módulo. Se retira la pregunta sobre PR sin expediente como bloqueo. El listado entrega datos/referencias y menú, manteniendo sus controles existentes; no se amplía a políticas de módulos. Esta reconciliación no cierra tareas de implementación ni E2E.

## Entregables y límites

| Área | Entregable |
|---|---|
| DTOs/Models | Referencias canónicas y negociación localizada compatibles; sin nuevos campos de matriz de permisos. |
| Repository | Predicado confiable y lecturas de acceso/contexto requeridas por el listado. |
| Services | Resolutores PR/DA/MIG aprobados, identidad/contexto y cinco descriptores simples. Sin evaluadores nuevos de políticas de firma/versiones/reemplazo. |
| API | Rutas, catálogo de errores y DI modular existentes; contrato serializado compatible. |
| Core | Pruebas propias, documentación, evidencia y flujo multirrepo. |
| React separado | Mostrar las cinco opciones y despachar a módulos, conservando apertura/DELETE y contexto originador. |

Los nueve campos aprobados se conservan. Se retiran del plan del listado 4.1–4.6 y 4.14–4.20.4 anteriores: emisión/metadata adicional y evaluadores/preparadores pertenecen a sus módulos. También se retira la exigencia de matriz JWT nueva y casos internos de versiones del listado. No se declara ese trabajo ejecutado ni se borran acuerdos o SQL.

## Criterios activos de aceptación

Todos pendientes de prueba runtime.

| Criterio | Resultado observable | RQ y tareas |
|---|---|---|
| CA-01 Ámbito | StructuredFilters no cambia relación; filas/total de dos radicados se mantienen aislados. | RQ-01; 4.8, 6.6/6.9 |
| CA-02 Contexto | Documento/gabinete/origen conservados con CanDelete=false y nuevas referencias acreditadas. | RQ-02/13; 1.2, 4.9–4.13, 6.9 |
| CA-03 Menú | Cinco entradas exactas, planas y en orden del video; sin opciones adicionales de abrir/restaurar/eliminar versión. | RQ-03/14; 4.21, 6.3/6.10 |
| CA-04 Contrato | Shape/aliases/IncludeConfig/versiones compatibles sin DocumentActions ni flags nuevos de permisos. | RQ-04/16; 4.7, 6.3 |
| CA-05 Módulos | Cada handler invoca su módulo; permisos/propiedad/maestros se validan allí y no se deducen del listado. | RQ-05/06/09/10/15/17; 2.2, 5.3 y FE-03/06 |
| CA-06 Tipología | Reutiliza contrato exacto SCRUM-500 y módulo valida; listar no ejecuta PATCH/preparador. | RQ-07/08; 6.11/6.17 y FE-04 |
| CA-07 Integración existente | Apertura fuera del menú y DELETE conservados; no alta simulada ni escrituras de listado. | RQ-10/12; 4.22, 6.12/6.17 |
| CA-08 Errores/cierre | ERR/LEG/DOC vigentes, resultados propios, E2E reales supervisadas y módulos pendientes declarados. | RQ-11/12; 6.7/6.13/6.14, 7.1–7.5 |

## Dependencias técnicas y traspaso

1. Fijar referencias exactas PR/DA/MIG desde el documento 11 dentro de la API compartida (1.2).
2. Identificar el handler/contrato real de destino para las cinco opciones (2.2). La falta de integración se declara; no se inventa un endpoint ni se implementa el módulo desde el listado.
3. Reconciliar PR Plan/sync/estado nativo con el impacto reducido (1.3) antes de crear archivos/PRs. No se ejecuta publicación durante refinamiento.
4. Acordar entorno/datos/supervisión antes de E2E reales; la visibilidad del menú por sí sola no acredita operación ejecutada.

Cada traspaso backend incluye [AGENTS](../../../../../AGENTS.md), [LEG](../../../../Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md), [ERR](../../../../Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md), [DOC](../../../../Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md), [OPSXJ](../../../../../openspec/context/OPSXJ_BACKEND_RULES.md), tareas/rutas, contratos/consumidores, commits y evidencias reales. No se presume herencia entre repos. No modificar almacenamiento, políticas DELETE ni administración RBAC.
