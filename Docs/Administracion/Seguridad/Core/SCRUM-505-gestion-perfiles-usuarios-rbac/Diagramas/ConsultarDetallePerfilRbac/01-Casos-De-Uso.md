# R02 — Caso de uso

Conservar el detalle existente y añadir revisión opcional del impacto en la misma lectura autorizada.

```mermaid
flowchart LR
  external_operador["Operador de Gestion [external]"]
  concept_intencion(["Conservar el detalle existente y añadir revisión opcional del impacto en la misma lectura autorizada. [concept]"])
  code_RbacAdministracionConsultasController["RbacAdministracionConsultasController [code]"]
  code_RbacAdministracionConsultasService["RbacAdministracionConsultasService [code]"]
  concept_resultado(["Resultado compatible o error controlado [concept]"])
  external_operador --> concept_intencion
  concept_intencion --> code_RbacAdministracionConsultasController
  code_RbacAdministracionConsultasController --> code_RbacAdministracionConsultasService
  code_RbacAdministracionConsultasService --> concept_resultado
```

OperacionImpacto=asignar|revocar|activar|desactivar; UsuarioImpactoId positivo solo para asignar/revocar. Sin esos parámetros mantiene la consulta previa. meta.Metadata.Impacto añade Operacion, EstadoAnterior, EstadoActual previsto, HuellaImpacto, UsuariosAfectados y RequiereNuevoLogin. Detalle/conteos/impacto proceden del mismo snapshot y se acreditan ambas capacidades antes de consultar recursos.

`ConsultarDetallePerfilRbacAsync(perfilCodigo: string, filtro: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacConsultaFiltroDto, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>`
`ConsultarProyeccionAdministrativaRbacAsync(principal: System.Security.Claims.ClaimsPrincipal, tipo: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaTipo, filtro: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacConsultaFiltroDto, perfilCodigo: string?, usuarioId: uint, requestId: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Services.Service.Administracion.Seguridad.Rbac.RbacRespuestaHttp>`
`ConsultarRevisionImpactoGestionRbacAsync(contexto: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacAdministracionContexto, comando: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacComandoCompartido, capacidad: string, revisar: System.Func<MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacEstadoGestion, MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacImpactoGestion>, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacRevisionGestion>`
