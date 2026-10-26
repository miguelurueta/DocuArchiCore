# 13 — Verificación integrada y documentación de entrega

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

Pruebas backend y coordinación de E2E con React; no reimplementar funcionalidades.

## DEPENDENCIAS Y ALCANCE

01–12, incluidos 06A y 11A, implementados; correo excluido del circuito operativo hasta su integración futura.

El alcance de este corte es el descrito aquí; no implementar por anticipado todas las capacidades del paquete. No reabrir decisiones funcionales aprobadas.

## IMPLEMENTACION REQUERIDA

### Integración histórica obligatoria para entregar el ciclo completo

Incluir [BE-16](../../IntegracionContextoHistorico/Prompts/BackEnd/16-BE-integracion-ciclo-respuesta-historico.md), [BE-14 reversión](../../Reversion/Prompts/BackEnd/14-BE-reversion-controlada-respuesta.md) y FE-15 cuando se entregue reversión. No bloquear preparación inicial 06A/11A. Matriz: formalización commit -> obligación durable -> procesamiento asíncrono -> índice -> consulta/generación/validación del agente. Reversión debe excluir versión como vigente aunque índice/cache estén atrasados; misma respuesta/radicado formalizada nuevamente publica versión nueva sin duplicar número ni mezclar fragmentos antiguos.

Ejecutar escenarios de pérdida/duplicación de eventos, cambio solo de estado con mismo hash, ID bajo checkpoint, timestamps iguales, eventos fuera de orden, OCR que finaliza después de reversión, permisos revocados y fallo parcial de persistencia. Observar fuentes/citas efectivamente recibidas por el agente y revalidación antes de aceptar/validar resultados, no solo filas indexadas. No activar reversión sin prueba de exclusión durante retraso deliberado del indexador. Fallos históricos no deshacen formalización ni reinician plazos; obligación y diagnóstico quedan recuperables. Si el agente o consumidor todavía falta, declarar integración pendiente, no PASS de entrega por mocks. Registrar compatibilidad HTTP y ERR-01 a ERR-08 en los contratos afectados.


### Aprobación previa: condición de formalización

Añadir matriz transversal de aprobación previa: sin operación y pendiente visible; no requerida; requerida sin solicitar; solicitud vigente pendiente aunque aprobación fuera opcional; positiva vigente; anulación/decisión desfavorable con fecha; versión desactualizada; varias solicitudes aplicables y evidencia desconocida. Probar backend directo sin React, preparación obsoleta, cambios de documento, creación/decisión de solicitud concurrentes con aceptación/ejecución/commit, reintento bloqueado y autorización de otros actores. Acreditar que nunca se registra formalización exitosa con pendiente vigente, ni se repiten efectos al resolver el bloqueo. No inventar códigos numéricos ni reglas de agregación: usar catálogo/consumidores verificados y documentar impedimento si falta evidencia. Verificar ERR-01 a ERR-08 y compatibilidad HTTP; un PASS textual no prueba la exclusión concurrente.

Leer la sección «Aprobación previa a formalización» de [la exploración de progreso](../../Exploracion/Exploracion-Progreso-Formalizacion-React.md). Los códigos nuevos del DTO son propuesta contractual: contrastar catálogo y escritores reales, no asignar significados a números legacy sin evidencia.


### Integración aprobada con actividad final (2026-10-24)

Probar cierre habitual Final con formalización válida sin exigir universalmente estado 2/despacho; envío a Gestión con sucesora Normal; y cierre delegado físico con despacho completo por política. Cubrir respuesta obligatoria, solo confirmación, aprobación pendiente, final ausente/ambiguo, response requerido por conector satisfecho con evidencia real y autorización independiente del actor. Verificar cierre sin confirmación electrónica ni entrega física, fallo posterior a formalización y reintento sin repetir documentos. Exigir evidencia HTTP y compatibilidad conforme a ERR-01 a ERR-08.

Leer la sección «Cierre final de Gestión contrastado con el legado» de la exploración principal. Es evidencia estática del legado, no certificación de implementación moderna.


1. Inventariar evidencia y contratos por prompt y commits exactos; elaborar matriz requisito aprobado -> escritor -> consumidor -> prueba -> resultado. Ejecutar recorrido real de preparación, expediente, PDF/firma, formalización, despacho, cierre manual/batch y constancias.
2. Separar evidencia real de proveedores de pruebas con dobles. No declarar firma propia operativa sin verificación del contrato/ambiente autorizado; si falta infraestructura, registrar bloqueo concreto sin PASS ficticio.
3. Probar errores HTTP serializados y flujo React con mensajes de usuario seguros; no limitar aceptación a compilación o prompt-review.
4. Cubrir aislamiento empresa/área, dos actores, edición y aprobación concurrentes, perfil cambiado, recuperación postcommit/XML, estados históricos, límites de datos y duplicación de efectos.
5. Verificar tiempo de respuesta frente a formalización, duración de actividad y tiempo logístico independientes, calendarios y no desplazamiento de reportes por reenvíos. Comprobar consumidores de contexto histórico y descarga pública aplicables.
6. Probar devolución y redespacho con trámite cerrado, historial íntegro, constancias tardías y expediente cerrado pendiente de incorporación.
7. Preparar guía de despliegue/migración aditiva, respaldo, compatibilidad, activación gradual y reversión sin borrar operaciones/evidencias. No ejecutar despliegues productivos por este prompt.
8. Entregar guía frontend y operativa del centro, configuración batch, diagnóstico y pendientes. EMAIL-SERVICE sigue diferido: marcar integración electrónica no entregada, no crear otro motor ni actualizar sus tickets.

## VERIFICACION DE ENTREGA GRADUAL

Verificar preparación 06A/11A sin dependencia ni efectos de formalización: principal solo lectura, corrección externa, sin listado duplicado de adjuntos y confirmación deshabilitada. Después verificar activación real 06/11, revalidación de política/correo y ausencia de duplicación de reglas. La aceptación inicial de 06A/11A no debe esperar este corte final ni los ejecutores 02–05.

## ESCENARIOS ESPECIFICOS DE ACEPTACION

### Seguimiento durable visible en React

Verificar [seguimiento React](../../Exploracion/Exploracion-Progreso-Formalizacion-React.md) con contratos 01, operación 02, aceptación/commit 06 y cierre 09. Probar progreso real, etapas no requeridas/bloqueadas/reconciliación, consulta sin efectos, recarga y navegador nuevo, recuperación sin ID tras timeout, tarea fuera de pendientes, listado autorizado, permisos revocados y separación formalización/cierre/entrega. En React verificar entrada Ver progreso, resumen bajo toolbar, acceso de seguimiento independiente de gate del editor, polling cancelable y no duplicado tabs/parallel, snapshot antiguo/otro ID descartado, offline y error de consulta sin marcar operación fallida. Probar que reintentar cierre no repite firma/documentos y que ninguna confirmación local produce éxito/certificado ficticio. Registrar evidencia de contrato HTTP ERR-01 a ERR-08 y resultados visibles; no certificar runtime por PASS de prompts.


Matriz integral con resultados reproducibles y commits, E2E autorizado con limpieza acotada de datos de prueba, ausencia de secretos, regresión manual, compatibilidad de contratos y lista explícita de limitaciones.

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

