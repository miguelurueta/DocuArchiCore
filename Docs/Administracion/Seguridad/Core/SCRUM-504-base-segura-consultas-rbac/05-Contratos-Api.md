# Contratos HTTP SCRUM-504

## Objetivo y ficha individual de cada API

| API | Objetivo | Contrato detallado | Cuatro diagramas |
|---|---|---|---|
| R01 | Encontrar perfiles y conocer su estado y metadatos antes de abrir su detalle. | [Ficha](Apis/R01-Consultar-Perfiles.md) | [Casos de uso](Diagramas/ConsultarCatalogoPerfilesRbac/01-Casos-De-Uso.md) · [Secuencia](Diagramas/ConsultarCatalogoPerfilesRbac/02-Secuencia.md) · [Estados](Diagramas/ConsultarCatalogoPerfilesRbac/03-Estados.md) · [Clases](Diagramas/ConsultarCatalogoPerfilesRbac/04-Clases.md) |
| R02 | Consultar un perfil concreto para mostrar su ficha y contextualizar sus pestañas de permisos y usuarios. | [Ficha](Apis/R02-Consultar-Detalle-Perfil.md) | [Casos de uso](Diagramas/ConsultarDetallePerfilRbac/01-Casos-De-Uso.md) · [Secuencia](Diagramas/ConsultarDetallePerfilRbac/02-Secuencia.md) · [Estados](Diagramas/ConsultarDetallePerfilRbac/03-Estados.md) · [Clases](Diagramas/ConsultarDetallePerfilRbac/04-Clases.md) |
| R03 | Explorar el catálogo existente de permisos por módulo, estado y texto, sin crear códigos nuevos. | [Ficha](Apis/R03-Consultar-Catalogo-Permisos.md) | [Casos de uso](Diagramas/ConsultarCatalogoPermisosRbac/01-Casos-De-Uso.md) · [Secuencia](Diagramas/ConsultarCatalogoPermisosRbac/02-Secuencia.md) · [Estados](Diagramas/ConsultarCatalogoPermisosRbac/03-Estados.md) · [Clases](Diagramas/ConsultarCatalogoPermisosRbac/04-Clases.md) |
| R04 | Ver qué permisos están vinculados al perfil y distinguir el estado del permiso, del perfil y del vínculo. | [Ficha](Apis/R04-Consultar-Permisos-Perfil.md) | [Casos de uso](Diagramas/ConsultarPermisosAsignadosAlPerfilRbac/01-Casos-De-Uso.md) · [Secuencia](Diagramas/ConsultarPermisosAsignadosAlPerfilRbac/02-Secuencia.md) · [Estados](Diagramas/ConsultarPermisosAsignadosAlPerfilRbac/03-Estados.md) · [Clases](Diagramas/ConsultarPermisosAsignadosAlPerfilRbac/04-Clases.md) |
| R05 | Identificar las personas vinculadas al perfil, su estado de acceso y la historia de asignación o revocación. | [Ficha](Apis/R05-Consultar-Usuarios-Perfil.md) | [Casos de uso](Diagramas/ConsultarUsuariosVinculadosAlPerfilRbac/01-Casos-De-Uso.md) · [Secuencia](Diagramas/ConsultarUsuariosVinculadosAlPerfilRbac/02-Secuencia.md) · [Estados](Diagramas/ConsultarUsuariosVinculadosAlPerfilRbac/03-Estados.md) · [Clases](Diagramas/ConsultarUsuariosVinculadosAlPerfilRbac/04-Clases.md) |
| R06 | Consultar todos los perfiles asociados a la persona seleccionada, conservando los estados de cada asignación. | [Ficha](Apis/R06-Consultar-Perfiles-Usuario.md) | [Casos de uso](Diagramas/ConsultarPerfilesAsignadosAlUsuarioRbac/01-Casos-De-Uso.md) · [Secuencia](Diagramas/ConsultarPerfilesAsignadosAlUsuarioRbac/02-Secuencia.md) · [Estados](Diagramas/ConsultarPerfilesAsignadosAlUsuarioRbac/03-Estados.md) · [Clases](Diagramas/ConsultarPerfilesAsignadosAlUsuarioRbac/04-Clases.md) |
| R07 | Explicar el acceso administrativo efectivo de una persona mediante la unión de todos sus perfiles activos y sus vías de concesión. | [Ficha](Apis/R07-Consultar-Permisos-Efectivos-Usuario.md) | [Casos de uso](Diagramas/ConsultarPermisosAdministrativosEfectivosUsuario/01-Casos-De-Uso.md) · [Secuencia](Diagramas/ConsultarPermisosAdministrativosEfectivosUsuario/02-Secuencia.md) · [Estados](Diagramas/ConsultarPermisosAdministrativosEfectivosUsuario/03-Estados.md) · [Clases](Diagramas/ConsultarPermisosAdministrativosEfectivosUsuario/04-Clases.md) |
| R16 | Consultar trazabilidad de cambios RBAC nuevos e históricos con procedencia, actor, destinatario y correlación. | [Ficha](Apis/R16-Consultar-Auditoria.md) | [Casos de uso](Diagramas/ConsultarEventosAuditoriaRbac/01-Casos-De-Uso.md) · [Secuencia](Diagramas/ConsultarEventosAuditoriaRbac/02-Secuencia.md) · [Estados](Diagramas/ConsultarEventosAuditoriaRbac/03-Estados.md) · [Clases](Diagramas/ConsultarEventosAuditoriaRbac/04-Clases.md) |

Base `/api/administracion/seguridad/rbac`. JWT Bearer validado por esquema existente. [Authorize] y política ADM_RBAC_CONSULTAR para R01..R07; R16 exige exclusivamente ADM_RBAC_AUDITORIA_CONSULTAR además de autenticación. En cada petición se comprueba capacidad vigente en DB antes de comprobar existencia de recursos.

| ID | GET relativo | data de éxito |
|---|---|---|
| R01 | /perfiles | RbacPerfilDto[] |
| R02 | /perfiles/{perfilCodigo} | RbacPerfilDto |
| R03 | /permisos | RbacPermisoDto[] |
| R04 | /perfiles/{perfilCodigo}/permisos | RbacPerfilPermisoDto[] |
| R05 | /perfiles/{perfilCodigo}/usuarios | RbacMiembroDto[] |
| R06 | /usuarios/{usuarioId}/perfiles | RbacUsuarioPerfilDto[] |
| R07 | /usuarios/{usuarioId}/permisos-efectivos | RbacPermisoEfectivoDto[] |
| R16 | /auditoria | RbacEventoDto[] |

Envelope: success/message/data/meta/errors. Éxito 200 con message="OK"; vacío es [] y conserva Total real. Meta usa Total/Page/PageSize/Status/RequestId. No confundir mayúsculas internas con la envoltura histórica en minúsculas; PropertyNamingPolicy=null se conserva.

Filtros: Page>=1, PageSize 1..100 (25 por defecto), Buscar<=120 literal (sin interpretar %/_ como comodines). Activo filtra entidad: perfil en R01/R06, permiso en R03/R04/R07, persona en R05, CambioAplicado en R16. RelacionActiva es independiente y solo aplica a R04/R05/R06. Modulo<=80 solo en R03/R04/R07. En R16: Origen gestion/historico, Familia perfil/usuario_perfil/perfil_permiso, PerfilCodigo canónico, ActorId/DestinatarioId positivos y rango DesdeUtc inclusivo/HastaUtc exclusivo. Rechazar filtros de otra ruta. R02 exige Page=1 y no recibe Buscar/Activo.

Orden estable: Codigo/Id; miembros Login/UsuarioId; eventos FechaUtc DESC, Origen, EventoId DESC. Total procede de COUNT del mismo filtro bajo snapshot y no del número de filas retornadas. R07 pagina permisos deduplicados y consulta después todos sus perfiles activos de origen de la página. Persona inactiva no obtiene permisos efectivos.

Códigos de perfil: `[A-Z][A-Z0-9_]{0,79}`; ID uint positivo. No se acepta actorId, alias, DSN, tenant o SQL como autoridad del request. ActorId de auditoría es solamente filtro de lectura, no la identidad del actor. Un catálogo de ámbitos configura alias/empresa/módulo/nombre y acreditación explícita del aislamiento; no se habilita por inferir un alias.

Errores: 400 RBAC_SOLICITUD_INVALIDA; 401 RBAC_NO_AUTENTICADO; 403 RBAC_OPERACION_NO_AUTORIZADA; 404 RBAC_RECURSO_NO_ENCONTRADO; 503 RBAC_DEPENDENCIA_NO_DISPONIBLE/RBAC_RESULTADO_INCIERTO; 500 RBAC_OPERACION_FALLIDA. La base de comandos añade 409 RBAC_ESTADO_EN_CONFLICTO, sin exponer endpoints de escritura en esta entrega. message es el código público estable; errors[].Code/UserMessage separa código y mensaje funcional. meta.Metadata contiene Stage/Operation/TechnicalCode/TechnicalDetail controlados, aun en Production. Causas/SQL/tokens/motivos no se serializan ni registran crudos; no se inventa causa cuando no está disponible.

Soporte de comandos futuro: motivo requerido 1..250 representable en latin1; UUID Idempotency-Key y expectativa ausente/activo/inactivo; código de perfil inmutable. Crear perfil devuelve 201 y el mismo resultado en replay; otros comandos 200. Metadatos Nombre<=120/Descripcion<=250 y valores esperados participan en la huella; las entregas 505/506 completan sus DTOs/validación de transición sin duplicar unidad/políticas/auditoría. Solo negocio ADM delegable; autoridad RBAC/perfil reservado se provisiona manualmente. No se crea directorio de personas.


Compatibilidad BE-04: la base conserva RBAC_SOLICITUD_INVALIDA, RBAC_OPERACION_NO_AUTORIZADA,
RBAC_DELEGACION_NO_PERMITIDA, RBAC_RECURSO_NO_ENCONTRADO, RBAC_ESTADO_EN_CONFLICTO,
RBAC_DEPENDENCIA_NO_DISPONIBLE y RBAC_OPERACION_FALLIDA. Agrega RBAC_NO_AUTENTICADO para la
frontera exclusiva nueva y RBAC_RESULTADO_INCIERTO para conciliación; no modifica challenges globales.
RbacResultadoComando persiste UsuariosAfectados y RequiereNuevoLogin con el resultado original:
el contador procede de miembros actuales comprobados dentro del callback, nunca de sesiones/token invalidados.
RequiereNuevoLogin es verdadero si hay cambio en una relación o en activación/desactivación que afecta emisión;
crear un perfil vacío o editar metadatos no exige renovar tokens. El replay no recalcula estos campos.
Los futuros DTOs de escritura conservan perfilCodigo/permisoCodigo de la key/huella autorizada y proyectan
los estados, cambioAplicado, usuariosAfectados y requiereNuevoLogin del resultado durable.
