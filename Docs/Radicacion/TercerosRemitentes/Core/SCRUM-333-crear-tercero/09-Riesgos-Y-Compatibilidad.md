# Riesgos Y Compatibilidad

Compatibilidad:
- No se modifica el ASMX legacy.
- No se modifica estructura fisica de BD.
- No se cambia contrato existente de formulario SCRUM-332.

Riesgos residuales:
- La tabla destino es dinamica; la seguridad depende de metadata correcta en `campos_plantilla_validacion`.
- La prueba E2E real queda pendiente por ambiente.
- El proyecto de tests tiene errores preexistentes de compilacion en tests de `PlantillaRadicacionController`, lo que impide ejecutar el filtro focal.

Mitigaciones:
- Service rechaza campos fuera de whitelist.
- Repository valida identificadores dinamicos antes de construir `QueryOptions`.
- Errores tecnicos se sanitizan antes de responder al frontend.

