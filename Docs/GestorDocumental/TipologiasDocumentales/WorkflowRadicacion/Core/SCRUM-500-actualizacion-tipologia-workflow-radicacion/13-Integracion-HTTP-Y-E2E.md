# Integración HTTP aislada y alcance E2E — SCRUM-500

Verificación vigente de esta integración automatizada: 277 pasa 345 casos, incluidos los hosts Kestrel con MySQL/archivos desechables, y 276 pasa 97 regresiones. El enlace JSON exclusivo y su diagnóstico se explican en [32](32-Revision-ERR-Y-Causa-JSON.md); se conserva la naturaleza automatizada de estos fixtures y la separación de las matrices reales.

Actualización de lectura: esta integración Kestrel/MySQL con datos desechables conserva su naturaleza automatizada. Los casos reales posteriores están en 15..24, con estados restaurados en 247; el protocolo focalizado posterior está en 25/252. El inventario completo y los diagramas con firmas exactas están en [27](27-Inventario-Tecnico.md), [28](28-Casos-De-Uso-Y-Revision-HTTP.md) y [secuencia canónica](Diagramas/02-Secuencia.md). Sus resultados no completan por sí solos las matrices reales pendientes.

**Rectificación 140:** estas ejecuciones son integración automatizada con datos desechables. No cumplen el E2E real supervisado solicitado por el usuario; 6.14/6.15 están pendientes. El plan de ejecución real y la evidencia requerida están en [14](14-E2E-Real-Supervisado.md). Se conservan nombres históricos E2E de tests/TRX para su trazabilidad, sin atribuirles aceptación.

La operación implementada es `PATCH /api/gestor-documental/tipologias-documentales/actualizacion/workflow-radicacion/{idDocumento}`. Su contrato está en [06](06-Contrato-HTTP.md); la coordinación y recuperación propias están en [07](07-Recuperacion-Propia-Tipologia.md). Solo modifica documentos e inventarios existentes. La ausencia legítima de expediente permite continuar sin crear expediente, índice ni XML.

## Componentes y firmas

Las rutas de esta tabla son relativas al repositorio indicado. El manifiesto del checkpoint identifica los bytes realmente compilados. DocuArchi.Api se implementa en el worktree aislado registrado por OPSXJ; las dos configuraciones locales previas del checkout principal se conservan según [125](Evidencias/125-aislamiento-api-http.json).

| Repositorio y archivo | Símbolo / firma y responsabilidad |
|---|---|
| DocuArchi.Api — `Controllers/GestorDocumental/TipologiasDocumentales/Actualizacion/WorkflowRadicacion/ActualizarTipologiaWorkflowRadicacionController.cs` | `ActualizarTipologiaWorkflowRadicacionAsync(string idDocumento, ActualizarTipologiaWorkflowRadicacionRequestDto? solicitud, CancellationToken cancelacion) -> Task<IActionResult>`. Autoriza con JWT, convierte el ID positivo y entrega estado HTTP explícito. No contiene reglas ni SQL. |
| DocuArchi.Api — `Infrastructure/TipologiasDocumentales/Actualizacion/FronteraHttpActualizacionTipologia.cs` | Filtros MVC de recurso, acción y excepción exclusivos del Controller nuevo. Negocian JSON, normalizan ModelState y evitan publicar texto del parser o excepciones. El orden -10000 antecede a los filtros automáticos de ApiController. |
| DocuArchi.Api — `Infrastructure/TipologiasDocumentales/Actualizacion/ResultadoAutorizacionActualizacionTipologia.cs` | `HandleAsync(RequestDelegate, HttpContext, AuthorizationPolicy, PolicyAuthorizationResult) -> Task`. Proyecta challenge/forbid solo cuando el endpoint pertenece al Controller nuevo; para otras rutas delega en el handler estándar existente. |
| DocuArchi.Api — `Infrastructure/DependencyInjection/ActualizacionTipologiaServiceCollectionExtensions.cs` | `AgregarActualizacionTipologiaDocumental(IServiceCollection servicios) -> IServiceCollection`. Registra interfaces propias de repositorio, autorización, coordinación, recuperación, servicio, factoría, filtro y worker. |
| DocuArchi.Api — `Infrastructure/DependencyInjection/GestorDocumentalServiceCollectionExtensions.cs` | `AddGestorDocumental(IServiceCollection services, IConfiguration configuration) -> IServiceCollection` conserva su firma pública y agrega la llamada modular junto a `AddTipologiasDocumentales`. No se agregan registros a Program.cs. |
| MiApp.Services — `Service/GestorDocumental/TipologiasDocumentales/Actualizacion/ActualizacionTipologiaWorkflowRadicacionService.cs` | `IActualizacionTipologiaWorkflowRadicacionService.ActualizarTipologiaWorkflowRadicacionAsync(ActualizarTipologiaWorkflowRadicacionRequestDto solicitud, long idDocumento, string requestId, CancellationToken cancelacion) -> Task<ResultadoHttpActualizacionTipologia>`. Invoca el coordinador, comprueba identidad/contexto del resultado y mapea el contrato público con AutoMapper. |
| MiApp.Services — `Service/Mapping/GestorDocumental/TipologiasDocumentales/ActualizacionTipologiaMapping.cs` | `RegistrarMapeoActualizacionTipologia(Profile perfil) -> void`. Registra clasificación y resultado comprobado hacia sus DTOs. Lo invoca el constructor existente de `AutoMapperProfile`. No publica manifiestos, excepciones ni causas privadas. |
| MiApp.Services — `Service/GestorDocumental/TipologiasDocumentales/Actualizacion/ErrorActualizacionTipologiaFactory.cs` | Conserva el catálogo de estado/Code/UserMessage y diagnóstico seguro. Publica solamente el conteo de causas secundarias cuando existen; las causas permanecen privadas. |
| MiApp.Models — `Models/GestorDocumental/TipologiasDocumentales/Actualizacion/CoordinacionTransaccionalTipologia.cs` | `ResultadoCoordinacionTipologia.Contexto` procede de la preparación autorizada; el Controller no reconstruye el contexto desde clasificaciones ni desde datos del cliente. |

## Recorrido y límites

```mermaid
flowchart TD
    external_consumidor["Consumidor HTTP autorizado [external]"]
    code_auth["ResultadoAutorizacionActualizacionTipologia [code]"]
    code_frontera["FronteraHttpActualizacionTipologia [code]"]
    code_controller["ActualizarTipologiaWorkflowRadicacionController [code]"]
    code_servicio["ActualizacionTipologiaWorkflowRadicacionService [code]"]
    code_coordinador["CoordinadorActualizacionTipologia [code]"]
    code_sql["UnidadSqlActualizacionTipologia [code]"]
    code_repository["EscrituraActualizacionTipologiaRepository [code]"]
    code_xml["RegistroDurableXmlTipologia [code]"]
    external_consumidor --> code_auth --> code_frontera --> code_controller
    code_controller --> code_servicio --> code_coordinador
    code_coordinador --> code_sql --> code_repository
    code_coordinador --> code_xml
```

La secuencia detallada de escritura, commit y comprobación posterior se fija en 07. Este diagrama muestra las dependencias del recorrido; no redefine su orden transaccional. El consumidor es externo porque no se implementa frontend en este SCRUM. Ningún componente es de almacenamiento. La retirada conserva la clasificación separada de cada fila y vacía únicamente la tipología; un positivo WF/RA aplica la clasificación de la regla canónica, que puede pertenecer a otra serie/subserie.

El handler se registra de forma que funcione tanto antes como después de `AddAuthorization`. La ejecución [128](Evidencias/128-resultados-http/) detectó tres respuestas JWT sin envoltorio; [129](Evidencias/129-correccion-registro-autorizacion.json) instala la corrección y [130](Evidencias/130-resultados-http/) pasa los 42 contratos. Las rutas ajenas mantienen el handler estándar; se comprueba una ruta autorizada preexistente de fixture con 401 vacío. La regresión del GET real y de almacenamiento conserva su tarea propia 6.16.

La serialización del resultado es local al Controller y conserva los nombres PascalCase del DTO y los null explícitos. La validación de Accept respeta calidad cero y el rango más específico. La correlación procede de TraceIdentifier del servidor; el header arbitrario X-Request-ID no se copia. Los errores anteriores a ejecutar el caso de uso también usan el catálogo propio. Se preservan las opciones JWT, los eventos y las opciones JSON/ModelState globales.

## Pruebas y reproducción

`tests/TramiteDiasVencimiento.Tests/TipologiasDocumentalesActualizacionHttpTests.cs` utiliza Production y las clases productivas del Controller, frontera, autorización por claims, servicio, factoría, mapping y extensión DI. Los 42 casos de contrato sustituyen únicamente el coordinador por un resultado controlado; su doble invoca el autorizador real del módulo. No acreditan persistencia por sí solos.

Los dos casos de integración usan Kestrel en un puerto local efímero, JWT firmado/validado con una clave exclusivamente de fixture y el contenedor MySQL 8.0.36 desechable. La DI productiva resuelve el coordinador, motor Dapper, repositorios y recuperación reales; se sustituye únicamente la fábrica de conexiones para dirigirla a la base desechable. Se inicia también el worker propio. No se arranca Program.cs ni se cargan credenciales/configuraciones de negocio.

| Caso de integración aislada | Oráculos independientes |
|---|---|
| Radicación | Documento ausente y permiso de otro módulo rechazan antes de mutar. La retirada no exige expediente; el segundo PATCH es no-op. Conexión MySQL nueva verifica tipología null en gabinete/inventario, clasificación anterior, una auditoría por tabla y cero expedientes creados. |
| Workflow | Rechaza permiso ajeno y tarea manipulada. Un handle de lectura bloquea el reemplazo del segundo XML: devuelve 500 y conserva/restaura SQL y los bytes originales. El reintento aplica la regla de otra serie; la repetición es no-op. Conexión nueva acredita gabinete/inventario/índices/auditorías; se compara el árbol completo de ambos XML y no quedan journals activos. |

[131](Evidencias/131-resultados-http/) pasó 44/44 antes de agregar el negativo de proveedor. [132](Evidencias/132-resultados-http/) ejecuta además un fallo MySQL 1054 real: Dapper devuelve resultado fallido y el repositorio conserva la causa; servicio y HTTP mantienen Stage/Operation/TechnicalCode, RequestId y log correlacionado, sin columna ni SQL crudos. Después se restablece el esquema del fixture y la retirada funciona. Ninguna modificación de esa prueba se aplica a una base de negocio.

El runner reproducible de integración es `Tools/e2e-agent/run-tipologia-workflow-radicacion-integracion.ps1 -Contexto WORKFLOW|RADICACION|AMBOS`. Admite `-ApiProjectPath` y `-AfterCommonTargets` para un worktree nativo; el proyecto de pruebas conserva por defecto la referencia al checkout hermano habitual. `-SinCompilar` requiere un binario ya comprobado. El runner exige exactamente uno o dos casos aprobados y cero omitidos: Docker ausente no se declara PASS. Los resultados TRX y los hashes finales se conservan en el checkpoint, no en un job nuevo de CI.

Estas pruebas comprueban HTTP local, Windows y MySQL 8.0.36. No certifican despliegue de negocio, MySQL 5.1, dos servidores, pérdida de energía ni exclusión global frente a escritores ajenos. La revisión semántica LEG, la aceptación ERR y el cierre DOC requieren sus artefactos vigentes antes de publicar.
