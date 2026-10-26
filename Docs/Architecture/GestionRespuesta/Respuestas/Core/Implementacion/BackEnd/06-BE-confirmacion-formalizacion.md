# 06 — Confirmación de formalización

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

Frontera de negocio que fija la respuesta y sus intenciones; no termina automáticamente Workflow.

## DEPENDENCIAS Y ALCANCE

01–05 y [06A preparación](06A-BE-preparacion-formulario.md) integrados y verificados. La carga inicial es responsabilidad exclusiva de 06A; este corte implementa confirmación y formalización posterior.

El alcance de este corte es el descrito aquí; no implementar por anticipado todas las capacidades del paquete. No reabrir decisiones funcionales aprobadas.

## IMPLEMENTACION REQUERIDA

### Alimentación automática del contexto histórico

Aplicar el contrato de [BE-16 integración histórica](../../IntegracionContextoHistorico/Prompts/BackEnd/16-BE-integracion-ciclo-respuesta-historico.md). Acordar identidad/version de negocio y obligación durable antes de implementar productor. Registrar la obligación de actualizar contexto al confirmar formalización, coherente con commit local; si hay bases distintas, aportar captura y reconciliación verificable, no afirmar transacción distribuida ni dejar pérdida silenciosa. Identificar respuesta, versión, documentos exactos, tipo de evento y correlación, sin contenido sensible. Nueva formalización conserva radicado/ID y genera nueva versión/evento; no depender de ID creciente, hash documental o FECHA_RESPUETA como único disparador.

Extracción/OCR e indexación se ejecutan en segundo plano por el consumidor de BE-16: formalizar/cerrar no espera ese procesamiento. Publicar estado histórico pendiente/disponible/fallido separado de formalización y envío; no informar disponible por registrar la intención. Fallo de indexación conserva formalización y obligación recuperable. Consumidor inicialmente inactivo no impide persistir la obligación, pero bloquea declarar integración histórica entregada. Probar commit/intención, timeout/reintento sin duplicados, worker atrasado y nueva versión mismo ID; verificar lo que recibe el agente conforme a BE-13/16.


### Aprobación previa: condición de formalización

Rechazar formalización por API cuando exista solicitud vigente de aprobación pendiente, con independencia del actor, de lo mostrado por React y de que inicialmente la aprobación fuera opcional. Cuando la política exige aprobación, requerir decisión positiva vigente para el documento/version a formalizar; no tratar fecha no nula, anulación o ausencia de solicitud como aprobación. Reutilizar política/consulta 06A, sin confiar en campos de autorización del cliente. Comprobar antes de aceptar 02 y revalidar al ejecutar y antes del commit de FECHA_RESPUETA. Coordinar versión/bloqueo con escritores de solicitud, decisión y edición para impedir carrera entre comprobación y commit, sin transacción larga durante efectos externos. Si falta trazabilidad de versión en legado, identificar esquema/writer y diseñar adaptación aditiva con pruebas; no inventar aprobación de versión ni aprobar por defecto. Ante cambio concurrente conservar operación y artefactos recuperables bloqueados, sin formalización exitosa ni envío. Probar invocación directa eludiendo botón, actor delegado, decisión anulada con fecha, versión modificada, política obligatoria sin solicitud, varias solicitudes aplicables y aprobación registrada concurrentemente.

Leer la sección «Aprobación previa a formalización» de [la exploración de progreso](../../Exploracion/Exploracion-Progreso-Formalizacion-React.md). Los códigos nuevos del DTO son propuesta contractual: contrastar catálogo y escritores reales, no asignar significados a números legacy sin evidencia.


### Integración aprobada con actividad final (2026-10-24)

Persistir respuesta, FECHA_RESPUETA, número saliente e identidad documental según la modalidad y consumidores reales para habilitar posteriormente 09. No fijar estado 2 para simular despacho ni escribir FECHA_FIN o estados Workflow desde formalización. Un fallo posterior de cierre conserva la formalización; reintentar solo transición, sin repetir PDF/firma/expediente.

Leer la sección «Cierre final de Gestión contrastado con el legado» de la exploración principal. Es evidencia estática del legado, no certificación de implementación moderna.


1. Consumir y revalidar la preparación de 06A e implementar solicitud de formalización usando la operación 02. Backend verifica aprobación, pertenencia respuesta/radicado/tarea, permisos, versión, documento definitivo, firma requerida e incorporación obligatoria completa.
2. Exigir correo válido del solicitante en el flujo electrónico antes de formalizar; las copias no lo sustituyen. Validación sintáctica no acredita existencia ni entrega; no añadir verificación síncrona del buzón.
3. Confirmar en transacción local documento/versión, fecha de respuesta, estado compatible, auditoría e intenciones durables. Resolver transacciones entre bases mediante infraestructura existente y reconciliación, nunca declarar atomicidad distribuida sin soporte.
4. Fijar FECHA_RESPUETA una sola vez y duración de respuesta con calendario contrastado; mantener FECHA_FIN y recepción logística independientes. Reenvío/constancia no cambia la formalización.
5. Si el almacenamiento ocurrió y falla el commit, recuperar la misma operación sin nuevo número, PDF o expediente. Rechazar edición concurrente o aprobación de versión distinta.
6. El correo queda como intención pendiente de integración; no invocar ni configurar EMAIL-SERVICE en este prompt, ni mostrar aceptación/entrega simuladas. Si no se puede persistir la obligación, no informar formalización completa.
7. Documentar operaciones y estados que habilitan 07/09 y la consulta de pendientes; respetar modalidades físicas/electrónicas resueltas por configuración backend, sin ampliar obligatoriedad de correo a otros módulos.

## REVALIDACION DE LA PREPARACION Y FORMALIZACION

Reutilizar contrato y resolvedor de política de 06A; no duplicar su controller ni las reglas de carga. Antes de iniciar 02, verificar pertenencia, permisos, aprobación, versión del borrador, firmante autorizado, tipo de respuesta activo y decisiones permitidas. El documento definitivo firmado y la incorporación completa se exigen antes de declarar formalización completa, no circularmente antes de iniciar su generación en 02–05.

Obtener el correo principal desde la fuente registrada; no aceptar un reemplazo enviado por React. Su corrección/captura pertenece a la gestión autorizada del tercero/solicitante o radicación. Si cambió desde la preparación, devolver conflicto y exigir revisión explícita de los datos; no enviar silenciosamente al nuevo destino. Validar principal cuando aplica el canal electrónico y copias separadas, sin promover una copia a principal ni agregar destinatarios ocultamente. No actualizar datos maestros desde esta operación.

Revalidar política, firmante y permisos al confirmar: no permitir desactivar obligaciones ni activar opciones no aplicables. Mantener firma del PDF y correo certificado separados. Fijar en la operación durable destinatarios y decisiones aceptadas; misma clave con contenido diferente produce conflicto, no sobrescritura. Conservar historial de intentos, sin implementar reenvío de EMAIL-SERVICE diferido.

Consultar y fijar los documentos aplicables al formalizar desde su fuente real, aunque no se listan en la preparación del formulario. Conservar versión y aprobaciones, sin confiar en IDs arbitrarios del navegador ni omitir documentos por no mostrarlos en el modal. No convertir campos ausentes de la preparación inicial en requisitos circulares para abrir el formulario.

## ESCENARIOS ESPECIFICOS DE ACEPTACION

### Seguimiento durable visible en React

Integrar BE-02 con el panel especificado en [exploración React](../../Exploracion/Exploracion-Progreso-Formalizacion-React.md). La aceptación devuelve la identidad durable y versión solo después de persistirla; documentar diferencia entre aceptada/en curso y formalización completada. No mantener la petición abierta hasta acabar PDF/firma para poder consultar progreso. Recuperar misma operación por intención ante reintentos/timeouts. Publicar formalización completa únicamente después de commit de respuesta/fecha/auditoría/intenciones y requisitos documentales confirmados. Fallo de cierre posterior conserva formalización completa y bloqueo de cierre separado. Probar aceptación vs finalización HTTP, timeout antes de recibir ID y consulta tras commit.


Reintento tras almacenamiento confirmado y commit fallido, correo inválido, aprobación pendiente, documento sustituido, fecha estable, intención durable, no cierre Workflow como efecto oculto, reporte/contexto histórico compatibles.

Añadir manipulación del principal en request, cambio autorizado del correo entre preparación y confirmación, principal ausente/inválido, copias sin principal, permiso revocado, firmante no autorizado y política concurrente. Probar casillas obligatorias alteradas, opción no aplicable y coherencia con cada fila de matriz 06A. Verificar documentos fijados aunque el modal no los liste, no actualización de maestros ni destinatarios ocultos, reintentos y misma clave con contenido diferente. Observar respuestas HTTP y consumidores conforme a ERR-01 a ERR-08.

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

