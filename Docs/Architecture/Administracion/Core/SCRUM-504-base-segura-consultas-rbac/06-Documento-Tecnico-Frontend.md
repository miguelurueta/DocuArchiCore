# Consumo frontend

El alcance React está en SCRUM-507; estas rutas no crean pantallas, menú o login. Reutilizar cliente, adaptador de claims, Autorizado y controles del frontend conforme al prompt FE-02. Solicitar un nuevo login Gestión cuando se necesite un JWT con capacidades actualizadas; un JWT previo nunca evita la comprobación de autoridad vigente de estas APIs.

Listados usan data tipada y meta.Total/Page/PageSize. Mostrar estados de entidad/enlace por separado; inactivo no equivale a inexistente. R07 distingue permiso efectivo de sus perfiles de origen y no entrega token. R16 requiere capacidad específica y usa (Origen,Id) como key de fila. CorrelacionEvento es histórica; meta.RequestId identifica la petición actual. No mostrar motivos privados, key o huella.

Ante 401 utilizar el flujo de autenticación existente. 403 deniega la operación; 404 muestra recurso inexistente después de autorizar; 503 distingue dependencia/ámbito no disponibles de un listado vacío. Mostrar errors[].UserMessage y conservar errors[].Code/meta.RequestId y diagnóstico seguro de meta.Metadata para soporte. No reconstruir permisos desde nombres de perfil ni aceptar alias/actor como parámetros de seguridad.

Los botones de escritura pertenecen a las entregas siguientes; ninguna ruta de esta entrega asigna o revoca relaciones. Una lista administrativa de permisos no implica acceso documental personal del operador.
