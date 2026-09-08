# Modelo De Requerimientos

## Objetivo

Exponer metadata normalizada de validacion UI en el formulario dinamico de terceros/remitentes sin obligar al frontend a parsear `TipoCampo`.

## Actores

- Usuario autenticado que abre formulario de tercero/remitente.
- Frontend de radicacion que renderiza campos dinamicos.
- API `POST /api/PlantillaRadicado/terceros/formulario`.

## Precondiciones

- El usuario tiene JWT valido.
- El request incluye `IdScript` valido.
- La relacion `relacion_script_plantilla` resuelve la plantilla real.
- La tabla `campos_plantilla_validacion` contiene metadata de campos.

## Postcondiciones

- Cada campo visible retorna `MaxLength`.
- Cada campo visible retorna `ValidaCapitalText`.
- Los campos invisibles no se retornan en `Campos[]`.
- Las propiedades existentes del contrato se conservan.

## Reglas De Negocio

- `MaxLength` solo se calcula para `VARCHAR(n)`, `CHAR(n)` y `NVARCHAR(n)`.
- Tipos no textuales retornan `MaxLength = null`.
- `ValidaCapitalText` retorna `true` solo cuando `valida_capital_text = 1`.
- `Obligatorio` sigue dependiendo de `Obligatorio_Campo == 1`.
- La plantilla no se hardcodea; se resuelve desde `IdScript`.

## Flujo Principal

1. Frontend envia `IdScript` y `Modo`.
2. Controller valida autenticacion, claim `defaulalias` y permisos.
3. Service resuelve plantilla y metadata por el flujo existente.
4. Service filtra campos con `Visible_Campo == 1`.
5. Service mapea `MaxLength` y `ValidaCapitalText`.
6. API retorna `AppResponses<TerceroFormularioResponseDto>`.

## Flujos Alternos

- En modo editar, `Valor` se conserva desde el registro existente y las reglas salen desde metadata.
- Si `Tipo_Campo` no declara longitud textual confiable, `MaxLength` retorna `null`.

## Validaciones

- No retornar campos invisibles.
- No inventar longitudes para `TEXT`, `INT`, `DATE`, `DATETIME` o `DECIMAL(10,2)`.
- No modificar `Control`, `Autocomplete`, `Valor`, `Permisos` ni `Ubicacion`.

## Criterios De Aceptacion

- Campo visible `VARCHAR(100)` retorna `MaxLength = 100`.
- Campo visible `VARCHAR(135)` retorna `MaxLength = 135`.
- Campo visible con `valida_capital_text = 1` retorna `ValidaCapitalText = true`.
- E2E real confirma la respuesta contra MySQL para `IdScript = 794`.

## Dependencias

- `TercerosPlantillaValidacionController`.
- `TercerosPlantillaValidacionService`.
- `CAMPOS_PLANTILLA_VALIDACION_PQR`.
- `campos_plantilla_validacion`.

## Fuera De Alcance

- Crear endpoint paralelo.
- Cambiar repository o SQL.
- Cambiar DI.
- Implementar reglas frontend.
- Normalizar duplicidad de terceros.
