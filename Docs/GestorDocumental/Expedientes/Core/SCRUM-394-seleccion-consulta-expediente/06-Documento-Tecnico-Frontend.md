# Integración frontend

Frontend conserva `idExpediente` y `codigoUnico` del elemento seleccionado. Debe buscar con debounce, enviar máximo 50 registros, mostrar estados loading/empty/error y no enviar alias de base de datos ni capacidades. Antes de relacionar llama `validar-seleccion` con `moduloOrigen=RADICACION`. Un 401 solicita nueva sesión; 403 oculta o deshabilita la acción; 400 muestra `UserMessage`; 404 limpia la selección obsoleta.

## Objetivo
Integrar selección reutilizable sin depender de Radicación.
## Seguridad
Enviar JWT; nunca enviar permisos ni alias DB.
## Tabla De Flujo
| Paso | Request | Response |
|---|---|---|
| Buscar | POST search | página de opciones |
| Seleccionar | GET detalle | expediente normalizado |
| Confirmar | POST validar-seleccion | seleccionable y avisos |
## Estados UI
idle, loading, empty, ready, invalid y error.
## Manejo De Errores
Interpretar HTTP y mostrar `UserMessage` con `requestId` para soporte.
## Valores Que Frontend Debe Conservar
`idExpediente` y `codigoUnico`.
## Checklist
- JWT enviado.
- Debounce y limit aplicados.
- Selección revalidada antes de guardar.
- Errores y estados vacíos representados.
# Compatibilidad de controles

- `AppInputTags`: compatible directamente; para expedientes debe usarse `allowCustomValue={false}`, `mode="single"`, `options={items}` y opcionalmente `onSelectOption`.
- `AppInputSelect`: compatible con `label`, `value`, `disabled` y `meta`.
- `AppInput`: compatible al proyectar `items` como sus opciones `label/value`.
- `AppInputSearch`: compatible con `value` y `label`.

La selección persiste `value` (ID del expediente), mientras la etiqueta visible usa `label`.
