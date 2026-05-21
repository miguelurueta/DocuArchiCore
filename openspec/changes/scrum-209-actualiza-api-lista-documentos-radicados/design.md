## Context

- Jira issue key: SCRUM-209
- Jira summary: ACTUALIZA-API-LISTA-DOCUMENTOS-RADICADOS
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-209

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md

## Problem Statement

El endpoint `query` responde hoy con configuración multi-columna fija cuando `IncludeConfig=true`.
Esto impide el consumo correcto de `flatDocuments`, donde el frontend espera una vista simplificada basada en label documental y menú de acciones.
Además, el fallback del label no está especificado como contrato explícito, generando ambigüedad entre backend y frontend.

## Approach

- Mantener `ViewMode` con dos ramas explícitas:
  - `hierarchical`: conservar comportamiento vigente.
  - `flatDocuments`: construir contrato de tabla simplificado.
- Formalizar el label documental en backend:
  - `TIPODOCUMENTO` si tiene valor.
  - fallback oficial `DOC {ID}` si viene vacío.
- Ajustar `BuildTable` para que `flatDocuments` no exponga columnas irrelevantes (`PAG`, `ESTADO_FIRMA_DIGITAL`, etc.).
- Mantener payload de `ver_documento` con `IdDocumento` y `NombreGabinete`.
- Preservar compatibilidad del endpoint `action` y del wrapper `AppResponses<T>`.

## Decisions

- Se adopta `DOC {ID}` como fallback único de label.
- La simplificación de columnas aplica solo a `flatDocuments`.
- No se cambia la ruta del endpoint ni el esquema base de claims.

## Risks and Mitigations

- Riesgo: regresión en consumidores que esperaban columnas extra en `flatDocuments`.
  - Mitigación: delimitar el cambio por `ViewMode`; `hierarchical` queda intacto.
- Riesgo: diferencias de naming (`Id` vs `RowId`) entre consumidores.
  - Mitigación: mantener estructura actual de `Rows` y documentar contrato final en spec/tests.
- Riesgo: menús de acción no alineados con frontend.
  - Mitigación: pruebas de contrato para `RowActions` y payload de `ver_documento`.
