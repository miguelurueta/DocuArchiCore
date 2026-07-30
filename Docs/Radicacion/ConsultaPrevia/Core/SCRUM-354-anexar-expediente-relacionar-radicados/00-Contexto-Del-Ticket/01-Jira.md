# SCRUM-354 - API relacionar radicado consulta previa

Jira: SCRUM-354

Objetivo: implementar las acciones backend modernas para anexar un radicado a un expediente y relacionar radicados desde Consulta Previa, sin migrar controles WebForms legacy.

Endpoints:

- `POST /api/radicacion/consulta-previa/anexar-expediente`
- `POST /api/radicacion/consulta-previa/relacionar`

Contexto obligatorio:

- `openspec/context/OPSXJ_BACKEND_RULES.md`
- `Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md`
- `Docs/Architecture/Radicacion/ConsultaPrevia/PROMPT-BE-05-COPIAR-DATOS-RADICADO-CONSULTA-PREVIA.md`

