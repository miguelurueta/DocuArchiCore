# Resumen

SCRUM: SCRUM-350
Modulo: Radicacion / ConsultaPrevia
Objetivo: entregar a React la estructura dinamica de campos consultables para Consulta Previa de Radicado.

Repos impactados:

| Repo | Alcance |
|---|---|
| DocuArchi.Api | Controller, Swagger y DI modular |
| MiApp.DTOs | Contrato publico |
| MiApp.Models | Modelos internos |
| MiApp.Repository | Consulta de metadata |
| MiApp.Services | Fachada, reglas, normalizacion y errores |
| DocuArchiCore | OpenSpec, documentacion, pruebas y evidencia |

Contrato afectado: nuevo endpoint `GET /api/radicacion/consulta-previa/plantillas/{idPlantilla}/estructura?tipo=entrante|saliente`.

Riesgo principal: identificar la fuente real de metadata de plantilla/campos sin acoplar el endpoint a nombres de tablas o controles legacy.

