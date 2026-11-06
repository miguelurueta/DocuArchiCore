# Prompt 19 — Validar documentos y tipologías obligatorias antes de terminar Radicación

<!-- opsxj: {"id":"radicacion-validacion-documental-independiente","summary":"Implementar validación documental independiente antes de terminar Radicación"} -->

Fecha: 2026-11-04. Prompt independiente para registrar y ejecutar en un SCRUM propio. Publicarlo no autoriza implementación ni escrituras E2E y no agrega tareas a SCRUM-487.

## ROL ESPERADO

Actúa como arquitecto backend senior .NET de Radicación/Workflow/Gestión Documental. Contrasta legado y código moderno; implementa la capacidad documental independiente sobre los comandos existentes, conservando cambios ajenos y antecedentes.

## OBJETIVO

Implementar métodos C# de producción nuevos y modificar los servicios y repositorios necesarios para proteger los comandos existentes de salida de Radicación Entrante.

Antes de que un radicado salga del módulo de Radicación, el backend debe comprobar:

1. Existe soporte documental persistido y correctamente vinculado al radicado.
2. Cada archivo tiene clasificación válida cuando `OBLIGA_LISTA_CHEQUEO=1`.
3. Están presentes todas las tipologías configuradas con `OBLIGATORIO=1`.
4. Se respetan las restricciones `UNICO=1` dentro de su alcance real.

El incumplimiento impide cerrar el origen, crear el siguiente/final y cambiar DA de 0 a 2. Comprobar desde Radicación, sin diferir a recepción Workflow ni confiar en un botón React.

Cubrir los recorridos existentes:

| Recorrido de salida de Radicación | Comando que debe protegerse |
|---|---|
| Ruta, conector Normal | `POST /api/workflow/tareas/{idTarea}/terminaciones` |
| Ruta, conector Final | Mismo POST; operación Final resuelta en servidor |
| Flujo, conector Normal | Mismo POST; conector y nodo del flujo autorizados |
| Flujo, conector Final | Mismo POST; conservar semántica final |
| Destino gestionado / enviar a gestión | Mismo POST, selección gestionada y sus validaciones existentes |
| Terminar radicado sin Workflow | `POST /api/radicacion/estados/{idEstadoRadicado}/cierre` |

Exigir documento mínimo aunque no haya tipologías obligatorias. Clasificación global y obligaciones específicas son independientes. Sin bandera del cliente, endpoint paralelo o configuración inventada para saltar el control.

Cubrir modalidades implementadas de Radicación Entrante; no extender a saliente/interna, producción, migración ni Workflow puro/posterior. Sin Workflow, partir del radicado y no de un IdTarea ficticio.

## CONTEXTO Y EVIDENCIA A REVALIDAR

La exploración contrastó el legado `D:/imagenesda/DocuachiNet/DocuArchiNet/`. Los siguientes son hechos de código, no resultados de una ejecución nueva del legado:

| Fuente legacy | Comportamiento observado |
|---|---|
| `radicador/WebFormRadicacionEntrante.aspx.vb`, llamadas en torno a 1664, 1944, 2041, 2119 y 2196 | Los envíos llaman a `Terminar_Tarea_Workflow_Bacth` con `verifica_tarea_documento=1`. |
| `workflow/ClassWorkflow.vb:2542` y control desde 2614 | Si ese parámetro vale 1, consulta el documento relacionado y rechaza ID nulo/cero con «Imposible terminar la tarea sin documento relacionado». |
| `workflow/Class_DAT_ADIC_TAR.vb:603` | `SolicitaidImagenTareaworkflow` lee ID_IMAGEN en DAT_ADIC_TAR{ruta}; no verifica bytes del archivo. |
| `radicador/Class_ra_dig_config_digitalizacion.vb` | OBLIGA_LISTA_CHEQUEO exige tipología por archivo; no todas las opciones. |
| `radicador/ra_dig_tipos_docum_lista_chequeo.vb:802` | `Lista_tipos_documentales_obligatorios_tramite` obtiene reglas `OBLIGATORIO=1`. |
| `workflow/ClassWorkflowDigitalizacion.vb:1942` / 1990 | Comprueba todas las obligatorias por ENLASE, ID_TIPODOCUMENTO, ID_SERIE y subserie aplicable, usando tipología de subserie o serie según configuración. |
| Mismo archivo, desde 1887 | Al guardar verifica selección de tipología cuando es globalmente obligatoria y comprueba `UNICO=1`. |
| `workflow/Webworkflow.aspx.vb:5023`, Buttonaceptar_Click | Comprueba obligatorias al aceptar enlace Workflow, condicionado a sesión; no es guardia central de Radicación. |
| `js/radicacion/WebFormRadicacionEntrante.js:1439` / `webservice/WebServiceRadicacion.asmx.vb:1777` | Compara casillas del navegador; no acredita archivos persistidos. |
| `radicador/WebFormRadicacionEntrante.aspx.vb`, Button_tool_termitar_radicado_Click | Cierre sin Workflow separado; no hereda la guardia Batch. |

Revalidar estas referencias. No trasladar casillas como evidencia, gabinete/IDs del navegador ni SQL concatenado; no ejecutar VB/scripts legacy en el backend moderno.

Caso que motivó el cambio, consulta de solo lectura del 2026-11-04:

| Dato | Valor observado |
|---|---|
| Trámite | 296, FACTURA SERVICIOS PUBLICOS, plantilla 67 |
| Configuración de digitalización | 30, `OBLIGA_LISTA_CHEQUEO=1` |
| Filas de lista de chequeo | 111, 112, 113 y 114; sus tipologías configuradas son 44, 46, 48 y 43 |
| Banderas específicas | Las cuatro filas tienen `OBLIGATORIO=0` y `UNICO=0` |
| Radicado moderno / tarea | 2600466700126 / 1112 |
| Dato adicional | Registro 893 de `DAT_ADIC_TARCONTABILIDADCCV`, `ID_IMAGEN=NULL` |
| Resultado previo | El POST moderno permitió el envío Normal y creó el estado 2793. |

Datos históricos, no constantes ni fixtures. No modificar ese radicado. El trámite 296 prueba documento mínimo/clasificación, no obligatoriedad específica mientras conserve sus banderas.

## ANTECEDENTES Y LÍMITE ENTRE SCRUM

Leer y contrastar:

- [Prompt 18 — envío inicial manual](18-corregir-envio-inicial-radicacion-terminacion-manual.md), desarrollado por SCRUM-487. Ese cambio retira los vetos automáticos del marcador y coordina DA 0→2; no implementa esta capacidad documental.
- [Prompt 14 — enviar a gestión](14-completar-enviar-a-gestion.md), [Prompt 09 — cierre de Radicación](09-cierre-radicacion.md) y [Prompt 17 — diagnóstico](17-corregir-propagacion-diagnostico-errores-terminacion.md).
- [Exploración de obligatoriedad de tipologías](../../../../GestorDocumental/TipologiasDocumentales/Core/obligatoriedad-tipologias-documentales/EXPLORACION-Obligatoriedad-Tipologias-Documentales.md) y su [prompt del catálogo](../../../../GestorDocumental/TipologiasDocumentales/Core/obligatoriedad-tipologias-documentales/PROMPT-IMPLEMENTACION-Obligatoriedad-Tipologias-Documentales.md). El catálogo y la completitud al terminar son capacidades distintas.
- `Docs/GestorDocumental/TipologiasDocumentales/Core/SCRUM-303-tipologias-documentales-carga-archivos/`, antecedentes SCRUM-304/309 y `SCRUM-408-contextos-explicitos-extensibles/` de esa misma área.
- `Docs/Workflow/Terminar/Core/SCRUM-428-propagacion-diagnostico-errores/` y la documentación propia de SCRUM-487 cuando esté disponible en la base revisada.
- [AGENTS del coordinador](../../../../../../AGENTS.md) y `openspec/context/OPSXJ_BACKEND_RULES.md`.

Elegir base estable y registrar commits de terminación, tipologías y almacenamiento. SCRUM-485/487 son antecedentes: no desarrollar dentro de sus ramas/worktrees ni depender de binarios no publicados. Si falta una integración necesaria, declararla como dependencia separada sin absorber sus correcciones o modificar sus tareas.

Crear OpenSpec y tareas atómicas del nuevo SCRUM con diseño, reglas, áreas, trazabilidad, complejidad y verificación. Sin inventar ticket; decisiones, contratos, pruebas y evidencias propios, enlazados a los antecedentes.

## IMPLEMENTACIÓN INDEPENDIENTE

Crear capacidad modular propia: SCRUM, rama, OpenSpec, commits, documentación y entrega independientes de SCRUM-487. No exige microservicio, proyecto adicional ni endpoint nuevo.

Servicios/interfaces en MiApp.Services/Service/Radicacion/ValidacionDocumental/, lectores en MiApp.Repository/Repositorio/Radicacion/ValidacionDocumental/ y modelos propios. Núcleo: contexto confiable de radicado → cumplimiento/causas; sin comandos/tokens/planes/tipos Workflow, cierres ni notificaciones.

Comandos conservan autorización, idempotencia, transacción y persistencia. Adaptadores delgados invocan la capacidad con contexto validado y acceso transaccional adecuado; reutilizar puertos/catálogos aptos sin copiar reglas de terminación.

Pruebas propias en Tests/TramiteDiasVencimiento.Tests/Radicacion/ValidacionDocumental/ e integración por comando. Acreditar mismo núcleo para cierre sin Workflow y envío Ruta/Flujo/gestionado; revisar núcleo e integraciones separadamente.

## RUTAS Y ARQUITECTURA

Inventariar las fuentes reales; los nombres siguientes existen en los checkouts revisados y deben comprobarse en la base elegida:

```text
DocuArchi.Api/Controllers/Workflow/Terminar/WorkflowTaskTerminationsController.cs
DocuArchi.Api/Controllers/Radicacion/Terminar/CloseRadicationController.cs
DocuArchi.Api/Controllers/GestorDocumental/TipologiasDocumentales/SolicitaListaTipologiasDocumentalesController.cs
MiApp.Services/Service/Workflow/Terminar/WorkflowTerminationPreparationResolver.cs
MiApp.Services/Service/Workflow/Terminar/WorkflowDocumentRequirementEvaluator.cs
MiApp.Services/Service/Workflow/Terminar/CompleteWorkflowTaskService.cs
MiApp.Services/Service/Radicacion/Terminar/CloseRadicationService.cs
MiApp.Services/Service/GestorDocumental/TipologiasDocumentales/
MiApp.Repository/Repositorio/Workflow/Terminar/WorkflowRadicacionManualContextRepository.cs
MiApp.Repository/Repositorio/Radicacion/Terminar/CloseRadicationRepository.cs
MiApp.Repository/Repositorio/GestorDocumental/TipologiasDocumentales/SolicitaListaTipologiasDocumentalesRepository.cs
MiApp.Repository/Repositorio/GestorDocumental/AlmacenamientoDocumental/
Tests/TramiteDiasVencimiento.Tests/Workflow/Terminar/
Tools/e2e-agent/
```

El catálogo ya expone RequiereTipologia, Obligatorio y Unico; eso no valida el POST. Reutilizar lecturas/resolvedores sin HTTP interno ni reconstrucción desde dropdown. Un DTO que pierde serie/subserie o identidad de regla no basta para evaluar completitud.

Componentes indispensables en rutas canónicas DocuArchi.Api/Controllers/<Dominio>/<Componente>/, MiApp.Services/Service/<Dominio>/<Componente>/, MiApp.Repository/Repositorio/<Dominio>/<Componente>/, MiApp.Models/Models/<Dominio>/<Componente>/ y MiApp.DTOs/DTOs/<Dominio>/<Componente>/. Ubicar capacidad compartida en Radicación y consumirla desde adaptadores, sin validadores divergentes.

Controller conserva [ApiController], [Authorize], AppResponses<T> y OpenAPI; sin SQL ni acceso directo a repositories, delegar a service/use case. Repository usa DapperCrudEngine + QueryOptions y capacidades transaccionales existentes. Bloqueos parametrizados y encapsulados por proveedor; no introducir Entity Framework. Identificadores dinámicos solo de configuración confiable validada, nunca del cliente.

DI mediante extension method modular en `DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs`; Program.cs solo llama `builder.Services.Add<Modulo>(builder.Configuration)`, sustituyendo el módulo real. No introducir registros detallados en Program.cs ni modelos internos dentro de DTOs públicos.

## REGLAS FUNCIONALES Y DE IMPLEMENTACIÓN

### R-01. Determinar aplicabilidad y contexto en servidor

Los adaptadores resuelven identidad, radicado autorizado, plantilla/tipo, modalidad, ruta, vínculo y origen persistidos y los traducen al contexto propio. Conservar token/actor/destino/respuesta gestionados; sin Workflow, usar estado DA autorizado.

No decidir aplicabilidad por botón, Referer, casilla, alias DA aislado, marcador 0/1, requiere_respuesta, util_radicacion_simple o ID del cliente. No exigir tarea inexistente ni rediseñar la modalidad que sitúa operaciones posteriores en Workflow; proteger su salida efectiva desde Radicación.

Workflow puro/posterior válido conserva reglas, sin consultas DA innecesarias. Fallo de lectura no significa no aplicabilidad; rechazar relaciones ambiguas/contradictorias con causa controlada.

### R-02. Resolver soporte persistido y su vínculo

Inventariar gabinete, documento, vínculos y datos adicionales. Definir documento válido como registro confirmado por su ciclo real, del radicado/contexto autorizado, con vínculo íntegro y sin estados de eliminación/fallo excluidos.

No contar RAD_GESTION, consecutivo general, folios/anexos textuales, respuesta sin archivo, casillas, temporales o filas incompletas. Coincidir en tipología, actor o destinatario no autoriza documentos ajenos. ID_IMAGEN positivo aislado tampoco acredita integridad.

Distinguir vínculo roto de ausencia, sin reparación automática. En soportes compartidos, anexos, expedientes o relacionados respetar pertenencia y visibilidad existentes; no contar indiscriminadamente documentos del expediente/padre.

Si no existe al menos un soporte válido, rechazar incluso cuando `OBLIGA_LISTA_CHEQUEO=0`, no hay configuración de digitalización o no existen reglas `OBLIGATORIO=1`. Un error de lectura nunca se transforma en lista vacía ni en éxito.

### R-03. Evaluar clasificación global y obligaciones específicas por separado

Resolver `ra_dig_config_digitalizacion.OBLIGA_LISTA_CHEQUEO` por trámite y dirección reales:

- Valor 1: cada documento computado como soporte debe tener tipología válida para su contexto. Documento sin clasificar, ID centinela o clasificación inconsistente no satisface la regla.
- Valor 0 o ausencia real de configuración: conservar el comportamiento de clasificación opcional existente. El documento mínimo sigue siendo obligatorio.
- Configuración contradictoria/ambigua o valor fuera del dominio: diagnóstico de configuración, sin elegir la primera fila para continuar. No inventar una configuración sustitutiva.

Evaluar siempre las reglas específicas `OBLIGATORIO=1`, aunque la clasificación global sea opcional. Si no hay reglas específicas, no exigir todas las opciones del catálogo. No utilizar `AplicaTrd`, cantidad de tipologías, obligación de expediente o `requiere_respuesta` como sustitutos de estas banderas.

### R-04. Verificar todas las tipologías requeridas con su identidad completa

Satisfacer todas las reglas exigidas con documentos del mismo radicado/gabinete y serie/subserie aplicable. No agrupar por descripción o ID público si mezcla obligaciones distintas.

No confundir ID_TIPO_DOCUMENTAL_CHEQUEO con ID de tipología del gabinete o catálogo. Mapear explícitamente tipo_doc_series y tipos_doc_subseries; no asumir IDs iguales.

No contar joins duplicados o versiones técnicas como documentos independientes. Regla sin correspondencia válida es configuración incompleta; justificar equivalencias sin ocultar ambigüedad con DISTINCT.

### R-05. Conservar unicidad y controles actuales de carga

UNICO=1 conserva identidad y alcance reales: tipología opcional única puede faltar, pero no repetirse. Distinguir documentos independientes de versiones/anexos técnicos.

Reutilizar controles de almacenamiento sin rediseñar carga/contratos. Duplicados incompatibles generan rechazo específico, sin borrar/fusionar archivos, reparar históricos o cambiar banderas para pasar pruebas.

### R-06. Integrar la guardia en todos los comandos y preservar replay

Implementar el evaluador independiente descrito, compartido por los adaptadores, con resultado tipado y causas conocidas. No presentar nombres propuestos como implementados.

Rechazar antes de efectos durables en Ruta/Flujo Normal/Final, gestionado y cierre sin Workflow. Conservar respuesta/aprobaciones/token/destino gestionados y transacción/autorización de cierre.

Reconciliar replay antes de precondiciones consumidas: devolver resultado canónico sin nuevo envío, validación como operación nueva, auditoría ni notificación indebida. Misma clave y otro cuerpo conserva conflicto; otra clave no reabre un estado cerrado.

### R-07. Acreditar consistencia y ausencia de efectos parciales

Definir orden de lectura/bloqueo y revalidación dentro de la UoW existente ante cambios entre preparación y commit. Probar eliminación/desvinculación, reclasificación, cambio de obligatoriedad/unicidad y altas concurrentes relevantes.

Reutilizar sesión, transacción y topología elegibles del comando, sin commit DA independiente. Probar otros radicados/tareas en la misma base. Revisar el WHERE generado por QueryOptions: AND tras un JOIN puede restringir su ON sin filtrar la tarea.

Acreditar motores, schemas, transaccionalidad, índices y capacidades de gabinete. Bloquear metadatos SQL no demuestra atomicidad de bytes distribuidos. Si no puede comprobarse consistencia, registrar bloqueo/diseño pendiente sin degradar el control. Sin DDL ni cambios globales en base compartida; justificar migraciones separadamente.

Ante rechazo conservar estado DA, selección/fechas/marcador Workflow y ausencia de sucesor/final, auditoría de éxito, intención COMPLETED, outbox y notificación. Trazabilidad de fallo existente no se presenta como envío confirmado.

### R-08. Preservar consultas y compatibilidad funcional

GET de modalidad/preview no muta ni cambia de modalidad por faltar archivo. POST verifica hechos actuales aunque se haya consultado antes el catálogo.

Conservar rutas, autorización, casing, campos, selección manual/gestionada, tokenVersion, política/token e Idempotency-Key. Inspeccionar React sin modificarlo. Sin cambios globales a DTOs compartidos, AppResponses o AppMeta.

## RESTRICCIONES CRÍTICAS

Conservar propietario inicial, fechas históricas, marcadores, estado_modulo_radicado, alta Workflow/respuesta, bandejas, permisos documentales y relaciones de expediente. Mantener selección/autorización de cada modo; sin habilitar terminación sin selección ni reabrir tareas enviadas.

## APLICABILIDAD / CONTRATO DE ERRORES

Tipo: API existente. Alcance: incumplimientos y fallos documentales de POST de envío/cierre desde Radicación. Aplicar [ERR-01 a ERR-08](../../../../Core/REGLA-DIAGNOSTICO-ERRORES-API.md) durante diseño, implementación y pruebas. Reutilizar ErrorCatalog, ErrorDescriptor y ErrorResponseFactory de Workflow/CloseRadication, diagnóstico y correlación; sin framework paralelo ni migración general.

- ERR-01/02: separar errors[].Code público estable, errors[].UserMessage funcional y meta.RequestId, conservando message. Publicar en respuesta HTTP diagnóstico sanitizado con meta.Metadata.Stage, Operation, TechnicalCode y TechnicalDetail disponibles o contrato equivalente acreditado. Distinguir ausencia, clasificación, faltantes, unicidad, vínculo, configuración, consulta y concurrencia. No inventar causas ni repetir un código genérico como motivo técnico.
- ERR-03: conservar la causa y cadena desde Repository a Services y HTTP, incluidos resultados `Success=false` sin excepción. Separar causa principal de fallos secundarios de rollback/compensación; nunca convertir error de lectura en ausencia o permiso para cerrar.
- ERR-04: sanitizar antes de truncar; prohibido publicar ex.Message crudo, ex.ToString(), SQL, rutas absolutas, stack traces, secretos, datos personales o contenido documental. Usar descripciones controladas; informar faltantes solo con mecanismo autorizado compatible con catálogo/contrato, sin texto arbitrario del proveedor/documento.
- ERR-05: correlacionar respuesta y logs por requestId. Registrar stage, operation, errorCode, metaStatus, durationMs y usuarioId cuando resuelto. Prohibir registrar tokens, passwords, connection strings, contenido documental, SQL sensible, claves completas de idempotencia o cuerpos privados.
- ERR-06: mantener diagnóstico seguro en Production, visible en Network, sin depender de stdout, Development o páginas de excepción. Console requiere implementación frontend.
- ERR-07: inspeccionar consumidores React, serializadores y HTTP status. Preservar message y códigos/estados ajenos. Reutilizar clasificación de incumplimiento/configuración/concurrencia compatible; documentar ampliaciones por comando y proponer códigos nuevos solo si son indispensables. No convertir incumplimiento conocido en 500/503 genérico.
- ERR-08: ejecutar pruebas HTTP serializadas, causa conocida/desconocida, fallo sin excepción, sanitización antes de truncar, correlación, rollback secundario cuando exista, Production y compatibilidad del consumidor. La revisión textual no certifica su ejecución.

Registrar architecture-review.json.apiErrorReview con scope existing_api_errors, razón y ocho entradas ERR-01..ERR-08: explicación observada, código/prueba/resultado con SHA256 final, comando real, testOutcome y commits revisados. Sin placeholders ni passed con pruebas pendientes.

## LEGIBILIDAD DEL CÓDIGO

Aplicar [LEG-01 a LEG-08](../../../../Core/REGLA-LEGIBILIDAD-METODOS.md) a métodos productivos nuevos y modificados, interfaces, públicos/privados, sobrecargas y constructores. Usar nombres descriptivos en español con verbo y objeto/finalidad; conservar Async en Task/ValueTask y evitar nombres genéricos sin dominio.

Documentar XML útil en español encima de cada miembro: summary con propósito, condiciones/efectos reales; param no vacío por cada parámetro real, typeparam aplicable y returns no vacío cuando hay retorno, incluso Task. Constructores primarios: XML sobre tipo y parámetros reales de inyección. Sin parámetros copiados ni excepciones inventadas.

Mantener alcance incremental sin renombrado general del histórico intacto. Justificar por miembro excepciones de nombre por framework, dependencia o contrato compatible; XML sigue obligatorio. Inspeccionar código y registrar revisión semántica por miembro/sourceHash vigente en architecture-review.json.codeReadabilityReview, con explicación y excepción aplicable. PASS estructural/textual no acredita significado.

## PRUEBAS OBLIGATORIAS

### Matriz funcional, repository, integración y contrato

Ejecutar build y pruebas unit/focal, repository, DI, contrato HTTP y persistencia pertinentes al cambio; reutilizar infraestructura existente. La siguiente matriz es mínima y debe trazarse con pruebas identificables:

| Caso | Resultado exigido |
|---|---|
| Cero documentos; clasificación global opcional y sin obligatorias | Rechazo por documento mínimo, sin efectos. |
| Cero documentos; clasificación global obligatoria | Rechazo, sin permitir que catálogo vacío o carga pendiente lo resuelvan. |
| Documento válido sin tipología; política global 0, sin reglas específicas | Se permite si cumple las demás condiciones. |
| Documento sin clasificación; política global 1 | Rechazo por clasificación. |
| Documento clasificado; cuatro opciones con OBLIGATORIO=0 | No exigir las cuatro; comprobar documento mínimo y clasificación. |
| Global 0 y una tipología OBLIGATORIO=1 ausente | Rechazo por la obligación específica. |
| Dos o más obligatorias, solo una presente | Rechazo; verificar cada faltante sin publicar contenido sensible. |
| Todas las obligatorias válidas y clasificadas | Éxito con una sola transición/cierre. |
| Tipología correcta en otro radicado o serie/subserie distinta | No computa como cumplimiento. |
| ID de chequeo distinto del ID de tipología | Mapeo correcto; no comparación de IDs incompatibles. |
| Tipología opcional UNICO=1 ausente / presente una vez / duplicada | Ausencia válida / presencia válida / rechazo de duplicidad real. |
| Join multiplicador, versiones técnicas y documentos de otras tareas | No falsear duplicidad, presencia ni ausencia. |
| ID_IMAGEN huérfano, registro temporal/eliminado/fallido | Diagnóstico según causa y ciclo real; no soporte válido. |
| Falta de configuración global real / configuración ambigua | Opcionalidad existente / rechazo diagnosticado; no ocultar fallo de consulta. |
| Consulta con excepción o Success=false | Causa preservada y rechazo; ninguna transición. |
| Cambio documental/configuración entre lectura y commit | Conflicto/revalidación; no cierre con hechos obsoletos. |
| Fallo de escritura, rollback o compensación secundaria | Integridad conservada, causa principal diferenciada. |
| Replay idéntico / clave reutilizada con otro payload | Resultado canónico sin duplicados / conflicto existente. |
| Workflow puro o actividad posterior con DA enviado | Mantener recorrido existente; sin nuevos requisitos DA no aplicables. |
| Usuario ajeno, plantilla/tipo ajenos, versión vencida, conector no autorizado | Mantener los rechazos existentes. |

Cruzar ausencia y cumplimiento documental con Ruta/Flujo × Normal/Final y marcadores iniciales 0/1 admitidos por SCRUM-487. Probar también gestionado y cierre sin Workflow. No sumar pruebas omitidas a las aprobadas ni afirmar cero regresión por compilar. Repetir las regresiones previas afectadas y documentar cualquier comportamiento que cambie intencionalmente.

### E2E REALES, una a una y con aprobación del usuario

Revisar inventario local E2E con e2e:inventory y Tools/e2e-agent/. Registrar decisión de runner antes de crearlo. Reutilizar login/JWT real, API completa del checkout correcto, HTTP y repositorios reales; TestServer/fakes no sustituyen la E2E de negocio.

Usar servidor de pruebas actual de este equipo, sin Docker y sin imprimir configuración privada. Aprobar cada caso con actor, trámite, documentos, reglas y efectos antes de sus mutaciones; esa aprobación cubre las acciones descritas, sin pedirla de nuevo por cada HTTP. Aprobaciones anteriores y este prompt no autorizan la serie nueva. Ejecutar una a una, entregar registros y esperar aceptación antes del siguiente caso.

Fixtures propios y documentos no sensibles admitidos por almacenamiento real; no insertar filas para fingir carga, modificar políticas para crear candidatos ni consumir históricos/referencias. Corrupción/concurrencia difíciles: integración física en esquemas propios, separando los E2E pendientes.

Plan E2E mínimo:

1. Crear radicado propio sin soporte; POST real debe rechazar con DA activo, origen intacto y sin sucesor, auditoría de éxito o intención completada. Conservar fixture identificado.
2. Mismo fixture: aprobar carga real mediante API moderna de documento válido clasificado; enviar y repetir con misma clave. Verificar DA 0→2, estados/vínculos/marcadores, auditoría e idempotencia sin duplicados.
3. Elegir trámite real con OBLIGATORIO=1. Cargar otro documento permitido dejando un obligatorio ausente: rechazo. Tras aprobación, cargar faltante mediante API y demostrar éxito en el mismo radicado. Si hay varias obligaciones, comprobarlas todas.
4. Acreditar Ruta Normal, Flujo Normal, Ruta Final, Flujo Final, gestionado y cierre sin Workflow, cada uno con rechazo sin soporte y éxito completo. Reutilizar fixtures dentro de cada caso; Ruta Normal no certifica otros caminos.
5. UNICO=1 real: comprobar rechazo del segundo documento independiente por almacenamiento cuando corresponda. Duplicados persistidos: integración física propia; no desactivar controles para fabricar E2E.

Trámite 296: candidato a documento mínimo/clasificación, no obligatoriedad específica. Sin candidato/precondición: enumerar bloqueo y mantener pendiente, sin inventar reglas ni declarar cobertura completa.

Registrar por caso actor sin credenciales, configuración, IDs de trámite/plantilla/radicado/tarea/estados/documentos y mapeo de tipologías; endpoint/HTTP/Code/requestId, antes/después, auditoría, intención/replay, fuentes/bases/binarios/hashes, comando y aceptación del usuario. Sin cuerpos privados, claves completas o contenido documental. Listar filas para revisión.

Ante resultado incierto, descubrirlo y conservar fixture; no crear otro a ciegas. No reparar 2600466700126 ni consumir la referencia 2600466700108. Detener solo hosts propios.

## DOCUMENTACIÓN TÉCNICA Y VALIDACIÓN LOCAL

Ubicar y actualizar documentación existente con enlaces de continuidad. Crear carpeta propia con ID real según Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/; propuesta: Docs/Radicacion/TerminarTarea/Core/SCRUM-<ID>-validacion-documental-previa/.

Incluir 01-Resumen.md, 02-Cambios-Tecnicos.md, modelo de requerimientos/casos, inventario de funciones, 05-Pruebas.md, 05-Contratos-Api.md, 06-Documento-Tecnico-Frontend.md, decisiones/riesgos, traspasos y evidencias. Inventario real de funciones, parámetros/tipos, retornos, errores, relaciones e interfaces/implementaciones. Diagramas requeridos: Diagramas/01-Casos-De-Uso.md, Diagramas/02-Secuencia.md, Diagramas/03-Estados.md y Diagramas/04-Clases.md.

Aplicar [DOC-01 a DOC-08](../../../../Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md); declarar documentation-local-policy: v1 y code-readability-policy: v1. Delimitar repositorios/fuentes/exclusiones, cuatro diagramas exigidos independientemente de los encontrados y convención code_/external_/concept_. Secuencias con firmas/tipos/retornos exactos; casos con actores, precondiciones, principal, alternativas, errores y resultados, ligados a endpoints/autorización/DTOs.

Ejecutar al final el control documental solo local con la infraestructura existente:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:docs-validate-local -- -ConfigPath Docs/Radicacion/TerminarTarea/Core/SCRUM-<ID>-validacion-documental-previa/documentation-local.json
```

Sustituir ID; registrar comando, resultado, sourceDigest, revisión, alcance y pendientes. Roslyn/Mermaid acredita estructura, no fidelidad completa ni cobertura total. Mantener CI intacto, sin otro gate remoto.

## CRITERIOS DE ACEPTACIÓN

1. Cada salida desde Radicación de alcance comprueba soporte mínimo, clasificación, todas las obligaciones específicas y unicidad aplicable con datos persistidos.
2. El incumplimiento no deja el radicado enviado, el origen cerrado ni efectos de éxito parciales. No existe bypass mediante API directa, otra modalidad o marcador inicial 0/1.
3. GET de modalidad/preview siguen siendo consultas; POST aplica el control actual sin confiar en frontend.
4. Se conservan compatibilidad, autorización, atomicidad acreditada, selección, semántica Normal/Final, reglas gestionadas y replay. Workflow ajeno al contexto inicial mantiene sus reglas existentes.
5. ERR-01..08 y LEG-01..08 cuentan con revisión y evidencia vigente; DOC-01..08 pasa localmente. No declarar cumplimiento por prompt-review, inventario exportado o build.
6. E2E reales obligatorias ejecutadas y resultados aceptados individualmente; casos pendientes/proveedores no ejecutados se enumeran y bloquean la certificación correspondiente.

## ENTREGABLE FINAL Y TRASPASOS

Entregar tabla de funciones nuevas/modificadas: repo, ruta/nombre exactos, antes/después, motivo y prueba; diseño/invocación de guardia compartida; mapeo físico documental/TRD; errores HTTP; registros E2E y aceptación; comandos/resultados, límites y pendientes.

Cada traspaso a DocuArchi.Api, MiApp.Services, MiApp.Repository, MiApp.Models o MiApp.DTOs debe incluir [AGENTS del coordinador](../../../../../../AGENTS.md), [ERR-01..08](../../../../Core/REGLA-DIAGNOSTICO-ERRORES-API.md), [LEG-01..08](../../../../Core/REGLA-LEGIBILIDAD-METODOS.md), [DOC-01..08](../../../../Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md), este prompt, archivos autorizados, bases/commits revisados y rutas de evidencia. Esas instrucciones no se heredan automáticamente en repos hermanos.

No publicar, mergear, modificar Jira ni ejecutar E2E de negocio por la mera creación de este prompt. La implementación se coordina bajo el SCRUM nuevo, conservando separado SCRUM-487.
