# SCRUM-505 — Gestión de perfiles y membresías

[Cambios por repositorio](03-Cambios-Tecnicos.md) · [Pruebas vigentes](07-Pruebas.md) · [Observabilidad](08-Observabilidad.md) · [Riesgos y compatibilidad](09-Riesgos-Y-Compatibilidad.md). Se conservan los documentos y evidencias anteriores en sus rutas históricas.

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

[Resumen](01-Resumen.md) · [Cambios](02-Cambios-Tecnicos.md) · [Casos](02-Modelo-De-Requerimientos.md) · [Funciones](04-Funciones.md) · [Pruebas](05-Pruebas.md) · [Contratos](05-Contratos-Api.md) · [Consumo frontend](06-Documento-Tecnico-Frontend.md) · [Diagramas](Diagramas/README.md).

Antecedente [SCRUM-504](../SCRUM-504-base-segura-consultas-rbac/README.md), cuyo soporte y evidencias se conservan separados. SCRUM-506 y React quedan fuera del alcance.

[Matriz E2E real por cada API](07-Matriz-E2E-Por-Api.md): 16/16 APIs y 64 solicitudes TCP; login real, persistencia y limpieza verificadas.

[Validaci?n visible con datos reales](08-Validacion-Visible-Datos-Reales.md): recorrido individual adicional sobre docuarchi, con informes locales verificables.

[Precision del error de codigo existente](09-Precision-Error-Crear-Perfil.md): HTTP/Code compatibles y mensaje accionable.

[Precision de conflictos de estado e impacto](10-Precision-Conflictos-Revision.md).

[Precision de validacion de clave y motivo](11-Precision-Validaciones-Comandos.md).

[Cierre del diagnostico de edicion y contrato OpenAPI](12-Cierre-Diagnostico-Edicion-Y-OpenApi.md): 206 pruebas y 16 APIs TCP; mensajes precisos de R13 y declaraciones de error en seis acciones, con compatibilidad y limites documentados.

[Integración candidata de Core con los cinco backends fusionados](13-Integracion-Candidata-Core.md): manifiesto de siete SHA, reconstrucción Release PASS, 206 pruebas, 16 APIs TCP y Swagger Production. Fotografía previa al merge; el cierre posterior se acredita en el informe 14.

[Entrega local final del conjunto mergeado](14-Entrega-Local-Final.md): siete checkouts en main, receipt verified, Debug/Release, Swagger Production y configuración preservada.
