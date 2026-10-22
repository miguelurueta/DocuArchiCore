## Context

- Jira issue key: SCRUM-426
- Jira summary: EXPEDIENTE-CORREGIR-CONTROL-ERROR
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-426

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

PROMPT-16-BE-DIAGNOSTICO-ERRORES-CREAR-EXPEDIENTE ROL ESPERADO Actuar como ingeniero backend senior .NET responsable de contratos HTTP, persistencia transaccional y observabilidad. Contrastar el comportamiento real de cada capa y del consumidor frontend, implementar solamente la diferencia necesaria y respaldar las conclusiones con pruebas. No confundir aprobación automática del prompt con validación de la implementación. Objetivo Implementar una corrección quirúrgica en POST /api/gestion-expedientes para que los fallos técnicos incluyan un diagnóstico útil y sanitizado en la respuesta HTTP, consultable desde Network → Response del navegador incluso en IIS/Production con stdout desactivado. Conservar el contrato consumido por el frontend, las reglas de negocio y la atomicidad DB/XML. Esta tarea corrige la capacidad de diagnóstico; no presupone ni resuelve por sí sola la causa del incidente original. Contexto obligatorio Leer Exploracion/DIAGNOSTICO-EXPEDIENTE-CREATE-FAILED.md , relativo a esta carpeta. El intento posterior se realizó en otro equipo con IIS, el 19/10/2026 aproximadamente a las 08:15, mediante POST <http://localhost:5173/DocuArchiApi/api/gestion-expedientes ,> con RequestId 40000007-0005-fe00-b63f-84710c7967bb . Payload compartido: {
  "nombreExpediente": "Prueba",
  "idTipoExpediente": 8,
  "idTipoUnidadDocumental": 1,
  "idInstrumento": 3,
  "fechaExtremaInicial": "2026-10-19",
  "idArea": 46,
  "idCiclo": 4,
  "idFondo": 1,
  "idOrganigrama": 1,
  "idSerie": 23,
  "idUnidadConservacion": 3
} La respuesta contiene message = EXPEDIENTE_CREATE_FAILED , errors[0].Code igual, Field = create y mensajes de usuario genéricos. No se conoce todavía la etapa ni la excepción del intento remoto. Las comprobaciones locales del 18/10 no demuestran el estado del servidor remoto ni el rollback del nuevo intento. No atribuir la causa a permisos, SQL, XML o despliegue sin evidencia. Inspección previa Leer las instrucciones aplicables de cada repositorio y revisar el código vigente antes de editar: MiApp.Services/Service/GestorDocumental/Expedientes/CrearExpedienteUseCase.cs . MiApp.Services/Service/GestorDocumental/Expedientes/CrearExpedienteErrors.cs . MiApp.Repository/Repositorio/GestorDocumental/Expedientes/ExpedienteWriteRepository.cs y resultados de los motores Dapper utilizados. DocuArchi.Api/Controllers/GestorDocumental/Expedientes/GestionExpedientesCreateModelController.cs . MiApp.DTOs/DTOs/Utilidades/AppResponses.cs y DTOs/Errors/AppError.cs . Referencia de almacenamiento: AlmacenarDocumentoUseCase.cs , Errors/StorageErrorResponseFactory.cs , Errors/StorageErrorCatalog.cs dentro de MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental , y su controlador en DocuArchi.Api . Pruebas existentes de creación, contrato y sanitización en DocuArchiCore/tests/TramiteDiasVencimiento.Tests . Consumidor frontend real del POST: cliente HTTP, tipos, normalización de errores, notificaciones y comparaciones por message . Localizar el repositorio real; no asumir que DocuArchiCore.Web contiene ese consumidor. Almacenamiento separa el mensaje técnico sanitizado del mensaje de usuario, pero coloca el primero en message . Adoptar esa separación sin copiar el cambio de significado de message : el controlador actual de expedientes usa ese campo para resolver el HTTP status y algunos consumidores podrían usarlo como código. Contrato aditivo obligatorio Preservar success , message , data , errors , meta.Status , meta.RequestId , los códigos públicos existentes y los estados HTTP. No modificar el contrato de éxito ni los mensajes de validación por esta tarea. Para fallos técnicos, agregar exclusivamente diagnóstico bajo meta.Metadata , ya disponible como Dictionary<string, object?>? en AppMeta : Stage : etapa existente ( authorize , scope , retention , lookup , transaction ). Operation : operación específica cuando se conoce; no inventarla a partir de texto ambiguo. TechnicalCode : código estable que distinga el fallo técnico observado. TechnicalDetail : explicación sanitizada y acotada, útil para diagnóstico. Ejemplo ilustrativo si se confirma un fallo de inserción; no representa la causa del incidente: {
  "success": false,
  "message": "EXPEDIENTE_CREATE_FAILED",
  "data": null,
  "meta": {
    "Status": "error",
    "RequestId": "<request-id>",
    "Metadata": {
      "Stage": "transaction",
      "Operation": "insert-expediente",
      "TechnicalCode": "EXPEDIENTE_INSERT_FAILED",
      "TechnicalDetail": "No fue posible insertar el expediente: <detalle sanitizado>."
    }
  },
  "errors": [{
    "Type": "Infrastructure",
    "Code": "EXPEDIENTE_CREATE_FAILED",
    "Message": "No fue posible crear el expediente.",
    "UserMessage": "No fue posible crear el expediente.",
    "Field": "create"
  }]
} El ejemplo omite otros campos de meta por brevedad; no eliminarlos. No exigir actualizar el frontend para continuar creando expedientes o mostrando errores. Verificar consumidores estrictos que rechacen metadata antes de declarar compatibilidad. Network debe mostrar el diagnóstico sin cambios frontend; un console.error explícito es opcional y no debe confundirse con el objetivo backend ni añadirse a interceptores globales sin necesidad. Cambios de implementación Extender la fábrica de errores de creación con contexto diagnóstico opcional, manteniendo las llamadas y respuestas actuales sin contexto. Transportar la etapa y la operación fallida desde su origen. Distinguir apertura de conexión, inicio de transacción, lectura/bloqueo de consecutivo, inserción del expediente, actualización del consecutivo, auditoría, inicialización XML y commit cuando corresponda. Usar códigos/contexto estructurado; no clasificar leyendo mensajes libres. Examinar los resultados Dapper que hoy se sustituyen por EXPEDIENTE_LOOKUP_FAILED , EXPEDIENTE_INSERT_FAILED , EXPEDIENTE_SEQUENCE_UNAVAILABLE , EXPEDIENTE_SEQUENCE_UPDATE_FAILED y EXPEDIENTE_LOG_FAILED . Conservar el detalle original disponible para logging interno y derivar una versión pública sanitizada. Si la capa inferior ya lo perdió, explicitar la limitación y corregir solamente el tramo necesario, sin refactorizar globalmente el motor. Para excepciones no clasificadas, devolver un diagnóstico sanitizado con etapa real y código de fallback. No presentar el código genérico repetido como si fuera la causa. Preservar la excepción original y su cadena al envolverla. Mantener el logging estructurado correlacionado por RequestId, etapa, operación y código técnico. Los errores secundarios de rollback/compensación deben registrarse sin ocultar la excepción principal ni afirmar rollback exitoso si falló. No introducir un nuevo sistema global de logging en este cambio. Revisar el catch (UnauthorizedAccessException) global: también puede capturar fallos de filesystem y etiquetarlos como autorización de alcance. Documentar y probar la distinción; si se corrige, conservar 403 para denegaciones de autorización reales y tratar el acceso a archivos fallido como infraestructura 500. Declarar este ajuste semántico explícitamente en la entrega. Sanitizacion Reutilizar el patrón existente de almacenamiento tras revisar sus límites. No asumir que sus expresiones regulares cubren todos los formatos. Evitar una dependencia de dominio innecesaria; extraer utilidad mínima compartida solo si está justificado y no cambia las respuestas de almacenamiento. El diagnóstico público no debe incluir credenciales, cadenas de conexión, tokens, cookies, SQL completo, rutas físicas absolutas, stack traces ni datos personales o valores del payload provenientes de mensajes del proveedor. Preferir códigos del proveedor y descripciones controladas cuando no se pueda asegurar la sanitización. Filtrar antes de truncar y limitar TechnicalDetail a 300 caracteres, con fallback útil para detalles vacíos. No devolver ex.ToString() ni InnerException serializada. No ex.Message crudo hacia frontend; usar exclusivamente el detalle sanitizado y conservar UserMessage para la presentación al usuario. No registrar tokens, passwords, connection strings, contenido documental ni SQL sensible. La preservación de la causa original en memoria no autoriza registrar secretos: revisar también los mensajes de excepción enviados al logger y aplicar redacción cuando contengan esos datos. La metadata debe funcionar en Production: no depender de DeveloperExceptionPage, cambiar el entorno a Development, activar stdout ni publicar excepciones sin filtrar. PRUEBAS OBLIGATORIAS Y CRITERIOS DE ACEPTACION Ejecutar build de los proyectos afectados, pruebas unit y pruebas focal de contrato, catálogo de errores, controlador, repositorio y sanitización. Registrar comandos y resultados reales. Antes de añadir una prueba E2E, ejecutar e2e:inventory en Tools/e2e-agent/ , registrar evidencia del inventario y reutilizar o extender el escenario existente cuando corresponda. La prueba HTTP descrita abajo debe cubrir el flujo completo aplicable en un entorno de pruebas; si falta acceso al servidor o al consumidor, registrar la limitación y no presentarla como ejecutada. Pruebas de contrato serializado: conservar casing y valores existentes; añadir Metadata en fallo técnico; éxito y validaciones sin cambios. Pruebas de fallos controlados en consulta y transacción: etapa, operación y código correctos; distinguir inserción, auditoría y XML sin depender de un mensaje genérico. Pruebas de sanitización con secretos, rutas Windows/UNC/Unix, SQL, stack traces, valores sensibles, mensajes vacíos y largos. Verificar también el detalle de errores anidados utilizado para construir la respuesta. Pruebas del controlador: conservar 201/400/403/404/422/500 según el contrato; el diagnóstico no debe alterar la resolución del estado HTTP. Pruebas de rollback y compensación aplicables: no introducir persistencia parcial; errores secundarios no sustituyen la causa original. Revisar el consumidor frontend y documentar archivos/evidencia de compatibilidad. Si no está accesible, declarar pendiente esa verificación, sin afirmar compatibilidad absoluta. Ejecutar una prueba HTTP de fallo controlado en entorno de pruebas con configuración Production y stdout desactivado. Correlacionar respuesta y log por RequestId. Verificar en Network que el diagnóstico llega sin reemplazar el mensaje mostrado al usuario. La reproducción real del payload histórico requiere el usuario/contexto y despliegue correctos; no usar IDs históricos como fixtures universales ni provocar fallos destructivos en producción. No afirmar resuelto el incidente original solamente porque ahora hay metadata. RESTRICCIONES CRITICAS Conservar el controlador en la ruta canónica DocuArchi.Api/Controllers/<Dominio>/<Componente>/ , que en este caso es DocuArchi.Api/Controllers/GestorDocumental/Expedientes/ . No crear un endpoint paralelo para diagnosticar este fallo. Mantener [ApiController] , [Authorize] , la ruta HTTP y el contrato AppResponses<T> . No SQL en controller; no acceso directo a repositorios desde controller; delegar a service/use case. Conservar el patrón ErrorCatalog, ErrorDescriptor y ErrorResponseFactory existente de creación, extendiéndolo de forma compatible y con pruebas de catálogo. No duplicar el catálogo de almacenamiento. El repositorio debe mantener DapperCrudEngine + QueryOptions y sus capacidades transaccionales existentes. No introducir Entity Framework. Prohibido SQL concatenado; mantener consultas parametrizadas. Actualizar Swagger/OpenAPI del POST existente con ejemplos de request, response success/error, metadata diagnóstica y códigos HTTP. La metadata no altera por sí sola el status ni exige un endpoint nuevo. En logs estructurados conservar requestId , usuarioId cuando se haya resuelto, stage , operation , durationMs , errorCode y metaStatus . No inventar identidad si falla authorize ni colocar datos del usuario en metadata pública. El código público y el técnico deben poder distinguirse. No modificar esquemas, catálogos, reglas de retención, payload de creación, endpoint de edición, API de almacenamiento, permisos de carpetas productivas ni configuración IIS por defecto. No activar logging de emergencia como solución permanente. Cualquier ampliación indispensable debe sustentarse con evidencia concreta. DOCUMENTACION TECNICA Por ser un FIX, ubicar documentacion existente y actualizar documentacion existente del componente antes de crear documentos duplicados. Comenzar por Docs/Architecture/Expediente/ y su exploración enlazada. La convención para un expediente documental de cambio es Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/ ; reemplazar los marcadores por el dominio, componente y ticket reales, sin inventar un SCRUM. Si falta una ubicación indispensable y no puede inferirse del repositorio o de esta ruta indicada, solicitar ruta al usuario mientras se continúa el trabajo independiente. Actualizar en el expediente documental existente, o crear cuando falten en la ubicación confirmada: 01-Resumen.md : problema, alcance y diferencia entre diagnóstico y causa raíz. 02-Cambios-Tecnicos.md : capas afectadas y documentación de funciones, parametros, retorno y errores; incluir propagación y sanitización del contexto técnico. 05-Pruebas.md : comandos, resultados, evidencia HTTP y limitaciones. 05-Contratos-Api.md : contrato aditivo, estados HTTP, ejemplos y compatibilidad de serialización. 06-Documento-Tecnico-Frontend.md : consumidores revisados, uso de UserMessage, inspección en Network y compatibilidad de Metadata. Diagramas/01-Casos-De-Uso.md , Diagramas/02-Secuencia.md , Diagramas/03-Estados.md y Diagramas/04-Clases.md : actualizar diagramas Mermaid existentes con el flujo afectado; crear representaciones breves donde no existan. Reflejar captura, sanitización, respuesta y rollback sin rediseñar el dominio. Actualizar la exploración con la mejora de observabilidad y sus evidencias, sin marcar resuelto el incidente histórico mientras falte su reproducción causal. ENTREGABLE FINAL Implementación mínima, pruebas relevantes ejecutadas y resultado, ejemplo real de respuesta sanitizada, revisión de compatibilidad frontend y lista de limitaciones pendientes. Identificar repositorios/archivos cambiados y cualquier ajuste semántico de status. Distinguir claramente la mejora de diagnóstico de la investigación de la causa raíz del incidente.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Al construir APIs, implementar y probar ERR-01..08 de Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md; incluir estas obligaciones en traspasos a repos hermanos.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-426-expediente-corregir-control-error.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

Topology template: none

Allowed topology templates:
- none
- dto-service-api-core

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Final integration PR: https://github.com/miguelurueta/DocuArchiCore/pull/718

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.Repository | implementation | repo_build | none | causa preservada y regresión transaccional verificada |
| 2 | MiApp.Services | implementation | repo_build | MiApp.Repository | contrato aditivo, sanitización y logs correlacionados |
| 3 | DocuArchi.Api | implementation | repo_build | MiApp.Repository, MiApp.Services | OpenAPI real y respuesta HTTP Production |
| 4 | DocuArchiCore | final_integration | full_reconstruct | MiApp.Repository, MiApp.Services, DocuArchi.Api | pruebas ejecutadas, revisión ERR-01..08 y evidencia vigente |

## Decisiones y requisitos trazables

El diseño técnico detallado, las rutas y sus alternativas se registran en [refinement.md](refinement.md), D-01..D-08, y se vinculan con RQ-01..RQ-08 de la especificación. Estado: diseño y tareas revisados por el usuario; continuación autorizada. Evidencias de implementación en el informe SCRUM-426.

| Decisión | Solución | Límite y evidencia requerida |
|---|---|---|
| D-01 / RQ-01 | Extensión opcional de la fábrica existente hacia `meta.Metadata` | El controlador sigue resolviendo HTTP por `message`; probar 201/400/403/404/422/500 y serialización real. |
| D-02 / RQ-02 | Conservar `QueryResult.Cause` y el detalle disponible en la cadena interna | Reutilizar la propiedad interna existente, sin cambiar DTOs; verificar fallos devueltos y excepciones lanzadas. |
| D-03 / RQ-03 | Contexto de operación desde el repositorio y causas secundarias separadas | Mantener bloqueo, orden y parámetros de escritura; comprobar rollback/compensación. Commit incierto exige verificar persistencia. |
| D-04 / RQ-04 | Proyección de detalle a vocabulario controlado antes de limitar 300 caracteres | El patrón regex de almacenamiento no cubre texto personal arbitrario; no modificar almacenamiento. Probar secretos y causas anidadas. |
| D-05 / RQ-05 | Respuesta y log comparten contexto seguro y RequestId | Capturar también la excepción que recibe el logger para comprobar que no se filtra su cadena. |
| D-06 / RQ-06 | Distinguir autorización real de acceso a XML | Cambia explícitamente un falso 403 de filesystem a infraestructura 500; probar ambas ramas por HTTP. |
| D-07 / RQ-07 | Interfaces/DI/endpoint existentes; OpenAPI y compatibilidad del consumidor | Sin nuevos registros en Program.cs, controladores paralelos ni cambio React. |
| D-08 / RQ-08 | Reutilizar pruebas focales, Kestrel Production y MySQL aislado; inventario E2E previo | Distinguir HTTP con dobles, integración MySQL y live E2E; no afirmar incidente remoto corregido. |

## Contrato de errores

Aplicabilidad: API existente, `existing_api_errors`, ERR-01..08. Se conservan los demás campos de AppResponses, el casing configurado y los códigos públicos.

```json
{
  "success": false,
  "message": "EXPEDIENTE_CREATE_FAILED",
  "data": null,
  "errors": [{ "Type": "Infrastructure", "Code": "EXPEDIENTE_CREATE_FAILED", "Field": "create", "Message": "No fue posible crear el expediente.", "UserMessage": "No fue posible crear el expediente." }],
  "meta": { "Status": "error", "RequestId": "request-correlacionado", "Metadata": {
    "Stage": "transaction", "Operation": "insert-expediente", "TechnicalCode": "EXPEDIENTE_INSERT_FAILED",
    "TechnicalDetail": "No fue posible insertar el expediente."
  } }
}
```

Ejemplo de diseño; no acredita ejecución. Metadata solo en fallo técnico. Los campos no disponibles no se inventan. No se registra SQL, alias, payload, rutas, usuario nominal ni identificaciones en diagnóstico público. Logs incluyen UsuarioId solo cuando fue resuelto, además de RequestId, Stage, Operation, TechnicalCode, ErrorCode, DurationMs y MetaStatus.

## Compatibilidad y alcance de rutas

Antes de modificar se inspeccionaron `CrearExpedienteErrors.cs`, `CrearExpedienteUseCase.cs`, `ExpedienteWriteRepository.cs`, `DapperCrudEngine.cs`, `AppResponses.cs` y el controlador canónico. Las funciones públicas de servicio y repositorio conservan sus interfaces. La excepción contextual propuesta deriva de `InvalidOperationException`; se revisarán los tests que asumen tipos exactos de excepción interna.

Consumidor: `D:/imagenesda/React/DocuArchiCore.react/src/modules/gestionExpedientes/services/gestionExpedientes.service.ts`, `utils/gestionExpedientesError.ts` y `src/shared/api/appResponseError.ts`. Este último prioriza `errors[].UserMessage`, no meta.Metadata. La compatibilidad estática observada requiere prueba del normalizador con la respuesta aditiva; el recorrido visual del navegador permanece pendiente hasta ejecutarlo. Las discrepancias previas sobre longitud/obligatoriedad del nombre no se corrigen en este ticket.

La documentación principal del componente ya existe en `Docs/GestorDocumental/Expedientes/Core/SCRUM-401-crear-expediente/`. Se actualizarán sus referencias y la exploración `Docs/Architecture/Expediente/Exploracion/DIAGNOSTICO-EXPEDIENTE-CREATE-FAILED.md`; se añadirá un informe de SCRUM-426 al mismo expediente para conservar trazabilidad sin duplicar toda la documentación.

## Revisión inicial y riesgos abiertos

- No se requiere DDL ni un nuevo modelo de tabla; no corresponde pedir un esquema para esta corrección.
- No se crea interfaz/DI para una proyección pura de errores: no introduce recursos ni dependencias externas. La clasificación de proveedor debe permanecer en el límite adecuado y verificarse al revisar código.
- El lookup y la retención se comparten con otras operaciones. La preservación de causa no debe alterar sus códigos públicos; incluir regresión de edición y retención.
- La base de datos y el filesystem no forman una transacción distribuida. Preservar compensación; registrar fallo secundario sin afirmar rollback exitoso.
- Una excepción durante cierre/disposición de recursos tampoco debe ocultar la principal; revisar expresamente el cambio adelantado.
- No se ha reproducido el incidente remoto de IIS del 19/10/2026. No usar su payload/IDs como fixture universal ni introducir fallos en producción.

## Secuencia de ejecución y aceptación

1. Registrar reconstrucción del workspace con `SyncMode none`, indicando el árbol local y sus cambios adelantados.
2. Consolidar discovery, requisitos, diseño, tareas y matriz de impacto; revisar OpenSpec antes de implementar.
3. Ajustar la implementación local a las decisiones revisadas, sin tomarla como solución aprobada por existir.
4. Ejecutar pruebas focales, contrato HTTP Production sin consola, persistencia MySQL aislada y compatibilidad del consumidor; documentar limitaciones de E2E/servidor histórico.
5. Build, OpenAPI, revisión arquitectónica ERR-01..08 con evidencia ejecutada y SHA256, documentación y PR Composition Strategy consistentes.
6. Publicación proporcional, CI, merge y archivo solo tras cumplir los gates. El workaround de visibilidad se limita a ventanas autorizadas y restaura PRIVATE.

## Ajuste indispensable de seguridad compartida

Al preservar causas en retención, su consumidor existente `MiApp.Services/Service/GestorDocumental/InstrumentosArchivisticos/InstrumentoArchivisticoRetencionService.cs` recibiría una cadena más detallada. Su catch genérico deja de pasar `ex` a ILogger y registra únicamente el tipo. No cambia su respuesta pública ni introduce diagnóstico nuevo en esa API. `Service_PreservedRepositoryCauseDoesNotLeakToLoggerOrChangeResponse` compara JSON con/sin causa y revisa el argumento Exception del logger. Se trata del tramo indispensable de D-02/D-05, sin migración general.

Los diagramas existentes incorporan las cuatro vistas Mermaid requeridas, conservando CODE-REF y reflexión de firmas. La prueba documental se adapta para exigir una vista del tipo correcto y fences balanceados; se conserva la comprobación del UML anterior.

## Cobertura E2E adicional solicitada por QA

La tarea 6.7 agrega `Tools/e2e-agent/run-scrum426-real.cjs`, `src/scrum426ReadCatalog.ps1` y `test/scrum426ExpedienteDiagnostics.live.e2e.test.js`, reutilizando login, HTTP, validación de fixtures y lector MySQL existentes. JWT emitido por login real, API Production completa sin overrides de DI, DDL real y catálogos proyectados en Docker MySQL5.7. Se ejecutaron siete escenarios de control/fallo/recuperación; evidencia en el expediente documental existente, `evidencias/scrum426/live-diagnostics.json`. No hay cambios funcionales adicionales. El historial de correcciones de preparación no se oculta. El ciclo anterior live de SCRUM-427 sigue siendo regresión funcional, distinto de esta prueba específica.

La selección CI anterior cayó en el manifiesto heredado de fix-scrum-391 por faltar un manifiesto propio; debe fijarse una unidad de validación SCRUM-426 con los commits reales antes de integrar Core. No alterar el workflow ni omitir ese gate para ocultarlo.
