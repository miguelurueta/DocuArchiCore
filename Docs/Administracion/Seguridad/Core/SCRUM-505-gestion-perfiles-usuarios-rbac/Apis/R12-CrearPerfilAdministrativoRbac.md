# R12 — Crear un perfil con código único, vacío e inactivo, con auditoría atómica.

`POST /api/administracion/seguridad/rbac/perfiles`

Capacidad: `ADM_RBAC_PERFIL_CREAR`. Actor y ámbito se acreditan en servidor.

```http
Idempotency-Key: 40a87478-e0c2-4a8f-a0ed-e75f0de686bd
Content-Type: application/json
```
Exige EstadoEsperado=ausente, Codigo/Nombre/Descripcion explícitos y motivo. Codigo canónico mayúsculo e inmutable; duplicado o equivalente por collation produce 409. No concede permisos ni crea membresías. HTTP 201 también en replay.

Contrato de entrada: `RbacCrearPerfilDto`; claves/motivos no se registran ni se publican. Resultado: seis campos CambioAplicado, EstadoAnterior, EstadoActual, Reproducido, UsuariosAfectados y RequiereNuevoLogin. Estado HTTP 201 conservado en replay. Expectativa obsoleta o misma clave con intención diferente devuelve 409; no se transforma en no-op.

400 intención/filtros inválidos; 401 no autenticado; 403 capacidad/delegación prohibida; 404 recurso ausente después de autorizar; 409 expectativa/huella/clave en conflicto; 503 dependencia o confirmación incierta; 500 causa no clasificada controlada.

- [Caso de uso](../Diagramas/CrearPerfilAdministrativoRbac/01-Casos-De-Uso.md)
- [Secuencia](../Diagramas/CrearPerfilAdministrativoRbac/02-Secuencia.md)
- [Estados](../Diagramas/CrearPerfilAdministrativoRbac/03-Estados.md)
- [Clases](../Diagramas/CrearPerfilAdministrativoRbac/04-Clases.md)

Caso `UC-03`; origen RQ-09 y D-01..D-08.

`CrearPerfilAdministrativoRbacAsync(solicitud: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacCrearPerfilDto, clave: string?, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>`
`CrearPerfilAdministrativoRbacAsync(principal: System.Security.Claims.ClaimsPrincipal, solicitud: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacCrearPerfilDto, clave: string?, requestId: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Services.Service.Administracion.Seguridad.Rbac.RbacRespuestaHttp>`
`EjecutarGestionPerfilOAsignacionRbacAsync(contexto: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacAdministracionContexto, comando: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacComandoCompartido, requestId: string, revisar: System.Func<MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacEstadoGestion, MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacImpactoGestion>, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacComandoConfirmado>`

Validacion 400 de Idempotency-Key y Motivo: [causas, mensajes y limites](../11-Precision-Validaciones-Comandos.md); HTTP/Code/DTO y contexto se conservan.
