# Funciones verificadas

## `MenuL.FiltraEstructuraPermisosMenuPrincipal`

- **Repo:** `MiApp.Services`
- **Ruta:** `Service/Home/Menu/MenuL.cs`
- **Firma:** `Task<AppResponse<object>> FiltraEstructuraPermisosMenuPrincipal(string tipoModulo, int idUusuarioGestion, List<RaMenuPrincipal> raMenuPrincipal, string defaultDbAlias)`.
- **Responsabilidad:** aplica permisos legacy y la resolución declarativa RBAC al menú; conserva ancestros de hijos autorizados y elimina contenedores administrativos vacíos.
- **Parametros:** tipo de módulo, id de usuario, árbol del menú y alias de base resuelto en servidor.
- **Retorno:** `AppResponse<object>` con la lista filtrada cuando la operación es exitosa.
- **Errores:** retorna un error sanitizado ante una dependencia de menú inválida; la fuente RBAC no disponible oculta el alcance administrativo.
- **Dependencias:** `ICurrentUserService`, `IRbacPermissionService`, `IMenuR` y servicios de sesión existentes.
- **Validaciones cubiertas:** ausencia de permiso, permiso de consulta en un hijo y fuente RBAC no disponible.
- **Observabilidad:** ante fuente RBAC no disponible registra una advertencia con usuario, alias, cantidad leída y cantidad ocultada; no registra token.
- **Pruebas:** `AdministracionMenuRbacTests` (3 PASS).

## `AdministracionClaimsProvider.BuildAsync`

- **Repo:** `MiApp.Services`
- **Responsabilidad:** emite claims repetibles `perm` para permisos administrativos activos y distintos.
- **Parametros:** identificador de usuario y alias resuelto desde backend.
- **Retorno:** colección de claims `perm` administrativos activos.
- **Errores:** una fuente no disponible se degrada a cero claims administrativos, sin exponer detalle técnico.
- **Dependencias:** `IRbacPermissionService` y contexto HTTP para observabilidad.
- **Comportamiento de error:** una fuente RBAC indisponible retorna cero claims administrativos; no afecta los claims legacy.
- **Cobertura ejecutada:** `AdministracionClaimsProviderTests`.

## `POST /api/Menu/inicioMenu`

- **Repo:** `DocuArchi.Api`
- **Controller:** `MenuController.ServiceSolicitaEstructuraMenuPrincipal`.
- **Autorización:** `[Authorize]`.
- **Parametros:** no recibe permisos del cliente; el usuario se deriva del JWT autenticado.
- **Retorno:** `AppResponses<List<RaMenuPrincipalDto>>` compatible.
- **Errores:** `400` ante resultado funcional no exitoso y `500` sanitizado ante excepción inesperada.
- **Dependencias:** `IMenuL`, `IMenuR`, `ISesionActual` e `ICurrentUserService`.
- **Respuesta:** contrato `AppResponses` de menú existente, sin modificación en SCRUM-364.
- **Prueba live pendiente:** requiere API disponible y usuarios de prueba provisionados.
