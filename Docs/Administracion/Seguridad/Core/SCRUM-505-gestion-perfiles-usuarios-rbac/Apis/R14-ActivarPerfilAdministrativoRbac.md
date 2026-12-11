# R14 — Activar un perfil revisando el contenido y las relaciones que recuperarían efecto.

`POST /api/administracion/seguridad/rbac/perfiles/{perfilCodigo}/activar`

Capacidad: `ADM_RBAC_PERFIL_ESTADO`. Actor y ámbito se acreditan en servidor.

```http
Idempotency-Key: 40a87478-e0c2-4a8f-a0ed-e75f0de686bd
Content-Type: application/json
```
Perfil reservado o propio del actor prohibido. Revisa todos los permisos enlazados activos contra delegabilidad, incluso enlaces que no están en una página. Conserva las relaciones; actor y UTC actualizan auditoría del perfil solo ante cambio.

Contrato de entrada: `RbacCambioEstadoDto`; claves/motivos no se registran ni se publican. Resultado: seis campos CambioAplicado, EstadoAnterior, EstadoActual, Reproducido, UsuariosAfectados y RequiereNuevoLogin. Estado HTTP 200 conservado en replay. Expectativa obsoleta o misma clave con intención diferente devuelve 409; no se transforma en no-op.

400 intención/filtros inválidos; 401 no autenticado; 403 capacidad/delegación prohibida; 404 recurso ausente después de autorizar; 409 expectativa/huella/clave en conflicto; 503 dependencia o confirmación incierta; 500 causa no clasificada controlada.

- [Caso de uso](../Diagramas/ActivarPerfilAdministrativoRbac/01-Casos-De-Uso.md)
- [Secuencia](../Diagramas/ActivarPerfilAdministrativoRbac/02-Secuencia.md)
- [Estados](../Diagramas/ActivarPerfilAdministrativoRbac/03-Estados.md)
- [Clases](../Diagramas/ActivarPerfilAdministrativoRbac/04-Clases.md)

Caso `UC-05`; origen RQ-11 y D-01..D-08.

`ActivarPerfilAdministrativoRbacAsync(perfilCodigo: string, solicitud: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacCambioEstadoDto, clave: string?, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>`
`ActivarPerfilAdministrativoRbacAsync(principal: System.Security.Claims.ClaimsPrincipal, perfilCodigo: string, solicitud: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacCambioEstadoDto, clave: string?, requestId: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Services.Service.Administracion.Seguridad.Rbac.RbacRespuestaHttp>`
`EjecutarGestionPerfilOAsignacionRbacAsync(contexto: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacAdministracionContexto, comando: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacComandoCompartido, requestId: string, revisar: System.Func<MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacEstadoGestion, MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacImpactoGestion>, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacComandoConfirmado>`

Validacion 400 de Idempotency-Key y Motivo: [causas, mensajes y limites](../11-Precision-Validaciones-Comandos.md); HTTP/Code/DTO y contexto se conservan.
