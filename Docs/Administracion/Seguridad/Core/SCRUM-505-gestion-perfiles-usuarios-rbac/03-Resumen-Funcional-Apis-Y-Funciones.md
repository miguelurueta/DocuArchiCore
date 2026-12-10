# Resumen de APIs y funciones

| API | Ruta | Objetivo | Función y contrato |
|---|---|---|---|
| R08 | POST /usuarios/{usuarioId}/perfiles/{perfilCodigo}/asignar | Asignar o reactivar explícitamente el perfil a un tercero, conservando sus otros perfiles. | [AsignarPerfilAUsuarioGestionRbacAsync](Apis/R08-AsignarPerfilAUsuarioGestionRbac.md) |
| R09 | POST /usuarios/{usuarioId}/perfiles/{perfilCodigo}/revocar | Revocar exclusivamente el vínculo usuario-perfil elegido, conservando sus otras vías. | [RevocarPerfilDeUsuarioGestionRbacAsync](Apis/R09-RevocarPerfilDeUsuarioGestionRbac.md) |
| R12 | POST /perfiles | Crear un perfil con código único, vacío e inactivo, con auditoría atómica. | [CrearPerfilAdministrativoRbacAsync](Apis/R12-CrearPerfilAdministrativoRbac.md) |
| R13 | PATCH /perfiles/{perfilCodigo} | Editar únicamente nombre y descripción con comprobación del estado y de los valores anteriores. | [EditarMetadatosPerfilAdministrativoRbacAsync](Apis/R13-EditarMetadatosPerfilAdministrativoRbac.md) |
| R14 | POST /perfiles/{perfilCodigo}/activar | Activar un perfil revisando el contenido y las relaciones que recuperarían efecto. | [ActivarPerfilAdministrativoRbacAsync](Apis/R14-ActivarPerfilAdministrativoRbac.md) |
| R15 | POST /perfiles/{perfilCodigo}/desactivar | Desactivar globalmente el perfil preservando relaciones y trazabilidad. | [DesactivarPerfilAdministrativoRbacAsync](Apis/R15-DesactivarPerfilAdministrativoRbac.md) |
| R02 | GET /perfiles/{perfilCodigo} | Conservar el detalle existente y añadir revisión opcional del impacto en la misma lectura autorizada. | [ConsultarDetallePerfilRbacAsync](Apis/R02-ConsultarDetallePerfilRbac.md) |
| R06 | GET /usuarios/{usuarioId}/perfiles | Consultar un vínculo exacto usuario-perfil con su estado independiente y paginación compatible. | [ConsultarPerfilesAsignadosAlUsuarioRbacAsync](Apis/R06-ConsultarPerfilesAsignadosAlUsuarioRbac.md) |

Cada ficha enlaza sus cuatro diagramas y sus firmas. Los métodos de soporte, privados y tipos completos se documentan en [inventario](04-Funciones.md), con objetivo por símbolo. La capa HTTP delega; Service acredita/valida/mapea; Repository usa DapperCrud/QueryOptions sobre la unidad y registro existentes.
