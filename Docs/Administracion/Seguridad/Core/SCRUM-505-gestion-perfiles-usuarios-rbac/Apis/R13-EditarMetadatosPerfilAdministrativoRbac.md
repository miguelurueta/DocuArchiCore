# R13 — Editar únicamente nombre y descripción con comprobación del estado y de los valores anteriores.

`PATCH /api/administracion/seguridad/rbac/perfiles/{perfilCodigo}`

Capacidad: `ADM_RBAC_PERFIL_EDITAR`. Actor y ámbito se acreditan en servidor.

```http
Idempotency-Key: 40a87478-e0c2-4a8f-a0ed-e75f0de686bd
Content-Type: application/json
```
NombreEsperado y DescripcionEsperada son explícitos; null difiere de vacío. No edita código, estado, miembros ni permisos. Perfil reservado o propio del actor, 403. Igualdad de valores y expectativas permite no-op.

Contrato de entrada: `RbacEditarPerfilDto`; claves/motivos no se registran ni se publican. Resultado: seis campos CambioAplicado, EstadoAnterior, EstadoActual, Reproducido, UsuariosAfectados y RequiereNuevoLogin. Estado HTTP 200 conservado en replay. Expectativa obsoleta o misma clave con intención diferente devuelve 409; no se transforma en no-op.

400 intención/filtros inválidos; 401 no autenticado; 403 capacidad/delegación prohibida; 404 recurso ausente después de autorizar; 409 expectativa/huella/clave en conflicto; 503 dependencia o confirmación incierta; 500 causa no clasificada controlada.

- [Caso de uso](../Diagramas/EditarMetadatosPerfilAdministrativoRbac/01-Casos-De-Uso.md)
- [Secuencia](../Diagramas/EditarMetadatosPerfilAdministrativoRbac/02-Secuencia.md)
- [Estados](../Diagramas/EditarMetadatosPerfilAdministrativoRbac/03-Estados.md)
- [Clases](../Diagramas/EditarMetadatosPerfilAdministrativoRbac/04-Clases.md)

Caso `UC-04`; origen RQ-10 y D-01..D-08.

`EditarMetadatosPerfilAdministrativoRbacAsync(perfilCodigo: string, solicitud: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacEditarPerfilDto, clave: string?, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>`
`EditarMetadatosPerfilAdministrativoRbacAsync(principal: System.Security.Claims.ClaimsPrincipal, perfilCodigo: string, solicitud: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacEditarPerfilDto, clave: string?, requestId: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Services.Service.Administracion.Seguridad.Rbac.RbacRespuestaHttp>`
`EjecutarGestionPerfilOAsignacionRbacAsync(contexto: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacAdministracionContexto, comando: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacComandoCompartido, requestId: string, revisar: System.Func<MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacEstadoGestion, MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacImpactoGestion>, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacComandoConfirmado>`

Validacion 400 de Idempotency-Key y Motivo: [causas, mensajes y limites](../11-Precision-Validaciones-Comandos.md); HTTP/Code/DTO y contexto se conservan.
