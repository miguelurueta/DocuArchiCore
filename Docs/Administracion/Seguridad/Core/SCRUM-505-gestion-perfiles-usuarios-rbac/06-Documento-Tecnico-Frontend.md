# Consumo frontend de SCRUM-505

Documento de integración, sin cambios React ni aceptación visual. Contexto leído: maqueta en `D:/imagenesda/React/DocuArchiCore.react/docs/Architecture/Administracion/Core/SCRUM-PENDIENTE-maqueta-frontend-rbac`; antecedente [contrato AppTable de SCRUM-504](../SCRUM-504-base-segura-consultas-rbac/12-Compatibilidad-Maqueta-AppTable.md). Implementación productiva pertenece a SCRUM-507.

## Controles y lecturas

Reutilizar AppToolbar, AppTabs, AppTable/AppTableQueryWrapper, AppButton, AppModal, AppInputSearch, AppInputSelect, AppInput y AppCheckbox, con Input.TextArea de Ant Design para motivo, como en la maqueta. Los controles no ejecutan por sí solos el contrato de estas APIs. El hook/service adapta el envelope a filas, paginación, carga, error y vacío; no conectar estos GET al POST de tablas dinámicas.

AppTable recibe rows/columns/loading/total/getRowId/paginationMode. AppTableQueryWrapper controla queryState/onQueryChange/onRefresh. Usar paginación servidor con meta.Total/Page/PageSize y enviar solo filtros admitidos. El orden backend es fijo: no presentar un orden/filtro local de una página como orden global. Adaptar casing wire de forma explícita; un cast TypeScript no renombra propiedades.

R06 devuelve Perfil anidado y RelacionActiva independiente; no tratar Perfil.Activo como estado del vínculo. Definir RowModel con id estable tanto en escritorio como tarjetas; por ejemplo UsuarioId más Perfil.Id. Total=0 en consulta exacta sin filtros excluyentes acredita ausencia al instante de lectura; no inferirla porque la persona no aparezca en la página actual.

## Flujo de modal para asignar/revocar

1. Seleccionar persona/perfil; consultar R06 con PerfilCodigo exacto si se necesita mostrar el vínculo concreto.
2. Revisar R02 con OperacionImpacto=asignar/revocar y UsuarioImpactoId. Usar el estado anterior, huella e impacto devueltos; los conteos de configuración del perfil no equivalen al acceso ganado/perdido.
3. Mostrar motivo, revisión y confirmación explícita. Mantener una intención con GUID Idempotency-Key, cuerpo, estado y HuellaImpactoEsperada; conservarlos durante reintentos de esa intención.
4. Confirmar el POST específico. Un 409 exige volver a leer/revisar antes de construir otra intención; no sustituir silenciosamente expectativas por las actuales. Si la confirmación es incierta, no cambiar clave ni cuerpo hasta reconciliar la intención original.
5. Tras éxito, reconsultar las vistas afectadas (vínculo, miembros, perfil y permisos efectivos cuando corresponda). Si falla esa lectura, conservar el éxito del comando y reintentar solo la lectura. El replay comunica el resultado original, no el estado actual del recurso.

Activar/desactivar usa la misma revisión R02 sin UsuarioImpactoId. Crear no pide huella y devuelve perfil vacío/inactivo; editar usa valores de nombre/descripción y estado esperados, sin cambiar código. No existe borrado físico ni concesión masiva silenciosa.

## Capacidades por acción

| Acción | Claim perm |
|---|---|
| Crear | ADM_RBAC_PERFIL_CREAR |
| Editar metadatos | ADM_RBAC_PERFIL_EDITAR |
| Activar/desactivar | ADM_RBAC_PERFIL_ESTADO |
| Asignar/reactivar perfil a persona | ADM_RBAC_USUARIO_ASIGNAR |
| Revocar perfil de persona | ADM_RBAC_USUARIO_REVOCAR |
| Consultar | ADM_RBAC_CONSULTAR |

demo-edit es únicamente simulación de la maqueta. Ocultar botones no sustituye autorización: backend contrasta JWT, ámbito y autoridad actual, perfil protegido/propio y contenido delegable. Un token antiguo no adquiere los permisos recién concedidos; nueva autenticación vuelve a calcular su unión activa. Revocar un perfil no retira un permiso conservado por otro perfil. RequiereNuevoLogin no invalida tokens emitidos.

## Estados y errores de presentación

Mostrar carga, vacío, acceso denegado, dependencia no disponible y conflicto como estados diferentes. Leer errors[].Code/UserMessage y meta.RequestId; el diagnóstico técnico seguro está disponible también en Production. No convertir 403/404/503 en tablas vacías, ni repetir una mutación confirmada porque falle un GET posterior. No mostrar claves, motivo privado devuelto por infraestructura, huella de solicitud o snapshot interno.

R10/R11 y la gestión de permisos del perfil pertenecen a SCRUM-506. El directorio de usuarios se consulta con R18, no se crean personas desde estos comandos. La navegación y cualquier relación de menú se gestionan por su contrato propio; registrar un permiso en adm_permiso no crea una entrada visible automáticamente.
