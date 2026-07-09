# Riesgos Y Compatibilidad

## Compatibilidad

- HTTP/JSON: compatible.
- Frontend: sin cambios.
- Base de datos: sin DDL.
- Legacy VB: compatible con `MODULO_REGISTRO = RADICACION`.

## Riesgos Residuales

| Riesgo | Mitigacion |
|---|---|
| Datos historicos o llamadas internas envian modalidades como modulo | Aliases defensivos en `AuditModuleCatalog`. |
| Relajar builder permitiria modulos incorrectos | Builder sigue rechazando `WORKFLOW`, `DOCUARCHI` y `PRODUCCION`. |
| Configuracion de plantilla incompleta | Service conserva validacion de `Descripcion_tipo_radicacion`. |
| E2E real con payload entregado se detiene antes de Q07 por workflow `Id_Actvidad` | Se documenta como bloqueo ajeno a SCRUM-326; unitarias cubren Q07 y la E2E confirma ausencia del error `ModuloRegistro`. |

## Restricciones Confirmadas

- No pedir `ModuloRegistro` al frontend.
- No guardar modalidades funcionales en `MODULO_REGISTRO`.
- No modificar `tipoModuloRadicacion`.
- No modificar secuencia Q01-Q09.
