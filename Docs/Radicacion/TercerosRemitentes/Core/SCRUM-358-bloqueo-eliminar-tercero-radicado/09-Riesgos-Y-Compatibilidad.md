# Riesgos Y Compatibilidad

## Compatibilidad

- No cambia la ruta HTTP.
- No cambia request ni response DTO.
- No cambia permisos.
- No cambia DI.
- No cambia el service.
- No cambia tablas ni migraciones.

## Riesgos

| Riesgo | Mitigacion |
|---|---|
| Plantilla dinamica de radicacion sin columna `Destinatario_Externo_id_Dest_Ext`. | Las plantillas creadas por el flujo de radicacion entrante incluyen esta columna fija. Si una plantilla historica no la tiene, el repository retornara error controlado. |
| `ra_relacion_pla_validacion_pla_radicacion` no se alimente en todos los flujos. | El bloqueo principal ya no depende de esa tabla; consulta directamente la tabla dinamica de radicacion. |
| Confusion con `remit_dest_interno_id_remit_dest_int`. | Documentado como columna interna, no criterio principal para tercero externo. |

## Rollback

Revertir el cambio en `SolicitaPlantillasRadicacionConReferenciaAsync` devolveria el comportamiento anterior, pero reabriria el bug de permitir eliminar terceros externos ya radicados.
