# SCRUM-347 - Ubicacion condicional de terceros/remitentes

## Objetivo

Implementar soporte backend para los campos de ubicacion legacy de terceros/remitentes (`Pais`, `Departamento`, `Municipio` o `Ciudad`) solo cuando la plantilla de validacion tenga `Habilita_Ubicacion = 1`.

## Alcance

- `POST /api/PlantillaRadicado/terceros/formulario` ahora puede retornar `ubicacion`.
- Nuevos endpoints de catalogo:
  - `GET /api/PlantillaRadicado/terceros/ubicacion/paises`
  - `GET /api/PlantillaRadicado/terceros/ubicacion/departamentos`
  - `GET /api/PlantillaRadicado/terceros/ubicacion/municipios`
- Contratos modernos en `MiApp.DTOs`.
- Servicio y repositorio nuevos para ubicacion.
- Pruebas focales de service, repository, controller y DI.

## Decision legacy

No se migran controles WebForms (`FindControl`, `UpdatePanel`, `Hidden`, `DropDownList`, `drowlist`). El backend entrega metadata y opciones; el frontend renderiza selects modernos.
