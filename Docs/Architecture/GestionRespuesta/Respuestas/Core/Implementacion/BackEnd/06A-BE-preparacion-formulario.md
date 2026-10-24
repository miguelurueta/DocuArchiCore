# 06A — Preparación inicial del formulario de respuesta

## ROL ESPERADO

Arquitecto y desarrollador senior ASP.NET Core/.NET 10, Dapper, Workflow y gestión documental. Implementar en repos hermanos; este repositorio coordinador contiene documentación y tooling.

## CONTEXTO Y FUENTES OBLIGATORIAS

Leer antes de editar:
- [Decisiones y flujo vigente](../../Exploracion/Exploracion-Arquitectura-Formalizacion-Firma-Envio-Cierre.md).
- [Contraste de código, BD y prompts](../../Exploracion/Contraste-Decisiones-Codigo-Prompts-Formalizacion-Despacho-Cierre.md).
- [Flujo legacy](../../Exploracion/Exploracion-Flujo-Legacy-Gestion-Respuesta.md).
- [Guía de implementación](../README.md).

Revalidar el checkout y AGENTS de cada repo. Las observaciones Development/E2E no certifican producción. No copiar estados legacy sin revisar lectores y escritores; no asumir que un ticket finalizado acredita integración. Consultas BD inicialmente de solo lectura; migraciones versionadas y aplicadas únicamente en entorno autorizado. No exponer credenciales ni datos personales.

Raíz backend: D:/imagenesda/GestorDocumental/DocuArchiCore/. Repos: DocuArchi.Api, MiApp.DTOs, MiApp.Models, MiApp.Services, MiApp.Repository y abstracciones existentes. Frontend consumidor: D:/imagenesda/React/DocuArchiCore.react. Registrar commits y archivos efectivamente inspeccionados.

## OBJETIVO

Implementar una consulta autorizada y sin efectos de negocio para cargar el formulario antes de implementar confirmación/formalización. El alcance incluye contrato HTTP, controller, servicio de preparación, lecturas de repositorio, DI, pruebas y documentación. No generar documentos, firmar, crear expediente, enviar correo, iniciar operación durable ni modificar Workflow al consultar.

## DEPENDENCIAS Y ALCANCE

Solo contrato de preparación 01 y servicios de consulta existentes verificados. No depende de 02–05 ni de 06 (confirmación). Entregar su contrato a [11A React preparación](../FrontEnd/11A-FE-preparacion-formulario.md). Mantener 06 como corte posterior, sin endpoint de confirmación ficticio.

## IMPLEMENTACION REQUERIDA

### Aprobación previa: condición de formalización

Resolver y devolver estado de aprobación y motivos que impiden formalizar como parte de preparación, sin exigir operationId ni iniciar 02. Pendiente de aprobación es un resultado funcional visible con capacidad de formalizar falsa, no una pantalla vacía ni fallo técnico. Consultar solicitudes vigentes de la respuesta con alcance y permisos reales; no depender solo del actor propietario o del resumen ra_respuesta_radicado. Reutilizar lectura existente cuando corresponda, sin extrapolar HasPendingApprovalAsync a decisión positiva/version aprobada. La fecha FECHA_REGISTRO_APROBACION no basta: contrastar decisión, vigencia y documento/version. Declarar bloqueo si la evidencia necesaria no está disponible, distinguiéndolo de no requerida. La referencia de preparación incluye concurrencia de documento/política/aprobación para revalidar en 06. Mostrar estado no debe conceder firmantes ni permisos por sí mismo. Probar preparación sin operación, solicitud pendiente, aprobación vigente/desactualizada, anulación con fecha, múltiples solicitudes y fallo de lectura sin degradación permisiva.

Leer la sección «Aprobación previa a formalización» de [la exploración de progreso](../../Exploracion/Exploracion-Progreso-Formalizacion-React.md). Los códigos nuevos del DTO son propuesta contractual: contrastar catálogo y escritores reales, no asignar significados a números legacy sin evidencia.


1. Inventariar rutas/consumidores y acordar en 01 la ruta real de preparación por respuesta/tarea. Resolver empresa, actor y permisos por claims y comprobar pertenencia de respuesta/radicado/tarea antes de exponer datos. Controller -> servicio -> repositorio; reutilizar servicios de consulta, no encadenar controllers o llamadas HTTP internas.
2. Resolver por servidor plantilla, destinatario externo y solicitud de aprobación cuando exista. Inspeccionar SolicitaEstructuraRespuestaIdTareaRepository y su proyección: propiedades del modelo no acreditan campos HTTP. No fabricar identificadores ni usar los suministrados por React como autoridad. La consulta de estructura existente puede actualizar la asociación de tarea en su fallback: no reutilizar ese camino con efectos en esta preparación; extraer/reutilizar la lectura pura y devolver ausencia/conflicto explícito cuando corresponda.
3. Entregar contexto real de respuesta, radicado, destinatario y vencimiento; correo principal registrado, firmantes autorizados con ID/nombre/cargo, selección inicial justificada, tipos de respuesta activos y reglas de las tres casillas. No incluir listado ni cantidad de adjuntos: ya se gestionan en otra sección. Tampoco condicionar esta carga a expediente o PDF definitivo existente.
4. Reutilizar consultas de correo del remitente, firmas autorizadas, firmas por aprobación y usuario principal. La consulta de correo exige plantilla y destinatario externo; distinguir ausencia de correo/configuración de fallo técnico, inspeccionando si el servicio existente pierde esa distinción. La consulta orquestada de firmas exige aprobación positiva: resolver el caso sin aprobación con servicios existentes, sin enviar 0. Revisar último firmante del formato como candidato solo si sigue autorizado; sin selección inequívoca solicitar elección, y sin candidatos informar bloqueo. El certificado default no selecciona al firmante.
5. Para envío electrónico, firma digital del PDF y centro de envío, devolver valor inicial, aplicabilidad, obligatoriedad, posibilidad de edición y razón funcional. Preparar matriz fuente/campo/valor -> regla y pruebas antes de codificar. Seguir la fuente real de estado_tipo_respuesta en Generar_interface_confirmar_respuesta y su equivalente moderno; no adivinar la equivalencia de valores. Si falta una configuración indispensable, documentar el caso y devolver bloqueo controlado, nunca defaults permisivos. Reutilizar un único resolvedor de política que 06 volverá a consultar, sin depender del ejecutor 05.
6. Firma: util_firma_digital_protocolo_respuesta=1 obliga; 0/NULL no exige; otros valores son configuración inválida. No interpretar no requerida como autorización automática para firma opcional: identificar evidencia de permiso/configuración vigente y fijar su matriz; no inventar una configuración nueva sin decisión explícita. util_envio_correo_certificado determina modalidad del correo, no firma del PDF ni activación del canal. La disponibilidad operativa de EMAIL-SERVICE se distingue de las obligaciones del trámite.
7. Correo principal solo lectura en este formulario. Corregirlo o completarlo corresponde a la gestión autorizada del tercero/solicitante o radicación; no crear permiso ni auditoría de corrección para la notificación. Si falta o es inválido, informar la condición y bloquear la futura confirmación electrónica, permitiendo visualizar el formulario. Mostrar destino de navegación solo si existe y está autorizado; no inventar pantalla/API para corregir. Copias separadas no sustituyen principal. Recargar después de una corrección autorizada externa.
8. Definir versión/referencia verificable de los datos y política usados, reutilizando mecanismos existentes. No requerir la persistencia de operaciones de 02 para leer. La confirmación futura revalidará por servidor y rechazará cambios relevantes; no confiar en un snapshot enviado por el cliente. Mantener claro que la primera entrega no dispone de confirmación habilitada.

## ESCENARIOS ESPECIFICOS DE ACEPTACION

Probar respuesta HTTP serializada con datos reales, aislamiento por objeto/empresa/área, contexto inconsistente, correo ausente/inválido y fallo de consulta, firmantes con y sin aprobación, candidato previo revocado, catálogo vacío y selección ambigua. Cubrir cada fila de la matriz de casillas, política inválida/desconocida y fallo de configuración sin degradación permisiva. Verificar consulta sin escrituras de negocio, sin fallback que modifique tarea, sin firma/expediente/envío ni listado de adjuntos. No permitir corrección local del principal. Probar relectura tras modificación autorizada externa y referencia/versionado compatible con 06. Tests focales de DI, repositorio, servicio y HTTP; no exigir integración con ejecutores 02–05 para aceptar este corte.

## ESTRUCTURA AFECTADA Y RUTA ESPERADA

Patrón canónico: DocuArchi.Api/Controllers/<Dominio>/<Componente>/, MiApp.DTOs/DTOs/<Dominio>/<Componente>/, MiApp.Models/Models/<Dominio>/<Componente>/, MiApp.Services/Service/<Dominio>/<Componente>/ y MiApp.Repository/Repositorio/<Dominio>/<Componente>/.
Para este paquete resolver Dominio=GestionCorrespondencia y Componente=GestionRespuesta, con subcarpetas Core y la capacidad concreta. Son ubicaciones propuestas para piezas nuevas; ubicar y reutilizar las existentes antes de crear duplicados. No crear una capa si el corte no la necesita.

Revisar Service/GestorDocumental/Editor/ServiceFullSaveEditorDocument.cs, Service/GestorDocumental/Expedientes/CrearExpedienteUseCase.cs, Service/GestorDocumental/AlmacenamientoDocumental/, Service/Workflow/Terminar/ y Repositorio/Workflow/Terminar/. El ejecutor de firma no es el endpoint GET de consulta.

DI mediante DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs; reutilizar GestionCorrespondenciaRespuestaServiceCollectionExtensions cuando corresponda. Program.cs únicamente invoca builder.Services.Add<Modulo>(builder.Configuration), sustituyendo Modulo por la extensión real. Revisar lifetimes, scopes de worker y configuración; no crear nombres literales con placeholders.

## FLUJO OFICIAL Y RESTRICCIONES CRITICAS

Cliente -> Controller -> Service/use case -> Repository -> persistencia -> AppResponses<T>. Controller delgado con [ApiController], [Authorize] y validación de contrato: no SQL, no acceso directo a repositories; delegar a service/use case. Reutilizar [Authorize]/políticas reales y claims; autorización por objeto/empresa/área en backend.
Repository con DapperCrudEngine + QueryOptions y transacciones compartidas existentes. Prohibido SQL concatenado; no introducir Entity Framework. Parametrizar valores y resolver tablas dinámicas solo por catálogo confiable. No mantener transacción durante llamadas externas.

Swagger/OpenAPI documenta request/response, códigos HTTP, errores, autorización, idempotencia y ejemplos sanitizados. Definir rutas finales tras inventario de colisiones y consumidores; no afirmar que una ruta propuesta existe. Los contratos se acuerdan en 01 y se implementan en el corte dueño; no exponer endpoints ficticios que devuelvan éxito.

Reutilizar núcleo de terminación y almacenamiento; no escribir directamente estados Workflow desde otro módulo. Preservar versión y aprobación del documento. No reabrir por constancias o devoluciones. No actualizar datos maestros por corregir el destino de un envío.

EMAIL-SERVICE queda diferido por instrucción del usuario. No modificar sus prompts/tickets ni configurar el proveedor. Conservar intenciones pendientes y contratos de integración, sin fingir envío, entrega o certificación.

## APLICABILIDAD / CONTRATO DE ERRORES

Tipo: API nueva en capacidades nuevas; API existente cuando se amplía un contrato o su manejo de errores. Aplican [ERR-01 a ERR-08](../../../../../Core/REGLA-DIAGNOSTICO-ERRORES-API.md). Para cortes internos y verificación, comprobar la propagación hasta la frontera HTTP consumidora; no crear una API solo para cumplir esta sección. Declarar scope y razón por operación en architecture-review.json.apiErrorReview.

ERR-01/02: Separar errors[].Code estable y errors[].UserMessage funcional, conservar message y meta.RequestId. Publicar diagnóstico sanitizado en respuesta HTTP: meta.Metadata.Stage, Operation, TechnicalCode y TechnicalDetail disponibles. No inventar causa desconocida.
ERR-03: Preservar causa y cadena entre repositorio, servicio y frontera HTTP, incluso resultado fallido Success=false. Distinguir causa principal y fallos secundarios de rollback/compensación.
ERR-04: Sanitizacion antes de truncar. No exponer ex.Message crudo, ex.ToString(), SQL, secretos, rutas absolutas, stack traces ni datos personales/documentales. Preferir descripciones controladas cuando la limpieza del proveedor no esté garantizada.
ERR-05: Correlacionar respuesta y logs por requestId. Registrar stage, operation, errorCode, metaStatus, durationMs y usuarioId cuando resuelto y pertinente. No registrar tokens, passwords, connection strings, contenido documental ni SQL sensible.
ERR-06: Diagnóstico seguro disponible en Production, visible en Network, sin depender de stdout ni Development. Console requiere implementación frontend y no se promete automáticamente.
ERR-07: Inspeccionar consumidores, serializadores y resolución de HTTP status; conservar significado de message, códigos y estados existentes. Exigir evidencia y pruebas de compatibilidad. Si ya hay diagnóstico equivalente, documentar contrato alternativo y equivalencia, sin migración general de APIs.
ERR-08: Ejecutar pruebas de contrato, sanitización, propagación de causa, compatibilidad y correlación observable. Inspeccionar código, no solo declaraciones textuales. Reutilizar ErrorCatalog, ErrorDescriptor y ErrorResponseFactory existentes; crear extensiones focales solo si falta cobertura.

Registrar evidencia por requisito en architecture-review.json.apiErrorReview con scope/razón, rutas y hashes SHA256 de código, pruebas y resultados, comandos ejecutados, configuración Production y commits revisados. Incluir la norma y estas obligaciones en cada traspaso a repos hermanos: el AGENTS del coordinador no se hereda. No declarar cumplimiento por PASS textual, compilación o presencia de campos.

## PRUEBAS OBLIGATORIAS

Inventariar primero pruebas existentes en Tools/e2e-agent/ (e2e:inventory o exploración E2E documentada). Reutilizarlas antes de crear nuevas. Ejecutar build y pruebas unit/focal pertinentes, contract HTTP serializado, DI y repository/transacción; E2E en entorno autorizado para el recorrido del corte. Documentar comandos reales y resultados; no inventar evidencia ni activar CI/workflow solo por editar documentación.
Cubrir causa conocida/desconocida, resultado fallido sin excepción, fallo secundario, sanitización antes de truncado, correlación y Production. Incluir regresión del consumidor existente, aislamiento de empresa/área, concurrencia e idempotencia. Las pruebas específicas de este prompt son obligatorias además de esta base.

## DOCUMENTACION TECNICA

Ubicar documentación existente y actualizarla cuando se modifique una capacidad; enlazarla desde el paquete, sin duplicar contratos obsoletos. Para capacidad nueva usar patrón Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/ sustituyendo el ticket por el real cuando exista. Mientras no haya ticket, documentar bajo Docs/Architecture/GestionRespuesta/Respuestas/Core/Implementacion/Documentacion/ con subcarpeta del número de prompt; no inventar SCRUM.
Entregar 01-Resumen.md, 02-Cambios-Tecnicos.md, 02-Modelo-De-Requerimientos.md, 03-Funciones.md, 04-Contratos.md, 05-Contratos-Api.md, 05-Pruebas.md, 06-Documento-Tecnico-Frontend.md, 06-Observabilidad.md y 09-Riesgos-Y-Compatibilidad.md.
Diagramas/01-Casos-De-Uso.md, Diagramas/02-Secuencia.md, Diagramas/03-Estados.md y Diagramas/04-Clases.md con Mermaid. Documentar funciones, parámetros, retorno, errores, permisos, transacción, dependencias y recuperación. Para worker incluir configuración, activación, reintento y operación; para persistencia incluir migración y reversión sin pérdida de evidencia. Los nombres son entregables requeridos durante implementación, no archivos runtime ya existentes.

## CRITERIOS DE ACEPTACION

Todos los escenarios específicos y las dependencias del corte tienen evidencia; no hay éxito simulado ni cambio implícito de reglas aprobadas. Contratos/consumidores compatibles o migración explícita aprobada, sin degradar seguridad. No pendientes críticos ocultos bajo una compilación exitosa. Si falta un contrato externo indispensable, documentar bloqueo preciso y completar trabajo independiente sin inventarlo.

## ENTREGABLE FINAL

Archivos modificados por repo, commits inspeccionados, decisiones de compatibilidad, pruebas y resultados, documentación actualizada, revisión ERR-01..08 con evidencia y limitaciones reales. No publicar, desplegar ni modificar Jira por la sola ejecución de este prompt.

