# Cambios técnicos

`DocuArchi.Api`: ocho acciones GET en RbacAdministracionConsultasController, políticas explícitas y DI modular AddAdministracion. RbacFronteraStartupFilter normaliza errores propios de binding/challenge/forbid exclusivamente bajo el prefijo RBAC; conserva el handler de autorización de Tipologías y otras rutas. No cambia Program.cs, login, menú o serialización global.

`MiApp.Services`: ResolverContextoAcreditadoAdministracionRbac exige principal autenticado, uid/usuarioid únicos y coherentes, empresa/módulo/nombre/alias contra Administracion:Rbac:Ambitos. Rechaza recovery tokens y alias compartido por varios ámbitos. Validación funcional cerrada y mapping de proyecciones mediante AutoMapper; no contiene SQL. Guardas puras reservan ADM_RBAC_* y ADMIN_SEGURIDAD_RBAC; una capacidad de administrar no exige acceso documental personal al negocio.

`MiApp.Repository`: conteo y página comparten snapshot RepeatableRead y la misma conexión. La autoridad actual incluye persona, perfil, usuario–perfil, permiso–perfil y permiso habilitados. El destinatario de la ruta nunca sustituye al actor. Una falla de lectura no se transforma en lista vacía.

Unidad de escritura compartida: cerrojo adm_rbac_serializacion(id=1) antes de autoridad y recursos; los futuros repositorios consumen RbacSesionRepositorio sin confirmar/cerrar sus recursos. Evento y cambio se confirman juntos. Clave global por base en adm_rbac_gestion_evento; SHA256 incluye actor/empresa/módulo/comando/expectativa/motivo. Replay se reautoriza y no vuelve a ejecutar el callback. Otra huella produce 409. No-op se audita sin renovar asignación. Commit incierto conserva diagnóstico para conciliar por la misma key. Cero reintentos automáticos; nunca repetir un comando con una key nueva para resolver una incertidumbre.

Auditoría: vista adm_rbac_eventos_consulta combina eventos nuevos e históricos sin migrarlos. Identidad pública (Origen,Id). Motivo privado, key, huella y resultado interno no se exponen. FechaUtc representa el campo UTC del evento; correlación histórica se distingue de meta.RequestId actual. Perfiles/relaciones conservan sus fechas históricas sin inventarles otra zona horaria.

DDL manual separado de bootstrap y reversión; CREATE implica commit y no se revierte con ROLLBACK. El runtime no instala tablas ni capacidades. Escrituras manuales externas al protocolo requieren ventana administrativa; no se promete aislamiento frente a un DBA que ignore locks. El manifiesto previo de concesiones acredita exactamente qué se puede revertir.

Límites: las capacidades/ámbitos requieren instalación y acreditación por destino; SourceAvailable del lector legacy conserva su contrato. Las nuevas rutas tienen proyecciones propias. Los futuros comandos deben comprobar estado real/delegabilidad completa dentro del callback de la unidad; probar este soporte no acepta sus APIs todavía inexistentes.
