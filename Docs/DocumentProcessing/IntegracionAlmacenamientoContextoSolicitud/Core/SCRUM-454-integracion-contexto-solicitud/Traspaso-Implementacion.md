# Traspaso SCRUM-454

Aplicar openspec/changes/scrum-454-05-ocr-almacenamiento-integracion-con-co/design.md y specs/jira-scrum-454/spec.md, con baselines de Evidencias/Baseline-Repos.json. Las piezas nuevas descritas son propuestas hasta su implementación.

Rutas concretas: Models/Models/GestionCorrespondencia/GestionSolicitud/AgentContext/; Repository/Repositorio/GestionCorrespondencia/GestionSolicitud/AgentContext/; Services/Service/GestionCorrespondencia/GestionSolicitud/AgentContext/Indexing/; Api/Infrastructure/DependencyInjection/SolicitudDocumentalContextServiceCollectionExtensions.cs y HostedServices existentes. Adaptador de Solicitud alrededor del contrato de admisión común, sin invertir dependencia del núcleo.

Normas explícitas del coordinador, no heredadas por repos hermanos: [AGENTS.md](../../../../../AGENTS.md), [LEG-01..08](../../../../Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md), [ERR-01..08](../../../../Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md), [DOC-01..08 y radiografia-v1](../../../../Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md). Resolver sus rutas desde el coordinador si el enlace relativo no corresponde al checkout ejecutor.

LEG: métodos, interfaces y constructores afectados con nombres españoles descriptivos, Async y XML útil de summary/param/returns reales. Justificar nombres impuestos por interfaces/framework por miembro y revisar significado/hash antes de publicar. No renombrado histórico general.

ERR: identificar contrato, consumidor y puntos de pérdida de causa antes de editar. Preservar Code/UserMessage/message/HTTP/requestId; diagnóstico disponible sanitizado en Production, sanitizar antes de truncar y conservar causa primaria/resultados fallidos y compensación secundaria. Logs correlacionados sin secretos, rutas o contenido documental. Ejecutar HTTP serializado de causa conocida/desconocida, resultado sin excepción, compensación, sanitización/correlación/compatibilidad y registrar ocho requisitos con código/prueba/resultado/hash y comandos reales en architecture-review.json.apiErrorReview.

DOC: carpeta técnica propia454, funciones/resumen con rutas reales, secuencia por API con filtros/helpers y ramas, clases con miembros, flujo textual final, Visor/SVG/PNG y revisión semántica/visual vigente. Registrar SQL cuando se requiera o justificar no aplicabilidad. Prueba local estructural no equivale a fidelidad runtime ni sustituye CI.

Pruebas y evidencia: Docs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-454-integracion-contexto-solicitud/Evidencias/ y07-Pruebas.md; E2E existente, datos/login reales, productor→worker→índice→HTTP, entradas/salidas/tablas antes/después. Identificar commits exactos por repo, CI propia para cada diff de código y reconstrucción final inmutable. Conservar configuraciones privadas del usuario. El usuario aplica SQL faltante.
