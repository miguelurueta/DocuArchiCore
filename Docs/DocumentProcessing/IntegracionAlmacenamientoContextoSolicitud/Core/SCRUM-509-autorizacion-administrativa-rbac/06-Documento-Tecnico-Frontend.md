# Integración de consumidores — SCRUM-509

Este cambio no implementa React. La búsqueda literal en el árbol React disponible no encontró un consumidor de estas once rutas; el cliente TypeScript documental de SCRUM-453 es ilustrativo. Se conserva el contrato público y deben revisarse consumidores externos antes del despliegue.

Consultar `perm` de la sesión para decidir qué acciones presentar. Las tres capacidades no se incluyen entre sí: una interfaz de operación puede necesitar OPERAR para admitir un comando y CONSULTAR para seguir su statusUrl. CONFIGURAR solo permite cambiar política; pausar exige OPERAR. El permiso de menú ADM_OCR_ALMACENAMIENTO_CONSULTA controla visibilidad y no garantiza que una llamada API esté autorizada.

El backend conserva 401 de autenticación y el 403 con envelope. Para un rechazo administrativo, mantener el significado de `message`, `errors[].Code` y `errors[].UserMessage`. Usar `meta.RequestId`/`X-Correlation-ID` para soporte. `meta.Metadata` puede contener Stage, Operation y diagnóstico técnico seguro disponible; TechnicalCode/TechnicalDetail pueden ser null y no se deben inventar ni sustituir el mensaje funcional por texto de excepción. El backend no garantiza que aparezca automáticamente un mensaje en Console; la respuesta sí es observable en Network.

Los comandos aceptados responden 202 y Location/statusUrl. No iniciar OCR ni asumir finalización por recibir Accepted. Conservar expectedRevision y la misma idempotencyKey para un replay equivalente. Un 409 conserva su significado de revisión/estado incompatible; refrescar el recurso autorizado antes de plantear otro comando. Mantener precisión de long/ulong según el contrato existente.

Las dos lecturas documentales requieren IdUsuarioDa y ACL vigente aun cuando haya capacidades administrativas. No presentar ausencia de permiso como existencia confirmada de un documento ajeno. Una revocación persistida de ACL debe afectar la siguiente lectura con el mismo JWT; cambios RBAC de capacidades se reflejan al obtener una sesión nueva y no invalidan por sí solos el JWT anterior.

Para comprobar el contrato actual usar los [36 intercambios HTTP efectivamente observados](Evidencias/Regresion/intercambios-http.json) y las [firmas/propiedades reales](04-Funciones.md). Las respuestas positivas completas y la aceptación E2E siguen pendientes; no se sustituyen con ejemplos.
