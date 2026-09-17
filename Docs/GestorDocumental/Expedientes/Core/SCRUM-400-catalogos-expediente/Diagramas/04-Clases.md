# Relaciones reales

Controllers -> IExpedienteCreateModelService / IExpedienteCatalogService.

ExpedienteCreateModelService -> IExpedienteCatalogService + IInstrumentoArchivisticoQueryService + IInstrumentoArchivisticoScopePolicy + ICurrentUserService.

ExpedienteCatalogService -> IExpedienteTypeCatalogRepository + IArchivoCatalogRepository + IOrganizationalStructureCatalogRepository + IResponsableGestionRepository + IInstrumentoArchivisticoScopePolicy.

Implementaciones de repositorio -> IDapperCrudEngine.

Las rutas fuente exactas están inventariadas en `04-Funciones.md`.

Convención: `[CODE]` es un símbolo compilado; `[EXTERNAL]` es infraestructura externa; `[CONCEPT]` es una agrupación documental.

CODE-REF: MiApp.Repository.Repositorio.GestorDocumental.Expedientes.IExpedienteTypeCatalogRepository.ListActiveAsync(System.String) : System.Threading.Tasks.Task<System.Collections.Generic.IReadOnlyList<MiApp.Repository.Repositorio.GestorDocumental.Expedientes.ExpedienteTypeRow>>
CODE-REF: MiApp.Repository.Repositorio.GestorDocumental.Expedientes.IOrganizationalStructureCatalogRepository.ListActiveAreasAsync(System.Int32,System.Collections.Generic.IReadOnlyCollection<System.Int32>?,System.String) : System.Threading.Tasks.Task<System.Collections.Generic.IReadOnlyList<MiApp.Repository.Repositorio.GestorDocumental.Expedientes.OrganizationalAreaRow>>
CODE-REF: MiApp.Repository.Repositorio.GestorDocumental.Expedientes.IResponsableGestionRepository.SearchAsync(System.String,System.Int32,System.String) : System.Threading.Tasks.Task<System.Collections.Generic.IReadOnlyList<MiApp.Repository.Repositorio.GestorDocumental.Expedientes.ResponsableGestionRow>>

[CODE] ExpedienteCreateModelDto
  Capabilities : ExpedienteCapabilitiesDto
  TiposExpediente : IReadOnlyList<TipoExpedienteDto>
  Defaults : ExpedienteCreateDefaultsDto

[CODE] ResponsableGestionDto
  IdResponsable : Int32
  NombreCompleto : String
  Identificacion : String?
  Cargo : String?
  Area : String?
