# SCRUM-425: diagnóstico de errores en prompt-review
Se añade revisión textual de requisitos de errores API al comando existente. La [norma única](../../../Core/REGLA-DIAGNOSTICO-ERRORES-API.md) define ERR-01 a ERR-08. No cambia ninguna API runtime.
## Cobertura
AGENTS.md del coordinador se aplica a este árbol y enlaza la norma. La plantilla Enterprise histórica, la nueva sección reutilizable, OPSXJ_BACKEND_RULES y el borrador arquitectónico también la enlazan.
Los repos hermanos no heredan ese AGENTS: los prompts de traspaso deben incluir el enlace. No se modificaron instrucciones globales ni satélites.
Se reutilizan opsxj.ps1, la suite CLI existente y su infraestructura temporal. Documentación previa: Docs/Architecture/Core/Opsxj/SCRUM-276-prompt-review-before-jira/.
