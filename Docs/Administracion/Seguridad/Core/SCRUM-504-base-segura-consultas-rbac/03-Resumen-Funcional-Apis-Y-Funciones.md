# Resumen funcional de APIs y funciones SCRUM-504

Este documento explica el objetivo de las ocho APIs creadas y de los 54 miembros ejecutables documentados: 39 métodos y 15 constructores, incluidos contratos de interfaces. Las firmas completas, parámetros, tipos de retorno, propiedades y dependencias de los 278 símbolos se conservan en [04-Funciones.md](04-Funciones.md). Los servicios frontend propuestos se identifican aparte en [06-Documento-Tecnico-Frontend.md](06-Documento-Tecnico-Frontend.md); no se presentan como código React ya implementado.

| API | Acción C# creada | Objetivo | Contrato y cuatro diagramas |
|---|---|---|---|
| R01 | `ConsultarCatalogoPerfilesRbacAsync` | Encontrar perfiles y conocer su estado y metadatos antes de abrir su detalle. | [Ficha](Apis/R01-Consultar-Perfiles.md) · [Casos de uso](Diagramas/ConsultarCatalogoPerfilesRbac/01-Casos-De-Uso.md) · [Secuencia](Diagramas/ConsultarCatalogoPerfilesRbac/02-Secuencia.md) · [Estados](Diagramas/ConsultarCatalogoPerfilesRbac/03-Estados.md) · [Clases](Diagramas/ConsultarCatalogoPerfilesRbac/04-Clases.md) |
| R02 | `ConsultarDetallePerfilRbacAsync` | Consultar un perfil concreto para mostrar su ficha y contextualizar sus pestañas de permisos y usuarios. | [Ficha](Apis/R02-Consultar-Detalle-Perfil.md) · [Casos de uso](Diagramas/ConsultarDetallePerfilRbac/01-Casos-De-Uso.md) · [Secuencia](Diagramas/ConsultarDetallePerfilRbac/02-Secuencia.md) · [Estados](Diagramas/ConsultarDetallePerfilRbac/03-Estados.md) · [Clases](Diagramas/ConsultarDetallePerfilRbac/04-Clases.md) |
| R03 | `ConsultarCatalogoPermisosRbacAsync` | Explorar el catálogo existente de permisos por módulo, estado y texto, sin crear códigos nuevos. | [Ficha](Apis/R03-Consultar-Catalogo-Permisos.md) · [Casos de uso](Diagramas/ConsultarCatalogoPermisosRbac/01-Casos-De-Uso.md) · [Secuencia](Diagramas/ConsultarCatalogoPermisosRbac/02-Secuencia.md) · [Estados](Diagramas/ConsultarCatalogoPermisosRbac/03-Estados.md) · [Clases](Diagramas/ConsultarCatalogoPermisosRbac/04-Clases.md) |
| R04 | `ConsultarPermisosAsignadosAlPerfilRbacAsync` | Ver qué permisos están vinculados al perfil y distinguir el estado del permiso, del perfil y del vínculo. | [Ficha](Apis/R04-Consultar-Permisos-Perfil.md) · [Casos de uso](Diagramas/ConsultarPermisosAsignadosAlPerfilRbac/01-Casos-De-Uso.md) · [Secuencia](Diagramas/ConsultarPermisosAsignadosAlPerfilRbac/02-Secuencia.md) · [Estados](Diagramas/ConsultarPermisosAsignadosAlPerfilRbac/03-Estados.md) · [Clases](Diagramas/ConsultarPermisosAsignadosAlPerfilRbac/04-Clases.md) |
| R05 | `ConsultarUsuariosVinculadosAlPerfilRbacAsync` | Identificar las personas vinculadas al perfil, su estado de acceso y la historia de asignación o revocación. | [Ficha](Apis/R05-Consultar-Usuarios-Perfil.md) · [Casos de uso](Diagramas/ConsultarUsuariosVinculadosAlPerfilRbac/01-Casos-De-Uso.md) · [Secuencia](Diagramas/ConsultarUsuariosVinculadosAlPerfilRbac/02-Secuencia.md) · [Estados](Diagramas/ConsultarUsuariosVinculadosAlPerfilRbac/03-Estados.md) · [Clases](Diagramas/ConsultarUsuariosVinculadosAlPerfilRbac/04-Clases.md) |
| R06 | `ConsultarPerfilesAsignadosAlUsuarioRbacAsync` | Consultar todos los perfiles asociados a la persona seleccionada, conservando los estados de cada asignación. | [Ficha](Apis/R06-Consultar-Perfiles-Usuario.md) · [Casos de uso](Diagramas/ConsultarPerfilesAsignadosAlUsuarioRbac/01-Casos-De-Uso.md) · [Secuencia](Diagramas/ConsultarPerfilesAsignadosAlUsuarioRbac/02-Secuencia.md) · [Estados](Diagramas/ConsultarPerfilesAsignadosAlUsuarioRbac/03-Estados.md) · [Clases](Diagramas/ConsultarPerfilesAsignadosAlUsuarioRbac/04-Clases.md) |
| R07 | `ConsultarPermisosAdministrativosEfectivosUsuarioAsync` | Explicar el acceso administrativo efectivo de una persona mediante la unión de todos sus perfiles activos y sus vías de concesión. | [Ficha](Apis/R07-Consultar-Permisos-Efectivos-Usuario.md) · [Casos de uso](Diagramas/ConsultarPermisosAdministrativosEfectivosUsuario/01-Casos-De-Uso.md) · [Secuencia](Diagramas/ConsultarPermisosAdministrativosEfectivosUsuario/02-Secuencia.md) · [Estados](Diagramas/ConsultarPermisosAdministrativosEfectivosUsuario/03-Estados.md) · [Clases](Diagramas/ConsultarPermisosAdministrativosEfectivosUsuario/04-Clases.md) |
| R16 | `ConsultarEventosAuditoriaRbacAsync` | Consultar trazabilidad de cambios RBAC nuevos e históricos con procedencia, actor, destinatario y correlación. | [Ficha](Apis/R16-Consultar-Auditoria.md) · [Casos de uso](Diagramas/ConsultarEventosAuditoriaRbac/01-Casos-De-Uso.md) · [Secuencia](Diagramas/ConsultarEventosAuditoriaRbac/02-Secuencia.md) · [Estados](Diagramas/ConsultarEventosAuditoriaRbac/03-Estados.md) · [Clases](Diagramas/ConsultarEventosAuditoriaRbac/04-Clases.md) |

## Funciones y constructores por capa

Las interfaces describen obligaciones; las implementaciones ejecutan el comportamiento. El soporte de comandos se creó para SCRUM-505/506 y no publica endpoints de escritura en SCRUM-504. Las ocho acciones GET mantienen la ruta, la política y el envelope descritos en sus fichas.

### DocuArchi.Api

| ID | Clase o interfaz | Función / constructor | Objetivo y efecto |
|---|---|---|---|
| F01 | `RbacAdministracionConsultasController` | `RbacAdministracionConsultasController(...)` | Recibir el caso de consulta por DI y mantener la frontera HTTP sin acceso directo a persistencia. |
| F02 | `RbacAdministracionConsultasController` | `ConsultarCatalogoPerfilesRbacAsync` | Encontrar perfiles y conocer su estado y metadatos antes de abrir su detalle. |
| F03 | `RbacAdministracionConsultasController` | `ConsultarCatalogoPermisosRbacAsync` | Explorar el catálogo existente de permisos por módulo, estado y texto, sin crear códigos nuevos. |
| F04 | `RbacAdministracionConsultasController` | `ConsultarDetallePerfilRbacAsync` | Consultar un perfil concreto para mostrar su ficha y contextualizar sus pestañas de permisos y usuarios. |
| F05 | `RbacAdministracionConsultasController` | `ConsultarEventosAuditoriaRbacAsync` | Consultar trazabilidad de cambios RBAC nuevos e históricos con procedencia, actor, destinatario y correlación. |
| F06 | `RbacAdministracionConsultasController` | `ConsultarPerfilesAsignadosAlUsuarioRbacAsync` | Consultar todos los perfiles asociados a la persona seleccionada, conservando los estados de cada asignación. |
| F07 | `RbacAdministracionConsultasController` | `ConsultarPermisosAdministrativosEfectivosUsuarioAsync` | Explicar el acceso administrativo efectivo de una persona mediante la unión de todos sus perfiles activos y sus vías de concesión. |
| F08 | `RbacAdministracionConsultasController` | `ConsultarPermisosAsignadosAlPerfilRbacAsync` | Ver qué permisos están vinculados al perfil y distinguir el estado del permiso, del perfil y del vínculo. |
| F09 | `RbacAdministracionConsultasController` | `ConsultarUsuariosVinculadosAlPerfilRbacAsync` | Identificar las personas vinculadas al perfil, su estado de acceso y la historia de asignación o revocación. |
| F10 | `RbacAdministracionConsultasController` | `ResponderConsultaAdministrativaRbacAsync` | Invocar el caso de uso con la ruta fija, el principal y la correlación HTTP; devolver su estado y envelope sin decidir permisos ni consultar SQL. |
| F11 | `RbacFronteraStartupFilter` | `Configure` | Insertar la frontera propia RBAC en el pipeline y delegar la configuración restante; nombre impuesto por IStartupFilter. |
| F12 | `RbacFronteraStartupFilter` | `NormalizarRespuestaErrorHttpRbacAsync` | Normalizar binding, challenge, forbid y excepciones solo bajo la ruta RBAC; conservar el contrato de otras APIs. |
| F13 | `AdministracionServiceCollectionExtensions` | `AddAdministracion` | Registrar políticas, servicios, repositorios, AutoMapper y frontera del módulo mediante la composición existente; no instala esquema ni concede permisos. |

### MiApp.Services

| ID | Clase o interfaz | Función / constructor | Objetivo y efecto |
|---|---|---|---|
| F14 | `IRbacAdministracionConsultasService` | `ConsultarProyeccionAdministrativaRbacAsync` | Contrato de interfaz: acreditar el principal, validar criterios, invocar el repositorio y mapear la proyección a su DTO; en fallo devolver diagnóstico seguro y correlacionado. |
| F15 | `RbacAdministracionConsultasService` | `RbacAdministracionConsultasService(...)` | Recibir resolver, repositorio, mapper y fábrica de errores para orquestar consultas sin SQL. |
| F16 | `RbacAdministracionConsultasService` | `ConsultarProyeccionAdministrativaRbacAsync` | Acreditar el principal, validar criterios, invocar el repositorio y mapear la proyección a su DTO; en fallo devolver diagnóstico seguro y correlacionado. |
| F17 | `RbacAdministracionConsultasService` | `ValidarFiltrosConsultaAdministrativaRbac` | Comprobar límites, offset, códigos, destinatarios, rango de fechas y aplicabilidad de los campos reconocidos por cada ruta. |
| F18 | `RbacAdministracionMapping` | `RbacAdministracionMapping(...)` | Configurar las proyecciones a DTO propios; mapear EventoId a Id, FechaUtc como UTC y objetos anidados de relaciones sin decidir permisos. |
| F19 | `IRbacAdministracionContextoResolver` | `ResolverContextoAcreditadoAdministracionRbac` | Contrato de interfaz: obtener actor y ámbito acreditados contrastando claims escalares coherentes con la configuración del servidor y su catálogo de alias; no acepta autoridad del request. |
| F20 | `RbacAdministracionContextoResolver` | `RbacAdministracionContextoResolver(...)` | Recibir ámbitos acreditados y catálogo de conexiones; la resolución de identidad por sí sola no abre una conexión. |
| F21 | `RbacAdministracionContextoResolver` | `ObtenerClaimUnicoIdentidadRbac` | Exigir exactamente un valor del claim de identidad solicitado para rechazar contextos ambiguos antes de acceder a datos. |
| F22 | `RbacAdministracionContextoResolver` | `ResolverContextoAcreditadoAdministracionRbac` | Obtener actor y ámbito acreditados contrastando claims escalares coherentes con la configuración del servidor y su catálogo de alias; no acepta autoridad del request. |
| F23 | `IRbacDelegacionGuardas` | `ValidarDelegacionCambioPerfilRbac` | Contrato de interfaz: impedir cambios de contenido o estado de perfiles propios/reservados y la delegación de capacidades reservadas; guarda pura para los comandos futuros. |
| F24 | `IRbacDelegacionGuardas` | `ValidarDelegacionPerfilAUsuarioRbac` | Contrato de interfaz: impedir autoasignación e IDs inválidos y validar el contenido delegable del perfil que recibiría un tercero. |
| F25 | `RbacDelegacionGuardas` | `EsPermisoAdministrativoDelegable` | Reconocer códigos administrativos canónicos ADM_ de negocio y excluir las capacidades ADM_RBAC_ reservadas. |
| F26 | `RbacDelegacionGuardas` | `ValidarDelegacionCambioPerfilRbac` | Impedir cambios de contenido o estado de perfiles propios/reservados y la delegación de capacidades reservadas; guarda pura para los comandos futuros. |
| F27 | `RbacDelegacionGuardas` | `ValidarDelegacionPerfilAUsuarioRbac` | Impedir autoasignación e IDs inválidos y validar el contenido delegable del perfil que recibiría un tercero. |
| F28 | `IRbacErrorResponseFactory` | `CrearRespuestaErrorAdministrativoRbac` | Contrato de interfaz: clasificar la causa y la incertidumbre de commit, proyectar HTTP/envelope seguros y registrar una correlación común sin SQL, secretos o excepción cruda. |
| F29 | `RbacErrorDescriptor` | `RbacErrorDescriptor(...)` | Asociar HTTP status y mensaje seguro del usuario dentro del catálogo cerrado de errores. |
| F30 | `RbacErrorResponseFactory` | `RbacErrorResponseFactory(...)` | Recibir el logger estructurado usado para correlacionar fallos sin publicar la causa cruda. |
| F31 | `RbacErrorResponseFactory` | `CrearRespuestaErrorAdministrativoRbac` | Clasificar la causa y la incertidumbre de commit, proyectar HTTP/envelope seguros y registrar una correlación común sin SQL, secretos o excepción cruda. |
| F32 | `RbacRespuestaHttp` | `RbacRespuestaHttp(...)` | Transportar el estado HTTP efectivo y su envelope público al controlador. |

### MiApp.Repository

| ID | Clase o interfaz | Función / constructor | Objetivo y efecto |
|---|---|---|---|
| F33 | `IRbacAdministracionConsultasRepository` | `ConsultarProyeccionAdministrativaRbacAsync` | Contrato de interfaz: elegir la capacidad de lectura o auditoría y ejecutar la proyección bajo la autoridad vigente de la unidad, antes de revelar si existe un recurso. |
| F34 | `RbacAdministracionConsultasRepository` | `RbacAdministracionConsultasRepository(...)` | Recibir la unidad autorizada que presta conexión y transacción para las ocho proyecciones. |
| F35 | `RbacAdministracionConsultasRepository` | `ConstruirOpcionesConsultaAdministrativaRbac` | Elegir SQL e identificadores fijos para cada tipo de lectura; separar valores parametrizados, filtros y orden estable. |
| F36 | `RbacAdministracionConsultasRepository` | `ConsultarPaginaAdministrativaRbacConTotalAsync` | Comprobar el recurso, contar y paginar en el mismo snapshot; para R07 reconstruir todos los perfiles activos de origen de cada permiso paginado. |
| F37 | `RbacAdministracionConsultasRepository` | `ConsultarProyeccionAdministrativaRbacAsync` | Elegir la capacidad de lectura o auditoría y ejecutar la proyección bajo la autoridad vigente de la unidad, antes de revelar si existe un recurso. |
| F38 | `RbacAdministracionConsultasRepository` | `ExigirExistenciaRecursoAdministrativoRbacAsync` | Distinguir recurso ausente (404), existente inactivo y resultados ambiguos; se ejecuta después de la autorización vigente. |
| F39 | `IRbacRegistroComandoRepository` | `AplicarOReproducirComandoRbacAuditadoAsync` | Contrato de interfaz: reautorizar un comando interno, comparar su huella global y reproducir el resultado durable o ejecutar cambio y evento en una única transacción; no es una API de escritura publicada. |
| F40 | `RbacRegistroComandoRepository` | `RbacRegistroComandoRepository(...)` | Recibir la unidad común para persistir o reproducir comandos internos auditados. |
| F41 | `RbacRegistroComandoRepository` | `AplicarOReproducirComandoRbacAuditadoAsync` | Reautorizar un comando interno, comparar su huella global y reproducir el resultado durable o ejecutar cambio y evento en una única transacción; no es una API de escritura publicada. |
| F42 | `RbacRegistroComandoRepository` | `ValidarContratoComandoAdministrativoRbac` | Rechazar formas, estados, motivos, metadatos y delegaciones reservadas inválidas antes de ejecutar el comando interno; no sustituye la validación de transición del futuro callback. |
| F43 | `IRbacUnidadTrabajo` | `EjecutarTrabajoRbacConAutorizacionVigenteAsync` | Contrato de interfaz: administrar conexión y RepeatableRead, comprobar autoridad actual y ejecutar el trabajo; en escritura serializar primero y confirmar cambio/evento juntos, preservando causas primarias y secundarias. |
| F44 | `RbacSesionRepositorio` | `RbacSesionRepositorio(...)` | Agrupar contexto, engine, recursos prestados, cancelación y capacidad de escritura; los colaboradores no los confirman ni cierran. |
| F45 | `RbacSesionRepositorio` | `ActualizarCamposRecursoRbacEnTransaccionAsync` | Actualizar una fila esperada de perfil o relación permitida con el engine transaccional existente; no confirma ni cierra recursos prestados. |
| F46 | `RbacSesionRepositorio` | `ConsultarFilasRbacEnTransaccionAsync` | Leer proyecciones con GetAllBeginTransAsync sobre la conexión compartida; propagar cancelación y resultados fallidos con su causa en lugar de fabricar un vacío. |
| F47 | `RbacSesionRepositorio` | `CrearExcepcionRbacDesdeResultadoMotor` | Conservar código, clasificación, mensaje interno y causa del resultado fallido dentro de una excepción controlada, sin publicarlos en crudo. |
| F48 | `RbacSesionRepositorio` | `RegistrarEventoAuditoriaComandoRbacAsync` | Insertar el evento de gestión del comando en la misma transacción prestada mediante el engine existente; un fallo impide confirmar la unidad. |
| F49 | `RbacUnidadTrabajo` | `RbacUnidadTrabajo(...)` | Recibir la fábrica de conexiones y el engine existentes para centralizar autoridad, transacción y diagnóstico. |
| F50 | `RbacUnidadTrabajo` | `EjecutarTrabajoRbacConAutorizacionVigenteAsync` | Administrar conexión y RepeatableRead, comprobar autoridad actual y ejecutar el trabajo; en escritura serializar primero y confirmar cambio/evento juntos, preservando causas primarias y secundarias. |

### MiApp.Models

| ID | Clase o interfaz | Función / constructor | Objetivo y efecto |
|---|---|---|---|
| F51 | `RbacConsultaPagina` | `RbacConsultaPagina(...)` | Transportar filas internas y total real del mismo snapshot hacia el servicio. |
| F52 | `RbacAdministracionContexto` | `RbacAdministracionContexto(...)` | Transportar actor, empresa, módulo y alias ya acreditados; no contiene secretos. |
| F53 | `RbacAdministracionException` | `RbacAdministracionException(...)` | Conservar código funcional, etapa, operación y causa interna para la clasificación segura de errores. |
| F54 | `RbacComandoConfirmado` | `RbacComandoConfirmado(...)` | Transportar resultado durable e indicador de replay sin volver a ejecutar una intención ya confirmada. |


## Ampliación R17

API y función `ConsultarCatalogoPermisosContextualizadoAlPerfilRbacAsync`: Consultar catálogo de permisos contextualizado al perfil. Propósito: EstadoAsignacion: activo/inactivo/ausente/sin_asignar. sin_asignar incluye ausente e inactivo; Activo filtra el permiso. RelacionActiva no se acepta como filtro. Perfil inactivo conserva su catálogo; ausencia de vínculo devuelve RelacionActiva/AsignadoEn/AsignadoPor null. [Contrato](Apis/R17-ConsultarCatalogoPermisosContextualizadoAlPerfilRbac.md).

## Ampliación R18

API y función `BuscarUsuariosParaSeleccionAdministrativaRbacAsync`: Buscar usuarios para selección administrativa. Propósito: Buscar literal por ID/login; orden Login, UsuarioId. Activo filtra Estado_Usuario=1. Incluye personas sin perfiles y no expone nombre personal, área, correo ni datos documentales. [Contrato](Apis/R18-BuscarUsuariosParaSeleccionAdministrativaRbac.md).
