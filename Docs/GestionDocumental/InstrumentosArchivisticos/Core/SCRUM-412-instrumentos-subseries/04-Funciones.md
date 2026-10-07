# Funciones

| Ruta | Firma | Responsabilidad | Parametros | Retorno | Errores | Dependencias | Observabilidad | Pruebas |
|---|---|---|---|---|---|---|---|---|
| Controller/InstrumentosArchivisticosController.cs | ListSubSeries(int,int) | adaptar HTTP | idInstrumento, idSerie | ActionResult AppResponses | 400/403/404/500 | query service, current user | log estructurado | contrato de ruta |
| Service/InstrumentoArchivisticoQueryService.cs | ListSubSeriesAsync(int,int,string,string) | validar scope y mapear | IDs, alias, requestId | lista DTO | catálogo sanitizado | policy, repository | requestId | mapping y errores |
| Repository/InstrumentoArchivisticoRepository.cs | GetSeriesAsync / ListSubSeriesAsync | validar relación y leer | IDs, áreas, alias | row/lista | excepción interna estable | IDapperCrudEngine | no registra PII | QueryOptions |
| Repository/ExpedienteWriteRepository.cs | GetForEditAsync(int,string,CancellationToken) | recuperar responsable único | expediente, alias | edit record | error interno estable | IDapperCrudEngine | no aplica | única/ausente/ambigua |

ListSubSeriesAsync valida identificadores, resuelve el alcance, verifica que el instrumento sea visible y que la serie le pertenezca dentro de las áreas autorizadas. Solo entonces consulta subseries_documentales.

El código visible usa Codigo_Arbitrario cuando tiene valor y, en caso contrario, Consecutivo_Subserie. Una subserie es seleccionable solo si Estado_SubSerie = 1 y Estado_Publico_Sub_Serie = 1.

Al editar, IDENFICACION_RESPONSABLE_EXPEDIENTE se contrasta con responsables activos. Cero o más de una coincidencia dejan idResponsable = null.
