# Vista general SCRUM-505

Resumen basado en el recorrido de R08; las ocho rutas tienen sus cuatro vistas propias en carpetas por nombre de API.

# R08 — Clases e interfaces

```mermaid
classDiagram
  class code_RbacGestionPerfilesController["RbacGestionPerfilesController [code]"]
  class code_IRbacGestionPerfilesService["IRbacGestionPerfilesService [code]"]
  class code_RbacGestionPerfilesService["RbacGestionPerfilesService [code]"]
  class code_IRbacGestionPerfilesRepository["IRbacGestionPerfilesRepository [code]"]
  class code_RbacGestionPerfilesRepository["RbacGestionPerfilesRepository [code]"]
  class code_IRbacRegistroComandoRepository["IRbacRegistroComandoRepository [code]"]
  class code_RbacRegistroComandoRepository["RbacRegistroComandoRepository [code]"]
  class code_IRbacUnidadTrabajo["IRbacUnidadTrabajo [code]"]
  class code_RbacUnidadTrabajo["RbacUnidadTrabajo [code]"]
  class code_IRbacImpactoGestionService["IRbacImpactoGestionService [code]"]
  class code_RbacImpactoGestionService["RbacImpactoGestionService [code]"]
  class code_RbacSesionRepositorio["RbacSesionRepositorio [code]"]
  class code_IRbacDelegacionGuardas["IRbacDelegacionGuardas [code]"]
  class code_RbacDelegacionGuardas["RbacDelegacionGuardas [code]"]
  class code_RbacAdministracionConsultasController["RbacAdministracionConsultasController [code]"]
  class code_RbacAdministracionConsultasService["RbacAdministracionConsultasService [code]"]
  class code_RbacAdministracionConsultasRepository["RbacAdministracionConsultasRepository [code]"]
  class code_RbacAdministracionContextoResolver["RbacAdministracionContextoResolver [code]"]
  class code_RbacErrorResponseFactory["RbacErrorResponseFactory [code]"]
  class code_RbacComandoCompartido["RbacComandoCompartido [code]"]
  class code_RbacResultadoGestionDto["RbacResultadoGestionDto [code]"]
  class code_RbacImpactoGestionDto["RbacImpactoGestionDto [code]"]
  class code_RbacCambioEstadoDto["RbacCambioEstadoDto [code]"]
  code_RbacGestionPerfilesController --> code_IRbacGestionPerfilesService
  code_RbacGestionPerfilesService ..|> code_IRbacGestionPerfilesService
  code_RbacGestionPerfilesService --> code_IRbacGestionPerfilesRepository
  code_RbacGestionPerfilesService --> code_IRbacImpactoGestionService
  code_RbacGestionPerfilesRepository ..|> code_IRbacGestionPerfilesRepository
  code_RbacGestionPerfilesRepository --> code_IRbacRegistroComandoRepository
  code_RbacGestionPerfilesRepository --> code_IRbacUnidadTrabajo
  code_RbacRegistroComandoRepository ..|> code_IRbacRegistroComandoRepository
  code_RbacRegistroComandoRepository --> code_IRbacUnidadTrabajo
  code_RbacUnidadTrabajo ..|> code_IRbacUnidadTrabajo
  code_RbacImpactoGestionService ..|> code_IRbacImpactoGestionService
  code_RbacImpactoGestionService --> code_IRbacDelegacionGuardas
  code_RbacDelegacionGuardas ..|> code_IRbacDelegacionGuardas
  code_RbacAdministracionConsultasService --> code_IRbacGestionPerfilesService
  code_RbacAdministracionConsultasRepository --> code_IRbacUnidadTrabajo
  code_RbacErrorResponseFactory --> code_RbacErrorResponseFactory
  class code_RbacCambioEstadoDto {
    +string EstadoEsperado
    +string HuellaImpactoEsperada
    +string Motivo
  }
```

Las flechas representan únicamente implementaciones y dependencias de constructor acreditadas por Roslyn. Los DTO son datos del contrato; no se dibujan como dependencias de inyección inexistentes. El filtro compartido incluye campos de otras rutas, cuya aplicabilidad se valida en el servicio.

Persona y perfil activos; autoconcesión y perfil reservado prohibidos. Revisar todo contenido delegable. Reactivar limpia revocado_por/en y registra asignado_por/en del actor/UTC actuales; un no-op no reescribe la fila.

`EstadoEsperado: string`
`HuellaImpactoEsperada: string`
`Motivo: string`
`AsignarPerfilAUsuarioGestionRbacAsync(perfilCodigo: string, usuarioId: uint, solicitud: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacCambioEstadoDto, clave: string?, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>`
