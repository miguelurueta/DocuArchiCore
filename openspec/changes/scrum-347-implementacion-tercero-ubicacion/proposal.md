## Why

El formulario moderno de terceros/remitentes debe soportar los campos legacy de ubicacion solo cuando la plantilla tenga `Habilita_Ubicacion = 1`. La migracion debe exponer pais, departamento y municipio/ciudad sin traer deuda WebForms ni contratos `drowlist`.

## What Changes

- Agregar metadata opcional `ubicacion` al retorno de `POST /api/PlantillaRadicado/terceros/formulario`.
- Agregar endpoints GET de catalogos en cascada para paises, departamentos y municipios.
- Agregar DTOs modernos para metadata y opciones de seleccion.
- Agregar servicio/repositorio de ubicacion con `DapperCrudEngine` + `QueryOptions`.
- Actualizar DI, errores controlados y pruebas focalizadas.

## Capabilities

### New Capabilities
- jira-scrum-347: Ubicacion condicional para terceros/remitentes segun configuracion de plantilla.

### Modified Capabilities
- Terceros/remitentes: formulario dinamico, catálogos de ubicacion, DI, errores y pruebas.

## Impact

- Jira issue: https://contasoftcompany.atlassian.net/browse/SCRUM-347
- OpenSpec change path: openspec/changes/scrum-347-implementacion-tercero-ubicacion/
- Backend rules reference: openspec/context/OPSXJ_BACKEND_RULES.md
- Backend architecture review standard: Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md
