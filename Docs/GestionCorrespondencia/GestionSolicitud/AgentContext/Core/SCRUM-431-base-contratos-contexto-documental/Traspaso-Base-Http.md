# Traspaso explícito a repos hermanos

Alcance: ramas SCRUM-431 de DocuArchi.Api, MiApp.DTOs, MiApp.Models, MiApp.Repository y MiApp.Services; las rutas concretas están en [funciones](04-Funciones-Resumen.md) y [evidencia](Evidencias/Base-Http/resultado.json). No heredan automáticamente AGENTS del coordinador.

Aplicar [AGENTS.md](../../../../../../AGENTS.md), [LEG-01..08](../../../../../Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md), [DOC-01..08](../../../../../Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md) y [ERR-01..08](../../../../../Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md). Revisar nombre español, XML y semántica por miembro/hash; excepciones ASP.NET Core se justifican individualmente. No renombrar históricos ajenos.

Registrar evidencia de respuesta HTTP serializada, causa disponible, sanitización antes de truncado, correlación y Production en architecture-review.json.apiErrorReview; revisar compatibilidad de infraestructura compartida y commits realmente entregados. Los 40 casos HTTP con dobles no son E2E. El E2E real aún no acredita el positivo por BaseScopes:DA; no aprobar publicación con ese hueco. Enlaces/hashes no certifican comportamiento por sí solos. Completar DOC/radiografia-v1, visor/exportaciones y actualizar el TXT en el mismo cambio antes del cierre. Sin CI ni workflows de GitHub.
