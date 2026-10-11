# Cambios técnicos

La implementación agrega cuatro controllers, dos servicios, cuatro contratos de repositorio con sus implementaciones y los DTOs del formulario. La extensión existente `AddGestionExpedientes` registra todos los componentes como `Scoped`.

Las consultas acceden a `ra_tipo_expediente`, `tipos_unidad_documental`, `tipo_unidad_conservacion`, `ra_de_fondo_documental`, `ra_de_tipos_ciclos_archivo`, `registro_organigrama`, `areas_depart_radicacion` y `remit_dest_interno`. Los filtros estructurados se entregan a `QueryOptions`; la búsqueda de responsables usa parámetros Dapper y aplica `limit` normalizado entre 1 y 20.

Se reutilizan `IInstrumentoArchivisticoQueryService`, `IInstrumentoArchivisticoScopePolicy`, `ICurrentUserService`, `ExpedienteCapabilitiesDto` y `CicloArchivoDto`. No se agregó registro DI directo en `Program.cs`; allí solo se amplió la clasificación de dominios Swagger para las nuevas rutas.

Para el agregado `create-model`, `IExpedienteCycleContextService` parte exclusivamente de los instrumentos visibles, los agrupa por `idTipoInstrumento` y consulta una vez por tipo `ra_de_tipos_ciclos_archivo`, usando `estado_ciclo_archivo = idTipoInstrumento`. Compone cada resultado con `idInstrumento`, `idTipoInstrumento` y `tipoInstrumento` del instrumento, y con `Id_tipos_ciclo_archivo`/`Nombre_Tipo_ciclo_archivo` de la fila de ciclo. El orden estable es por `idInstrumento` y después por `idCiclo`.
