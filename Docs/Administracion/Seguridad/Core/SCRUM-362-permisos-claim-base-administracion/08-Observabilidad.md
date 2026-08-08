# Observabilidad

El proveedor `AdministracionClaimsProvider` es la frontera de observabilidad del cambio. Para una resolucion disponible registra nivel `Information`; para contexto invalido o fuente no disponible registra `Warning`.

| Campo | Uso | Restriccion |
|---|---|---|
| `requestId` | Correlacion de la solicitud de login. | No sustituye ni revela JWT. |
| `usuarioId` | Diagnostico del usuario interno autenticado. | No incluye login, password ni perfil. |
| `durationMs` | Medicion de la resolucion RBAC. | Solo duracion. |
| `errorCode` | `RBAC_PERMISSION_CONTEXT_INVALID` o `RBAC_PERMISSION_SOURCE_UNAVAILABLE`. | No contiene excepcion cruda. |
| `metaStatus` | `success`, `denied` o `unavailable`. | Estado tecnico sanitizado. |
| `permissionCount` | Cantidad emitida en exito. | Nunca lista codigos completos. |

Se prohíbe loguear JWT, Authorization, passwords, connection strings, SQL, stacks, contenido documental y el conjunto de permisos. El repository retorna una señal de disponibilidad sin propagar detalles; el proveedor convierte esa señal en log estructurado y cero claims administrativos.
