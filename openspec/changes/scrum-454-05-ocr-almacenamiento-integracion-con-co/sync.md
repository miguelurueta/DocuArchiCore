# Repo Impact Plan — SCRUM-454

## Ticket

- Jira: https://contasoftcompany.atlassian.net/browse/SCRUM-454
- Cambio: openspec/changes/scrum-454-05-ocr-almacenamiento-integracion-con-co/
- Plan de dependencias: design.md, PR Composition Strategy.

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | DI modular y conexión a hosted services existentes | pending | n/a | pending | planned |
| DocuArchiCore | yes | implementation_required | Pruebas, E2E, documentación y reconstrucción final | pending | https://github.com/miguelurueta/DocuArchiCore/pull/828 | pending | planned |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | traceability_only | Contrato público435 conservado, sin cambio planificado | pending | n/a | pending | tracked |
| MiApp.Services | yes | implementation_required | Adaptador de admisión y consumo autorizado de fondo | pending | n/a | pending | planned |
| MiApp.Repository | yes | implementation_required | Outbox transaccional y consumo en tablas existentes | pending | n/a | pending | planned |
| MiApp.Models | yes | implementation_required | Sobre interno de admisión y reservas | pending | n/a | pending | planned |

## Dependency Resolution

Baselines completos en Docs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-454-integracion-contexto-solicitud/Evidencias/Baseline-Repos.json. Models → Repository → Services → Api → Core; DTOs/Abstractions conservan sus contratos actuales. Crear PR únicamente para implementation_required.

## Traspasos obligatorios

Enlazar AGENTS.md y las normas Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md (LEG-01..08), REGLA-DIAGNOSTICO-ERRORES-API.md (ERR-01..08) y REGLA-VALIDACION-DOCUMENTAL-LOCAL.md (DOC-01..08/radiografia-v1) con rutas de evidencia y commits. No se heredan automáticamente en repos hermanos. CI por repositorio con código y reconstrucción final; documentación solo local.
