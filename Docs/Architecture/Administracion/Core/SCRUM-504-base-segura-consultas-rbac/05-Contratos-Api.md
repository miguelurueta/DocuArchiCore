# Contratos HTTP SCRUM-504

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

Errores: 400 RBAC_SOLICITUD_INVALIDA; 401 RBAC_NO_AUTENTICADO; 403 RBAC_OPERACION_NO_AUTORIZADA; 404 RBAC_RECURSO_NO_ENCONTRADO; 503 RBAC_DEPENDENCIA_NO_DISPONIBLE/RBAC_DEPENDENCIA_NO_DISPONIBLE/RBAC_RESULTADO_INCIERTO; 500 RBAC_OPERACION_FALLIDA. La base de comandos añade 409 RBAC_ESTADO_EN_CONFLICTO, sin exponer endpoints de escritura en esta entrega. message es el código público estable; errors[].Code/UserMessage separa código y mensaje funcional. meta.Metadata contiene Stage/Operation/TechnicalCode/TechnicalDetail controlados, aun en Production. Causas/SQL/tokens/motivos no se serializan ni registran crudos; no se inventa causa cuando no está disponible.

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
