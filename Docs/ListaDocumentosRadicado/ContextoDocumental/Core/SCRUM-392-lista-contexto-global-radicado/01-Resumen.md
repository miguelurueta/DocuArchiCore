# SCRUM-392 — Resumen

SCRUM: SCRUM-392. Módulo: Gestor Documental / Contexto Documental.

Objetivo: resolver de forma canónica el gabinete y campo de un radicado de Radicación o Workflow y usar ese contexto para consultar su lista de documentos en modo `CONSULTA`.

Repos impactados: DocuArchi.Api, MiApp.DTOs, MiApp.Models, MiApp.Services, MiApp.Repository y DocuArchiCore.

Flujo funcional: autenticación → resolución explícita del contexto → consulta `ListaDocumentosRadicados/query` → lista paginada. CONSULTA es sólo lectura y no habilita eliminación.

Compatibilidad: MySQL legacy con tipos `1/2` y campos `RADICADO`, `ENLASE`, `NUMERORADICA` y `RECIBOCAJA`. Persistencia mediante DapperCrudEngine y QueryOptions.

Resultado: E2E local real aprobada con el radicado `2600466700062`, tres documentos y total tres. Véase [07-Pruebas-E2E-Real.md](07-Pruebas-E2E-Real.md).

Endpoint principal: `GET /api/gestor-documental/radicados/{radicado}/contexto-documental`.
