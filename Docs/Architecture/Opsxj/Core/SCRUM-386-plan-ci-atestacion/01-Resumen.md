# SCRUM-386 — Plan de CI y atestación remota

## Objetivo

Convertir la clasificación CI en un `validation-plan` inmutable por unidad
funcional y publicar una atestación remota reutilizable sólo para evidencia
allowlisted compatible.

## Alcance

El cambio afecta `Tools/jira-open`, workflows de GitHub Actions, fixtures,
pruebas y documentación de DocuArchiCore. No modifica código de negocio ni
repositorios satélite.

## Endpoint

No aplica. Es tooling de CI sin endpoint HTTP, Controller, autenticación ni
contrato de API público.

## Resultado

Un PR usa `pull_request.base.sha` y `pull_request.head.sha`; un push verifica
`before..after`. Datos ambiguos quedan `blocked`; un PR documental sin
atestación reutilizable ejecuta explícitamente el perfil `docs`, en vez de
producir un verde documental artificial.
