# Refinamiento SCRUM-416

Estado: diseño/especificación y plan para revisión; implementación y aceptación runtime pendientes. Inicio original: 98595486fc3f42907e43340b62ca217aad4fc485, PR coordinador #732. El texto Jira inicial permanece en ese commit.

## Hallazgos comprobados

| Frontera | Evidencia actual | Corrección acordada en diseño |
|---|---|---|
| Repository | BuildSelectOptions no selecciona módulo; row está en Repository. | D-01, sin cambiar Models ni agregar consulta. |
| Service | Invoca provisionador incondicionalmente después de activo existente. | D-02/03, rama antes de Workflow. |
| Provisionador | requestTask se acepta antes de registro.IdTareaWorkflow. | D-02, ignorar hint y preservar servidor. |
| Update | Exige tarea>0 y valida/actualiza ambas columnas. | D-04, null sólo para conservar tarea en módulo3, también fuera de reglas. |
| Controller | Alias WF opcional; rechazos del servicio todos400. | Mantener alias opcional; FORBIDDEN403 solicitado es cambio observable puntual. |
| Serializador | Program PropertyNamingPolicy=null. | Probar PascalCase real y null; no global camelCase. |
| Errores | Repository descarta Cause; catch sin ex; normalizadores propagan Message/UserMessage ajenos. | D-06/07: proyección controlada, preservación local y metadatos aditivos, sin migración general. |
| React | Map/activate no requieren tarea; tipo nullable; test gabinete sin tarea usa radicado y no llama método Workflow. | Evidencia estática favorable; ejecutar pruebas/contrato al implementar, no afirmar navegador. |
| E2E322 | Login/HTTP reales pero preparación mueve hasta5 activos arbitrarios y no observa SQL directo. | Reutilizar infraestructura con fixtures propios; no ejecutar ese runner tal cual. |

## Legacy sólo lectura
Archivo: D:/imagenesda/DocuachiNet/DocuArchiNet/radicador/Class_ra_rad_estados_modulo_radicacion.vb.
- Asignar_radicado alrededor de1443: creación condicionada a tarea0, módulo2 y evalua_registro_flujo=1 (no omitir esta tercera condición de la evidencia).
- Alrededor de1767: rama módulo3 habilita carga/documentos, sin crear tarea en esa rama. Alrededor de1802: selección documental usa idEstado cuando tarea0.
- Solicitar_enviar_radicado_a_estado_pendiente alrededor de1956 llama Asignar_radicado(0,"YES",1,...). Aunque el tercer argumento es1, el recorrido de envío actualiza estado mediante Actualiza_estado_registro_modulo_radicacion alrededor de1195 (helper alrededor de726) y sale al reconocer id_registro_estado=0 alrededor de1266, antes de la creación Workflow de1443. No crea ni elimina tarea en ese recorrido. Esta evidencia no autoriza copiar SQL, UI o Session.

## Reutilización y pruebas pendientes
Inventario ejecutado en modo local_read_only: SCRUM-416=0 coincidencias; SCRUM-322=15 (14documentación,1live_e2e). No son pruebas ejecutadas. El clon inicialmente carecía de commander; se reutilizó NODE_PATH con node_modules existente del agente, sin instalar/modificar dependencias.

Suites a extender: TomarRadicadoPendienteServiceTests (6 casos actuales), TomarRadicadoPendienteRepositoryTests (3), RadicacionPendientesControllerTests (incluye3 casos Tomar y regresión de métodos vecinos). Falta cubrir provisionador real, módulo, autoridad del hint, null wire/OpenAPI, causas fallidas y HTTP Production. Runner propio 416 se construirá sobre auth/httpClient/config/MySQL existente; no otra infraestructura.

Comandos ejecutados: openspec.cmd status --change scrum-416-actualiza-estado-pendiente-radicacion --json; npm.cmd --prefix Tools/e2e-agent run e2e:inventory -- --scope SCRUM-416 --format json; mismo inventario --scope SCRUM-322. Pruebas funcionales, builds y E2E: NO ejecutados durante refinamiento.

## Riesgos que no se ocultan
Cambiar long a long? requiere recompilar consumidores .NET. El 403 de pertenencia es observable y debe probarse en consumidor real. Registro inicial/Enviar pendiente/terminación no se tocan. La comprobación previa de activo no es un lock entre filas diferentes. Recuperación concurrente puede crear tarea y perder el update DA: no se introduce compensación ni se promete atomicidad DA/WF. E2E de la misma fila y ausencia de creación al reutilizar no demuestran exactly-once general.

## Documentación y handoff
Carpeta propia Docs/Radicacion/Tramite/Core/SCRUM-416-tomar-pendiente-modulos-2-y-3; enlazar arquitectura322 y actualizar sólo premisas vigentes al implementar. Esta separación cumple AGENTS y la instrucción del usuario de carpeta por implementación, conservando el contexto canónico del ticket. En satélites incluir norma ERR-01..08, rutas de evidencia y D/RQ; AGENTS del coordinador no se hereda. apiErrorReview queda pendiente hasta observar código/pruebas/resultados reales.

## Extensión solicitada: tratamiento uniforme de errores

Se concretó D-11/RQ-12 tras revisar fábrica/normalizadores/provisionador/repository/controller, AppMeta y patrones ya implementados en otros dominios. Hallazgos y hashes: evidence/error-treatment-review.json. Se agregan cinco tareas atómicas (5.6/5.7/7.10/8.6/9.12), baseline de55 tareas, ampliado por D-12 a67: 2 de exploración completas y65 pendientes. La ampliación afecta sólo /tomar y su recuperación; sin nuevo endpoint, migración global, motor base o código React. No se implementó producto ni se ejecutaron pruebas funcionales.

D-12/RQ-13: corrección diagnóstica limitada a métodos compartidos de consultas DA/WF, servicio de ruta y registro Workflow inventariados; firmas anteriores compatibles y SQL/reglas sin cambios. Preservar causa antes de conversión, distinguir ausencia de fallo y conservar secundarios reales. Ver evidence/database-error-chain-audit.json y documentación 11-Auditoria-Cadena-Base-Datos.md. La prueba de integración vacía/Skip no acredita aceptación. Implementación y E2E pendientes.

Implementación local en curso: D-13/RQ-14 exceptúa exclusivamente Cause=ex del update base, pérdida reproducida por trigger real. No es una migración del motor. Documentación técnica propia actualizada; publicación/merge/Jira pendientes.
