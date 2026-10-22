# Cambios por capa

SCRUM-429 · GET /api/gestion-expedientes/{idExpediente} · Implementación integrada en main con CI verificado; despliegue no certificado. El archivo y Jira siguen el flujo nativo.

| Repositorio / archivo | Cambio efectivo | Dependencias y límites |
|---|---|---|
| Repository: ExpedienteRepository.cs | Columns, fila interna y mapping completo; captura etapa antes de consulta/relación/mapping | ID y alias originales; sin modificar Search/Autocomplete |
| Repository: ExpedienteOrganizationReadSupport.cs | QueryOptions DISTINCT positivos antes de LIMIT 2; Resolve solo acepta un ID distinto | Puro, sin DI ni Services |
| Repository: ExpedienteWriteRepository.cs | GetForEditAsync reutiliza la regla de organigrama | UpdateAsync y políticas intactos |
| Repository: ExpedienteRowVersionTokenCodec.cs | Algoritmo único trasladado: ticks Int64 big endian, base64url sin padding | No depende de Services |
| Repository: ExpedienteDetailReadException.cs | Conserva Cause o ErrorMessage interno de QueryResult y contexto | Nunca se serializa ni se entrega al logger |
| Services: ExpedienteRowVersionCodec.cs | Fachada pública delega Encode/TryDecode | Firmas y tokens existentes |
| Services: ExpedienteDetailDiagnostic.cs | Vocabulario controlado, clasificación numérica de proveedor reutilizada | Sin mensajes crudos, máximo 300 caracteres |
| Services: ExpedienteService.cs | Solo GetByIdAsync: Metadata aditiva y evento correlacionado | Mensaje, codes y otros métodos preservados |
| API: DetalleExpedientesController.cs | EndpointDescription y respuestas 400/404/401 | Resolución HTTP existente intacta |

Se mantiene la deuda arquitectónica previa de salida DTO desde Repository; no se introduce una capa global ni se migra otro endpoint. [Contrato final](05-Contratos-Api.md).
