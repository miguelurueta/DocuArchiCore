# Riesgos y compatibilidad

## Compatibilidad

- No hay cambio HTTP ni OpenAPI.
- No se modifican DTOs publicos.
- No se modifica DDL.
- `IOcrArtifactRepository` agrega metodo nuevo sin romper consumidores existentes.
- DI se agrega en extension modular ya existente.

## Riesgos

| Riesgo | Mitigacion |
|---|---|
| PDF/A completo depende de herramienta externa. | E2E consulta `ocrmypdf --version` y documenta ausencia sin simular exito. |
| Rutas fisicas pueden filtrarse si un consumidor externo usa descriptor interno. | Documentacion y contrato indican que `InternalPath` no sale a frontend/API. |
| Politicas de retencion aun no borran archivos fisicos. | SCRUM-305 resuelve decision; ejecucion fisica queda para worker/retention consumer. |
| No hay DB real en pruebas unitarias. | Repository usa patron existente y E2E valida codigo; pruebas con DB quedan para entorno con alias real. |

## Deuda tecnica evitada

- No se crea controller OCR improvisado.
- No se agrega SQL en services.
- No se usa Entity Framework.
- No se toca Office.
- No se implementa worker fuera de alcance.
