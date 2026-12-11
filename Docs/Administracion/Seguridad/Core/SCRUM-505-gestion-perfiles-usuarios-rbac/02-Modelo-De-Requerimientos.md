# Casos de uso SCRUM-505

## Objetivo, actores y reglas comunes

Objetivo: gestionar perfiles y vínculos usuario-perfil con autoridad vigente, revisión de impacto, expectativas, idempotencia durable y evento atómico. Actores: operador autenticado de Gestión con la capacidad específica, persona destinataria y servicios internos de autorización/persistencia. Las precondiciones y alternativas de cada caso se conservan debajo en sus campos `preconditions` y `alternatives`.

Flujo común: acreditar identidad/ámbito y capacidades; revisar el recurso cuando corresponda; enviar una intención con motivo, expectativas y clave; reautorizar en la unidad; resolver replay antes de ejecutar una intención nueva; confirmar recurso y evento juntos; consultar el estado vigente por separado. Reglas: no aceptar identidad del cliente, no delegar contenido reservado y no sustituir expectativas obsoletas silenciosamente.

Postcondiciones: un comando aceptado conserva un resultado durable; un replay no agrega mutación/evento; un rechazo previo al commit no confirma cambios propios. Un resultado incierto debe reconciliarse con la misma intención. Los criterios de aceptación y resultados específicos se desarrollan por caso y se contrastan con [pruebas](07-Pruebas.md).

Fuera de alcance: eliminación física, comandos permiso-perfil R10/R11 de SCRUM-506, implementación React de SCRUM-507, invalidación automática de JWT y despliegue productivo. El soporte previo sigue documentado en [SCRUM-504](../SCRUM-504-base-segura-consultas-rbac/README.md).

Se documentan ocho rutas nuevas/modificadas y se enlaza el antecedente de las ocho consultas intactas de SCRUM-504. Las firmas proceden del compilador; cada caso distingue autoridad, precondiciones, alternativas y resultados.

## UC-01 — R08
actors: Operador de Gestión autenticado con ADM_RBAC_USUARIO_ASIGNAR.
preconditions: Ámbito aislado acreditado en servidor, fuente disponible y capacidades actuales comprobadas antes del recurso.
mainFlow: POST /api/administracion/seguridad/rbac/usuarios/{usuarioId}/perfiles/{perfilCodigo}/asignar: Asignar o reactivar explícitamente el perfil a un tercero, conservando sus otros perfiles.
alternatives: Persona y perfil activos; autoconcesión y perfil reservado prohibidos. Revisar todo contenido delegable. Reactivar limpia revocado_por/en y registra asignado_por/en del actor/UTC actuales; un no-op no reescribe la fila.
errors: 400 intención/filtros inválidos; 401 no autenticado; 403 capacidad/delegación prohibida; 404 recurso ausente después de autorizar; 409 expectativa/huella/clave en conflicto; 503 dependencia o confirmación incierta; 500 causa no clasificada controlada.
results: Envelope compatible success/message/data/meta/errors y RequestId actual; no publicar claves, motivo privado, huella de solicitud ni snapshot. Cambio y evento atómicos; no-op nuevo auditado sin reescribir autoría, replay histórico sin mutación ni evento adicional.

- `AsignarPerfilAUsuarioGestionRbacAsync(perfilCodigo: string, usuarioId: uint, solicitud: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacCambioEstadoDto, clave: string?, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>`
- `AsignarPerfilAUsuarioGestionRbacAsync(principal: System.Security.Claims.ClaimsPrincipal, perfilCodigo: string, usuarioId: uint, solicitud: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacCambioEstadoDto, clave: string?, requestId: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Services.Service.Administracion.Seguridad.Rbac.RbacRespuestaHttp>`
- `EjecutarGestionPerfilOAsignacionRbacAsync(contexto: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacAdministracionContexto, comando: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacComandoCompartido, requestId: string, revisar: System.Func<MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacEstadoGestion, MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacImpactoGestion>, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacComandoConfirmado>`

## UC-02 — R09
actors: Operador de Gestión autenticado con ADM_RBAC_USUARIO_REVOCAR.
preconditions: Ámbito aislado acreditado en servidor, fuente disponible y capacidades actuales comprobadas antes del recurso.
mainFlow: POST /api/administracion/seguridad/rbac/usuarios/{usuarioId}/perfiles/{perfilCodigo}/revocar: Revocar exclusivamente el vínculo usuario-perfil elegido, conservando sus otras vías.
alternatives: Admite persona o perfil inactivos. Ausente/inactivo con expectativa coincidente permite no-op sin fabricar filas. Conserva asignado_por/en, registra revocado_por/en y motivo de una revocación real. Perfil reservado protegido.
errors: 400 intención/filtros inválidos; 401 no autenticado; 403 capacidad/delegación prohibida; 404 recurso ausente después de autorizar; 409 expectativa/huella/clave en conflicto; 503 dependencia o confirmación incierta; 500 causa no clasificada controlada.
results: Envelope compatible success/message/data/meta/errors y RequestId actual; no publicar claves, motivo privado, huella de solicitud ni snapshot. Cambio y evento atómicos; no-op nuevo auditado sin reescribir autoría, replay histórico sin mutación ni evento adicional.

- `RevocarPerfilDeUsuarioGestionRbacAsync(perfilCodigo: string, usuarioId: uint, solicitud: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacCambioEstadoDto, clave: string?, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>`
- `RevocarPerfilDeUsuarioGestionRbacAsync(principal: System.Security.Claims.ClaimsPrincipal, perfilCodigo: string, usuarioId: uint, solicitud: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacCambioEstadoDto, clave: string?, requestId: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Services.Service.Administracion.Seguridad.Rbac.RbacRespuestaHttp>`
- `EjecutarGestionPerfilOAsignacionRbacAsync(contexto: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacAdministracionContexto, comando: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacComandoCompartido, requestId: string, revisar: System.Func<MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacEstadoGestion, MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacImpactoGestion>, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacComandoConfirmado>`

## UC-03 — R12
actors: Operador de Gestión autenticado con ADM_RBAC_PERFIL_CREAR.
preconditions: Ámbito aislado acreditado en servidor, fuente disponible y capacidades actuales comprobadas antes del recurso.
mainFlow: POST /api/administracion/seguridad/rbac/perfiles: Crear un perfil con código único, vacío e inactivo, con auditoría atómica.
alternatives: Exige EstadoEsperado=ausente, Codigo/Nombre/Descripcion explícitos y motivo. Codigo canónico mayúsculo e inmutable; duplicado o equivalente por collation produce 409. No concede permisos ni crea membresías. HTTP 201 también en replay.
errors: 400 intención/filtros inválidos; 401 no autenticado; 403 capacidad/delegación prohibida; 404 recurso ausente después de autorizar; 409 expectativa/huella/clave en conflicto; 503 dependencia o confirmación incierta; 500 causa no clasificada controlada.
results: Envelope compatible success/message/data/meta/errors y RequestId actual; no publicar claves, motivo privado, huella de solicitud ni snapshot. Cambio y evento atómicos; no-op nuevo auditado sin reescribir autoría, replay histórico sin mutación ni evento adicional.

- `CrearPerfilAdministrativoRbacAsync(solicitud: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacCrearPerfilDto, clave: string?, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>`
- `CrearPerfilAdministrativoRbacAsync(principal: System.Security.Claims.ClaimsPrincipal, solicitud: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacCrearPerfilDto, clave: string?, requestId: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Services.Service.Administracion.Seguridad.Rbac.RbacRespuestaHttp>`
- `EjecutarGestionPerfilOAsignacionRbacAsync(contexto: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacAdministracionContexto, comando: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacComandoCompartido, requestId: string, revisar: System.Func<MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacEstadoGestion, MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacImpactoGestion>, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacComandoConfirmado>`

## UC-04 — R13
actors: Operador de Gestión autenticado con ADM_RBAC_PERFIL_EDITAR.
preconditions: Ámbito aislado acreditado en servidor, fuente disponible y capacidades actuales comprobadas antes del recurso.
mainFlow: PATCH /api/administracion/seguridad/rbac/perfiles/{perfilCodigo}: Editar únicamente nombre y descripción con comprobación del estado y de los valores anteriores.
alternatives: NombreEsperado y DescripcionEsperada son explícitos; null difiere de vacío. No edita código, estado, miembros ni permisos. Perfil reservado o propio del actor, 403. Igualdad de valores y expectativas permite no-op.
errors: 400 intención/filtros inválidos; 401 no autenticado; 403 capacidad/delegación prohibida; 404 recurso ausente después de autorizar; 409 expectativa/huella/clave en conflicto; 503 dependencia o confirmación incierta; 500 causa no clasificada controlada.
results: Envelope compatible success/message/data/meta/errors y RequestId actual; no publicar claves, motivo privado, huella de solicitud ni snapshot. Cambio y evento atómicos; no-op nuevo auditado sin reescribir autoría, replay histórico sin mutación ni evento adicional.

- `EditarMetadatosPerfilAdministrativoRbacAsync(perfilCodigo: string, solicitud: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacEditarPerfilDto, clave: string?, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>`
- `EditarMetadatosPerfilAdministrativoRbacAsync(principal: System.Security.Claims.ClaimsPrincipal, perfilCodigo: string, solicitud: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacEditarPerfilDto, clave: string?, requestId: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Services.Service.Administracion.Seguridad.Rbac.RbacRespuestaHttp>`
- `EjecutarGestionPerfilOAsignacionRbacAsync(contexto: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacAdministracionContexto, comando: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacComandoCompartido, requestId: string, revisar: System.Func<MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacEstadoGestion, MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacImpactoGestion>, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacComandoConfirmado>`

## UC-05 — R14
actors: Operador de Gestión autenticado con ADM_RBAC_PERFIL_ESTADO.
preconditions: Ámbito aislado acreditado en servidor, fuente disponible y capacidades actuales comprobadas antes del recurso.
mainFlow: POST /api/administracion/seguridad/rbac/perfiles/{perfilCodigo}/activar: Activar un perfil revisando el contenido y las relaciones que recuperarían efecto.
alternatives: Perfil reservado o propio del actor prohibido. Revisa todos los permisos enlazados activos contra delegabilidad, incluso enlaces que no están en una página. Conserva las relaciones; actor y UTC actualizan auditoría del perfil solo ante cambio.
errors: 400 intención/filtros inválidos; 401 no autenticado; 403 capacidad/delegación prohibida; 404 recurso ausente después de autorizar; 409 expectativa/huella/clave en conflicto; 503 dependencia o confirmación incierta; 500 causa no clasificada controlada.
results: Envelope compatible success/message/data/meta/errors y RequestId actual; no publicar claves, motivo privado, huella de solicitud ni snapshot. Cambio y evento atómicos; no-op nuevo auditado sin reescribir autoría, replay histórico sin mutación ni evento adicional.

- `ActivarPerfilAdministrativoRbacAsync(perfilCodigo: string, solicitud: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacCambioEstadoDto, clave: string?, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>`
- `ActivarPerfilAdministrativoRbacAsync(principal: System.Security.Claims.ClaimsPrincipal, perfilCodigo: string, solicitud: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacCambioEstadoDto, clave: string?, requestId: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Services.Service.Administracion.Seguridad.Rbac.RbacRespuestaHttp>`
- `EjecutarGestionPerfilOAsignacionRbacAsync(contexto: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacAdministracionContexto, comando: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacComandoCompartido, requestId: string, revisar: System.Func<MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacEstadoGestion, MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacImpactoGestion>, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacComandoConfirmado>`

## UC-06 — R15
actors: Operador de Gestión autenticado con ADM_RBAC_PERFIL_ESTADO.
preconditions: Ámbito aislado acreditado en servidor, fuente disponible y capacidades actuales comprobadas antes del recurso.
mainFlow: POST /api/administracion/seguridad/rbac/perfiles/{perfilCodigo}/desactivar: Desactivar globalmente el perfil preservando relaciones y trazabilidad.
alternatives: Perfil reservado o propio del actor prohibido. No borra relaciones ni personas. Cuenta solo cambios efectivos considerando otros perfiles; no modifica los tokens emitidos. Estado ya inactivo con expectativas e impacto coincidentes admite no-op.
errors: 400 intención/filtros inválidos; 401 no autenticado; 403 capacidad/delegación prohibida; 404 recurso ausente después de autorizar; 409 expectativa/huella/clave en conflicto; 503 dependencia o confirmación incierta; 500 causa no clasificada controlada.
results: Envelope compatible success/message/data/meta/errors y RequestId actual; no publicar claves, motivo privado, huella de solicitud ni snapshot. Cambio y evento atómicos; no-op nuevo auditado sin reescribir autoría, replay histórico sin mutación ni evento adicional.

- `DesactivarPerfilAdministrativoRbacAsync(perfilCodigo: string, solicitud: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacCambioEstadoDto, clave: string?, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>`
- `DesactivarPerfilAdministrativoRbacAsync(principal: System.Security.Claims.ClaimsPrincipal, perfilCodigo: string, solicitud: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacCambioEstadoDto, clave: string?, requestId: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Services.Service.Administracion.Seguridad.Rbac.RbacRespuestaHttp>`
- `EjecutarGestionPerfilOAsignacionRbacAsync(contexto: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacAdministracionContexto, comando: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacComandoCompartido, requestId: string, revisar: System.Func<MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacEstadoGestion, MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacImpactoGestion>, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacComandoConfirmado>`

## UC-07 — R02
actors: Operador de Gestión autenticado con ADM_RBAC_CONSULTAR + capacidad de la operación cuando se revisa impacto.
preconditions: Ámbito aislado acreditado en servidor, fuente disponible y capacidades actuales comprobadas antes del recurso.
mainFlow: GET /api/administracion/seguridad/rbac/perfiles/{perfilCodigo}: Conservar el detalle existente y añadir revisión opcional del impacto en la misma lectura autorizada.
alternatives: OperacionImpacto=asignar|revocar|activar|desactivar; UsuarioImpactoId positivo solo para asignar/revocar. Sin esos parámetros mantiene la consulta previa. meta.Metadata.Impacto añade Operacion, EstadoAnterior, EstadoActual previsto, HuellaImpacto, UsuariosAfectados y RequiereNuevoLogin. Detalle/conteos/impacto proceden del mismo snapshot y se acreditan ambas capacidades antes de consultar recursos.
errors: 400 intención/filtros inválidos; 401 no autenticado; 403 capacidad/delegación prohibida; 404 recurso ausente después de autorizar; 409 expectativa/huella/clave en conflicto; 503 dependencia o confirmación incierta; 500 causa no clasificada controlada.
results: Envelope compatible success/message/data/meta/errors y RequestId actual; no publicar claves, motivo privado, huella de solicitud ni snapshot. Lectura sin DML ni eventos; los arreglos paginados conservan Total/Page/PageSize.

- `ConsultarDetallePerfilRbacAsync(perfilCodigo: string, filtro: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacConsultaFiltroDto, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>`
- `ConsultarProyeccionAdministrativaRbacAsync(principal: System.Security.Claims.ClaimsPrincipal, tipo: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaTipo, filtro: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacConsultaFiltroDto, perfilCodigo: string?, usuarioId: uint, requestId: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Services.Service.Administracion.Seguridad.Rbac.RbacRespuestaHttp>`
- `ConsultarRevisionImpactoGestionRbacAsync(contexto: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacAdministracionContexto, comando: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacComandoCompartido, capacidad: string, revisar: System.Func<MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacEstadoGestion, MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacImpactoGestion>, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacRevisionGestion>`

## UC-08 — R06
actors: Operador de Gestión autenticado con ADM_RBAC_CONSULTAR.
preconditions: Ámbito aislado acreditado en servidor, fuente disponible y capacidades actuales comprobadas antes del recurso.
mainFlow: GET /api/administracion/seguridad/rbac/usuarios/{usuarioId}/perfiles: Consultar un vínculo exacto usuario-perfil con su estado independiente y paginación compatible.
alternatives: PerfilCodigo opcional exacto y parametrizado se aplica a filas y Total. Sin filtros excluyentes, Total=0 demuestra ausencia al instante de lectura; una página vacía no. Activo del perfil, UsuarioActivo y RelacionActiva son independientes. No admite filtros exclusivos de auditoría y no sustituye expectativa transaccional.
errors: 400 filtros inválidos; 401 no autenticado; 403 capacidad o autoridad vigente insuficiente; 404 usuario inexistente después de autorizar; 503 dependencia no disponible; 500 causa no clasificada controlada. Un vínculo ausente devuelve 200 con array vacío y Total=0 al consultar exactamente sin filtros excluyentes.
results: Envelope compatible success/message/data/meta/errors y RequestId actual; no publicar claves, motivo privado, huella de solicitud ni snapshot. Lectura sin DML ni eventos; los arreglos paginados conservan Total/Page/PageSize.

- `ConsultarPerfilesAsignadosAlUsuarioRbacAsync(usuarioId: uint, filtro: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacConsultaFiltroDto, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>`
- `ConsultarProyeccionAdministrativaRbacAsync(principal: System.Security.Claims.ClaimsPrincipal, tipo: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaTipo, filtro: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacConsultaFiltroDto, perfilCodigo: string?, usuarioId: uint, requestId: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Services.Service.Administracion.Seguridad.Rbac.RbacRespuestaHttp>`
- `ConsultarProyeccionAdministrativaRbacAsync(contexto: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacAdministracionContexto, criterios: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaCriterios, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaPagina>`

## UC-ANTECEDENTE
actors: Operador con capacidad de consulta o auditoría según la ruta previa.
preconditions: Contrato y políticas de SCRUM-504 conservados; fuentes incluidas para contraste de la frontera compartida.
mainFlow: Consultar las ocho rutas no modificadas siguiendo los casos y diagramas de SCRUM-504 enlazados como antecedente.
alternatives: Resultados vacíos y paginación conservan su significado original; no se añaden filtros de otra ruta.
errors: Se preservan los errores y diagnósticos de SCRUM-504; las 116 pruebas incluyen su regresión.
results: Sin nueva funcionalidad ni aceptación React; se conserva la documentación histórica como fuente de sus diagramas.

[Contratos y diagramas anteriores](../SCRUM-504-base-segura-consultas-rbac/05-Contratos-Api.md)
- `BuscarUsuariosParaSeleccionAdministrativaRbacAsync(filtro: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacConsultaFiltroDto, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>`
- `ConsultarCatalogoPerfilesRbacAsync(filtro: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacConsultaFiltroDto, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>`
- `ConsultarCatalogoPermisosContextualizadoAlPerfilRbacAsync(perfilCodigo: string, filtro: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacConsultaFiltroDto, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>`
- `ConsultarCatalogoPermisosRbacAsync(filtro: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacConsultaFiltroDto, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>`
- `ConsultarEventosAuditoriaRbacAsync(filtro: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacConsultaFiltroDto, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>`
- `ConsultarPermisosAdministrativosEfectivosUsuarioAsync(usuarioId: uint, filtro: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacConsultaFiltroDto, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>`
- `ConsultarPermisosAsignadosAlPerfilRbacAsync(perfilCodigo: string, filtro: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacConsultaFiltroDto, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>`
- `ConsultarUsuariosVinculadosAlPerfilRbacAsync(perfilCodigo: string, filtro: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacConsultaFiltroDto, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>`

## Contraste explícito de autorización y DTOs

Las fronteras siguientes se contrastaron con atributos, normalización global y validadores reales. Las ocho rutas intactas conservan el antecedente SCRUM-504.

### AsignarPerfilAUsuarioGestionRbacAsync

Ámbito aislado acreditado en servidor, fuente disponible y capacidades actuales comprobadas antes del recurso. JWT/policy: ADM_RBAC_USUARIO_ASIGNAR.

Binding MVC cerrado; DTO con JsonUnmappedMemberHandling.Disallow/required, GUID D no vacío, ValidarIntencionGestionPerfilRbac y guardas compartidas transaccionales; Persona y perfil activos; autoconcesión y perfil reservado prohibidos. Revisar todo contenido delegable. Reactivar limpia revocado_por/en y registra asignado_por/en del actor/UTC actuales; un no-op no reescribe la fila.

### RevocarPerfilDeUsuarioGestionRbacAsync

Ámbito aislado acreditado en servidor, fuente disponible y capacidades actuales comprobadas antes del recurso. JWT/policy: ADM_RBAC_USUARIO_REVOCAR.

Binding MVC cerrado; DTO con JsonUnmappedMemberHandling.Disallow/required, GUID D no vacío, ValidarIntencionGestionPerfilRbac y guardas compartidas transaccionales; Admite persona o perfil inactivos. Ausente/inactivo con expectativa coincidente permite no-op sin fabricar filas. Conserva asignado_por/en, registra revocado_por/en y motivo de una revocación real. Perfil reservado protegido.

### CrearPerfilAdministrativoRbacAsync

Ámbito aislado acreditado en servidor, fuente disponible y capacidades actuales comprobadas antes del recurso. JWT/policy: ADM_RBAC_PERFIL_CREAR.

Binding MVC cerrado; DTO con JsonUnmappedMemberHandling.Disallow/required, GUID D no vacío, ValidarIntencionGestionPerfilRbac y guardas compartidas transaccionales; Exige EstadoEsperado=ausente, Codigo/Nombre/Descripcion explícitos y motivo. Codigo canónico mayúsculo e inmutable; duplicado o equivalente por collation produce 409. No concede permisos ni crea membresías. HTTP 201 también en replay.

### EditarMetadatosPerfilAdministrativoRbacAsync

Ámbito aislado acreditado en servidor, fuente disponible y capacidades actuales comprobadas antes del recurso. JWT/policy: ADM_RBAC_PERFIL_EDITAR.

Binding MVC cerrado; DTO con JsonUnmappedMemberHandling.Disallow/required, GUID D no vacío, ValidarIntencionGestionPerfilRbac y guardas compartidas transaccionales; NombreEsperado y DescripcionEsperada son explícitos; null difiere de vacío. No edita código, estado, miembros ni permisos. Perfil reservado o propio del actor, 403. Igualdad de valores y expectativas permite no-op.

### ActivarPerfilAdministrativoRbacAsync

Ámbito aislado acreditado en servidor, fuente disponible y capacidades actuales comprobadas antes del recurso. JWT/policy: ADM_RBAC_PERFIL_ESTADO.

Binding MVC cerrado; DTO con JsonUnmappedMemberHandling.Disallow/required, GUID D no vacío, ValidarIntencionGestionPerfilRbac y guardas compartidas transaccionales; Perfil reservado o propio del actor prohibido. Revisa todos los permisos enlazados activos contra delegabilidad, incluso enlaces que no están en una página. Conserva las relaciones; actor y UTC actualizan auditoría del perfil solo ante cambio.

### DesactivarPerfilAdministrativoRbacAsync

Ámbito aislado acreditado en servidor, fuente disponible y capacidades actuales comprobadas antes del recurso. JWT/policy: ADM_RBAC_PERFIL_ESTADO.

Binding MVC cerrado; DTO con JsonUnmappedMemberHandling.Disallow/required, GUID D no vacío, ValidarIntencionGestionPerfilRbac y guardas compartidas transaccionales; Perfil reservado o propio del actor prohibido. No borra relaciones ni personas. Cuenta solo cambios efectivos considerando otros perfiles; no modifica los tokens emitidos. Estado ya inactivo con expectativas e impacto coincidentes admite no-op.

### ConsultarDetallePerfilRbacAsync

Ámbito aislado acreditado en servidor, fuente disponible y capacidades actuales comprobadas antes del recurso. JWT/policy: ADM_RBAC_CONSULTAR + capacidad de la operación cuando se revisa impacto.

Binding MVC cerrado; ValidarFiltrosConsultaAdministrativaRbac y aplicabilidad por ruta; OperacionImpacto=asignar|revocar|activar|desactivar; UsuarioImpactoId positivo solo para asignar/revocar. Sin esos parámetros mantiene la consulta previa. meta.Metadata.Impacto añade Operacion, EstadoAnterior, EstadoActual previsto, HuellaImpacto, UsuariosAfectados y RequiereNuevoLogin. Detalle/conteos/impacto proceden del mismo snapshot y se acreditan ambas capacidades antes de consultar recursos.

### ConsultarPerfilesAsignadosAlUsuarioRbacAsync

Ámbito aislado acreditado en servidor, fuente disponible y capacidades actuales comprobadas antes del recurso. JWT/policy: ADM_RBAC_CONSULTAR.

Binding MVC cerrado; ValidarFiltrosConsultaAdministrativaRbac y aplicabilidad por ruta; PerfilCodigo opcional exacto y parametrizado se aplica a filas y Total. Sin filtros excluyentes, Total=0 demuestra ausencia al instante de lectura; una página vacía no. Activo del perfil, UsuarioActivo y RelacionActiva son independientes. No admite filtros exclusivos de auditoría y no sustituye expectativa transaccional.

### BuscarUsuariosParaSeleccionAdministrativaRbacAsync

JWT Bearer y [Authorize] con ADM_RBAC_CONSULTAR; la unidad revalida persona/perfil/enlaces/permiso activos en el ambito acreditado antes de consultar recursos.

Binding MVC y atributos Range/StringLength/RegularExpression del filtro; ValidarFiltrosConsultaAdministrativaRbac comprueba offset, codigos, destinatario positivo y aplicabilidad. RbacFronteraStartupFilter normaliza 400/401/403 solo en RBAC.

### ConsultarCatalogoPerfilesRbacAsync

JWT Bearer y [Authorize] con ADM_RBAC_CONSULTAR; la unidad revalida persona/perfil/enlaces/permiso activos en el ambito acreditado antes de consultar recursos.

Binding MVC y atributos Range/StringLength/RegularExpression del filtro; ValidarFiltrosConsultaAdministrativaRbac comprueba offset, codigos, destinatario positivo y aplicabilidad. RbacFronteraStartupFilter normaliza 400/401/403 solo en RBAC.

### ConsultarCatalogoPermisosContextualizadoAlPerfilRbacAsync

JWT Bearer y [Authorize] con ADM_RBAC_CONSULTAR; la unidad revalida persona/perfil/enlaces/permiso activos en el ambito acreditado antes de consultar recursos.

Binding MVC y atributos Range/StringLength/RegularExpression del filtro; ValidarFiltrosConsultaAdministrativaRbac comprueba offset, codigos, destinatario positivo y aplicabilidad. RbacFronteraStartupFilter normaliza 400/401/403 solo en RBAC.

### ConsultarCatalogoPermisosRbacAsync

JWT Bearer y [Authorize] con ADM_RBAC_CONSULTAR; la unidad revalida persona/perfil/enlaces/permiso activos en el ambito acreditado antes de consultar recursos.

Binding MVC y atributos Range/StringLength/RegularExpression del filtro; ValidarFiltrosConsultaAdministrativaRbac comprueba offset, codigos, destinatario positivo y aplicabilidad. RbacFronteraStartupFilter normaliza 400/401/403 solo en RBAC.

### ConsultarEventosAuditoriaRbacAsync

JWT Bearer y [Authorize] con ADM_RBAC_AUDITORIA_CONSULTAR; la unidad revalida persona/perfil/enlaces/permiso activos en el ambito acreditado antes de consultar recursos.

Binding MVC y atributos Range/StringLength/RegularExpression del filtro; ValidarFiltrosConsultaAdministrativaRbac comprueba offset, codigos, destinatario positivo y aplicabilidad. RbacFronteraStartupFilter normaliza 400/401/403 solo en RBAC.

### ConsultarPermisosAdministrativosEfectivosUsuarioAsync

JWT Bearer y [Authorize] con ADM_RBAC_CONSULTAR; la unidad revalida persona/perfil/enlaces/permiso activos en el ambito acreditado antes de consultar recursos.

Binding MVC y atributos Range/StringLength/RegularExpression del filtro; ValidarFiltrosConsultaAdministrativaRbac comprueba offset, codigos, destinatario positivo y aplicabilidad. RbacFronteraStartupFilter normaliza 400/401/403 solo en RBAC.

### ConsultarPermisosAsignadosAlPerfilRbacAsync

JWT Bearer y [Authorize] con ADM_RBAC_CONSULTAR; la unidad revalida persona/perfil/enlaces/permiso activos en el ambito acreditado antes de consultar recursos.

Binding MVC y atributos Range/StringLength/RegularExpression del filtro; ValidarFiltrosConsultaAdministrativaRbac comprueba offset, codigos, destinatario positivo y aplicabilidad. RbacFronteraStartupFilter normaliza 400/401/403 solo en RBAC.

### ConsultarUsuariosVinculadosAlPerfilRbacAsync

JWT Bearer y [Authorize] con ADM_RBAC_CONSULTAR; la unidad revalida persona/perfil/enlaces/permiso activos en el ambito acreditado antes de consultar recursos.

Binding MVC y atributos Range/StringLength/RegularExpression del filtro; ValidarFiltrosConsultaAdministrativaRbac comprueba offset, codigos, destinatario positivo y aplicabilidad. RbacFronteraStartupFilter normaliza 400/401/403 solo en RBAC.
