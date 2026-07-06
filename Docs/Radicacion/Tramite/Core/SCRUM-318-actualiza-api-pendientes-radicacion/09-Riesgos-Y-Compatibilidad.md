# Riesgos y compatibilidad

## Compatibilidad

- GET conserva ruta y contrato general.
- POST es aditivo y no reemplaza GET.
- Campos nuevos son aditivos.
- `id_estado_radicado`, `consecutivo_radicado`, `remitente` y `fecha_registro` se conservan.
- Accion `asignacion-tarea` se conserva y agrega payload adicional.

## Riesgos Mitigados

| Riesgo | Mitigacion |
|---|---|
| Romper consumidores GET | GET delega a flujo compatible con `PageSize=0`. |
| SQL ambiguo por join | Filtros calificados en `RawConditions`. |
| SQL injection | Valores dinamicos via parametros de `QueryOptions`. |
| Modelos de escritura impactados | Se usa proyeccion read-only. |
| POST sin filas rompe AppTable | Se retorna tabla vacia con `Total=0`. |

## Riesgos Residuales

- SearchType y StructuredFilters quedan fuera de alcance.
- No se implementa contador liviano independiente.
- La disponibilidad de filas depende del usuario autenticado y su alias.

## Confirmaciones

- No se cambiaron estados de radicado.
- No se consume legacy `.asmx`.
- No se usa `Session` legacy.
- No se introduce endpoint paralelo de listado.
- No se amplian modelos de escritura para esta consulta.

