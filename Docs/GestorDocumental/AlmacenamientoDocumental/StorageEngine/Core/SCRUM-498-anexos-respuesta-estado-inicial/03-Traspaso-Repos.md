# Traspaso y bases revisadas

Repository preserva la causa interna en el resultado de Dapper. Services proyecta el diagnóstico del anexo y Core conserva pruebas, documentación y evidencia. La secuencia de integración es Repository → Services → Core. API, DTOs y Models aportan contexto.

[traspaso Services con bases y normas](../../../../../../openspec/changes/archive/2026-11-11-scrum-498-corregir-rechazo-de-anexos-de-respuesta/evidence/handoff-services.md); [bases de todos los repos](../../../../../../openspec/changes/archive/2026-11-11-scrum-498-corregir-rechazo-de-anexos-de-respuesta/evidence/baseline-repositories.json). El trabajo productivo está en la rama `scrum-498-corregir-rechazo-de-anexos-de-respuesta`, commit local de Services `c7009ddf8322f68f5fac5c944642365b41eac62f`. La API de las E2E usó el ensamblado compilado de los checkouts principales con [entrega development verificada](Evidencias/08-Cierre-Fase6.json).

Normas explícitas del coordinador, no heredadas automáticamente por repos hermanos:

- [REGLA-LEGIBILIDAD-METODOS.md](../../../../../Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md)
- [REGLA-DIAGNOSTICO-ERRORES-API.md](../../../../../Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md)
- [REGLA-VALIDACION-DOCUMENTAL-LOCAL.md](../../../../../Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md)
- [backend-architecture-review-skill-draft.md](../../../../../Architecture/Core/Skills/backend-architecture-review-skill-draft.md)

Aplicar los métodos, pruebas y revisiones por miembro exigidos en [AGENTS.md](../../../../../../AGENTS.md). El traspaso ERR incluye persistencia, respuesta HTTP serializada en Production, causa, sanitización, correlación y compatibilidad. La evidencia de fase 7 vincula los commits revisados con el código y las pruebas de cada requisito. La entrega development se verifica antes del arranque de la API y la final antes del cierre de Jira.
