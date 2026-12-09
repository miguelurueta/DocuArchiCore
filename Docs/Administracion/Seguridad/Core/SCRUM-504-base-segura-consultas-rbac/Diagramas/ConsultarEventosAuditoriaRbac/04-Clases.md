# R16 — Clases, interfaces y DTO

Accion: `ConsultarEventosAuditoriaRbacAsync`. Resultado publico: `RbacEventoDto[]`. Objetivo: Consultar trazabilidad de cambios RBAC nuevos e históricos con procedencia, actor, destinatario y correlación.

Las flechas representan unicamente dependencias constructoras o implementaciones comprobadas. Los DTO muestran atributos reales; sus campos anidados expresan estructura de datos y no una inyeccion por constructor. Los tipos de infraestructura/framework reutilizados quedan en el inventario completo.

```mermaid
classDiagram
  class code_RbacAdministracionConsultasController["RbacAdministracionConsultasController [code]"]
  class code_IRbacAdministracionConsultasService["IRbacAdministracionConsultasService [code]"]
  class code_RbacAdministracionConsultasService["RbacAdministracionConsultasService [code]"]
  class code_IRbacAdministracionContextoResolver["IRbacAdministracionContextoResolver [code]"]
  class code_RbacAdministracionContextoResolver["RbacAdministracionContextoResolver [code]"]
  class code_IRbacAdministracionConsultasRepository["IRbacAdministracionConsultasRepository [code]"]
  class code_RbacAdministracionConsultasRepository["RbacAdministracionConsultasRepository [code]"]
  class code_IRbacUnidadTrabajo["IRbacUnidadTrabajo [code]"]
  class code_RbacUnidadTrabajo["RbacUnidadTrabajo [code]"]
  class code_IRbacErrorResponseFactory["IRbacErrorResponseFactory [code]"]
  class code_RbacErrorResponseFactory["RbacErrorResponseFactory [code]"]
  class code_RbacConsultaFiltroDto["RbacConsultaFiltroDto [code]"]
  class code_RbacEventoDto["RbacEventoDto [code]"]
  class code_RbacAdministracionContexto["RbacAdministracionContexto [code]"]
  class code_RbacConsultaCriterios["RbacConsultaCriterios [code]"]
  class code_RbacConsultaPagina["RbacConsultaPagina [code]"]
  class code_RbacConsultaFila["RbacConsultaFila [code]"]
  class code_RbacSesionRepositorio["RbacSesionRepositorio [code]"]
  code_RbacAdministracionConsultasController --> code_IRbacAdministracionConsultasService
  code_RbacAdministracionConsultasService ..|> code_IRbacAdministracionConsultasService
  code_RbacAdministracionConsultasService --> code_IRbacAdministracionContextoResolver
  code_RbacAdministracionConsultasService --> code_IRbacAdministracionConsultasRepository
  code_RbacAdministracionConsultasService --> code_IRbacErrorResponseFactory
  code_RbacAdministracionContextoResolver ..|> code_IRbacAdministracionContextoResolver
  code_RbacAdministracionConsultasRepository ..|> code_IRbacAdministracionConsultasRepository
  code_RbacAdministracionConsultasRepository --> code_IRbacUnidadTrabajo
  code_RbacUnidadTrabajo ..|> code_IRbacUnidadTrabajo
  code_RbacErrorResponseFactory ..|> code_IRbacErrorResponseFactory


  class code_RbacConsultaFiltroDto {
    +bool? Activo
    +uint? ActorId
    +string? Buscar
    +DateTime? DesdeUtc
    +uint? DestinatarioId
    +string? EstadoAsignacion
    +string? Familia
    +DateTime? HastaUtc
    +string? Modulo
    +string? Origen
    +int Page
    +int PageSize
    +string? PerfilCodigo
    +bool? RelacionActiva
  }

  class code_RbacEventoDto {
    +uint ActorId
    +bool CambioAplicado
    +string ClaveEvento
    +string CorrelacionEvento
    +uint? DestinatarioId
    +string EstadoActual
    +string EstadoAnterior
    +string Familia
    +DateTime FechaUtc
    +ulong Id
    +string IdExacto
    +string Operacion
    +string Origen
    +string PerfilCodigo
    +string? PermisoCodigo
  }

  class code_RbacAdministracionContexto {
    +uint ActorId
    +string Alias
    +int EmpresaId
    +int ModuloId
  }

  class code_RbacConsultaCriterios {
    +bool? Activo
    +uint? ActorId
    +string? Buscar
    +DateTime? DesdeUtc
    +uint? DestinatarioId
    +string? EstadoAsignacion
    +string? Familia
    +DateTime? HastaUtc
    +string? Modulo
    +string? Origen
    +int Page
    +int PageSize
    +string? PerfilCodigo
    +bool? RelacionActiva
    +MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaTipo Tipo
    +uint UsuarioId
  }

  class code_RbacConsultaPagina {
    +MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaFila[] Filas
    +int Total
  }

  class code_RbacConsultaFila {
    +bool Activo
    +uint ActorId
    +DateTime? ActualizadoEn
    +uint? ActualizadoPor
    +DateTime? AsignacionContextualEn
    +DateTime AsignadoEn
    +uint? AsignadoPor
    +bool CambioAplicado
    +string Codigo
    +string CorrelacionEvento
    +DateTime CreadoEn
    +uint? CreadoPor
    +string? Descripcion
    +uint? DestinatarioId
    +string EstadoActual
    +string EstadoAnterior
    +string EstadoAsignacion
    +ulong EventoId
    +string Familia
    +DateTime FechaUtc
    +uint Id
    +string Login
    +string Modulo
    +string Nombre
    +string Operacion
    +string Origen
    +long OtrosPerfilesActivos
    +bool PerfilActivo
    +string PerfilCodigo
    +Collections.Generic.IReadOnlyList~string~ PerfilesOrigen
    +Collections.Generic.IReadOnlyList~MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacPerfilOrigenModelo~ PerfilesOrigenDetalle
    +string? PermisoCodigo
    +long PermisosActivos
    +long PermisosVinculados
    +bool RelacionActiva
    +bool? RelacionContextualActiva
    +DateTime? RevocadoEn
    +uint? RevocadoPor
    +bool UsuarioActivo
    +uint UsuarioId
    +long UsuariosActivos
    +long UsuariosVinculados
  }

  class code_RbacSesionRepositorio {
    +MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacAdministracionContexto Contexto
  }

```

`RbacConsultaFiltroDto` es compartido: solo los campos aplicables a R16 se aceptan (ver ficha). `RbacConsultaFila/Pagina` son internos; Service proyecta `RbacEventoDto[]` y no los expone directamente. No se crean clases Controller/Service distintas para cada endpoint: el diagrama identifica el recorrido compartido usado por esta accion y su DTO propio.


[Ficha de R16](../../Apis/R16-Consultar-Auditoria.md). [Resumen de objetivos](../../03-Resumen-Funcional-Apis-Y-Funciones.md).

<details>
<summary>Firmas actuales de los miembros representados</summary>

```text
DocuArchi.Api.Controllers.Administracion.Seguridad.Rbac.RbacAdministracionConsultasController :: ConsultarEventosAuditoriaRbacAsync(filtro: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacConsultaFiltroDto, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>
MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacConsultaFiltroDto :: Activo: bool?
MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacConsultaFiltroDto :: ActorId: uint?
MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacConsultaFiltroDto :: Buscar: string?
MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacConsultaFiltroDto :: DesdeUtc: System.DateTime?
MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacConsultaFiltroDto :: DestinatarioId: uint?
MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacConsultaFiltroDto :: Familia: string?
MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacConsultaFiltroDto :: HastaUtc: System.DateTime?
MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacConsultaFiltroDto :: Modulo: string?
MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacConsultaFiltroDto :: Origen: string?
MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacConsultaFiltroDto :: Page: int
MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacConsultaFiltroDto :: PageSize: int
MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacConsultaFiltroDto :: PerfilCodigo: string?
MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacConsultaFiltroDto :: RelacionActiva: bool?
MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacEventoDto :: ActorId: uint
MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacEventoDto :: CambioAplicado: bool
MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacEventoDto :: CorrelacionEvento: string
MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacEventoDto :: DestinatarioId: uint?
MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacEventoDto :: EstadoActual: string
MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacEventoDto :: EstadoAnterior: string
MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacEventoDto :: Familia: string
MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacEventoDto :: FechaUtc: System.DateTime
MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacEventoDto :: Id: ulong
MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacEventoDto :: Operacion: string
MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacEventoDto :: Origen: string
MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacEventoDto :: PerfilCodigo: string
MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacEventoDto :: PermisoCodigo: string?
MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacConsultaFiltroDto :: EstadoAsignacion: string?
MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacEventoDto :: ClaveEvento: string
MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacEventoDto :: IdExacto: string
MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacAdministracionContexto :: ActorId: uint
MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacAdministracionContexto :: Alias: string
MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacAdministracionContexto :: EmpresaId: int
MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacAdministracionContexto :: ModuloId: int
MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaCriterios :: Activo: bool?
MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaCriterios :: ActorId: uint?
MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaCriterios :: Buscar: string?
MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaCriterios :: DesdeUtc: System.DateTime?
MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaCriterios :: DestinatarioId: uint?
MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaCriterios :: EstadoAsignacion: string?
MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaCriterios :: Familia: string?
MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaCriterios :: HastaUtc: System.DateTime?
MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaCriterios :: Modulo: string?
MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaCriterios :: Origen: string?
MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaCriterios :: Page: int
MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaCriterios :: PageSize: int
MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaCriterios :: PerfilCodigo: string?
MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaCriterios :: RelacionActiva: bool?
MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaCriterios :: Tipo: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaTipo
MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaCriterios :: UsuarioId: uint
MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaPagina :: Filas: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaFila[]
MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaPagina :: Total: int
MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaFila :: Activo: bool
MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaFila :: ActorId: uint
MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaFila :: ActualizadoEn: System.DateTime?
MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaFila :: ActualizadoPor: uint?
MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaFila :: AsignacionContextualEn: System.DateTime?
MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaFila :: AsignadoEn: System.DateTime
MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaFila :: AsignadoPor: uint?
MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaFila :: CambioAplicado: bool
MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaFila :: Codigo: string
MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaFila :: CorrelacionEvento: string
MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaFila :: CreadoEn: System.DateTime
MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaFila :: CreadoPor: uint?
MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaFila :: Descripcion: string?
MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaFila :: DestinatarioId: uint?
MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaFila :: EstadoActual: string
MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaFila :: EstadoAnterior: string
MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaFila :: EstadoAsignacion: string
MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaFila :: EventoId: ulong
MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaFila :: Familia: string
MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaFila :: FechaUtc: System.DateTime
MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaFila :: Id: uint
MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaFila :: Login: string
MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaFila :: Modulo: string
MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaFila :: Nombre: string
MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaFila :: Operacion: string
MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaFila :: Origen: string
MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaFila :: OtrosPerfilesActivos: long
MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaFila :: PerfilActivo: bool
MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaFila :: PerfilCodigo: string
MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaFila :: PerfilesOrigen: System.Collections.Generic.IReadOnlyList<string>
MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaFila :: PerfilesOrigenDetalle: System.Collections.Generic.IReadOnlyList<MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacPerfilOrigenModelo>
MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaFila :: PermisoCodigo: string?
MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaFila :: PermisosActivos: long
MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaFila :: PermisosVinculados: long
MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaFila :: RelacionActiva: bool
MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaFila :: RelacionContextualActiva: bool?
MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaFila :: RevocadoEn: System.DateTime?
MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaFila :: RevocadoPor: uint?
MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaFila :: UsuarioActivo: bool
MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaFila :: UsuarioId: uint
MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaFila :: UsuariosActivos: long
MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaFila :: UsuariosVinculados: long
MiApp.Repository.Repositorio.Administracion.Seguridad.Rbac.RbacSesionRepositorio :: Contexto: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacAdministracionContexto
```

</details>
