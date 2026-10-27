# SCRUM-450 — Política, identidad y persistencia

Jira: https://contasoftcompany.atlassian.net/browse/SCRUM-450.

Estado: implementación y publicación completas (39/39 tareas); satélites integrados con CI aprobado. Procesamiento por gabinete sin restricción de usuario; 123 pruebas aprobadas, incluidas cinco pruebas en MySQL 5.1.37 con bases aisladas.

- [Resumen](01-Resumen.md).
- [Inventario, commits y diccionario](02-Cambios-Tecnicos.md).
- [Contratos](04-Contratos.md).
- [Pruebas y verificaciones](05-Pruebas.md).
- [Estados](Diagramas/03-Estados.md).

- [Funciones implementadas](03-Funciones.md).
- [Observabilidad y operación](06-Observabilidad.md).
- [Traspaso a repos](Traspaso-Repos.md).
- [Evidencia final y commits](Evidencias/implementation-validation.json).

## Antecedentes

- [Prompt fase 1](../../../../Architecture/ServicioDocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/01-politica-identidad-persistencia.md).
- [Contrato común](../../../../Architecture/ServicioDocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/00-contrato-comun.md).
- [DDL previo DocumentProcessing](../../../../Architecture/ServicioDocumentProcessing/Sql/01-create-ra-docproc-mysql51.sql).
- [Diseño PDF/A previo](../../../../Architecture/Almacenamiento/PdfA-Metadatos-StoragePipeline/07-Modelo-Datos-Jobs.md).

Evidencias históricas conservadas: [diseño inicial Jira](Evidencias/design-inicial-jira.md), [spec inicial](Evidencias/spec-inicial.md) y [contexto de repos anterior](Evidencias/multi-repo-context-anterior.md). Son snapshots de planificación, no ejecuciones de producto.

## Decisión incorporada

Procesamiento por gabinete sin filtro de usuario; base técnica mediante DocumentProcessing:StorageIntegration:BaseScopes y conexión configurada. Consulta/administración futura conserva controles del módulo consumidor. No depender de radicación/workflow para procesar.
