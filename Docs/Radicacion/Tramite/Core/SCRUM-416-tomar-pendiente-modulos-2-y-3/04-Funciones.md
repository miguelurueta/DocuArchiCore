# Funciones modificadas

| Función | Entrada / resultado | Validación o fallo |
|---|---|---|
| Repository.SolicitaRegistro | EstadoID + alias → row con UtilTipoModuloEnvio. | Ausencia real NOT_FOUND; fallo de engine conserva Cause y operación read-pending-record. |
| Repository.SolicitaActivoExistente | Plantilla/usuario/estadoID → activo o null. | Null exitoso permite continuar; fallo SQL no se interpreta como ausencia. |
| Repository.TomaPendiente | IDs + long? tarea + alias → filas afectadas. | null omite columna y reglas, positivo enlaza;0/negativo explícito rechaza; cuatro filtros intactos. |
| Service.TomaPendiente | Identidad/aliases/request compatible/requestId → AppResponses. | Permisos/estado/activo previos, módulo canónico, cardinalidad exacta, logs correlacionados. |
| Provisioner.ObtieneOTomaTareaWorkflow | Row y usuario servidor → ID positivo. | Ignora hint; usuario/grupo/actividad/ruta/gabinete/registro con contexto diagnóstico. |
| RegistrarTareaWorkflowAsync | Configuración servidor → ID de tarea. | Fases Q00/Q01/Q02/Q03/Q04/commit; causas primaria/secundarias y commit confirmado separados en modo diagnóstico. |
| Sobrecargas de lectura DA/WF | Parámetros previos + DatabaseOperationDiagnostics requerido explícito. | Capturan Cause antes de AppResponse/AppResponses; firmas anteriores permanecen. |
| TomarRadicadoPendienteErrors.Failure | Código conocido/requestId/contexto interno → envelope seguro. | Catálogo permitido, no reenvía Message/UserMessage/Field arbitrarios; SafeProjection reconstruye metadata delegada. |
| Controller.TomarPendiente | Ruta existente + body nullable →200/400/403/500. | Claims/catch con descripción segura; no cambia acciones vecinas. |
| DapperCrudEngine.UpdateDynamicWithValidationAsync | Firma y SQL originales. | Única línea nueva: result.Cause=ex en catch; el consumidor proyecta la causa. |
