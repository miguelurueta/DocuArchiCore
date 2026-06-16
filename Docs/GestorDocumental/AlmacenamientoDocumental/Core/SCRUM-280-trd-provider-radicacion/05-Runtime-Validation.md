# Runtime Validation

## Validaciones bloqueantes

El provider lanza excepcion de validacion CabinetIndex cuando:

- El contexto es nulo.
- Falta `CommonContext`.
- Falta `RequestId`.
- Falta `DefaultDbAlias`.
- Falta `NombreGabinete`.
- Falta policy.
- El source module no es `RADICACION`.
- Falta `StorageTrd`.
- Falta `IdTipoDocumento` frontend.
- Falta `NombreTipoDocumento` frontend.
- El source service retorna `null`.
- El source service retorna `TechnicalError`.
- El source service retorna `InvalidInput`.
- El source service retorna `Ambiguous`.
- La fuente se marca como `Found` pero no trae ningun campo TRD.
- No se generan campos.
- No se generan `ID_TIPODOCUMENTO` y `TIPODOCUMENTO`.

## Warnings no bloqueantes

Cuando la fuente RADICACION no trae un campo TRD especifico, pero el seed frontend lo trae, el provider:

- Usa el valor del seed.
- Marca el campo con source `REQUEST_SEED`.
- Agrega warning:

```text
{CAMPO} tomado desde seed frontend por ausencia en fuente RADICACION
```

## Prioridad de datos

La prioridad real de fuentes se concentra en `IRadicacionCabinetIndexSourceService`:

```text
expediente -> documento origen -> seed fallback en provider
```

El provider no consulta repositories ni SQL directamente.

