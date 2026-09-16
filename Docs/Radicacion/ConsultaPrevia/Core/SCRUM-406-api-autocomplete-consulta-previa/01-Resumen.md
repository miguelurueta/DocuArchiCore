# SCRUM-406 — Resumen

## Objetivo

Entregar autocomplete seguro para Consulta Previa sin permitir que el frontend controle alias, tabla o columna.

## Repos impactados

MiApp.DTOs, MiApp.Models, MiApp.Repository, MiApp.Services, DocuArchi.Api y DocuArchiCore.

## Endpoint

`POST /api/radicacion/consulta-previa/plantillas/{idPlantilla}/campos/{nombreCanonico}/autocomplete`.

El flujo completo y sus decisiones están en [FLUJO-TECNICO-AUTOCOMPLETE.md](FLUJO-TECNICO-AUTOCOMPLETE.md).
