# SCRUM-395 — Resumen

> Vigencia SCRUM-424: [actualización as-built](SCRUM-424-Actualizacion-As-Built.md).

## Objetivo

Se implementó la consulta autenticada de instrumentos archivísticos mediante listado y detalle. El módulo distingue managers con alcance global de usuarios restringidos, cuyo organigrama activo se resuelve exclusivamente en backend a partir del alias autenticado.

## Repos y endpoint

La solución integra `MiApp.DTOs`, `MiApp.Repository`, `MiApp.Services`, `DocuArchi.Api` y el coordinador `DocuArchiCore`. Expone `GET /api/instrumentos-archivisticos` y `GET /api/instrumentos-archivisticos/{idInstrumento}`.

## Alcance

- Listar instrumentos, con filtro opcional `soloActivos`.
- Consultar el detalle por `idInstrumento`.
- Normalizar tipos `1=TRD`, `2=TVD` y cualquier otro valor como `DESCONOCIDO`.
- Responder mediante `AppResponses<T>` con `requestId` y errores sanitizados.

## Fuera de alcance

Series documentales, ciclos, retención, creación/edición de expedientes y cualquier selección de scope desde frontend.
