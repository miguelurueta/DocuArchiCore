## Context

- Jira issue key: SCRUM-329
- Jira summary: ACTUALIZACION-RADICACION-ENTRANTE-TIPO-ENVIO
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-329

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

PROMPT ARQUITECTONICO - Backend Radicacion Core BE 06 - Corregir fuente de tipo modulo envio en registro de radicacion ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ ROL ESPERADO ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Actua como Arquitecto Backend .NET senior especializado en: migracion legacy VB/WebForms hacia API .NET moderna; paridad funcional legacy sin copiar implementacion insegura; radicacion documental entrante; reglas de negocio transaccionales; arquitectura Controller -> Service -> Repository; separacion entre parametros de frontend y reglas canonicas de backend; DapperCrudEngine, QueryOptions y consultas parametrizadas; contratos AppResponses<T> ; pruebas unitarias y de regresion; observabilidad y errores funcionales sanitizados. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ OBJETIVO ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Corregir la decision que determina si el registro de radicacion debe insertar en: ra_rad_estados_modulo_radicacion La fuente canonica debe ser: tipo_doc_entrante.util_tipo_modulo_envio resuelta por backend desde el tipo documental/tramite, no el parametro enviado por frontend: tipoModuloRadicacion El parametro del frontend puede permanecer como dato de entrada compatible o fallback tecnico, pero no debe sobreescribir la configuracion persistida del tramite cuando util_tipo_modulo_envio exista y sea mayor que cero. Motivo funcional: la radicacion real depende del tipo documental/tramite configurado en backend; el frontend no debe decidir si se registra estado en modulo radicacion; el legacy determina esta regla consultando tipo_doc_entrante.util_tipo_modulo_envio ; el flujo actual puede fallar si el front envia tipoModuloRadicacion = 1 y backend ya resolvio util_tipo_modulo_envio = 2 o 3 . Este prompt tambien debe dejar creada la prueba E2E de regresion para este bug. La prueba E2E pertenece al alcance del prompt, pero solo debe ejecutarse despues de aplicar la correccion de la policy y despues de confirmar que el ambiente autorizado permite radicacion real. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ RESTRICCIONES CRITICAS ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Estas restricciones son obligatorias y bloqueantes: no crear endpoints nuevos; no cambiar contrato publico salvo que una prueba demuestre necesidad real; no aceptar que frontend gobierne la decision de insertar ra_rad_estados_modulo_radicacion ; no usar tipoModuloRadicacion como fuente primaria cuando exista util_tipo_modulo_envio ; no romper compatibilidad con requests actuales; no eliminar tipoModuloRadicacion del DTO sin analisis de impacto frontend; no mover logica de negocio al controller; no duplicar reglas de decision en varios archivos; no introducir SQL concatenado; no interpolar valores de usuario, claims, ids, alias ni filtros dentro de SQL; no registrar JWT, Authorization , passwords, connection strings, contenido documental ni SQL sensible; no exponer excepciones crudas al frontend; no ejecutar radicacion real como parte de pruebas unitarias; no cambiar tablas ni migraciones de base de datos para esta correccion. Controller boundary obligatorio aunque no se espera controller nuevo: los controllers no deben ejecutar SQL; los controllers no deben acceder directo a repositories; los controllers deben validar claims y delegar a service/use case; si se toca un controller existente, debe conservar [ApiController] ; si se toca un controller existente, debe conservar [Authorize] ; si se toca documentacion Swagger/OpenAPI, debe aclarar que tipoModuloRadicacion no es la fuente canonica de la regla. Patron de errores obligatorio si se modifica flujo publico o contrato API: usar ErrorCatalog cuando exista en el dominio; usar ErrorDescriptor cuando exista en el dominio; usar ErrorResponseFactory cuando exista en el dominio; exigir Sanitizacion de errores antes de retornar respuesta publica; errores y metadata deben incluir requestId ; errores y metadata deben incluir Code ; errores y metadata deben incluir UserMessage ; errores tecnicos internos deben quedar en logs sanitizados, no en el contrato publico. Observabilidad minima si se toca service/repository: registrar o preservar requestId ; registrar o preservar usuarioId ; registrar o preservar durationMs ; registrar o preservar errorCode ; registrar o preservar metaStatus ; registrar operacion Radicacion.Registro.Policy.TipoModuloEnvio ; no registrar tokens; no registrar JWT; no registrar Authorization ; no registrar passwords; no registrar connection strings; no registrar contenido documental; no registrar SQL sensible. Regla critica: Si citaEstructuraTipoDoEntrante.util_tipo_modulo_envio > 0,
ese valor manda sobre request.tipoModuloRadicacion. Fallback permitido: Usar request.tipoModuloRadicacion solo si backend no pudo resolver
util_tipo_modulo_envio o si llega en cero/null por compatibilidad historica. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ RUTAS CANONICAS ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Rutas canonicas esperadas para componentes existentes o modificados: DocuArchi.Api/Controllers/<Dominio>/<Componente>/
MiApp.DTOs/DTOs/<Dominio>/<Componente>/
MiApp.Models/Models/<Dominio>/<Componente>/
MiApp.Services/Service/<Dominio>/<Componente>/
MiApp.Repository/Repositorio/<Dominio>/<Componente>/
DocuArchiCore/tests/<Modulo>.Tests/ Rutas fisicas canonicas esperadas: DocuArchi.Api\Controllers\Radicacion\Tramite\RadicacionController.cs
MiApp.Services/Service/Radicacion/Tramite/RegistrarRadicacionEntranteService.cs
MiApp.Repository/Repositorio/Radicador/Tramite/RegistrarRadicacionEntranteRepository.cs
MiApp.Repository/Repositorio/Radicador/Tramite/RegistroRadicacionPolicyService.cs
MiApp.DTOs/DTOs/Radicacion/Tramite/RegistrarRadicacionEntranteDtos.cs
MiApp.Models/Models/Radicacion/TipoTramite/TipoDocEntrante.cs
DocuArchiCore/tests/TramiteDiasVencimiento.Tests/ Ruta fisica canonica del controller: DocuArchi.Api\Controllers\Radicacion\Tramite\RadicacionController.cs Ruta API existente afectada indirectamente: POST /api/radicacion/tramite/registrar-radicacion-entrante No crear rutas API nuevas. Si la ruta real del controller difiere, ubicarla con busqueda en repo y documentar la ruta fisica final antes de modificar codigo. Ruta legacy de referencia funcional: D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\ Archivos legacy relevantes: radicador/Class_tipo_doc_entrante.vb
radicador/ClassRadicador.vb
radicador/Class_ra_rad_estados_modulo_radicacion.vb
RadicadorSimplificado/Class_ra_radicacion_simplificada.vb
workflow/ClassWorkflow.vb ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ DOCUMENTACION TECNICA OBLIGATORIA ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Crear o actualizar documentacion tecnica en: Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/
Docs/Radicacion/Tramite/Core/BE-06-fuente-tipo-modulo-envio-radicacion/
Docs/Architecture/Radicacion/Core/BE-06-fuente-tipo-modulo-envio-radicacion/ Ruta obligatoria de documentacion tecnica: Docs/Architecture/Radicacion/Core/BE-06-fuente-tipo-modulo-envio-radicacion/ Archivos obligatorios: 01-Resumen.md
02-Cambios-Tecnicos.md
03-Funciones.md
04-Paridad-Legacy.md
05-Contratos-Api.md
05-Pruebas.md
06-Documento-Tecnico-Frontend.md
Diagramas/01-Casos-De-Uso.md
Diagramas/02-Secuencia.md
Diagramas/03-Estados.md
Diagramas/04-Clases.md
Diagramas/05-Decisiones.md La documentacion debe explicar: ubicar y actualizar documentacion existente relacionada si ya existe; si no existe documentacion relacionada, dejar constancia explicita; que tipoModuloRadicacion viene del frontend; que util_tipo_modulo_envio viene de tipo_doc_entrante ; que la regla de negocio debe obedecer a backend/base de datos; por que tipoModuloRadicacion queda como fallback y no como autoridad; impacto esperado sobre ra_rad_estados_modulo_radicacion ; casos util_tipo_modulo_envio = 1 , 2 , 3 y 0/null . 03-Funciones.md debe documentar funciones, parametros, retorno y errores. Por cada funcion tocada debe incluir: nombre completo; ruta fisica; parametros; retorno; errores funcionales; excepciones controladas; dependencias externas; decision de negocio aplicada. 05-Contratos-Api.md debe documentar: endpoint existente afectado; request actual; response actual; campos sin cambio; aclaracion de compatibilidad sobre tipoModuloRadicacion ; errores publicos con requestId , Code y UserMessage . ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ CONTEXTO OBLIGATORIO ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Antes de modificar codigo, leer y confirmar el flujo actual: RegistrarRadicacionEntranteService
  -> resuelve citaEstructuraTipoDoEntrante
  -> normaliza requestCanonico.tipoModuloRadicacion
  -> llama RegistrarRadicacionEntranteRepository

RegistrarRadicacionEntranteRepository
  -> ejecuta registro transaccional de radicacion
  -> consulta RegistroRadicacionPolicyService
  -> segun decision ejecuta Q08

RegistroRadicacionPolicyService
  -> decide EjecutaQ06Q07
  -> decide EjecutaQ08
  -> decide EjecutaQ09 Tabla objetivo de la decision Q08: ra_rad_estados_modulo_radicacion Condicion legacy equivalente: tipo_envio_tramite = 2 Or tipo_envio_tramite = 3 Fuente legacy: Select util_tipo_modulo_envio
from tipo_doc_entrante
where id_Tipo_Doc_Entrante = id_tipo_tramite Funcion legacy: Solicita_tipo_modulo_soporte_documental_envio(
    id_tipo_tramite,
    ByRef tipo_modulo_gestion_envio
) Sesion legacy asociada: RA_TIPO_MODULO_GESTION_ENVIO_RADICADO Semantica legacy documentada: 1 = Modulo workflow
2 = Modulo simplificado y modulo radicacion
3 = Solo soporte documental sin gestion ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ REGLA DE NEGOCIO OBJETIVO ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Implementar una unica regla canonica: var tipoModuloEnvio = citaEstructuraTipoDoEntrante?.util_tipo_modulo_envio > 0
    ? citaEstructuraTipoDoEntrante.util_tipo_modulo_envio
    : request?.tipoModuloRadicacion ?? 1;

var ejecutaQ08 = tipoModuloEnvio == 2 || tipoModuloEnvio == 3; La regla puede ajustarse al estilo del proyecto, pero debe conservar esta prioridad: TipoDocEntrante.util_tipo_modulo_envio cuando sea mayor que cero. request.tipoModuloRadicacion solo como fallback. Valor seguro por defecto 1 cuando no exista informacion. No usar este patron: var tipoModuloRadicacion = request?.tipoModuloRadicacion > 0
    ? request.tipoModuloRadicacion
    : citaEstructuraTipoDoEntrante?.util_tipo_modulo_envio ?? 1; Ese patron es incorrecto porque permite que el frontend sobreescriba la configuracion del tramite. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ SERVICE ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Revisar RegistrarRadicacionEntranteService.cs y validar: que citaEstructuraTipoDoEntrante se resuelva antes de registrar; que util_tipo_modulo_envio venga poblado desde backend; que la validacion workflow del service ya use util_tipo_modulo_envio cuando aplique; que no exista otra decision equivalente basada exclusivamente en tipoModuloRadicacion ; que el dump temporal E2E, si existe, registre ambos valores para diagnostico: requestCanonico.tipoModuloRadicacion ; tipoDocumentoEntrante.util_tipo_modulo_envio . No mover el registro real desde repository hacia service en esta correccion. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ REPOSITORY ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Revisar RegistrarRadicacionEntranteRepository.cs y validar: que Q08 se ejecute solo a traves de RegistroRadicacionPolicyService ; que no exista un if duplicado con tipoModuloRadicacion == 2 || tipoModuloRadicacion == 3 ; que TipoDocEntrante citaEstructuraTipoDoEntrante llegue al policy con datos reales; que la metadata operativa no confunda tipoModuloRadicacion con tipoModuloEnvio ; que la insercion Q08 siga usando transaccion existente. Si se agrega metadata diagnostica, usar nombres explicitos: tipoModuloRadicacionRequest
tipoModuloEnvioBackend No exponer datos sensibles. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ POLICY ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Centralizar la correccion en: RegistroRadicacionPolicyService.cs Responsabilidades de la policy: decidir EjecutaQ06Q07 por requiere_respuesta ; decidir EjecutaQ08 por util_tipo_modulo_envio backend con fallback a request; decidir EjecutaQ09 por TipoRadicacion = PQR ; no consultar base de datos; no modificar request; no ejecutar SQL; no depender de controller; no depender de claims. La policy debe ser facilmente testeable sin base de datos. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ CONTROLLER ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ No se espera cambio de controller para esta correccion. Validar solamente: que tipoModuloRadicacion pueda seguir llegando por query para compatibilidad; que el XML comment no prometa que ese parametro gobierna la decision de modulo envio; que si se actualiza documentacion de Swagger, se aclare que es parametro de compatibilidad y no fuente canonica de la regla. Si se modifica el controller existente, exigir: ruta fisica canonica documentada; [ApiController] ; [Authorize] ; XML comments; ProducesResponseType ; sin SQL; sin acceso directo a repository; delegacion exclusiva a service/use case. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ RELACION CON FRONTEND ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ El frontend puede seguir enviando: tipoModuloRadicacion Pero backend debe tratarlo como: parametro de compatibilidad/fallback No como: fuente de verdad para insertar ra_rad_estados_modulo_radicacion Documento para frontend debe aclarar: no intentar corregir esta regla desde React; no condicionar envio de tipoModuloRadicacion para forzar soporte documental; el comportamiento real depende del tramite/tipo documental configurado en backend; si un tramite no entra al flujo esperado, revisar tipo_doc_entrante.util_tipo_modulo_envio . ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ PRUEBAS OBLIGATORIAS ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Agregar o ajustar pruebas unitarias para RegistroRadicacionPolicyService o el test repository existente. Casos minimos: util_tipo_modulo_envio = 2 y request.tipoModuloRadicacion = 1 debe ejecutar Q08. util_tipo_modulo_envio = 3 y request.tipoModuloRadicacion = 1 debe ejecutar Q08. util_tipo_modulo_envio = 1 y request.tipoModuloRadicacion = 2 no debe ejecutar Q08, porque backend manda. util_tipo_modulo_envio = 0 y request.tipoModuloRadicacion = 2 debe ejecutar Q08 por fallback. util_tipo_modulo_envio = 0 y request.tipoModuloRadicacion = 1 no debe ejecutar Q08. citaEstructuraTipoDoEntrante = null y request.tipoModuloRadicacion = 2 debe ejecutar Q08 por fallback compatible. request = null y util_tipo_modulo_envio = 2 debe ejecutar Q08 por backend. Pruebas de regresion repository: cuando backend trae util_tipo_modulo_envio = 2 aunque request venga en 1 , ExecutedSteps debe contener Q08 ; cuando backend trae util_tipo_modulo_envio = 1 aunque request venga en 2 , ExecutedSteps no debe contener Q08 . Pruebas de build obligatorias: dotnet build o el build focal equivalente del solution/proyecto afectado. Pruebas focales obligatorias: dotnet test --filter RegistrarRadicacionEntrante o el filtro real de pruebas afectadas en TramiteDiasVencimiento.Tests . E2E: crear la prueba E2E dentro del alcance de este prompt; la prueba E2E debe quedar preparada para ejecutarse solo despues de corregir el bug de prioridad util_tipo_modulo_envio vs tipoModuloRadicacion ; la prueba E2E no debe ejecutarse antes de que las pruebas unitarias/repository confirmen la correccion de Q08; la prueba E2E debe usar el flujo real de login/JWT ya existente en el repo; la prueba E2E debe enviar un request equivalente al front donde tipoModuloRadicacion = 1 ; el caso E2E debe usar un tramite/tipo documental cuya configuracion backend tenga util_tipo_modulo_envio = 2 o 3 ; el resultado esperado debe comprobar que se registra ra_rad_estados_modulo_radicacion ; el resultado esperado debe comprobar las tablas principales afectadas por la radicacion real; la prueba E2E debe documentar el mecanismo de limpieza, rollback o aislamiento de datos si el ambiente lo permite; si no existe limpieza automatica segura, la prueba debe quedar marcada como manual/ambiente-controlado y documentar los registros generados; no ejecutar pruebas E2E contra base real sin autorizacion explicita del responsable; no ejecutar E2E mientras el dump temporal de radicacion este activo bloqueando la radicacion real; si existe configuracion Radicacion:E2ERequestDump:Enabled = true , la prueba debe fallar con mensaje claro o saltarse con justificacion, porque no se ejecutaria la radicacion real. Ruta esperada para la prueba E2E: Tools/e2e-agent/ Si el repo ya tiene otra ubicacion canonica para E2E de API/JWT, usar esa ruta existente y documentarla en 05-Pruebas.md . ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ CRITERIOS DE ACEPTACION ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ La correccion se acepta si: RegistroRadicacionPolicyService usa util_tipo_modulo_envio como fuente primaria; tipoModuloRadicacion queda como fallback, no como autoridad; Q08 se ejecuta para util_tipo_modulo_envio = 2 ; Q08 se ejecuta para util_tipo_modulo_envio = 3 ; Q08 no se ejecuta para util_tipo_modulo_envio = 1 , aunque el frontend mande 2 ; las pruebas unitarias cubren la prioridad backend sobre frontend; queda creada la prueba E2E condicionada a la correccion del bug; la prueba E2E valida login/JWT con mecanismos existentes del repo; la prueba E2E valida que con tipoModuloRadicacion = 1 y util_tipo_modulo_envio = 2/3 se registre ra_rad_estados_modulo_radicacion ; la solucion no introduce endpoints nuevos; la solucion no rompe contratos existentes; la solucion compila; la documentacion deja trazabilidad contra legacy. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ FUERA DE ALCANCE ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ No hacer en este cambio: redisenar todo el flujo de radicacion; cambiar estructura de tablas; eliminar tipoModuloRadicacion del contrato publico; crear nuevo endpoint; modificar frontend; ejecutar radicacion real antes de corregir la policy y antes de autorizacion explicita; tocar reglas de PQR Q09; tocar reglas de respuesta Q06/Q07; cambiar workflow posterior al registro; resolver pendientes o estados activos; cambiar autenticacion JWT. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ ENTREGABLE FINAL ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Entregar: resumen corto de la correccion; archivos modificados; decision arquitectonica aplicada; pruebas ejecutadas y resultado; riesgos residuales si existen; confirmacion de que tipo_doc_entrante.util_tipo_modulo_envio manda sobre tipoModuloRadicacion .

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-329-actualizacion-radicacion-entrante-tipo-e.

## Ampliacion de alcance: paridad legacy de workflow

La exploracion del modulo legacy confirmo que la decision Q08 y la tarea workflow son responsabilidades
relacionadas pero no identicas:

- `util_tipo_modulo_envio = 2`: registra estado de modulo y crea tarea workflow real.
- `util_tipo_modulo_envio = 3`: registra estado de modulo, pero no exige crear tarea workflow en este cambio.
- `ra_rad_estados_modulo_radicacion.estado = 0`: radicado activo/asignado.
- `ra_rad_estados_modulo_radicacion.estado = 1`: radicado pendiente/lista de pendientes.

La API moderna debe conservar la fuente canonica `tipo_doc_entrante.util_tipo_modulo_envio` para Q08, y
ademas debe resolver el flujo workflow desde backend cuando el frontend envia
`RE_flujo_trabajo.id_tipo_flujo_workflow = 0`. La fuente backend para este caso es
`tipo_doc_entrante.ID_WF_FLUJOS_TRABAJO`, siempre que exista y sea mayor que cero.

Correcciones tecnicas requeridas:

- `RegistroEstadoIniciallBuilder`: insertar `estado = 0` para la fila Q08, porque Q08 solo se ejecuta
  para tipos de envio 2 o 3 y el legacy lo deja activo/asignado en el flujo de registro.
- `RegistrarRadicacionEntranteService`: normalizar el id de flujo en el request canonico desde
  `TipoDocEntrante.ID_WF_FLUJOS_TRABAJO` antes de validar actividad inicial, cuando el frontend envia cero.
- `RegistrarRadicacionEntranteService`: crear tarea workflow solo para `util_tipo_modulo_envio = 2`.
- `ActualizaEstadoModuloRadicacionAsync`: actualizar `ra_rad_estados_modulo_radicacion.estado = 0` junto con
  `id_tarea_workflow` despues de crear la tarea.
- `RegistroRadicadoTareaWorkflowRepository`: usar la columna canonica
  `INICIO_TAREAS_WORKFLOW_ID_TAREA` en `DAT_ADIC_TAR{NombreRuta}`.

Riesgo controlado:

- Si `util_tipo_modulo_envio = 2` pero no existe `ID_WF_FLUJOS_TRABAJO` ni flujo valido en el request,
  el servicio debe conservar paridad legacy: registrar tarea workflow por ruta activa usando `id_flujo_trabajo = 0`,
  `id_actividad_flujo_trabajo = 0` e `id_usuario_workflow_flujo_trabajo = 0`, siempre que existan ruta,
  grupo workflow y usuario workflow backend.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Final integration PR: https://github.com/miguelurueta/DocuArchiCore/pull/428

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.Repository | implementation | repo_build | none | Repository tests and radicacion workflow fixes must pass. |
| 2 | MiApp.Services | implementation | repo_build | MiApp.Repository | Service workflow normalization tests must pass. |
| 3 | DocuArchiCore | final_integration | full_reconstruct | MiApp.Repository, MiApp.Services | OpenSpec strict validation, architecture review, focal tests and live E2E evidence must pass. |
