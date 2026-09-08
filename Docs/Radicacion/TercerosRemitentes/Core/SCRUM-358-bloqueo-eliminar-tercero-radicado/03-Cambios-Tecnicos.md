# Cambios Tecnicos

| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| MiApp.Repository | `Repositorio/Radicador/PlantillaValidacion` | Repository | `SolicitaPlantillasRadicacionConReferenciaAsync` verifica uso del tercero externo en plantillas de radicacion | `idScript`, `idRegistro`, `defaultDbAlias` | `AppResponse<List<string>>` | Correccion de columna |
| DocuArchiCore | `tests/TramiteDiasVencimiento.Tests` | Test unitario repository | Valida que la consulta use `Destinatario_Externo_id_Dest_Ext` y no la columna interna | Mock `IDapperCrudEngine` | Assert de `QueryOptions` | Regresion focal |

## Persistencia

Antes:

```text
{plantilla_radicacion}.remit_dest_interno_id_remit_dest_int = idRegistro
```

Despues:

```text
{plantilla_radicacion}.Destinatario_Externo_id_Dest_Ext = idRegistro
```

## Compatibilidad

No se cambia el contrato publico del endpoint ni los DTOs. El cambio corrige el criterio de persistencia usado para detectar si el tercero externo ya fue radicado.

## Fuera De Alcance

- Crear nuevas tablas.
- Cambiar `ra_script_actividades`.
- Cambiar `ra_relacion_pla_validacion_pla_radicacion`.
- Cambiar frontend.
- Cambiar controller, DTOs, services o DI.
