# Riesgos Y Compatibilidad

## Compatibilidad

- Se preservan nombres legacy mediante `nombreCampoLegacy`.
- Se normalizan canonicos para UI: `pais`, `departamento`, `municipio`.
- Se soporta `Ciudad` como canonico `municipio`.
- No se cambia el schema ni la persistencia legacy.

## Riesgos

- Algunas plantillas pueden tener `Habilita_Ubicacion = 1` sin campos visibles de ubicacion; se retorna error funcional.
- El entorno real podria tener columnas de estado adicionales no confirmadas. No se agregaron filtros inventados.
- E2E real ejecutada contra API/JWT/DB reales en `http://localhost:5022`. No queda pendiente E2E para este cierre.

## Rollback

- Remover endpoints GET de ubicacion del controller.
- Remover inyecciones DI de ubicacion.
- Remover enriquecimiento `Ubicacion` del formulario.
- Mantener DTOs no rompe consumidores si `Ubicacion` queda null, pero pueden revertirse si se requiere rollback estricto.
