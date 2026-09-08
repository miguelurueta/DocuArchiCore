# Pruebas y riesgos

La prueba focal es `Tools/jira-open/test-ci-validate.ps1`; se ejecuta sin red con fixtures locales. El cambio no agrega Controllers, DTOs, Models, Services, Repositories ni registros DI: por ello la regla `OPSXJ_BACKEND_RULES.md` se satisface como revisión de no aplicabilidad. La ejecución real de backend y E2E permanece gobernada por el plan y por sus runners dedicados.
