# 02 — Operación durable de formalización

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

Persistencia y coordinación recuperable; no exponer éxito de formalización hasta integrar 06.

## DEPENDENCIAS Y ALCANCE

01 aprobado; los ejecutores documentales se conectan en 03–06.

El alcance de este corte es el descrito aquí; no implementar por anticipado todas las capacidades del paquete. No reabrir decisiones funcionales aprobadas.

## IMPLEMENTACION REQUERIDA

### Aprobación previa: condición de formalización

La aprobación previa puede consultarse desde 06A sin crear operación durable. No fabricar una operación ni activar worker solo para mostrar Pendiente de aprobación. Antes de aceptar/iniciar efectos de formalización, validar mediante regla compartida que no hay solicitudes vigentes pendientes y que la aprobación exigida cubre la versión vigente. Revalidar al ejecutar/reintentar y antes de confirmar con 06. Si cambia aprobación/documento durante trabajo ya aceptado, persistir bloqueo funcional y causa segura; no declarar formalizada, no publicar ni repetir efectos confirmados. Una aprobación posterior no reanuda ciegamente: revalidar snapshot, política, permisos y etapa recuperable. No mantener transacción SQL durante firma/conversión. Diseñar con los escritores de aprobación y edición una protección de concurrencia por respuesta/version para que una nueva solicitud y el commit de formalización no puedan ganar simultáneamente; no basta un GET previo. Documentar soporte real y ampliación focal necesaria si no existe. Probar carreras solicitud/aceptación/worker/commit y recuperación sin duplicar documentos.

Leer la sección «Aprobación previa a formalización» de [la exploración de progreso](../../Exploracion/Exploracion-Progreso-Formalizacion-React.md). Los códigos nuevos del DTO son propuesta contractual: contrastar catálogo y escritores reales, no asignar significados a números legacy sin evidencia.


1. Crear una operación persistida por respuesta/versión con estado, etapa, intentos, correlación, timestamps, motivo seguro y versión de concurrencia. Fijar snapshot de borrador, anexos, perfil de trámite y candidatos autorizados; revalidar permisos y estado de documentos al ejecutar.
2. Una misma clave y payload devuelve la operación; misma clave con intención diferente produce conflicto documentado. Concurrencia por respuesta debe impedir dos formalizaciones activas incompatibles incluso con distintas claves.
3. Reutilizar el número saliente ya asignado. Si hace falta generarlo, identificar el escritor de consecutivos existente y reservar/registrar atómicamente según su contrato; no replicar SQL legacy ni hacer MAX+1. Un número reservado no equivale a respuesta formalizada.
4. Coordinar etapas mediante puertos implementados en 03–06; mientras falte un ejecutor, no activar el flujo completo ni simular su éxito. Persistir avance antes/después del efecto y recuperar tras reinicio.
5. Usar lease/claim persistente o mecanismo durable existente con caducidad y recuperación, no mutex exclusivo en memoria. Resultados externos inciertos requieren reconciliación, no repetición ciega.
6. No mantener transacciones SQL abiertas durante conversión, firma o llamadas externas. Registrar compensaciones y artefactos recuperables sin borrar documentos confirmados.
7. Exponer consulta de operación y reintento autorizado de etapa, con estado y próxima acción seguros. Cancelar una espera HTTP no implica que desaparezca el trabajo ya aceptado.

## ESCENARIOS ESPECIFICOS DE ACEPTACION

### Seguimiento durable visible en React

Implementar los contratos de progreso de 01 y [exploración React](../../Exploracion/Exploracion-Progreso-Formalizacion-React.md): consulta por operationId, recuperación autorizada por respuesta/tarea/intención y listado paginado acotado que no dependa de tareas pendientes ni del navegador. Permitir recuperar tras timeout sin operationId recibido, sin duplicar intención.

Persistir avance de cada etapa y sus dependencias reales con versión creciente, timestamps y causas funcionales seguras; registrar el resultado con la transición local correspondiente. Efecto externo de resultado incierto queda en reconciliación y no se repite ni declara completado por transcurrir tiempo. No hacer de toda la operación una transacción SQL ni mantenerla abierta para conversión/firma.

Snapshot de formalización y proyecciones de cierre/seguimiento deben identificar sus fuentes y frescura; si no hay lectura consistente entre bases, informar desconocido/desactualizado y reconciliar, sin prometer atomicidad global. 06 publica formalización después de commit y 09 es dueño del cierre. Requisitos faltantes/acciones permitidas proceden de reglas backend, no parsing de logs. Distinguir sin operación, etapa no requerida, ejecutor pendiente de integración, bloqueo, fallo recuperable y error al consultar.

Reintento de etapa es comando autorizado, versionado e idempotente: backend elige etapa reejecutable, valida lease y evidencia, nunca acepta una etapa arbitraria para saltar controles. Consultar progreso es lectura sin efectos; cerrar UI o abortar GET no cancela trabajo aceptado. Reutilizar infraestructura durable y workers existentes; operación debe avanzar sin polling del cliente.

Probar recuperación tras reinicio y nuevo navegador, operación completada fuera de pendientes, permisos revocados, filtrado de listado, consultas fuera de orden, efecto confirmado/registro fallido, concurrencia de reintentos y localización tras timeout sin segunda operación. Sanitizar información persistida y serializada según ERR-01 a ERR-08; no exponer excepciones crudas como bloqueos.


Doble clic con claves iguales/distintas, reinicio por etapa, lease vencido, timeout externo incierto, conflicto de snapshot, recuperación sin segundo consecutivo.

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

