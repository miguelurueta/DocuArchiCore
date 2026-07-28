# SCRUM-356 - Actualizacion Reglas Formularios Tercero

## Objetivo

Actualizar el contrato de `POST /api/PlantillaRadicado/terceros/formulario` para que cada campo visible retorne metadata normalizada de validacion UI:

- `MaxLength`
- `ValidaCapitalText`

## Alcance

- DTO publico `TerceroCampoFormularioDto`.
- Mapeo en `TercerosPlantillaValidacionService.MapCampo`.
- Helper interno `ResolveMaxLength`.
- Pruebas focales de service.
- Documentacion base actualizada en `SCRUM-332-formulario-dinamico-tercero`.

## No Alcance

- No crea endpoint nuevo.
- No modifica controller.
- No modifica repository.
- No modifica frontend.
- No cambia la resolucion por `IdScript`.

## Documentacion Base Actualizada

`Docs/Radicacion/TercerosRemitentes/Core/SCRUM-332-formulario-dinamico-tercero/`
