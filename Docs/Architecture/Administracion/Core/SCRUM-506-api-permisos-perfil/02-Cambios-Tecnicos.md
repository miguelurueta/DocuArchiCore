# Cambios técnicos

API: RbacPermisosPerfilController contiene las dos acciones y valida que no haya query ni cabeceras de identidad/ámbito. La autenticación/política se ejecuta antes; el DTO rechaza propiedades JSON no mapeadas. Se conserva RbacFronteraStartupFilter para binding/challenge/forbid y excepciones, con la fábrica pública existente.

DTOs: RbacCambioPermisoPerfilDto requiere Motivo/EstadoEsperado; RbacResultadoPermisoPerfilDto publica siete campos. PascalCase en data y los nombres históricos de AppResponses se conservan conforme a la serialización observada. No se incorpora la huella de impacto propia del contrato distinto de SCRUM-505.

Models: RbacEstadoPermisoPerfil es una proyección interna, sin nueva tabla. Reutiliza perfiles, permisos, concesiones, comando y resultado durables existentes.

Services: valida UUID/códigos/estado y normaliza motivo con Trim, longitud 1..250 y latin1. Deriva actor/base del contexto acreditado y decide delegabilidad/expectativa sobre el snapshot prestado. AutoMapper proyecta sin IDs privados ni motivo/key; las causas se entregan a IRbacErrorResponseFactory sin ex.Message crudo.

Repository: resuelve códigos con BINARY, bloquea recursos y membresías dentro de la unidad compartida, sin límite de página. Inserta/reactiva la concesión o actualiza solo activo al revocar. La sesión solo amplía su lista cerrada de inserción con adm_perfil_permiso. No altera menús, personas, perfiles ni catálogo global.

Protocolo: cerrojo adm_rbac_serializacion antes de autoridad, recursos y key. El registro compartido reautoriza antes de replay y conserva resultado/no-op en adm_rbac_gestion_evento, familia perfil_permiso. Esta base aceptada de SCRUM-504 concilia la mención histórica a adm_rbac_evento del prompt: la tabla anterior conserva historia y la vista combina ambos orígenes, sin migrarlos.

No se promete detección ABA, versión global del perfil ni invalidación de JWT ajenos. UsuariosAfectados cuenta membresías activas del perfil; otras vías de permisos siguen vigentes. Escrituras DBA ajenas al protocolo requieren ventana administrativa. Los alias de dos ámbitos que comparten una DB no acreditan aislamiento empresarial; el resolver existente los bloquea si no hay un contrato verificado.

DI se agrega en AddAdministracion; no se modifica Program.cs ni se registran de nuevo políticas/infraestructura compartidas. Abstractions/Web/React no tienen cambios. Los archivos ajenos iniciales conservan trazabilidad en evidencias/contexto-repos-inicial.json.
