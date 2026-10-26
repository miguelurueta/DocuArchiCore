# 14 — Reversión controlada de respuesta con conservación de evidencia

## ROL ESPERADO

Arquitecto senior ASP.NET Core/.NET 10, Dapper, Workflow y gestión documental. Implementar en repos hermanos bajo D:/imagenesda/GestorDocumental/DocuArchiCore/, respetando sus AGENTS. Este coordinador contiene documentación/tooling.

## CONTEXTO Y FUENTES OBLIGATORIAS

Leer [reglas aprobadas y evidencia](../../Exploracion/Exploracion-Reversion-Controlada-Respuesta.md), [flujo legacy, sección 18](../../../Exploracion/Exploracion-Flujo-Legacy-Gestion-Respuesta.md), [arquitectura vigente](../../../Exploracion/Exploracion-Arquitectura-Formalizacion-Firma-Envio-Cierre.md) y [progreso React](../../../Exploracion/Exploracion-Progreso-Formalizacion-React.md).
Inspeccionar DocuArchi.Api, MiApp.DTOs, MiApp.Models, MiApp.Services, MiApp.Repository y D:/imagenesda/React/DocuArchiCore.react. Registrar commits/archivos y esquema efectivamente consultados; no afirmar implementación por una mención en un prompt. Consultas BD inicialmente de solo lectura.

Fuentes concretas: legado Gestion/Classgestionrespuesta.vb:7099/7252/11841 y workflow/Class_DAT_ADIC_TAR.vb:712; moderno DocuArchiPermissionsWF.REVERSA_RESPUESTA, WorkflowClaimsBuilder, operaciones de respuesta, editor/almacenamiento/expediente, núcleo Service/Workflow/Terminar, readers de contexto histórico Backfill/Incremental. Reutilizar wf.respuesta.reversar, no crear permiso equivalente ni aceptar login/password administrativo desde navegador.

## OBJETIVO

Crear preparación de reversión de solo lectura y ejecución durable autorizada para respuesta con tarea abierta y sin envío ejecutado. Conservar radicado saliente, historia, firmas/documentos e incorporaciones; habilitar nueva versión sin reiniciar plazos. No reabrir tareas ni corregir respuestas ya enviadas en este corte.

## DEPENDENCIAS Y ALCANCE

Contratos 01, operación durable 02, expediente/documento 03–05, formalización 06 y lectura pura 06A; integración con 09 y con 07/08/10 cuando estén activos. FE-15 consume contratos publicados. Si una dependencia no está disponible, no simular elegibilidad ni cancelar por defecto. No exige habilitar EMAIL-SERVICE; exige conocer de forma confiable las intenciones/efectos aplicables para autorizar la reversión.
Modificar focalmente capacidades existentes para participar en exclusión/versionado de reversión; no crear una segunda formalización, un segundo motor Workflow ni orquestador de correo.

## IMPLEMENTACION REQUERIDA

### Barrera de vigencia histórica y dependencia de activación

Aplicar [BE-16 integración histórica](../../../IntegracionContextoHistorico/Prompts/BackEnd/16-BE-integracion-ciclo-respuesta-historico.md). Acordar contrato antes de escribir: al reversar, registrar exclusión efectiva de versión como respuesta vigente y obligación durable de actualizar índice/caches, aunque FECHA_RESPUETA se limpia obligatoriamente a NULL. Conservar historia y citas; no borrar documentos para excluirlos. El lector del agente debe revalidar vigencia/permisos y no servir la versión desde índices, caches o snapshots atrasados. No basta encolar reindexación ni cambiar fecha/estado en la tabla fuente.

Coordinar commit y barrera de lectura; si recursos distintos no permiten atomicidad, usar exclusión transitoria y recuperación durable verificadas. No declarar reversión completa mientras pueda servirse la versión como vigente. OCR/indexación tardíos y eventos de formalización anteriores nunca pueden reactivarla: aplicar orden/version al publicar. Nueva formalización con mismo radicado produce versión distinta y nueva obligación. No habilitar esta capacidad hasta que la barrera de BE-16 esté implementada y probada con índice deliberadamente atrasado; la reindexación costosa sí queda asíncrona. Cubrir consulta/generación/validación concurrente con reversión y revalidación de evidencias antiguas sin destruir trazabilidad.


1. Inventariar escritores/lectores y construir matriz campo -> fuente -> consumidor -> cambio compatible -> prueba. Incluir FECHA_RESPUETA, ESTADO_RESPUESTA, RADICADO_RESPUESTA, ID_IMAGEN/ID_IMAGEN_RESPUESTA, ruta/tarea, fechas Workflow, indicadores, consulta pública y contexto histórico. El legado limpia varios campos: no copiar ese UPDATE.
2. Decisión aprobada: limpiar FECHA_RESPUETA y HORA_RESPUESTA a NULL al reversar. Capturar bajo el mismo control de concurrencia sus valores anteriores y el estado previo de la respuesta; persistirlos en auditoría durable junto con versión, actor, motivo, fecha de reversión y correlación. Limpieza y auditoría deben confirmarse en la misma transacción local: si falla cualquiera, rollback de ambas; no basta un log de aplicación. Inspeccionar y reutilizar ra_log_respuesta_radicado si su esquema real permite la evidencia; si requiere extensión, diseñar migración compatible, sin inventar columnas existentes. Documentar vigencia actual frente a historia y validar consumidores antes de activar. No cambiar masivamente datos existentes ni permitir lectores que interpreten respuesta reversada como vigente. Adaptar e invalidar/reindexar el documento afectado del contexto histórico según infraestructura real; mantener permisos y evidencia, sin borrar historia.
3. Preparación GET sin efectos: resolver respuesta/radicado/tarea/version y scope en servidor, permiso, formalización existente, estado real de tarea abierta, decisiones de aprobación, documentos, incorporaciones e intentos de envío. Devolver elegibilidad, motivos seguros y efectos previstos (radicado conservado, versión anterior histórica, intenciones cancelables), referencia/version de preparación y acciones permitidas. Definir OpenAPI, rutas definitivas tras inventario y límites/casing reales. No declarar endpoints propuestos existentes.
4. Bloquear si no hay objeto reversible, tarea terminada, envío físico/electrónico ejecutado, resultado externo incierto, o worker con efecto en curso no reconciliado. No deducir «nunca enviado» de ESTADO_ENVIO=0 o ausencia de MEDIO_ENVIO: revisar historia, incluidas devoluciones. Si falta evidencia necesaria, informar bloqueo desconocido, no autorizar por defecto.
5. Mapear restricciones legacy de aprobación (solicitud pendiente y aprobada no archivada) a fuentes/ciclo actuales. No anular/archivar solicitudes automáticamente ni aceptar fecha como decisión positiva. Conservar esas restricciones hasta identificar equivalente compatible; si falta operación de archivo/versionado, devolver impedimento concreto. Nueva versión editada requiere aprobación cuando corresponda y nueva firma; no reutilizar autorización de documento distinto.
6. Comando con identidad de respuesta, motivo obligatorio con límite validado contra esquema, referencia/version de preparación y clave idempotente. Actor/tenant/permiso desde servidor. Revalidar bajo bloqueo; misma clave/mismo contenido devuelve resultado, misma clave/distinto motivo/version produce conflicto. Proteger también claves distintas y actores distintos sobre una respuesta. Prohibir flag cliente que omita autorización, truncamiento silencioso y motivo en logs no sanitizados.
7. Coordinar reversión con formalización, edición, aprobación, cierre manual/batch y trabajadores de envío mediante el mecanismo compartido existente de concurrencia/versionado. Cancelar intenciones no ejecutadas con transición condicional y exclusión efectiva contra el claim/dispatch del worker; no basta cambiar una etiqueta tras leer estado. Un worker atrasado debe detectar versión revocada y no enviar. Si envío ganó o su efecto es incierto, no confirmar reversión: reconciliar/bloquear. No llamar proveedor de correo ni fingir retiro externo.
8. Persistir operación/evento de reversión, snapshot anterior mínimo suficiente, actor/motivo/fechas y vínculos versionados con respuesta/documentos/intenciones. Estado actual reversado pendiente de nueva formalización; no inventar código legacy ni reutilizar estado de despacho para representarlo. En una misma base usar transacción local para cambios y auditoría; entre recursos usar coordinación durable/recuperación. No prometer transacción global ni mantener SQL abierto durante llamadas externas.
9. Conservar RADICADO_RESPUESTA, integridad del PDF firmado y documentos/índice de expediente. Registrar antecedente reversado, sin sobrescribir bytes firmados ni quitar incorporación. Relación con sustituto se agrega cuando exista; nueva versión desde borrador seguro y autorizado sin perder contenido. No crear otro número ni expediente por la sola reversión. Si debe actualizarse metadato de índice, usar servicio autorizado y recuperación, sin reescritura directa del archivo.
10. Conservar fecha de radicación, vencimiento y duración acumulada. Nueva formalización registra fecha real, relaciona versiones y usa el mismo radicado; no retrofechar. Actualizar lectores de indicadores para distinguir formalización anterior, reversión y formalización vigente. Actualizar descripción «Por tramitar» solo si corresponde al estado real abierto, mediante integración existente; eso no reabre estados de Workflow ni permite borrar FECHA_FIN.
11. Reutilizar consulta durable de 02 para estado/reintento de reversión con tipo de operación explícito. Diferenciar bloqueada, en ejecución, completada y reconciliación de efectos parciales; snapshot compatible con FE-11/15. No marcar completada hasta asegurar que consumidores y envíos no usan versión reversada. Si se confirma RA y falla otra proyección, conservar evento y recuperar solo paso pendiente.
12. Documentar activación gradual: no habilitar acción hasta verificar contrato, persistencia, lectores y coordinaciones requeridas. EMAIL-SERVICE futuro debe cumplir la barrera de versión/cancelación antes de consumir estas intenciones; no modificar sus tickets ni afirmar integración entregada. No crear reapertura ni corrección postenvío como efecto oculto.

## ESCENARIOS ESPECIFICOS DE ACEPTACION

- Radicado conservado en reversión y nueva formalización, sin segunda reserva; motivo ausente/excesivo y actor sin permiso denegados.
- Sin respuesta, tarea finalizada, envío previo devuelto, falta de información o aceptación de proveedor incierta bloquean.
- Aprobación pendiente/aprobada no archivada según fuente real, anulación/archivo diferenciados y nueva versión sin aprobación heredada.
- Carrera envío/reversión: exactamente un resultado compatible, ningún envío posterior de versión reversada; probar worker pausado antes y después de reclamar.
- Carrera cierre, formalización y aprobación contra reversión; preparación antigua rechazada y doble comando/reintento sin eventos duplicados.
- Caída tras commit parcial: lectura muestra recuperación pendiente y reintento no borra firmas/documentos/expediente.
- Fallo al insertar auditoría revierte la limpieza; fallo al actualizar respuesta no deja auditoría de éxito; reintento idempotente no duplica eventos. Verificar en persistencia fecha/hora vigentes NULL, valores anteriores exactos en auditoría y RADICADO_RESPUESTA/documentos conservados.
- Fechas históricas preservadas, plazos sin reinicio, nueva formalización con fecha real; lectores de informes, descarga pública y contexto histórico no presentan versión reversada como vigente.
- Historial de incorporación y PDF firmado íntegros; nueva versión distinta y relación con sustituto; ningún éxito simulado de correo.
- GET preparación/seguimiento sin escrituras, datos de otro tenant/área protegidos, errores HTTP seguros conforme a ERR-01 a ERR-08.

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

Tipo: API nueva en capacidades nuevas; API existente cuando se amplía un contrato o su manejo de errores. Aplican [ERR-01 a ERR-08](../../../../../../Core/REGLA-DIAGNOSTICO-ERRORES-API.md). Para cortes internos y verificación, comprobar la propagación hasta la frontera HTTP consumidora; no crear una API solo para cumplir esta sección. Declarar scope y razón por operación en architecture-review.json.apiErrorReview.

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

