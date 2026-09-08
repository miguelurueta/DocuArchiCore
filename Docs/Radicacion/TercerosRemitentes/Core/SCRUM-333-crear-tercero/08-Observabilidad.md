# Observabilidad

Eventos registrados:
- `terceros_crear_success`
- `terceros_crear_unexpected`
- `terceros_crear_controller_unexpected`
- `terceros_homonimia_detected`
- `terceros_homonimia_confirmed`
- `terceros_homonimia_confirmation_invalid`
- `terceros_duplicidad_service_missing`

Campos:
- `requestId`
- `usuarioId`
- `idScript`
- `idRegistro`
- `durationMs`
- `idPlantillaValidacion`
- `codigoRegla`
- `candidatos`

fase:
- `controller`: autenticacion, claim `defaulalias` y permiso adicionar.
- `metadata`: resolucion de script, tabla dinamica, campos y primary key.
- `validacion_campos`: whitelist, obligatorios, tipos, longitud, correo y normalizacion.
- `duplicidad`: reglas activas y consulta de candidatos.
- `homonimia`: deteccion, revision y confirmacion.
- `persistencia`: insert dinamico y recarga de registro.
- `respuesta`: construccion de `rowTom`.

Datos prohibidos en logs:
- tokens
- passwords
- connection strings
- SQL con parametros de usuario
- contenido documental sensible

Errores:
- El factory sanitiza SQL, rutas fisicas, stack traces y secretos.
- `meta.Status` contiene codigo funcional.
- `meta.RequestId` conserva trazabilidad.

