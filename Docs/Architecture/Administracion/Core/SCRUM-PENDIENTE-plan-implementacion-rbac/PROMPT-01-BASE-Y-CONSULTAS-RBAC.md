# PROMPT 01 — Base segura y consultas administrativas

Estado: instrucciones de implementación, no APIs implementadas. SCRUM pendiente. [Orden y alcance](PLAN-DE-PROMPTS.md).

Base: `/api/administracion/seguridad/rbac`.

| ID | Método y ruta relativa | Objetivo |
|---|---|---|
| R01 | GET `/perfiles` | Listar/buscar perfiles con filtros y paginación. |
| R02 | GET `/perfiles/{perfilCodigo}` | Consultar detalle del perfil. |
| R03 | GET `/permisos` | Consultar permisos administrativos existentes. |
| R04 | GET `/perfiles/{perfilCodigo}/permisos` | Consultar relaciones y estado independiente de perfil/permiso/enlace. |
| R05 | GET `/perfiles/{perfilCodigo}/usuarios` | Consultar miembros e impacto, con paginación. |
| R06 | GET `/usuarios/{usuarioId}/perfiles` | Consultar asignaciones múltiples y estado de cada relación/perfil. |
| R07 | GET `/usuarios/{usuarioId}/permisos-efectivos` | Consultar unión administrativa actual y perfiles de origen; no emitir un token. |
| R16 | GET `/auditoria` | Consultar eventos con filtros, paginación y permiso específico. |

## Reglas y alcance de esta entrega

Tipo: API nueva. Alcance exclusivo: base compartida y R01..R07/R16 (ocho consultas). Este prompt es el único que implementa soporte de seguridad, políticas, transacciones, auditoría/idempotencia y entrega su SQL incremental manual.

Leer y transportar [REGLAS-COMUNES-RBAC.md](REGLAS-COMUNES-RBAC.md) con el prompt; contiene las reglas transversales y la propiedad del soporte compartido. Aplicar explícitamente [ERR-01..08](../../../Core/REGLA-DIAGNOSTICO-ERRORES-API.md), [LEG-01..08](../../../Core/REGLA-LEGIBILIDAD-METODOS.md) y [DOC-01..08](../../../Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md). Exigir evidencia HTTP serializada, causa/sanitización/correlación/Production, XML y revisión semántica de métodos afectados, y documentación contrastada con fuentes vigentes. Un PASS textual o build no acredita comportamiento.

## Objetivo y orden de trabajo

Reutilizar la exploración realizada y completar en una sola entrega la base segura y las ocho consultas de esta tabla. La formalización es una tarea inicial interna de este prompt; no exige otro prompt de investigación. Las pruebas y documentación forman parte de la implementación.

### 1. Cerrar contratos y soporte compartido antes de las escrituras

1. Consumir [la exploración](EXPLORACION-EXHAUSTIVA-RBAC.md), el contexto y sus hashes; revalidar solo deltas. Formalizar DTOs, códigos/status, filtros, paginación, expectativas, no-op y replay para las tres entregas. Distinguir destinatario de actor, identidad de Gestión y ámbito autorizado; no rehacer login/menú/claims ni introducir una búsqueda de personas no solicitada.
2. Cerrar la matriz de delegación y capacidades para consultas, ciclo de perfil, usuario–perfil y permiso–perfil. Proteger ADM_RBAC_* y ADMIN_SEGURIDAD_RBAC; definir autoadministración e impacto de activar perfiles. No exigir acceso documental personal a cada permiso de negocio para administrar una delegación autorizada. Entregar escenarios permitidos/denegados.
3. Diseñar y entregar SQL aditivo manual de auditoría y capacidades, con prevalidación/reversión revisable. La auditoría anterior exige permiso NOT NULL: no usar permisos ficticios para eventos de perfil/usuario–perfil. Resolver key/huella/replay entre familias, historia y resultado de commit incierto. Validar en fixture externo; no instalar desde startup ni aplicar en bases reales como efecto de ejecutar este prompt.
4. Implementar políticas mediante DI modular, autorización vigente, conexión/transacción compatible y propagación de diagnóstico reutilizando componentes existentes. No crear un emisor por permiso ni otra infraestructura de datos. Probar política ausente, actor sin capacidad, JWT antiguo tras revocación, fuente caída, alias inyectado, unicidad y fallo de auditoría/rollback.

### 2. Implementar las ocho consultas

5. R01..R06: contratos/proyecciones propios sobre tablas existentes, paginación con total real y orden estable, estados de entidad y enlace separados, campos mínimos de identidad. Probar vacío, varias páginas, 400, 401/403, recurso inexistente y dependencia caída. No exponer directamente DTOs internos incompletos como si ya fueran contratos HTTP.
6. R07: reutilizar la unión efectiva activa y devolver los perfiles de origen mediante lecturas acotadas. Probar dos perfiles para el mismo permiso y una vía revocada; no emitir JWT ni mezclar permisos PDF/legacy como ADM. SourceAvailable=false debe producir 503, no una lista vacía exitosa; preservar consumidores internos actuales.
7. R16: consultar auditoría con autorización específica, filtros, orden/paginación estables y procedencia de eventos históricos/nuevos. Validar con eventos sintéticos de las tres familias y posteriormente con la integración de las otras entregas. Controlar exposición de actor/destinatario/motivo, distinguir historia vacía de fuente caída y correlación histórica de la petición actual. No hay endpoints para editar/borrar eventos.

### 3. Aceptar y documentar esta entrega

8. Ejecutar pruebas focales, Repository con fixture externo, DI y HTTP serializado en Production para cada consulta; verificar ERR, sanitización/correlación, aislamiento entre bases, longitudes/charset y compatibilidad del proveedor/motor realmente probado. Probar login real y regresión de menú/claims; el endpoint TestUserClaim no sustituye aceptación productiva.
9. Entregar contratos, matriz de capacidades/delegación/estados, soporte transaccional probado, SQL revisable y documentación propia por SCRUM con evidencia ERR/LEG/DOC. Los comandos de las entregas siguientes consumen estos contratos y soporte. No marcar PASS de APIs futuras por validar aquí su fixture o esquema.

**Salida:** base compartida y ocho consultas aceptadas, con contratos listos para la gestión de perfiles/usuarios y BE-04. La aceptación integrada de eventos, permisos efectivos y login se repite al incorporar las escrituras; no se crea un prompt separado de cierre.
