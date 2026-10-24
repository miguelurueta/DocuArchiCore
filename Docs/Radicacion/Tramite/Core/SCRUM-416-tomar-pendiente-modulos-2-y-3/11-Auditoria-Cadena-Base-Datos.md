# Auditoría de errores de base de datos — SCRUM-416

Estado: hallazgos estáticos de baseline, con resolución local documentada al final. Se limita al recorrido de tomar pendiente y su recuperación Workflow. La descripción pública debe ser segura; conservar causa interna no implica publicar SQL, ex.Message, rutas, credenciales ni datos personales.

| Frontera | Método | Hallazgo confirmado |
|---|---|---|
| DA usuario | `MiApp.Repository/Repositorio/GestorDocumental/usuario/RemitDestInternoR.cs::SolicitaEstructuraIdUsuarioGestion` | Confunde consulta fallida con ausencia de usuario y pierde Cause. |
| DA plantilla | `MiApp.Repository/Repositorio/Radicador/PlantillaRadicado/SystemPlantillaRadicadoR.cs::SolicitaEstructuraPlantillaRadicacionDefault` | Presenta fallos técnicos como NotFound y pierde Cause. |
| WF usuario | `MiApp.Repository/Repositorio/Workflow/usuario/UsuarioWorkflowR.cs::SolicitaEstructuraIdUsuarioWorkflowId` | AppResponse, no QueryResult público: descarta Cause y mezcla fallo/ausencia. |
| WF grupo | `MiApp.Repository/Repositorio/Workflow/Grupo/GruposWorkflowR.cs::SolicitaIdActividadRelacionadaGrupo` | AppResponse descarta Cause; catch usa mensaje de intervalo de alarma ajeno a esta operación. |
| WF actividad | `MiApp.Repository/Repositorio/Workflow/Flujo/SolicitaDatosActividadInicioFlujoRepository.cs::SolicitaDatosActividadInicioFlujo` | Descarta Cause y expone textos crudos; vacío exitoso es distinto de fallo SQL. |
| WF ruta | `MiApp.Repository/Repositorio/Workflow/RutaTrabajo/SolicitaEstructuraRutaWorkflowRepository.cs::SolicitaEstructuraRutaWorkflow` | Pierde Cause; ausencia válida devuelve éxito con data null. |
| Servicio ruta | `MiApp.Services/Service/Workflow/RutaTrabajo/SolicitaEstructuraRutaWorkflowService.cs::SolicitaEstructuraRutaWorkflow` | Reenvía errores sin Metadata; catch puede exponer ex.Message. |
| Registro WF | `MiApp.Repository/Repositorio/Workflow/RutaTrabajo/RegistroRadicadoTareaWorkflowRepository.cs::RegistrarTareaWorkflowAsync` | AppError sin Code/UserMessage; ex.Message crudo; rollback silenciado y Dispose puede sustituir causa principal. |

## Corrección requerida y límites

D-12/RQ-13 exige capturar causas en su origen, antes de convertir QueryResult a AppResponse/AppResponses. QueryResult.Cause es internal: no es accesible directamente desde Services. Acceso diagnóstico tipado aditivo para /tomar, con firmas anteriores compatibles y un único núcleo SQL; DapperCrudEngine permanece intacto. El servicio de ruta debe conservar también el contexto diagnóstico. No se cambian reglas de registro inicial ni contratos de otros endpoints.

La transacción real de RegistrarTareaWorkflowAsync tiene rollback; el catch actual lo silencia. Conservar el fallo primario y registrar secundarios observados, intentar ambos Dispose independientemente y distinguir limpieza fallida después de commit confirmado. Esto no garantiza atomicidad distribuida DA/WF ni crea una compensación.

Una lectura fallida no es una fila inexistente. Un resultado válido vacío puede significar configuración ausente. Cero filas actualizadas es conflicto; más de una es integridad. Cada caso debe tener descripción y prueba propia, sin convertirlo en éxito vacío.

## Evidencia y aceptación

Rutas, SHA256 y anclas verificables: evidence/database-error-chain-audit.json del cambio OpenSpec. La prueba RegistroRadicadoTareaWorkflowRepositoryIntegrationTests tiene un Fact omitido con cuerpo vacío: no acredita MySQL ni rollback. Se exige reemplazarla por prueba ejecutable en infraestructura propia y capturas HTTP correlacionadas; registrar cualquier bloqueo sin afirmar PASS.

Ver [catálogo](05-Contratos-Api.md). No aprobar hasta comprobar todos los errores serializados con descripción no vacía, sanitización, causa disponible y compatibilidad. Build, auditoría estática y validación OpenSpec no sustituyen E2E.

## Resolución local y excepción comprobada

Los hallazgos de esta auditoría son baseline anterior. Se implementaron sobrecargas diagnósticas y contexto neutral interno; ver03/04/10 y pruebas actuales. La prueba vacía fue reemplazada por integración MySQL ejecutable. D-13/RQ-14 precisa la exclusión inicial del motor: se añadió exclusivamente Cause=ex al catch de UpdateDynamicWithValidationAsync tras detectarse pérdida real en el E2E. No cambia SQL, validaciones ni contrato público. Publicación e integración remotas completadas; ver evidencias/closure.json.
