# Publicación Jira — Administración histórica backend

Fecha: 2026-10-23. Proyecto SCRUM (DocuAchiCore). Sprint **1888 — ADMIN-CONTEXTO-HISTORICO-BE**, estado **future**, sin iniciar. Se abrevia el nombre acordado porque Jira exige menos de 30 caracteres.

Se crearon 16 tareas (SCRUM-456–471), todas **Por hacer**, asignadas a **Miguel Angel Urueta Miranda**, con etiquetas BACKEND, ADMIN-CONTEXTO-HISTORICO y ADMIN-HISTORICO-BE-XX. Se verificaron mediante GET: título, proyecto, tipo, asignación, sprint, etiquetas y texto completo de descripción. Las descripciones contienen el prompt y el contrato común completos; la norma ERR se referencia desde ellos, sin anexo redundante, para cumplir el límite de 32767 caracteres de Jira.

Búsqueda previa: sin coincidencias de los 16 nombres de archivo en descripciones accesibles. Antecedentes SCRUM-361/362/363/364 conservados; BE-16 es integración incremental, no recreación de RBAC/login/menú. No se duplicaron SCRUM-442/443. Correcciones de BE-03/08 revisadas sin bloqueadores ni mayores.

## Tickets

El ordinal BE identifica el prompt; las dependencias determinan ejecución. BE-16 se adelanta tras BE-01 para habilitar seguridad, antes de exponer consultas. Seguridad y pruebas se aplican durante cada implementación.

| Prompt | Ticket | Entrega | Fuente |
|---|---|---|---|
| BE-01 | [SCRUM-456](https://contasoftcompany.atlassian.net/browse/SCRUM-456) | Alcance y arquitectura | [01-alcance-arquitectura-consultas-admin-contexto-historico.md](../ContextoHistorico/Prompts/01-alcance-arquitectura-consultas-admin-contexto-historico.md) |
| BE-02 | [SCRUM-457](https://contasoftcompany.atlassian.net/browse/SCRUM-457) | Contratos DTO y controller | [02-contratos-dtos-controller-consultas-admin-contexto-historico.md](../ContextoHistorico/Prompts/02-contratos-dtos-controller-consultas-admin-contexto-historico.md) |
| BE-03 | [SCRUM-458](https://contasoftcompany.atlassian.net/browse/SCRUM-458) | Repositorios y consultas acotadas | [03-repositorios-queryoptions-consultas-admin-contexto-historico.md](../ContextoHistorico/Prompts/03-repositorios-queryoptions-consultas-admin-contexto-historico.md) |
| BE-04 | [SCRUM-459](https://contasoftcompany.atlassian.net/browse/SCRUM-459) | Operaciones documentos fragmentos y eventos | [04-consultas-operaciones-documentos-fragmentos-eventos.md](../ContextoHistorico/Prompts/04-consultas-operaciones-documentos-fragmentos-eventos.md) |
| BE-05 | [SCRUM-460](https://contasoftcompany.atlassian.net/browse/SCRUM-460) | Integridad y diagnostico de fallidos | [05-consultas-integridad-diagnostico-fallidos.md](../ContextoHistorico/Prompts/05-consultas-integridad-diagnostico-fallidos.md) |
| BE-06 | [SCRUM-461](https://contasoftcompany.atlassian.net/browse/SCRUM-461) | Seguridad auditoria y permisos | [06-seguridad-auditoria-observabilidad-consultas-admin.md](../ContextoHistorico/Prompts/06-seguridad-auditoria-observabilidad-consultas-admin.md) |
| BE-07 | [SCRUM-462](https://contasoftcompany.atlassian.net/browse/SCRUM-462) | Documentacion para frontend y soporte | [07-documentacion-frontend-soporte-operativo-consultas-admin.md](../ContextoHistorico/Prompts/07-documentacion-frontend-soporte-operativo-consultas-admin.md) |
| BE-08 | [SCRUM-463](https://contasoftcompany.atlassian.net/browse/SCRUM-463) | Pruebas E2E de consultas administrativas | [08-pruebas-e2e-consultas-admin-contexto-historico.md](../ContextoHistorico/Prompts/08-pruebas-e2e-consultas-admin-contexto-historico.md) |
| BE-09 | [SCRUM-464](https://contasoftcompany.atlassian.net/browse/SCRUM-464) | Inventario de configuracion efectiva | [09-inventario-configuracion-efectiva-contexto-historico.md](../ContextoHistorico/Prompts/09-inventario-configuracion-efectiva-contexto-historico.md) |
| BE-10 | [SCRUM-465](https://contasoftcompany.atlassian.net/browse/SCRUM-465) | Consulta de configuracion OCR compartida | [10-admin-config-ocr-contexto-historico.md](../ContextoHistorico/Prompts/10-admin-config-ocr-contexto-historico.md) |
| BE-11 | [SCRUM-466](https://contasoftcompany.atlassian.net/browse/SCRUM-466) | Consulta de configuracion Office compartida | [11-admin-config-office-extraction-contexto-historico.md](../ContextoHistorico/Prompts/11-admin-config-office-extraction-contexto-historico.md) |
| BE-12 | [SCRUM-467](https://contasoftcompany.atlassian.net/browse/SCRUM-467) | Salud y backlog de workers compartidos | [12-admin-workers-document-processing-contexto-historico.md](../ContextoHistorico/Prompts/12-admin-workers-document-processing-contexto-historico.md) |
| BE-13 | [SCRUM-468](https://contasoftcompany.atlassian.net/browse/SCRUM-468) | Artefactos y retencion de evidencia | [13-admin-storage-retencion-artefactos-contexto-historico.md](../ContextoHistorico/Prompts/13-admin-storage-retencion-artefactos-contexto-historico.md) |
| BE-14 | [SCRUM-469](https://contasoftcompany.atlassian.net/browse/SCRUM-469) | Politicas tecnicas chunking y limites | [14-admin-politicas-chunking-calidad-limites-contexto-historico.md](../ContextoHistorico/Prompts/14-admin-politicas-chunking-calidad-limites-contexto-historico.md) |
| BE-15 | [SCRUM-470](https://contasoftcompany.atlassian.net/browse/SCRUM-470) | Auditoria snapshots y drift | [15-admin-auditoria-snapshots-drift-config-contexto-historico.md](../ContextoHistorico/Prompts/15-admin-auditoria-snapshots-drift-config-contexto-historico.md) |
| BE-16 | [SCRUM-471](https://contasoftcompany.atlassian.net/browse/SCRUM-471) | Integracion incremental de menu y permisos | [16-admin-menu-permisos-modulo-administrador-contexto-historico.md](../ContextoHistorico/Prompts/16-admin-menu-permisos-modulo-administrador-contexto-historico.md) |

## Dependencias creadas y verificadas

28 enlaces Blocks, sin ciclos en el plan. Verificados ambos extremos, dirección y unicidad tras escritura; los 16 estados permanecieron Por hacer y el sprint future. Los enlaces indican precedencia y no son validadores automáticos de transición.

| Predecesor bloquea | Sucesor | ID enlace |
|---|---|---|
| SCRUM-456 | SCRUM-457 | 10069 |
| SCRUM-457 | SCRUM-458 | 10070 |
| SCRUM-458 | SCRUM-459 | 10071 |
| SCRUM-461 | SCRUM-459 | 10072 |
| SCRUM-459 | SCRUM-460 | 10073 |
| SCRUM-457 | SCRUM-461 | 10074 |
| SCRUM-471 | SCRUM-461 | 10075 |
| SCRUM-459 | SCRUM-462 | 10076 |
| SCRUM-460 | SCRUM-462 | 10077 |
| SCRUM-461 | SCRUM-462 | 10078 |
| SCRUM-462 | SCRUM-463 | 10079 |
| SCRUM-456 | SCRUM-464 | 10080 |
| SCRUM-464 | SCRUM-465 | 10081 |
| SCRUM-461 | SCRUM-465 | 10082 |
| SCRUM-464 | SCRUM-466 | 10083 |
| SCRUM-461 | SCRUM-466 | 10084 |
| SCRUM-464 | SCRUM-467 | 10085 |
| SCRUM-461 | SCRUM-467 | 10086 |
| SCRUM-464 | SCRUM-468 | 10087 |
| SCRUM-461 | SCRUM-468 | 10088 |
| SCRUM-464 | SCRUM-469 | 10089 |
| SCRUM-461 | SCRUM-469 | 10090 |
| SCRUM-465 | SCRUM-470 | 10091 |
| SCRUM-466 | SCRUM-470 | 10092 |
| SCRUM-467 | SCRUM-470 | 10093 |
| SCRUM-468 | SCRUM-470 | 10094 |
| SCRUM-469 | SCRUM-470 | 10095 |
| SCRUM-456 | SCRUM-471 | 10096 |

## Dependencias externas y evidencias

Los contratos compartidos SCRUM-450/453, la operación asíncrona de SCRUM-443 y los antecedentes 361–364 están referenciados en las descripciones. Esta publicación creó únicamente los 28 enlaces internos anteriores; no creó nuevos enlaces externos ni cambió sus estados. Los prerrequisitos técnicos por superficie siguen siendo obligatorios aunque no estén representados por un bloqueo adicional.

Evidencia local: `.tmp/jira-admin-historico-create/manifest.json`, `created-summary.json`, `links-verified.json` y respuestas `SCRUM-*-verified.json`. Los hashes de fuentes están en el manifiesto. Revisión textual en `.tmp/historico-backend-review-20261023/`; no certifica runtime, despliegue ni pruebas HTTP.
