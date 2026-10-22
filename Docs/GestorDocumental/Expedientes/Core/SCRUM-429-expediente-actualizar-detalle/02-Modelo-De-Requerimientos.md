# Trazabilidad

SCRUM-429 · GET /api/gestion-expedientes/{idExpediente} · Implementación integrada con CI aprobado; archivo verificado y Jira Finalizado. Sin certificación de despliegue.

| Requisito | Resultado | Código | Evidencia / verificación |
|---|---|---|---|
| RQ-01 | Proyección completa | `ExpedienteRepository.GetByIdAsync` | ExpedienteDetailRepositoryTests; live-detail.json |
| RQ-02 | Nulos y valores reales | `ExpedienteDetailRow / mapping` | ExpedienteDetailMySqlTests; live-detail.json |
| RQ-03 | Tipo desde FK RA | `IdTipoExpediente` | TIPO=99/RA=7; live-detail.json |
| RQ-04 | Organigrama único positivo | `ExpedienteOrganizationReadSupport` | cardinalidad; live-detail.json |
| RQ-05 | Versión compatible | `ExpedienteRowVersionTokenCodec / fachada Services` | fecha SQL y GetForEditAsync; mysql-projection.json |
| RQ-06 | Contrato y seguridad existentes | `DetalleExpedientesController` | HTTP 200/400/404/401; http-*.json |
| RQ-07 | Errores seguros correlacionados | `ExpedienteDetailDiagnostic / Service` | diagnostic tests; http-known.json; live-detail.json |
| RQ-08 | Persistencia y E2E reales | `MySqlTests / run-scrum429-real.cjs` | 3 MySQL + 12 E2E; dotnet-results.json |
| RQ-09 | Dossier técnico propio | `Este directorio` | README y documentos 01–10/diagramas |
| RQ-10 | Integración reproducible | `OpenSpec / orquestación` | workspace-reconstruction.json; integración y cierre verificados en closure-verified.json |

Las rutas de evidencia corresponden a `evidencias/implementacion/`. [Resultados](evidencias/implementacion/dotnet-results.json). La publicación permanece pendiente hasta CI/merge reales.
