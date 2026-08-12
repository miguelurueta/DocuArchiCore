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
- **Prueba live ejecutada:** el menú respondió `200` en ambos escenarios. Con
  cero `ADM_*` no incluyó Administrador; con el perfil administrativo activo
  incluyó el marcador de Contexto Histórico.

## API operativa de Contexto Histórico validada por E2E

### `GET /api/GestionCorrespondencia/respuestas/contexto-historico/indexacion/estado`

- **Autorización validada:** `gcor.ctxhist.index.estado` presente en el JWT
  recién emitido.
- **Parámetros usados:** alias `DA`, `desdeIdRespuestaRadicado=1`,
  `hastaIdRespuestaRadicado=14` y `maxDocumentos=20`.
- **Resultado live:** `200` con respuesta funcional exitosa.
- **Límite:** esta validación corresponde al permiso legacy-operativo y no
  sustituye los permisos `ADM_CTX_HIST_*` del módulo Administrador.

### `POST /api/GestionCorrespondencia/respuestas/contexto-historico/indexacion/backfill`

- **Autorización validada:** ausencia de `gcor.ctxhist.index.operar`.
- **Parámetros usados:** rango SCRUM-293 `0-14`, `batchSize=14` y
  `dryRun=true`.
- **Tampering probado:** el cliente declaró `gcor.ctxhist.index.operar` en el
  body, query y header `X-Client-Permissions`.
- **Resultado live:** `403` y respuesta funcional no exitosa; la declaración
  enviada por el cliente no modificó los permisos emitidos por el servidor.
