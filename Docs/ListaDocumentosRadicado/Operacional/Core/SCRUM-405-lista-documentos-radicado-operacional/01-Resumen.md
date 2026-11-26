# SCRUM-405 — Lista de documentos por radicado operacional

Actualización posterior: [SCRUM-503](../SCRUM-503-listado-documental-permisos-acciones/01-Resumen.md) amplía esta API con menú negociado y resolutores propios PR/DA/MIG. Para integrar el frontend, comenzar por la [actualización de la guía técnica](06-Documento-Tecnico-Frontend.md#actualización-de-integración-scrum-503--2026-11-26), que enlaza contratos, traspaso React y pruebas vigentes. El contenido siguiente conserva el alcance y la evidencia originales de SCRUM-405.

## Estado vigente tras SCRUM-503

La frontera autenticada original se conserva y SCRUM-503 amplía el componente con cinco resolutores, menú negociado y diagnóstico de errores seguro. Consulta permanece de lectura. El listado devuelve datos/referencias/descriptores y cada módulo valida y ejecuta su operación.

SCRUM-503 modifica API, Services, Repository, DTOs y Models; Core coordina pruebas/documentación. React permanece como entrega separada. [Contrato vigente](05-Contratos-Api.md), [guía frontend](06-Documento-Tecnico-Frontend.md) e [inventario completo actual](../SCRUM-503-listado-documental-permisos-acciones/19-Inventario-Tecnico.md).

Validación posterior: 158 pruebas aisladas PASS y 55 comprobaciones reales backend PASS, con cinco orígenes y ambas fachadas; sin ejecución de opciones ni navegador. [Resultados propios de SCRUM-503](../SCRUM-503-listado-documental-permisos-acciones/24-Resultados-E2E-Reales.md). Los datos/resultados de la ficha siguiente pertenecen a SCRUM-405 y no se reutilizan como PASS de la ampliación.

## Ficha histórica de SCRUM-405

| Campo | Detalle |
|---|---|
| Tipo | API backend operacional nueva, compatible y multirrepositorio |
| Issue | `SCRUM-405 — LISTA-DOCUMENTOS-RADICADO-OPRERACIONES` |
| Endpoint nuevo | `POST /api/GestorDocumental/Documentos/ListaDocumentosRadicadosOperacional/query` |
| Endpoint preservado | `POST /api/GestorDocumental/Documentos/ListaDocumentosRadicados/query` |
| Fuentes | `RADICACION` y `WORKFLOW` |
| Relación documental | Campo canónico `ENLASE`; scope único `documentsOnly` |
| Autorización de recurso | Propietario del radicado o usuario relacionado con la tarea Workflow |
| Capacidad | `Meta.CanDelete` calculado por fila con el pipeline de restricciones existente |
| Persistencia | Reutiliza DapperCrudEngine/QueryOptions; no crea tablas ni ejecuta DDL/DML |
| Frontend | Contrato documentado; React fuera del cambio |
| Certificación | Build, pruebas focales/contrato/DI y E2E live de lectura; DELETE no certificado |

## Decisión arquitectónica

La ruta operacional es una frontera de política, no una copia del listado. El controller obtiene identidad y aliases desde el JWT; el servicio normaliza la intención, resuelve y revalida el contexto; los repositories autorizan el recurso y consultan los documentos; el mapper y la construcción Dynamic UI existentes se reutilizan. El endpoint CONSULTA permanece de sólo lectura y no acepta que el cliente eleve `SourceModule`, scope o capacidades.

## Casos de uso implementados

| Caso | Actor | Endpoint | Resultado |
|---|---|---|---|
| Listar operacional por Radicación | Cliente autenticado con radicado propio | `POST /api/GestorDocumental/Documentos/ListaDocumentosRadicadosOperacional/query` | Dynamic UI, contexto canónico y `CanDelete` por fila |
| Listar operacional por Workflow | Cliente autenticado asignado a la tarea | mismo endpoint | Dynamic UI o 403/404/409 según resolución |
| Listar en modo CONSULTA | Cliente autenticado | `POST /api/GestorDocumental/Documentos/ListaDocumentosRadicados/query` | Siempre `CONSULTA`, `documentsOnly`, `CanDelete=false` |

La operación de listado no elimina documentos. El borrado sigue perteneciendo al DELETE especializado existente y vuelve a validar sus restricciones.

## Componentes no implementados en este cambio

- Integración React/UI: excluida por decisión explícita.
- E2E destructiva de DELETE: no ejecutada; la prueba live es de solo lectura porque no se creó un documento desechable en la misma corrida.
- Scopes diferentes de `documentsOnly`: retornan 422 en la API operacional.

Véase [03-Flujo-Tecnico-Detallado.md](03-Flujo-Tecnico-Detallado.md) y [05-Pruebas.md](05-Pruebas.md).
