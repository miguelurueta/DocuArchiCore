# Riesgos Y Compatibilidad

## Compatibilidad

- No se cambian rutas HTTP.
- No se cambia `AppResponses<T>`.
- `Permisos` conserva los mismos flags JSON.
- `TerceroFormularioPermisosDto` queda como alias obsoleto para referencias internas.

## Riesgos

| Riesgo | Mitigacion |
|---|---|
| Token sin claims RA actualizados | Backend responde `TERCEROS_PERMISOS_FORBIDDEN` |
| Frontend cachea permisos antiguos | Frontend debe refrescar sesion/perfil ante forbidden |
| Diferencias de casing en claims | `HasPermission` compara case-insensitive |
| Autocomplete expone datos a usuario sin permiso | Requiere al menos un permiso de tercero |

## Fuera De Alcance

- Cambiar la tabla `perfilar_usuario_radicador`.
- Cambiar carga inicial de claims RA.
- Crear endpoint nuevo de permisos.
- Cambiar UI frontend.
