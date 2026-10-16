# Funciones principales

| Ruta | Firma | Responsabilidad | Parámetros | Retorno | Errores | Dependencias | Observabilidad | Pruebas |
|---|---|---|---|---|---|---|---|---|
| `DocuArchi.Api/Controllers/GestionDocumental/InstrumentosArchivisticos/InstrumentosArchivisticosController.cs` | `ListSubSeries(int idInstrumento, int idSerie)` | adaptar HTTP | route IDs | `Task<ActionResult<AppResponses<IReadOnlyList<InstrumentoArchivisticoSubSerieDto>>>>` | 400/403/404/500 | query service, current user | log estructurado | contrato de ruta |
| `MiApp.Services/Service/GestorDocumental/InstrumentosArchivisticos/InstrumentoArchivisticoQueryService.cs` | `ListSubSeriesAsync(int idInstrumento, int idSerie, string alias, string requestId)` | validar scope y mapear | IDs, alias, requestId | `Task<AppResponses<IReadOnlyList<InstrumentoArchivisticoSubSerieDto>>>` | catálogo sanitizado | policy, repository | requestId | mapping y errores |
| `MiApp.Repository/Repositorio/GestorDocumental/InstrumentosArchivisticos/InstrumentoArchivisticoRepository.cs` | `GetSeriesAsync` / `ListSubSeriesAsync` | validar relación y leer | IDs, áreas, alias | row nullable/lista | excepción interna estable | `IDapperCrudEngine` | no registra PII | `QueryOptions` |
| `MiApp.Repository/Repositorio/GestorDocumental/Expedientes/ExpedienteWriteRepository.cs` | `GetForEditAsync(int idExpediente, string alias, CancellationToken cancellationToken)` | recuperar responsable único y selección | expediente, alias, cancelación | `Task<ExpedienteEditRecord?>` | error interno estable | `IDapperCrudEngine` | no aplica | única/ausente/ambigua |

ListSubSeriesAsync valida identificadores, resuelve el alcance, verifica que el instrumento sea visible y que la serie le pertenezca dentro de las áreas autorizadas. Solo entonces consulta subseries_documentales y ordena por Nombre_Subserie ascendente, con Id_SubSeries como desempate estable.

El código visible usa Codigo_Arbitrario cuando tiene valor y, en caso contrario, Consecutivo_Subserie. Una subserie es seleccionable solo si Estado_SubSerie = 1 y Estado_Publico_Sub_Serie = 1.

Al editar, `NOMBRE_RESPONSABLE_EXPEDIENTE` e `IDENFICACION_RESPONSABLE_EXPEDIENTE` se exponen como snapshot textual opcional, sin reconstruir identidad relacional.

El inventario exhaustivo dentro del alcance, incluidas interfaces, implementaciones, endpoints y DTOs, está en [10-Inventario-Tecnico.md](10-Inventario-Tecnico.md).
