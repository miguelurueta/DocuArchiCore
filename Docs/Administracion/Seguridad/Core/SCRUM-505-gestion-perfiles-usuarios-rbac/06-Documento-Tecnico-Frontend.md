# Consumo frontend de SCRUM-505

Documento de integración, sin cambios React ni aceptación visual. Contexto leído: maqueta en `D:/imagenesda/React/DocuArchiCore.react/docs/Architecture/Administracion/Core/SCRUM-PENDIENTE-maqueta-frontend-rbac`; antecedente [contrato AppTable de SCRUM-504](../SCRUM-504-base-segura-consultas-rbac/12-Compatibilidad-Maqueta-AppTable.md). Implementación productiva pertenece a SCRUM-507.

## Objetivo

Definir cómo SCRUM-507 consumirá los contratos implementados y distinguir resultado histórico de estado actual. Estas instrucciones no acreditan que el navegador ya ejecute el flujo.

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

### Seguridad

| Acción | Claim perm |
|---|---|
| Crear | ADM_RBAC_PERFIL_CREAR |
| Editar metadatos | ADM_RBAC_PERFIL_EDITAR |
| Activar/desactivar | ADM_RBAC_PERFIL_ESTADO |
| Asignar/reactivar perfil a persona | ADM_RBAC_USUARIO_ASIGNAR |
| Revocar perfil de persona | ADM_RBAC_USUARIO_REVOCAR |
| Consultar | ADM_RBAC_CONSULTAR |

demo-edit es únicamente simulación de la maqueta. Ocultar botones no sustituye autorización: backend contrasta JWT, ámbito y autoridad actual, perfil protegido/propio y contenido delegable. Un token antiguo no adquiere los permisos recién concedidos; nueva autenticación vuelve a calcular su unión activa. Revocar un perfil no retira un permiso conservado por otro perfil. RequiereNuevoLogin no invalida tokens emitidos.

## Estados UI y manejo de errores

Mostrar carga, vacío, acceso denegado, dependencia no disponible y conflicto como estados diferentes. Leer errors[].Code/UserMessage y meta.RequestId; el diagnóstico técnico seguro está disponible también en Production. No convertir 403/404/503 en tablas vacías, ni repetir una mutación confirmada porque falle un GET posterior. No mostrar claves, motivo privado devuelto por infraestructura, huella de solicitud o snapshot interno.

R10/R11 y la gestión de permisos del perfil pertenecen a SCRUM-506. El directorio de usuarios se consulta con R18, no se crean personas desde estos comandos. La navegación y cualquier relación de menú se gestionan por su contrato propio; registrar un permiso en adm_permiso no crea una entrada visible automáticamente.

## Tabla de flujo: Request y Response

| Paso | Request | Response y acción del consumidor |
|---|---|---|
| Leer vínculo | R06 con PerfilCodigo exacto y sin filtros excluyentes | Usar RelacionActiva y meta.Total; no deducir ausencia desde una página vacía |
| Revisar impacto | R02 con OperacionImpacto y destinatario solo para asignar/revocar | Conservar meta.Metadata.Impacto y mostrar efecto previsto |
| Crear o editar | R12/R13 con clave, motivo y expectativas; sin huella | 201 al crear vacío/inactivo; 200 al editar; consultar el recurso después |
| Confirmar transición | R08/R09/R14/R15 con la huella revisada | 200 con seis campos de resultado; respetar CambioAplicado/Reproducido |
| Resolver 409 | Leer y revisar otra vez antes de una intención distinta | Explicar conflicto; pedir nueva confirmación del usuario |
| Resolver 503 incierto | Repetir clave y cuerpo originales para reconciliar | No sustituir la intención ni interpretar ausencia de respuesta como rollback |
| Refrescar después del éxito | GET de las vistas afectadas | Si falla, conservar el éxito y reintentar solo la lectura |

## Valores que frontend debe conservar

Durante una intención: Idempotency-Key, cuerpo original, código/destinatario, motivo, estado esperado y huella de impacto cuando aplique. Para editar: valores NombreEsperado/DescripcionEsperada exactos, conservando null frente a vacío. Guardar RequestId para soporte, sin publicar tokens, claves o motivos en logs del cliente. Los estados del replay pertenecen a su primera ejecución; no reemplazan una lectura vigente.

## Checklist de integración pendiente

- Adaptar casing, envelope y paginación servidor en el hook/service de SCRUM-507.
- Diferenciar carga, vacío, 401/403, 409 y dependencia fallida.
- Probar confirmación explícita, reintento idéntico, no-op y fallo de lectura posterior.
- Mostrar el UserMessage y RequestId seguros; no inferir invalidación de JWT.
- Ejecutar aceptación visual cuando exista implementación React. Ninguna casilla se declara completada por las pruebas backend.
