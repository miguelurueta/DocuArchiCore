# Riesgos Y Compatibilidad

Compatibilidad:
- No se modifica el ASMX legacy.
- No se modifica estructura fisica de BD.
- No se cambia contrato existente de formulario SCRUM-332.
- Los campos de confirmacion de homonimia son opcionales y no rompen creaciones sin candidatos.
- La respuesta sigue usando `TerceroOperacionResponseDto` y `rowTom`.

Riesgos residuales:
- La tabla destino es dinamica; la seguridad depende de metadata correcta en `campos_plantilla_validacion`.
- La evaluacion de homonimia depende de reglas y normalizadores configurados correctamente.
- Si la configuracion de reglas referencia campos que no existen en metadata, la creacion debe fallar con error de configuracion controlado.
- La confirmacion de homonimia puede fallar si los candidatos cambiaron entre revision y confirmacion.

Mitigaciones:
- Service rechaza campos fuera de whitelist.
- Repository valida identificadores dinamicos antes de construir `QueryOptions`.
- Errores tecnicos se sanitizan antes de responder al frontend.
- El service bloquea la operacion si el servicio de duplicidad/homonimia no esta disponible.
- El E2E real de SCRUM-333 valido creacion, persistencia y duplicado en `destinatario_externo`.
- La regresion SCRUM-360 cubre casos negativos de homonimia y duplicidad configurables.

Rollback:
- Revertir endpoint `POST /api/PlantillaRadicado/terceros` si el despliegue exige retirar la API.
- Revertir `CrearAsync`, DTOs asociados y `CrearRegistroAsync`.
- Mantener ASMX legacy sin cambios como ruta de compatibilidad operativa.
- Si el fallo esta solo en reglas configurables, desactivar la regla afectada en configuracion antes de revertir codigo.

