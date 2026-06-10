# PROMPT-01 - Contrato RADICACION, seed y TRD

## Rol

Actua como ingeniero senior .NET del repositorio DocuArchiCore. Implementa solo cambios necesarios y respeta la arquitectura existente de StorageEngine.

## Contexto

Se va a implementar el primer servicio RADICACION para construir indices de gabinete mediante providers. El frontend puede enviar todos los campos como seed, incluyendo:

```json
{
  "Trd": {
    "IdArea": 0,
    "IdSerie": 0,
    "IdSubSerie": 0,
    "IdTipoDocumento": 0,
    "NombreArea": "string",
    "NombreSerie": "string",
    "NombreSubSerie": "string",
    "NombreTipoDocumento": "string"
  }
}
```

Regla aprobada:

```text
IdTipoDocumento y NombreTipoDocumento vienen del frontend y no deben ser sobrescritos por el provider RADICACION.
Si hay expediente relacionado, el provider hereda desde expediente IdArea, IdSerie, IdSubSerie, NombreArea, NombreSerie y NombreSubSerie.
Si no hay expediente, el provider puede completar esos datos desde el documento/radicado origen.
```

## Tarea

1. Localiza los DTOs/comandos actuales de almacenamiento documental y radicacion.
2. Agrega o adapta un contrato `Trd` para que viaje como seed hacia la construccion de indices.
3. Define un modelo interno claro, por ejemplo:
   - `RequestIndexSeed`
   - `RequestTrdSeed`
   - `RadicacionIndexSeed`
4. Marca en codigo, con nombres o metadata simple, la propiedad de los campos:
   - frontend-owned: `IdTipoDocumento`, `NombreTipoDocumento`.
   - provider-owned condicional: `IdArea`, `IdSerie`, `IdSubSerie`, `NombreArea`, `NombreSerie`, `NombreSubSerie`.
5. Asegura compatibilidad con el flujo actual `Command.CamposIndexacion`.

## Restricciones

- No modificar controllers salvo que el contrato actual no tenga forma de recibir `Trd`.
- No abrir transacciones.
- No consultar base de datos en esta etapa.
- No cambiar la semantica actual de `CamposIndexacion` cuando no haya provider.

## Criterios de aceptacion

- El request puede transportar `Trd` como seed.
- `StorageContext` o el contexto equivalente tiene acceso al seed.
- El flujo actual sin provider sigue funcionando.
- El contrato deja explicita la regla de que tipo documental viene del frontend.

