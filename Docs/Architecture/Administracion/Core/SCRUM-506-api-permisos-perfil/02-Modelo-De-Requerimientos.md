# Modelo de requerimientos

## UC-506-01 — Asignar o reactivar permiso

Actor: administrador autenticado con ADM_RBAC_ASIGNAR en JWT y autoridad vigente en la base acreditada.
Precondiciones: tablas/cerrojo disponibles; perfil/permiso activos; perfil no propio ni reservado; permiso ADM_ delegable y no ADM_RBAC_. Códigos canónicos, UUID D y motivo/expectativa válidos.
Flujo: validar frontera/actor/ámbito; abrir unidad y reautorizar; resolver replay; leer recursos bajo exclusión; decidir expectativa/delegación; insertar/reactivar si cambia; registrar evento/no-op y confirmar; devolver envelope con correlación actual.
Alternativas: activo con expectativa activa es no-op; misma key/cuerpo/actor reautoriza y reproduce sin renovar asignación; expectativa o huella divergente es 409.
Errores: 400 entrada; 401 autenticación; 403 autoridad/delegación; 404 recurso; 409 estado; 503 fuente/persistencia/auditoría; 500 inesperado. Un fallo de evento revierte la concesión.
Resultado: relación activa o resultado durable previo; no crea permisos, perfiles o usuarios.

## UC-506-02 — Revocar permiso

Actor: administrador autenticado con ADM_RBAC_REVOCAR, reautorizado en la unidad actual.
Precondiciones: mismas fronteras y delegación de UC-506-01, con expectativa explícita.
Flujo: misma unidad/registro compartidos; activo pasa a inactivo, conservando asignado_en/por; auditar y confirmar.
Alternativas: inactivo/ausente con expectativa coincidente es no-op auditado; no insertar una relación ausente. Replay conserva resultado original y la nueva correlación HTTP.
Errores: mismo catálogo, sin borrar historia ni desactivar globalmente perfil/permiso.
Resultado: vínculo inactivo/ausente o replay; no invalida JWT ni otras vías del mismo permiso.

## Fronteras comunes revisadas

[ApiController] y DTO con JsonUnmappedMemberHandling.Disallow rechazan cuerpos incompletos/desconocidos; los validadores propios cubren semántica, Trim y charset. Políticas específicas preceden el caso de uso; RbacFronteraStartupFilter conserva diagnóstico de errores en Production. El resolver verifica usuarioid/uid, empresa/módulo/alias frente a configuración y descarta recovery/ambigüedad. Actor, alias y privilegios no proceden de body/query/headers. No se infieren estas validaciones de DeclaredRequired ni del diagrama.

## Trazabilidad semántica exacta

### UC-506-01

actors: Administrador autenticado con ADM_RBAC_ASIGNAR

preconditions: Ámbito acreditado, autoridad vigente, recursos activos/delegables y expectativa/key/motivo válidos.

mainFlow: Decidir transición bajo unidad autorizada y confirmar relación/evento juntos sin modificar menús ni personas.

alternatives: No-op auditado sin renovar autoría; replay reautorizado sin DML; expectativa/key divergente 409; revocar ausente no inserta.

errors: 400 validación, 401 autenticación, 403 capacidad/delegación, 404 recurso, 409 estado/key, 503 dependencia/commit incierto, 500 inesperado seguro.

results: AppResponses y siete campos con correlación actual, sin invalidar JWT ni retirar vías alternativas.

- `AsignarPermisoAPerfilRbacAsync(perfilCodigo: string, permisoCodigo: string, solicitud: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacCambioPermisoPerfilDto, clave: string?, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>`
- `AsignarPermisoAPerfilRbacAsync(principal: System.Security.Claims.ClaimsPrincipal, perfilCodigo: string, permisoCodigo: string, solicitud: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacCambioPermisoPerfilDto, clave: string?, requestId: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Services.Service.Administracion.Seguridad.Rbac.RbacRespuestaHttp>`
- `EjecutarCambioPermisoPerfilRbacAsync(contexto: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacAdministracionContexto, comando: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacComandoCompartido, requestId: string, decidir: System.Func<MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacEstadoPermisoPerfil, MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacResultadoComando>, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacComandoConfirmado>`
### UC-506-02

actors: Administrador autenticado con ADM_RBAC_REVOCAR

preconditions: Ámbito acreditado, autoridad vigente, recursos activos/delegables y expectativa/key/motivo válidos.

mainFlow: Decidir transición bajo unidad autorizada y confirmar relación/evento juntos sin modificar menús ni personas.

alternatives: No-op auditado sin renovar autoría; replay reautorizado sin DML; expectativa/key divergente 409; revocar ausente no inserta.

errors: 400 validación, 401 autenticación, 403 capacidad/delegación, 404 recurso, 409 estado/key, 503 dependencia/commit incierto, 500 inesperado seguro.

results: AppResponses y siete campos con correlación actual, sin invalidar JWT ni retirar vías alternativas.

- `RevocarPermisoDePerfilRbacAsync(perfilCodigo: string, permisoCodigo: string, solicitud: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacCambioPermisoPerfilDto, clave: string?, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>`
- `RevocarPermisoDePerfilRbacAsync(principal: System.Security.Claims.ClaimsPrincipal, perfilCodigo: string, permisoCodigo: string, solicitud: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacCambioPermisoPerfilDto, clave: string?, requestId: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Services.Service.Administracion.Seguridad.Rbac.RbacRespuestaHttp>`
- `EjecutarCambioPermisoPerfilRbacAsync(contexto: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacAdministracionContexto, comando: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacComandoCompartido, requestId: string, decidir: System.Func<MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacEstadoPermisoPerfil, MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacResultadoComando>, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacComandoConfirmado>`

## Revisión de fronteras HTTP

Administrador autenticado con ADM_RBAC_ASIGNAR. Política de acción y autoridad viva dentro de unidad antes de recurso/replay.

DTO Disallow/required más validación propia UUID/códigos/Trim/latin1/estado. Query/headers de identidad rechazados y guardas transaccionales. StartupFilter normaliza Production sin redefinir autenticación global.

Administrador autenticado con ADM_RBAC_REVOCAR. Política de acción y autoridad viva dentro de unidad antes de recurso/replay.

DTO Disallow/required más validación propia UUID/códigos/Trim/latin1/estado. Query/headers de identidad rechazados y guardas transaccionales. StartupFilter normaliza Production sin redefinir autenticación global.

