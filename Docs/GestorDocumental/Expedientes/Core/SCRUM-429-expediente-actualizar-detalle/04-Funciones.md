# Funciones

SCRUM-429 · GET /api/gestion-expedientes/{idExpediente} · Implementación integrada en main con CI verificado; despliegue no certificado. El archivo y Jira siguen el flujo nativo.

| Función / firma | Entradas y validación | Retorno / errores | Dependencias / efectos |
|---|---|---|---|
| Controller.Get(int idExpediente) | ID de ruta int; JWT Authorize; alias defaulalias y TraceIdentifier del contexto | ActionResult<AppResponses<ExpedienteDetalleDto>>; 200/400/404, middleware401 | IExpedienteService; sin SQL |
| ExpedienteService.GetByIdAsync(int id,string alias,string requestId) | ID>0; alias autenticado; correlación existente o GUID si vacía | AppResponses: OK/ID_INVALID/NOT_FOUND/READ_FAILED; Metadata solo fallo técnico | IExpedienteRepository, currentUser y logger |
| ExpedienteRepository.GetByIdAsync(int idExpediente,string defaultAlias) | Filtro exacto ID y alias recibido | Task<ExpedienteDetalleDto?>; null sin fila, excepción con causa/contexto en fallo | IDapperCrudEngine, utilidades puras; solo SELECT |
| ExpedienteOrganizationReadSupport.Query(int areaId,string alias) | Área positiva validada por caller | QueryOptions DISTINCT/positivos/Limit2 | No ejecuta SQL por sí misma |
| ExpedienteOrganizationReadSupport.Resolve(IEnumerable<ExpedienteOrganizationReadRow> rows) | Filtra no positivos y deduplica | int? único; null ninguno/ambiguo | Pura; no First arbitrario |
| ExpedienteRowVersionTokenCodec.Encode(DateTime value) | Fecha persistida sin nueva conversión temporal | string de 11 caracteres base64url | Pura; precisión ticks |
| ExpedienteRowVersionTokenCodec.TryDecode(string? token,out DateTime value) | Largo, alfabeto, bytes y rango ticks | bool; inválido false; DateTimeKind.Unspecified | Pura; fachada Services mantiene firma |
| ExpedienteDetailReadException.FromResult<T>(string operation,QueryResult<T> result) | Success=false de proveedor | Excepción interna con Cause o detalle interno disponible | No respuesta pública |
| ExpedienteDetailDiagnostic.From(Exception exception) | Recorre causa/contexto; clasificación numérica conocida | Stage/Operation/TechnicalCode/TechnicalDetail controlados | No copia ex.Message ni SQL/rutas |
| ExpedienteDetailDiagnostic.ToMetadata() | Contexto ya proyectado | Dictionary<string,object?> de cuatro claves | Aditivo al envelope existente |
| ExpedienteWriteRepository.GetForEditAsync(int idExpediente, string alias, CancellationToken cancellationToken) | Lectura existente para editar; conserva validaciones | Task<ExpedienteEditRecord?> y organigrama bajo regla compartida; cancelación y errores públicos existentes | No cambia UpdateAsync |

Los archivos se identifican por capa en [03](03-Cambios-Tecnicos.md). El GET no inicia transacciones, actualiza auditoría ni genera XML. El servicio no añade una política por área: conserva la autorización existente; ver riesgos.
