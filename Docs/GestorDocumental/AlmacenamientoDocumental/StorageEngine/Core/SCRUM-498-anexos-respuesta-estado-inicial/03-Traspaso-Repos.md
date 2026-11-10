# Traspaso y bases revisadas

Services implementa el FIX; Core contiene pruebas, documentación y evidencia. API, Repository, DTOs y Models conservan producción sin cambios de este SCRUM; Models se inventaría como contrato consumido. No crear PRs satélite de contexto.

[traspaso Services con bases y normas](../../../../../../openspec/changes/scrum-498-corregir-rechazo-de-anexos-de-respuesta/evidence/handoff-services.md); [bases de todos los repos](../../../../../../openspec/changes/scrum-498-corregir-rechazo-de-anexos-de-respuesta/evidence/baseline-repositories.json). El trabajo productivo está en la rama `scrum-498-corregir-rechazo-de-anexos-de-respuesta`; el validador se ha probado por hash de archivo, todavía sin commit propio de implementación.

Normas explícitas del coordinador, no heredadas automáticamente por repos hermanos:

- [REGLA-LEGIBILIDAD-METODOS.md](../../../../../Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md)
- [REGLA-DIAGNOSTICO-ERRORES-API.md](../../../../../Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md)
- [REGLA-VALIDACION-DOCUMENTAL-LOCAL.md](../../../../../Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md)
- [backend-architecture-review-skill-draft.md](../../../../../Architecture/Core/Skills/backend-architecture-review-skill-draft.md)

Revisar métodos/constructor afectados, compatibilidad, causa, sanitización y correlación contra resultados reales; el contrato alternativo de errores requiere evidencia, no una migración global. La entrega development se verifica antes de la API gestionada de fase 6, y la final antes del cierre de Jira. Ningún PASS documental sustituye esos checkpoints.
