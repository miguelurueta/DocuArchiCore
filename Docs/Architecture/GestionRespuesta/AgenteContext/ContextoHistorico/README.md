# Contexto Historico - APIs administrativas de consulta

Esta carpeta contiene prompts arquitectonicos para implementar la capa de consultas administrativas de Contexto Historico, separada de las APIs operativas de indexacion ya existentes bajo:

```text
api/GestionCorrespondencia/respuestas/contexto-historico/indexacion/*
```

## Punto de partida

APIs administrativas existentes de operacion:

- `GET /api/GestionCorrespondencia/respuestas/contexto-historico/indexacion/estado`
- `POST /api/GestionCorrespondencia/respuestas/contexto-historico/indexacion/backfill`
- `POST /api/GestionCorrespondencia/respuestas/contexto-historico/indexacion/reconciliar`
- `POST /api/GestionCorrespondencia/respuestas/contexto-historico/indexacion/reindexar`
- `POST /api/GestionCorrespondencia/respuestas/contexto-historico/indexacion/reintentar-fallidos`
- `POST /api/GestionCorrespondencia/respuestas/contexto-historico/indexacion/extraer-documentos`

SCRUM-325 valido estas APIs de operacion con E2E real, JWT real y evidencia SQL. Esta nueva serie cubre la superficie faltante: consulta, diagnostico, auditoria, integridad y soporte administrativo.

## Prompts

| Orden | Archivo | Objetivo |
|---|---|---|
| 01 | `Prompts/01-alcance-arquitectura-consultas-admin-contexto-historico.md` | Definir alcance, boundaries, endpoints y criterios enterprise. |
| 02 | `Prompts/02-contratos-dtos-controller-consultas-admin-contexto-historico.md` | Implementar contratos DTO y controller de consultas. |
| 03 | `Prompts/03-repositorios-queryoptions-consultas-admin-contexto-historico.md` | Implementar repositorios de lectura con DapperCrudEngine y QueryOptions. |
| 04 | `Prompts/04-consultas-operaciones-documentos-fragmentos-eventos.md` | Implementar consultas por operaciones, documentos, fragmentos y eventos. |
| 05 | `Prompts/05-consultas-integridad-diagnostico-fallidos.md` | Implementar diagnostico de integridad, fallidos, colgados y reprocesables. |
| 06 | `Prompts/06-seguridad-auditoria-observabilidad-consultas-admin.md` | Separar permisos de lectura/diagnostico/auditoria y observabilidad segura. |
| 07 | `Prompts/07-documentacion-frontend-soporte-operativo-consultas-admin.md` | Documentar contratos, uso por soporte y lineamientos frontend. |
| 08 | `Prompts/08-pruebas-e2e-consultas-admin-contexto-historico.md` | Validar unit, contract, repository y E2E real de las consultas. |
| 09 | `Prompts/09-inventario-configuracion-efectiva-contexto-historico.md` | Inventariar y exponer configuracion efectiva sanitizada de Contexto Historico. |
| 10 | `Prompts/10-admin-config-ocr-contexto-historico.md` | Administrar perfiles, motores y fallback OCR usados por Contexto Historico. |
| 11 | `Prompts/11-admin-config-office-extraction-contexto-historico.md` | Administrar perfiles, motores y fallback Office Extraction. |
| 12 | `Prompts/12-admin-workers-document-processing-contexto-historico.md` | Consultar salud y configuracion de workers OCR/Office. |
| 13 | `Prompts/13-admin-storage-retencion-artefactos-contexto-historico.md` | Consultar y validar storage, artefactos y politicas de retencion. |
| 14 | `Prompts/14-admin-politicas-chunking-calidad-limites-contexto-historico.md` | Administrar politicas de chunking, calidad y limites operativos. |
| 15 | `Prompts/15-admin-auditoria-snapshots-drift-config-contexto-historico.md` | Auditar snapshots de configuracion, fallback y drift entre DB y entorno. |
| 16 | `Prompts/16-admin-menu-permisos-modulo-administrador-contexto-historico.md` | Crear modelo RBAC, permisos y menu Administrador > Contexto Historico sin romper `/api/Menu/inicioMenu`. |

## SQL

| Archivo | Objetivo |
|---|---|
| `../../../Administracion/Sql/01-admin-rbac-menu-base.sql` | Fuente transversal: define tablas RBAC normalizadas, integridad referencial, seeds base y registros de menu para Administrador > Contexto Historico. |

## Frontend

| Archivo | Objetivo |
|---|---|
| `Frontend/README.md` | Consolida la exploracion del repo React, la decision de modulo `Administrador` y la integracion esperada con menu/permisos. |
| `Frontend/01-fe-arquitectura-modulo-administrador-contexto-historico.md` | Crear la arquitectura base del modulo frontend `administrador/contextoHistorico`. |
| `Frontend/02-fe-dashboard-consultas-admin-contexto-historico.md` | Implementar el dashboard de resumen administrativo. |
| `Frontend/03-fe-operaciones-documentos-fragmentos-eventos.md` | Implementar vistas de operaciones, documentos, fragmentos y eventos. |
| `Frontend/04-fe-fallidos-integridad-artefactos.md` | Implementar vistas de fallidos, integridad y artefactos. |
| `Frontend/05-fe-configuracion-ocr-office-workers-storage.md` | Implementar vistas administrativas de configuracion OCR, Office, workers y storage. |
| `Frontend/06-fe-auditoria-snapshots-drift.md` | Implementar auditoria, snapshots y drift de configuracion. |
| `Frontend/07-fe-seguridad-sanitizacion-permisos.md` | Implementar controles frontend de seguridad, permisos y sanitizacion. |
| `Frontend/08-fe-pruebas-vitest-playwright-contexto-historico.md` | Implementar pruebas Vitest y Playwright para el modulo. |

## Principio arquitectonico

Las consultas administrativas son solo lectura. No deben ejecutar backfill, reindexacion, reconciliacion, retries ni extraccion documental. Las operaciones mutables siguen en el controller de indexacion existente.

Los prompts de configuracion administrativa deben separar consulta, validacion y mutacion. Rutas fisicas, binarios, connection strings, tokens, passwords y contenido documental deben tratarse como datos sensibles; por defecto solo se exponen de forma sanitizada o enmascarada.
