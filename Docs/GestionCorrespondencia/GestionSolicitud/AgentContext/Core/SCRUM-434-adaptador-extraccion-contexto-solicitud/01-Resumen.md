# SCRUM-434 — adaptador de extracción común

Estado: diseño e implementación en curso; ninguna prueba nueva declarada aprobada. Fuente: [Jira](https://contasoftcompany.atlassian.net/browse/SCRUM-434).

Se reutilizan resultados OCR/Office ya producidos y referencias de SCRUM-433. El adaptador separa preparación de fondo de lectura autorizada y limitada. El lector documental actual verifica originales; el nuevo recorrido preparado debe permanecer independiente de ese acceso físico.

Rutas previstas: MiApp.Services/Service/GestionCorrespondencia/GestionSolicitud/AgentContext/DocumentExtraction/SolicitudDocumentalExtractionService.cs y MiApp.Services/Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingPreparedTextReadService.cs. DI: DocuArchi.Api/Infrastructure/DependencyInjection/SolicitudDocumentalContextServiceCollectionExtensions.cs.

Antecedentes: [contratos 431](../SCRUM-431-base-contratos-contexto-documental/01-Resumen.md), [persistencia 432](../SCRUM-432-persistencia-contexto-documental-solicitud/01-Resumen.md), [indexación 433](../SCRUM-433-indexacion-contexto-documental-solicitud/01-Resumen.md). Esta carpeta conserva únicamente cambios y evidencias propios de 434.
