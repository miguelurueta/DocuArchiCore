# 01 — Contratos, estados y permisos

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

Contrato base y decisiones técnicas versionadas; no ejecutar todavía formalización ni cierre.

## DEPENDENCIAS Y ALCANCE

Ninguna; leer exploraciones antes de diseñar.

El alcance de este corte es el descrito aquí; no implementar por anticipado todas las capacidades del paquete. No reabrir decisiones funcionales aprobadas.

## IMPLEMENTACION REQUERIDA

### Aprobación previa: condición de formalización

Definir aprobación como dimensión previa e independiente de operationId: la preparación puede mostrar Pendiente de aprobación aunque no exista operación de formalización. Publicar requerimiento de aprobación, solicitudes vigentes aplicables, decisión, referencia/version del documento evaluado, vigencia, impedimentos y capacidad de formalizar. Identificadores/casing y estados públicos se acuerdan tras inventario real. Diferenciar no requerida, requerida sin solicitar, pendiente, aprobada vigente, decisión desfavorable/anulada y aprobación desactualizada/desconocida sin confundirlas con etapas de PDF. Una solicitud vigente sin resolver bloquea formalización aunque la política no obligara inicialmente a solicitarla. Si la política exige aprobación, no tener solicitud no habilita formalización. Fecha de decisión no prueba aprobación: la anulación legacy también la registra. Mapear decisiones y agregación de múltiples aprobadores desde reglas verificadas; no inventar unanimidad o mayoría. Si falta evidencia de decisión/vigencia/version requerida, devolver impedimento seguro. Las consultas son sin efectos; aplicar ERR-01..08 y pruebas HTTP/compatibilidad.

Leer la sección «Aprobación previa a formalización» de [la exploración de progreso](../../Exploracion/Exploracion-Progreso-Formalizacion-React.md). Los códigos nuevos del DTO son propuesta contractual: contrastar catálogo y escritores reales, no asignar significados a números legacy sin evidencia.


### Integración aprobada con actividad final (2026-10-24)

Definir matriz por circuito: cierre habitual Final, envío a Gestión Normal y cierre delegado centro/batch. No exigir universalmente ESTADO_RESPUESTA=2 ni despacho para Final. Mantener campos y fechas de ra_respuesta_radicado compatibles con sus escritores/lectores: formalización ASMX escribe estado 0 y sobrecarga WebForms estado 1; no normalizar masivamente. Backend resuelve política y actividad final; React no puede escoger un circuito para eludir requisitos.

Leer la sección «Cierre final de Gestión contrastado con el legado» de la exploración principal. Es evidencia estática del legado, no certificación de implementación moderna.


1. Identificar consumidores HTTP y persistencia antes de proponer rutas. Producir OpenAPI y DTOs compartidos para preparación, operación, formalización, despacho, seguimiento y cierre; distinguir contratos propuestos de endpoints efectivamente implementados.
2. Definir identificadores de respuesta, operación, documento/versión, despacho, intento anterior y tarea; tenant/alias/actor se resuelven por servidor, nunca desde datos autoritativos del cliente. Lectura autorizada por empresa y área, con paginación y límites.
3. Separar estados de formalización, Workflow, logística y evidencia. Mapear legacy 0..7 por recorrido: 4 es número saliente generado; 1 puede ser formalizada pendiente de despacho; 2 despacho; 3 archivo físico; 5 confirmación de solicitud; 6 archivo de trámite; 7 traslado. No convertirlos en un enum universal.
4. Separar FECHA_RESPUETA, FECHA_FIN, fechas de despacho/entrega. Reutilizar calendario moderno sin equiparar cálculo de vencimiento a duración. Inventariar reportes, acceso público y contexto histórico afectados.
5. Diseñar autorización del centro/batch distinta de permisos de guía. Mantener actor real y responsable separados, alcance por empresa/área, identidad técnica y denegación por defecto.
6. Diseñar historial explícito reutilizando ra_guia_interna; no reutilizar ra_respuesta_envia_entidades (traslados). Verificar relaciones auxiliares y metadatos reales antes de aprobar nuevas tablas.
7. Publicar matriz operación -> permiso -> estado previo -> precondiciones -> efecto -> error -> lector/escritor responsable. Definir migración aditiva, índices, versiones y estrategia compatible para MEDIO_ENVIO histórico vacío; no clasificar todos los NULL como físico.

## CONTRATO DE PREPARACION DEL FORMULARIO — ACTUALIZACION 2026-10-24

Aplicar la sección «Política del formulario de formalización y corrección del correo» de la exploración. Este corte define contratos; 06A implementa preparación y 11A su carga React; 06 implementa confirmación/formalización y 11 la integra después. Mantener las dependencias de 02–05 para la operación, expediente y documento firmado.

Definir un contrato de preparación que entregue respuesta/radicado/tarea autorizados, destinatario, vencimiento, referencia/versionado de preparación, firmantes permitidos con identificador/nombre/cargo, selección inicial justificada, tipos de respuesta activos, correo principal registrado de solo lectura separado de copias. No incluir listado/cantidad de adjuntos en la carga: se gestionan en otra sección y se validan al formalizar. Para cada opción (envío electrónico, firma digital del documento y centro de envío), expresar valor inicial, aplicabilidad, obligatoriedad, posibilidad de edición y razón funcional. Son requisitos semánticos: fijar nombres, tipos, nulabilidad y casing en OpenAPI tras contrastar el contrato real.

Inventariar y reutilizar servicios detrás de las consultas existentes de correo del remitente, firmas autorizadas/orquestadas, tipos de respuesta, estructura por tarea y adjuntos. No invocar controllers desde servicios ni duplicar acceso a datos. La consulta de correo necesita plantilla y destinatario externo; la de firmas orquestada requiere solicitud de aprobación positiva. Resolver esos datos desde la respuesta autorizada y contemplar explícitamente el caso sin solicitud de aprobación, sin fabricar IDs. Inspeccionar SolicitaEstructuraRespuestaIdTareaRepository, RaRespuestaRadicado y el mapper React: propiedades del modelo no equivalen a columnas proyectadas ni campos publicados. Verificar SystemPlantillaRadicadoIdPlantilla, CodigoDestExterno e IdSolicitudesAprobacionResp; completar el contrato necesario de forma compatible.

Definir selección inicial de firmante mediante las fuentes vigentes: permisos, aprobación cuando exista y último firmante del formato cuando siga autorizado. No seleccionar al actor ni el primer elemento por conveniencia. Si no hay candidato inequívoco, requerir selección autorizada; si no hay ninguno, informar bloqueo. El certificado default de 05 no constituye un firmante default ni concede autorización.

El contrato de confirmación acepta decisiones del usuario e identificadores válidos, no banderas que concedan permisos. Diseñar referencia/versionado de preparación y tratamiento explícito de conflictos; backend recalcula autorización y política conforme a la versión acordada. No cambiar decisiones silenciosamente ante configuración concurrente.

La corrección o captura del correo principal corresponde a la gestión autorizada del tercero/solicitante o radicación. No definir permiso de corrección por notificación ni recibir reemplazos desde el formulario. Si falta o es inválido, informar bloqueo del canal electrónico; si la consulta falla, no presentarlo como ausencia. Tras corrección externa, recargar preparación; 06 detecta cambios relevantes del principal antes de confirmar y exige revisión. Copias separadas no reemplazan principal. No incluir correos en diagnóstico técnico ni logs generales.

Contrato de preparación 06A independiente de operación durable 02 y ejecutores 03–05. Definir versión/referencia verificable sin exigir crear operaciones al leer. Entregar primero este contrato y su documentación a 06A/11A, dejando confirmación como capacidad posterior no disponible. No fingir endpoints. La matriz exacta de casillas se verifica en 06A contra fuentes reales, compartiendo resolvedor con 06.

La firma digital del PDF es distinta del correo certificado; ausencia de obligación no implica permiso para escoger una opción. La confirmación de entrega sigue separada del cierre y EMAIL-SERVICE permanece diferido.

## ESCENARIOS ESPECIFICOS DE ACEPTACION

### Seguimiento durable visible en React

Definir en OpenAPI el seguimiento durable descrito en [exploración React](../../Exploracion/Exploracion-Progreso-Formalizacion-React.md). Contratos propuestos, no endpoints acreditados: aceptación con operationId/version y resultado distinguible de formalización completa; consulta por operación; localización por respuesta/tarea o intención idempotente tras timeout; listado paginado autorizado de operaciones recuperables, incluidas tareas terminadas. Reutilizar endpoints equivalentes si existen tras inventario de colisiones.

El snapshot público contiene identidad de operación/respuesta/tarea, versión ordenable, estado de formalización, etapas con código estable, estado y fechas reales, requisitos faltantes con código/mensaje funcional, acciones permitidas, última actualización y correlación. Mantener estado de cierre y seguimiento separados, sin convertir entrega pendiente en formalización incompleta. Concretar casing/enums, estados no iniciado/en curso/completo/no requerido/bloqueado/fallo recuperable/reconciliación según modelo real; no inventar progreso porcentual. Definir origen y consistencia de cada campo entre bases, semántica sin operación, expiración/retención, estado desconocido y errores HTTP. Proteger consultas/listado por objeto/empresa/área y permisos vigentes después del cierre, sin filtrar datos por ID adivinado. El GET no formaliza, reintenta, crea asociaciones ni modifica Workflow. Aplican ERR-01 a ERR-08 y pruebas de contrato serializado y compatibilidad.


Contratos serializados y mapping legacy; acceso cruzado denegado; diferencia de actores; fechas independientes; matriz con cada operación y propietario de implementación.

Agregar contratos serializados de preparación con y sin aprobación, correo ausente frente a consulta fallida, firmante inicial no autorizado, opciones obligatorias/opcionales/no aplicables, principal de solo lectura, corrección externa autorizada y conflicto de versión. Verificar compatibilidad de consumidores existentes y nulabilidad/casing del mapper React. Documentar dueño de implementación de cada campo; ejemplos contractuales no acreditan endpoints operativos.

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

