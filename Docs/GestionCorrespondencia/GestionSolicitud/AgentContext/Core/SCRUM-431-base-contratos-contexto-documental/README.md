# SCRUM-431 — Contexto documental de solicitud

Base HTTP implementada e integrada en los cinco repos hermanos y Core después de CI remoto exitoso. La reconstrucción coordinada está aprobada; el archivo del flujo sigue pendiente. idRespuestaRadicado es opcional. Se conservan Radicación y Workflow y se añade Gestión de respuestas, con responsabilidad y ACL vigentes.

132 pruebas aprobadas: 49 HTTP Production con persistencia doblada, 6 de composición, 65 previas y 12 de identidad Workflow. El E2E separado pasó con un login real y 11 intercambios contra la API completa en Production, sin mocks, usando datos existentes. Los snapshots de las tablas seleccionadas no cambiaron. Se reutilizó una scope_key persistida y no se creó una clave nueva.

[Resumen](01-Resumen.md) · [Contrato](05-Contratos-Api.md) · [Guía técnica frontend](06-Documento-Tecnico-Frontend.md) · [Funciones y rutas](04-Funciones-Resumen.md) · [Pruebas](07-Pruebas.md) · [Flujo técnico TXT](Diagramas/Flujo-Tecnico-Operacion.txt) · [Visor con zoom](Diagramas/Visor.html)

Evidencia vigente: [132 casos y hashes](Evidencias/Continuacion-Final/resultado.json), [entradas HTTP reales](Evidencias/E2E-Datos-Existentes/2026-12-18T05-25-17.847Z-9149f3/entradas-http.json), [salidas HTTP reales](Evidencias/E2E-Datos-Existentes/2026-12-18T05-25-17.847Z-9149f3/salidas-http.json), [tablas antes](Evidencias/E2E-Datos-Existentes/2026-12-18T05-25-17.847Z-9149f3/tablas-antes.json) y [después](Evidencias/E2E-Datos-Existentes/2026-12-18T05-25-17.847Z-9149f3/tablas-despues.json). Los intentos previos fallidos se conservan como historia; no acreditan el resultado final.

El endpoint devuelve metadata partial/empty; la preparación y lectura de texto corresponden a fases posteriores. No requiere DDL, no hace OCR ni escribe datos de negocio. Las dependencias documentadas incluyen código histórico reutilizado; su inventario no atribuye esas implementaciones a SCRUM-431.

Los [seis repos con código pasaron CI remoto](10-Integracion-Continua.md), incluida la reconstrucción completa de los siete SHA del manifiesto. Los resultados locales anteriores se conservan como evidencia independiente. El HEAD final de Core pasó su gate y tooling antes de integrar el PR 817. La guía frontend ampliada distingue el backend entregado de la UI y pruebas de navegador pendientes.
