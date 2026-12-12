# Exploración: preferencias personales del sidebar

Fecha: 2026-12-12. Estado: **exploración consolidada; implementación pendiente**.

La capacidad conserva color y patrón por usuario entre sesiones, equipos y módulos que resuelven al mismo propietario de Gestión. Esta carpeta recoge el contrato de entrada, la revisión del repositorio, las consultas de lectura a las bases locales y las decisiones posteriores de la conversación. No crea endpoints, tablas ni migraciones.

## Documentos

| Documento | Contenido |
|---|---|
| [01-Alcance-Y-Decisiones.md](01-Alcance-Y-Decisiones.md) | Requisitos, acuerdos y evolución a otras preferencias |
| [02-Identidad-Y-Persistencia.md](02-Identidad-Y-Persistencia.md) | Propietario, hallazgos de datos, tabla, fechas y transacciones |
| [03-Contrato-Api.md](03-Contrato-Api.md) | Rutas, DTOs, serialización, validaciones y errores |
| [04-Evidencia-Y-Validacion.md](04-Evidencia-Y-Validacion.md) | Fuentes, limitaciones, pruebas pendientes y traspaso |
| [Fuentes/03-Contrato-Propuesto-Backend.md](Fuentes/03-Contrato-Propuesto-Backend.md) | Copia íntegra del documento de entrada |
| [Evidencias/exploracion-bd-sanitizada.json](Evidencias/exploracion-bd-sanitizada.json) | Copia de los resultados locales registrados durante la exploración |
| [Evidencias/trazabilidad-fuentes.json](Evidencias/trazabilidad-fuentes.json) | Commits, hashes y rutas de las fuentes de contexto |
| [Evidencias/validacion-documental.json](Evidencias/validacion-documental.json) | Resultado de la verificación local de esta consolidación |

## Decisiones y grado de confirmación

| Elemento | Estado |
|---|---|
| Usuario registrado en `remit_dest_interno` | Confirmado por el usuario y contrastado con código/base local |
| Prefijo `ra_usuario_preferencia_` | Aprobado explícitamente por el usuario |
| Tabla `ra_usuario_preferencia_sidebar` | Nombre confirmado en la conversación; pendiente de creación |
| Una preferencia por propietario canónico, compartida entre módulos | Diseño derivado del requisito y las relaciones observadas |
| Fechas de registro y actualización | Requisito confirmado: `created_at`, `updated_at`, generadas en UTC |
| Rutas bajo `/api/account/me/preferencias/sidebar` | Propuesta elegida por el asistente por delegación del usuario |
| Grupo Swagger `Cuenta.Preferencias` | Propuesta de organización |
| FK con RESTRICT y bloqueo transaccional del propietario | Propuestas arquitectónicas; pendientes de migración y pruebas |
| Notificaciones, accesibilidad y visualización | Ejemplos de evolución; fuera de la implementación inicial |

## Relación con antecedentes

- [Matriz canónica de rutas](../../../ApiOrganizacion/API_ROUTE_CANONICAL_MATRIX.md): orienta hacia `/api/account`; es un roadmap, no demuestra que exista esta API.
- [Organización previa de Swagger](../../../ApiOrganizacion/SIN-TICKET-2026-12-12-agrupacion-swagger/README.md): antecedente independiente, sin modificación de rutas.
- [Resolver de usuario JWT, SCRUM-231](../../../CurrentUserResolver/SCRUM-231-Resolver-Usuario-JWT.md): existe un servicio central de claims reutilizable; resolver claims no equivale a resolver el propietario canónico entre módulos.

El contrato original proponía `/usuarios/me/preferencias/sidebar`. El anexo de esta carpeta propone `/api/account/me/preferencias/sidebar`, tomando `/api` como prefijo del controlador y evitando duplicarlo en la URL base del cliente. El original se conserva sin editar para mantener trazabilidad.

## Alcance de revisión documental

Las fuentes de código son contexto de diseño y están inventariadas en la evidencia; no se documenta una nueva implementación C# ni un inventario exhaustivo de símbolos. Los diagramas son conceptuales y sus capacidades propuestas no se presentan como símbolos existentes. Esta consolidación no adopta ni declara un PASS completo de validación de implementación bajo `documentation-local-policy: v1`; la [norma DOC-01 a DOC-08](../../../Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md) se aplicará al cierre de la implementación que adopte esa política.

No hubo cambios de producción ni escrituras a las bases. Las consultas originales fueron SELECT de metadatos y agregados; consolidar esta carpeta no volvió a consultar las bases ni reejecutó pruebas funcionales. La evidencia corresponde al momento de la exploración y tiene las limitaciones descritas en [04](04-Evidencia-Y-Validacion.md).
