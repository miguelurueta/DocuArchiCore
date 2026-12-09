# Ampliación backend de consultas RBAC — SCRUM-504

Alcance implementado: D-13..D-17 y RQ-18..RQ-22 del cambio OpenSpec. Se preservan las ocho rutas previas y se añaden dos GET. No se modifican React, login, emisor de claims, menú, comandos de SCRUM-505/506 ni esquema productivo. La maqueta es contexto de lectura; estas pruebas no certifican integración visual.

## Consultas adicionales

Base: `/api/administracion/seguridad/rbac`. Ambas rutas exigen `perm=ADM_RBAC_CONSULTAR`, ámbito acreditado y autoridad vigente en la unidad transaccional existente. No se necesitan nuevas capacidades ni concesiones en base de datos.

| API | Ruta | Propósito y resultado |
|---|---|---|
| [R17](Apis/R17-ConsultarCatalogoPermisosContextualizadoAlPerfilRbac.md) | GET `/perfiles/{perfilCodigo}/catalogo-permisos` | Catálogo completo contextualizado; incluye permisos nunca vinculados. Devuelve `RbacPermisoContextualDto[]`. |
| [R18](Apis/R18-BuscarUsuariosParaSeleccionAdministrativaRbac.md) | GET `/usuarios` | Buscar personas por ID/Login dentro del ámbito administrativo, incluso sin perfiles. Devuelve `RbacUsuarioSeleccionDto[]`. |

R17 acepta Page, PageSize, Buscar, Activo, Modulo y EstadoAsignacion; R18 acepta Page, PageSize, Buscar y Activo. Page>=1, PageSize 1..100 (25 defecto), Buscar<=120 y Modulo<=80. Orden fijo: Codigo/Id de permiso para R17, Login/UsuarioId para R18. Filtros reconocidos incompatibles producen 400; parámetros arbitrarios desconocidos siguen sujetos al binding MVC existente y no se convierten en SQL u orden.

En R17 `Activo` refiere al permiso, no al perfil. `EstadoAsignacion` admite activo, inactivo, ausente y sin_asignar. Sin filtro incluye todo el catálogo. Un perfil inactivo conserva sus relaciones configuradas; no concede acceso efectivo. R03/R04 mantienen sus filtros y significados; no se amplía PerfilCodigo de query fuera de auditoría.

| Permiso | Vínculo | EstadoAsignacion de salida | RelacionActiva | AsignadoEn | Incluido en sin_asignar |
|---|---|---|---|---|---|
| A | Existente activo | activo | true | Fecha original | No |
| B | Existente revocado | inactivo | false | Fecha original | Sí |
| C | Nunca vinculado | ausente | null | null | Sí |

La salida contextual contiene PerfilCodigo, PerfilActivo, Permiso (proyección existente), EstadoAsignacion, RelacionActiva nullable, AsignadoEn nullable y AsignadoPor nullable. No fabricar fecha mínima ni interpretar ausente como vínculo revocado. El Total cuenta el conjunto filtrado antes de paginar; no restar páginas del catálogo y de R04.

R18 publica únicamente UsuarioId, Login y UsuarioActivo. Activo=true equivale a Estado_Usuario=1; false agrupa los demás estados como en R05. No devuelve nombre personal, iniciales, área, correo o contenido documental. Las fuentes de autocomplete revisadas de radicación/workflow pertenecen a contextos y autorización diferentes; no se reutilizan como directorio administrativo sin acreditación. La búsqueda nueva reutiliza tabla, conexión, autorización, engine y paginación existentes.

## Conteos agregados compatibles

R01, R02 y Perfil anidado en R06 añaden cuatro propiedades long. Se calculan en la misma lectura SQL con subconsultas correlacionadas e índices de perfil, sin una petición/conexión adicional por fila. No se añaden consultas HTTP por cada perfil.

| Propiedad | Qué cuenta |
|---|---|
| PermisosVinculados | Todos los vínculos permiso–perfil, activos o inactivos. |
| PermisosActivos | Vínculos activos cuyo permiso también está activo. |
| UsuariosVinculados | Todas las membresías, incluidas revocadas y personas inactivas. |
| UsuariosActivos | Membresías activas cuya persona tiene Estado_Usuario=1. |

Son conteos de configuración independientes del estado propio del perfil y de PageSize. Un perfil inactivo puede tener PermisosActivos positivos y seguir sin conceder acceso. No representan impacto de un comando ni acceso efectivo certificado.

R05 añade OtrosPerfilesActivos: número de membresías activas del mismo usuario en otros perfiles activos, excluido el perfil de ruta. No utiliza Total-1 y no exige que la membresía actual esté activa. La cifra describe perfiles del usuario aunque su persona esté inactiva; UsuarioActivo continúa separado.

## Efectivos y auditoría

R07 mantiene `Codigo` y `PerfilesOrigen:string[]`; añade Nombre, Descripcion, Modulo y `PerfilesOrigenDetalle:[{Codigo,Nombre}]`. Ambos conjuntos de orígenes conservan la misma ordenación por código y contienen todas las vías activas para cada permiso paginado. Primero se pagina/deduplica el permiso y después se consulta, en una sola lectura, los orígenes de esos IDs y destinatario dentro del mismo snapshot. No se usan páginas visibles de otros catálogos para completar nombres.

R16 mantiene `Id:ulong` numérico y añade propiedades calculadas antes de serializar:

```json
{
  "Origen": "gestion",
  "Id": 9007199254740993,
  "IdExacto": "9007199254740993",
  "ClaveEvento": "gestion:9007199254740993"
}
```

El consumidor que no maneje enteros de 64 bits dispone de la cadena exacta sin convertir un Number ya redondeado. Id no cambia de tipo, IdExacto usa cultura invariant y ClaveEvento separa las dos procedencias. FechaUtc sigue explícitamente UTC. Motivo privado, key, huella y resultado_json permanecen excluidos. Buscar sigue filtrando código de perfil; no se promete búsqueda por motivo/actor/operación. La capacidad de auditoría sigue siendo independiente de la consulta general.

## Recorrido y compatibilidad

Controller → Service → Repository → RbacUnidadTrabajo/RbacSesionRepositorio → IDapperCrudEngine.GetAllBeginTransAsync. Se reautorizan persona/perfil/membresía/enlace/permiso actuales antes de comprobar existencia del perfil y antes del COUNT/página. Una conexión y RepeatableRead mantienen autoridad, recurso, total, filas y enriquecimiento en la misma vista. No hay engine alternativo, SQL del cliente, migraciones o provisión automática.

Las nuevas acciones son ConsultarCatalogoPermisosContextualizadoAlPerfilRbacAsync y BuscarUsuariosParaSeleccionAdministrativaRbacAsync. El servicio incorpora dos tipos cerrados y valida aplicabilidad de EstadoAsignacion; el repositorio añade LEFT JOIN contextual, selección mínima, agregados y enriquecimiento de orígenes. AutoMapper conserva nulls de vínculo ausente y proyecciones públicas. [Inventario de firmas y objetivos](04-Funciones.md).

Envelope conservado: success/message/data/meta/errors; metadatos internos Total/Page/PageSize/RequestId. R02 sigue siendo objeto; los otros nueve GET retornan arreglos. No se transforma el contrato a POST DynamicUiTableDto. Los controles AppTable se estudiaron como presentación; este trabajo no cambia su configuración ni certifica su consumo.

Errores conservados: 400 parámetros, 401 autenticación, 403 autoridad/ámbito, 404 perfil o usuario de ruta inexistente después de autorizar, 503 fuente/ámbito indisponible, 500 inesperado controlado. R18 no produce 404 por búsqueda vacía. Frontera/fábrica existentes preservan código público/message, UserMessage, causa interna, diagnóstico técnico sanitizado y RequestId observable en Production. No exponer SQL, rutas físicas, tokens o excepciones crudas en respuestas/logs.

## Pruebas y evidencia

Se añadieron 19 casos: 15 unitarios/contrato y cuatro de integración/E2E HTTP. Junto a la suite administrativa previa se ejecutaron **74 casos, 74 correctos, cero omitidos** en MySQL **5.1.37-community**, con MySql.Data/DapperCrud y host HTTP Production. Datos A/B/C/D cubren permisos activos/inactivos, vínculos activos/revocados/ausentes, perfil y persona inactivos, conteos y paginación. Se verifican selector sin perfiles, orígenes múltiples, IdExacto>2^53, privacidad y autorización antes de 404 tras revocación.

Reporte: `openspec/changes/scrum-504-rbac-01-base-segura-y-consultas-administ/evidencias/ampliacion-mysql51-real.json`. Resultado TRX original en `.tmp/scrum504-ampliacion-mysql51-tests/mysql51.trx`, con copia/hash de evidencia al cerrar revisión. El fixture se creó con nombre aleatorio y marca de propiedad, se eliminó tras las pruebas y registró cero escrituras en docuarchi. No se usaron credenciales/JWT de personas reales para estas pruebas sintéticas.

La suite no acredita navegador React, ni aceptación de comandos futuros. El backend temporal de pruebas no sustituye el proceso local que ya estaba abierto: ese proceso conserva la versión que tenía cargada hasta una entrega/reinicio posterior autorizado.

## Normas y traspaso

Aplicar [ERR-01..08](../../../../Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md), [LEG-01..08](../../../../Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md) y [DOC-01..08](../../../../Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md) en repos hermanos. Cambios limitados al área RBAC; métodos nuevos/modificados en español con XML útil, parámetros y retorno reales, sin renombrado histórico general. Registrar revisión semántica por hash actual y evidencia ERR Production/correlación/sanitización/compatibilidad; no basta compilación ni prompt-review.

La revisión documental registra diez APIs y cuatro diagramas propios por cada una, además de los cuatro generales. El contrato y los casos incorporan R17/UC-09 y R18/UC-10. Conservar las evidencias históricas; la aprobación anterior no certifica esta ampliación y se renueva solo con evidencia vigente. Sin CI, merge o publicación automática.
