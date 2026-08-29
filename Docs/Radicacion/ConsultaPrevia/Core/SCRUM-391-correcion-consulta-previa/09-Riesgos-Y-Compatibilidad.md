# Riesgos y compatibilidad

## Compatibilidad

La Response agrega una propiedad opcional y conserva la semántica del preview
de SCRUM-353 y sus códigos HTTP.

## Riesgos

- Un tercero inexistente o usuario inactivo puede omitir la referencia.
- El JWT de E2E sin `defaulalias` aún no dispone de fixture live.
- Los warnings previos de la solución no se atribuyen al cambio; el build no
  presenta errores.

## Rollback

Eliminar o deshabilitar la resolución opcional de `referencia` devuelve el
contrato efectivo de SCRUM-353 sin cambios de base de datos ni migraciones.
