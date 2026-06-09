# Prompts de implementacion

Estos prompts dividen la arquitectura aprobada en tickets ejecutables.

Orden recomendado:

| Orden | Prompt | Proposito |
| --- | --- | --- |
| 1 | `PROMPT-01-politica-y-jobs-procesamiento-documental.md` | Crear politicas y jobs auditables. |
| 2 | `PROMPT-02-api-procesamiento-documental-pdfa-metadata.md` | Crear API y servicios reutilizables PDF/A metadata. |
| 3 | `PROMPT-03-worker-reintentos-procesamiento-documental.md` | Crear worker asincrono y reintentos. |
| 4 | `PROMPT-04-integracion-pdfa-metadata-con-almacenamiento.md` | Integrar jobs al final exitoso del almacenamiento. |
| 5 | `PROMPT-05-api-admin-reintentos-y-observabilidad.md` | Crear API administrativa de consulta/retry. |
| 6 | `PROMPT-06-pruebas-e2e-regresion-pdfa-metadata.md` | Cubrir E2E y regresion. |

Regla:

No ejecutar prompts fuera de orden salvo que exista una decision tecnica documentada.

