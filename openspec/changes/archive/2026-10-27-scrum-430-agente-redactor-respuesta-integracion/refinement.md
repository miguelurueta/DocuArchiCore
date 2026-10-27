# SCRUM-430 — Refinamiento

Se reutiliza el cambio activo; no se crea otro. Alcance solicitado: refinar propuesta, diseño, escenarios y tareas. No se implementó producto ni se aprobó su publicación.

Revisión estática realizada: controller/DTO/service/repository históricos, productor de fragmentos, DI, serializer y pruebas existentes. El contexto multirepo se regeneró y su versión previa se conserva. Inventario E2E ejecutado: sin cobertura específica 430; existen runner live 294 y regresiones .NET reutilizables. Fuente Jira inicial preservada como evidencia histórica.

Decisiones D-01..D-08 y requisitos RQ-01..RQ-08; 35 tareas atómicas (13 S, 22 M, 0 L). No hay tareas completadas que preservar de la plantilla.

Se preguntó preferencia de retención. En ausencia de otra indicación se propone referencias/hashes sin copiar texto; source_not_found cuando la versión ya no esté disponible. Guardar texto requiere revisar D-05, privacidad y retención antes de implementar. RetentionDays positivo es configuración operativa obligatoria para habilitación, sin default inventado.

Hallazgos para implementación: casing PascalCase global; fragmentos serializados estructurados leídos como List<string>; BuildFragmentId local; upstreamErrors descartados; logging con radicado; selección por conexión sin prueba suficiente de autorización documental. Estos hallazgos no declaran incidentes confirmados de producción ni cumplimiento ERR runtime.

apiErrorReview objetivo: existing_api_errors. No se genera revisión arquitectónica con passed hasta ejecutar HTTP/DB/E2E y observar respuesta/logs según ERR-01..08.
