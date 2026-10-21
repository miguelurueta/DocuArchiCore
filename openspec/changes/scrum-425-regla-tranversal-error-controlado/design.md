## Context
SCRUM-425: REGLA-TRANVERSAL-ERROR-CONTROLADO. Referencias: Docs/Architecture/Expediente/Exploracion/DIAGNOSTICO-EXPEDIENTE-CREATE-FAILED.md y PROMPT-16-BE-DIAGNOSTICO-ERRORES-CREAR-EXPEDIENTE.md. No se implementa sanitización runtime ni se corrige aquel incidente.
Arquitectura: openspec/context/OPSXJ_BACKEND_RULES.md, openspec/context/multi-repo-context.md y Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md.
Solo coordinador: no se requieren modelo, esquema, rutas de controller ni DI.

## Decisions
- D-01 / RQ-01: Fuente única Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md. AGENTS.md, plantilla reutilizable, plantilla Enterprise histórica, backend rules y borrador arquitectónico la enlazan. No asumir herencia en hermanos.
- D-02 / RQ-02: Get-ApiErrorPromptScope examina OBJETIVO, ALCANCE y APLICABILIDAD/CONTRATO DE ERRORES. Distingue nueva/existente, incidental y ambigua. Una exclusión contradictoria no anula instrucciones de modificar API.
- D-03 / RQ-03: ConvertTo-ErrorReviewText normaliza Unicode, acentos, casing, énfasis y saltos. Test-ApiErrorPromptRequirements evalúa instrucciones, admite requisitos distribuidos entre párrafos y emite códigos estables. Listas y JSON sin instrucciones no acreditan requisitos. Sin comprensión semántica completa.
- D-04 / RQ-04: ERR-07 solo para existentes. Admitir campos equivalentes con consumidores, serialización, HTTP status, conservación de message y pruebas. Consolidar dos hallazgos históricos de sanitización/excepción cruda cuando aplica ERR-04.
- D-05 / RQ-05: Mantener reporte, consola y exit 0/1/2. MAJOR no fuerza fallo. Pruebas AST y CLI en repos temporales sin red.
- D-06 / RQ-06: Documentar en Docs/Architecture/Opsxj/Core/SCRUM-425-regla-tranversal-error-controlado y enlazar documentación histórica. Revisar PROMPT-16 sin modificar su contenido.

- D-07 / RQ-07: El agente aplica ERR-01..08 durante construcción y revisión. El generador incluye obligaciones en diseño/tareas. Assert-ArchitectureReviewGate integra Test-ApiErrorImplementationReview: scope/reason obligatorios; para APIs ocho requisitos únicos, explicación, estado, comando y archivos code/test/result con SHA256. ERR-07 admite no aplica solo para APIs nuevas. Reutilizar modos enforced/advisory/off y vínculo de revisión al commit; no ejecutar comandos de evidencia. Revisiones anteriores deben completar declaración antes de publicar. El revisor humano valida alcance, aserciones y resultados; integridad de archivos no equivale a corrección semántica. No se cambia runtime ni se evalúan automáticamente APIs antiguas.

## Risks

Detección léxica conservadora, con falsos positivos/negativos posibles y revisión manual necesaria. Otras reglas históricas conservan detección amplia. AGENTS del coordinador no cubre hermanos; enviar enlace en traspasos. PASS no certifica seguridad ni ejecución runtime.

## PR Composition Strategy
Strategy: single_repo
Topology template: none
Final integration PR: DocuArchiCore
Full reconstruct policy: Conservar gates del flujo de publicación. La validación local de esta implementación es sintaxis y tests PowerShell; no corresponde build .NET ni E2E de negocio.

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | DocuArchiCore | final_integration | full_reconstruct | none | Revisión y CI vigentes |
