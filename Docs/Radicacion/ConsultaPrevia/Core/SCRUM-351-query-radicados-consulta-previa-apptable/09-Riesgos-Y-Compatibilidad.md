# Riesgos Y Compatibilidad

- La tabla fisica confirmada para la consulta historica de radicados es `rad_gestion`; el repository usa `DapperCrudEngine + QueryOptions` sobre esa fuente y no consulta la tabla operativa de estado `ra_rad_estados_modulo_radicacion`.
- Los campos dinamicos se proyectan solo si BE-01 los expone y el nombre fisico pasa validacion segura.
- No se introduce contrato WebForms ni ids legacy.
- El E2E live debe ejecutarse contra API y DB reales antes de archivar.
