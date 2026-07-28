# Riesgos Y Compatibilidad

## Compatibilidad

- No cambia endpoints legacy existentes.
- No cambia estructura fisica de base de datos.
- No devuelve HTML ni contratos ASMX.
- Mantiene `AppResponses<T>`.
- SCRUM-356 agrega propiedades opcionales/aditivas: `MaxLength` y `ValidaCapitalText`.

## Riesgos Residuales

- Los permisos granulares de tercero no tienen tabla/servicio especifico en el alcance actual; la respuesta retorna banderas derivadas del modo y la seguridad real queda en backend con autorizacion y claim.
- La seleccion de `Control` se deriva de metadata existente. Si frontend requiere reglas visuales mas finas, debe cerrarse una tabla de equivalencias por `tipo_iteractua_campo` y `tipo_agrupacion_campo`.
- La tabla dinamica se resuelve desde base de datos. Si metadata contiene nombres invalidos, el repository fallara de forma controlada.
- SCRUM-356: si frontend sigue parseando `TipoCampo`, puede duplicar logica; debe usar `MaxLength` como fuente oficial.

## No Regresion

Se conserva el endpoint existente `validacion-dinamica/asignar-campos` y `listaPlantilla`.

## Rollback

- Revertir registros DI de `AddTercerosPlantillaValidacion` en `Program.cs`.
- Revertir `TercerosPlantillaValidacionController`.
- Revertir DTOs, service, errores y repository del componente.
- No se requiere rollback de base de datos porque no hay migraciones ni cambios fisicos.
