# Refinamiento SCRUM-453

Alcance: diseño y plan; no aprobación de implementación ni activación productiva. Fuentes de fase04 y contrato común leídas junto a normas ERR/LEG/DOC, guía consolidada y estándar backend. Confirmación de rutas proviene de esas fuentes, no de una suposición por nombre.

## Código contrastado y brechas

| Fuente real | Conclusión para esta fase |
|---|---|
| MiApp.Repository/.../StorageProcessingPolicyRepository.cs | Ya implementa revisión y policy_audit antes/después; reutilizar |
| MiApp.Services/.../StorageProcessingPolicyResolver.cs | Herencia/pausa/perfil/límites efectivos existentes |
| MiApp.Services/.../StorageProcessingBackfillService.cs y repository homónimo | Backfill durable, checkpoint y permiso admin existentes; Resume no recibe idempotencyKey |
| MiApp.Models/.../StorageProcessingDispatchModels.cs | Backfill tiene ID numérico, estado/revisión/checkpoint; no contrato HTTP opaco uniforme |
| MiApp.Repository/.../StorageProcessingIntentRepository.cs | Transiciones/revisión existentes; falta comando administrativo retry idempotente |
| MiApp.Services/.../StorageProcessingResultService.cs | Resultados multifichero y lectores existentes; no API pública de búsqueda autorizada |
| MiApp.Services/.../StorageProcessingAdmissionService.cs: IsCurrentAsync | Con flag apagado devuelve true; puede escribir obsolete. No usar como única garantía de GET453 |
| MiApp.Repository/Repositorio/GestionCorrespondencia/GestionRespuesta/AgentContext/Comun/AgentContextRepository.cs: CanReadAsync | Permiso persistido grupo/usuario por gabinete; extracción a contrato común evita dependencia del núcleo respecto de AgentContext |
| MiApp.Services/.../AgentContextHistoricalAdapter.cs | Lectura usa claim IdUsuarioDa, distinto del actor administrativo |
| DocuArchi.Api/Controllers/DocumentProcessing/Core/DocumentProcessingController.cs | Rutas jobs existentes, no cubrirlas con un controlador solapado |
| MiApp.Services/Service/DocumentProcessing/Core/DocumentProcessingErrorResponseFactory.cs | Reutiliza causa controlada/sanitizador de almacenamiento; extender mecanismo, no duplicarlo |

Las rutas abreviadas del componente se resuelven como DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud en Service, Repositorio o Models de su repo. La autorización observada es de gabinete más existencia; no prueba una ACL fina universal. Si un consumidor impone permisos adicionales, debe componerlos antes de conteos; contexto no acreditado deniega. Pruebas concretas deberán demostrar esta frontera sin inventar tablas de ACL.

## Commits inspeccionados

- DocuArchiCore: db63744a038f120aae50c0589311bd9215429ee1
- MiApp.Models: 2f98bdd1560cd75017df8b7b0257db8b2836458c
- MiApp.DTOs: 9fd1371b94bffd0d3a1332b81d70abadf76993b6
- MiApp.Repository: c959f777b799cf99df7658d0392f762b91a18e5f
- MiApp.Services: 0a18dc1704df6d42b8be18be020368208c81f3cc
- DocuArchi.Api: da3a08ef5f3f0285bdb2c4971c6c5645f45d7ca0
- DocuArchiCore.Abstractions: d3208150e16bdebeeddbbb50b018fedd77f0fd65

## Traspaso obligatorio a hermanos

En DocuArchi.Api, MiApp.DTOs, MiApp.Models, MiApp.Repository y MiApp.Services incluir explícitamente [AGENTS.md](../../../AGENTS.md), [ERR-01..08](../../../Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md), [LEG-01..08](../../../Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md) y [DOC-01..08](../../../Docs/Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md). Las reglas del coordinador no se heredan allí.

Exigir métodos nuevos/modificados descriptivos en español y Async, XML útil sobre interfaces/constructores/métodos, param reales y returns, excepciones de nombres justificadas por contrato y revisión semántica por miembro/hash. Sin renombrado general histórico. Para APIs nuevas, inspeccionar consumidores/serializador y puntos de pérdida de causa antes de editar; preservar causa y rollback secundario, usar sanitización antes del truncado y logs correlacionados seguros también en Production. Ejecutar pruebas HTTP serializadas de causa conocida/desconocida, fallo sin excepción, compensación cuando exista y regresión de compatibilidad. Registrar ERR-01..08 con explicación, código/prueba/resultado/hash/comando realmente ejecutado en Docs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-453-politicas-consulta-autorizada/architecture-review.json.apiErrorReview; solo ERR-07 admite not_applicable justificado en new_api. Entregar commits revisados y rutas de evidencias, no un PASS basado en prompt/build. Validación documental final local, sin agregar CI.

## Evidencia inicial y límites

Baseline vivo452: 3/3 escenarios aprobados antes del inicio (PDF escaneado/textual, DOCX; API Production y proveedores reales; base aislada eliminada). Recibo local: .tmp/ocr-baseline/baseline-20261128204131643-da2386/execution.json. No acredita endpoints453. Pendientes: implementación, pruebas específicas, mediciones, revisión arquitectónica y publicación. Los gates de tareas/validación seguirán pendientes honestamente hasta ejecutarlas.
