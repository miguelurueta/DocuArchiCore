# SCRUM-420/SCRUM-424 — Corrección de defaults y dependencias

## Objetivo

Se corrigieron ocho APIs existentes del formulario de creación. El backend resuelve alcance y contexto inicial por separado, entrega solo opciones compatibles, usa defaults deterministas y revalida toda la jerarquía en el POST. `idResponsable` fue retirado; creador autenticado y responsable textual son conceptos distintos.

Jerarquía: `organigrama → área → instrumento → {ciclo, serie → subserie}`; `tipoExpediente → unidadConservacion`. Nombre, alias y responsable son textos opcionales asistidos por autocomplete, no relaciones.

## Repos

La implementación se distribuye, en orden de dependencia, entre `MiApp.DTOs`, `MiApp.Repository`, `MiApp.Services`, `DocuArchi.Api` y el coordinador `DocuArchiCore`. No requiere cambios en `MiApp.Models`, `DocuArchiCore.Abstractions` ni frontend.

## Endpoints

El alcance comprende `create-model`, áreas, instrumentos, series, subseries, ciclos, autocomplete textual y creación de expediente. Las firmas finales están en `05-Contratos-Api.md`.

Evidencia canónica: `Tools/e2e-agent/reports/scrum-424-expediente-dependencies-live/summary.json` y `openspec/changes/scrum-424-expediente-correcion-default-dependencia/evidence/e2e-real-2026-10-16.md`.
