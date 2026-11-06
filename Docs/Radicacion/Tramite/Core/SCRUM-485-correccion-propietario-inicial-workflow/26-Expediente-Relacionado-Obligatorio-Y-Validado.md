# SCRUM-485: expediente relacionado obligatorio y validado

Actualización autorizada el 2026-11-03, tarea 26.1..26.6, decisión D-25 y requisito RQ-25. Antecedentes del alta: [corrección de soporte](24-Implementacion-Soporte-Sin-Solicitud-Respuesta.md) y [fixture asignado para revisión](25-Punto-Revision-Documental-Sin-Cierre-Automatico.md). No modifica la disponibilidad del radicado 2600456700113 ni repara históricos.

## Alcance y normas trasladadas

Producción: MiApp.Services y MiApp.Repository. Las rutas, DTOs HTTP y estados existentes de DocuArchi.Api se conservan. React mantiene el selector de Expedientes y el tratamiento existente de error de registro; no se añade indicador visual de obligatoriedad por trámite en esta tarea. El control obligatorio se hace efectivo en servidor.

Aplican [ERR-01..08](../../../../Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md), [LEG-01..08](../../../../Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md) y [DOC-01..08](../../../../Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md), trasladadas expresamente a ambos hermanos. Revisar código real y ejecutar HTTP Production, causa/sanitización/correlación y compatibilidad; nombres españoles y XML en miembros afectados, con revisión semántica por hash. La validación documental es local, sin agregar CI ni ordenar una migración general de APIs.

## Regla implementada

| Entrada y configuración backend | Resultado |
|---|---|
| `obliga_exp_radicado=1`, sin selección | Rechazo `RADICACION_EXPEDIENTE_REQUIRED` antes de preparar escrituras |
| Expediente opcional sin selección | Conserva el alta anterior y no consulta expediente |
| ID negativo o texto sin identidad | Rechazo `RADICACION_EXPEDIENTE_INVALID`, también cuando sea opcional |
| ID positivo existente y estado 1 | Resuelve `CODIGO_UNICO` en DA y lo usa en la copia canónica del request |
| ID válido sin texto, o con texto cliente diferente | Completa/reemplaza el texto con el código backend, sin modificar el request original |
| ID inexistente | `RADICACION_EXPEDIENTE_NOT_FOUND` |
| Expediente no activo | `RADICACION_EXPEDIENTE_NOT_AVAILABLE` |
| ID devuelto distinto o código backend vacío | `RADICACION_EXPEDIENTE_INCONSISTENT` |
| Falta lector con selección informada | `RADICACION_EXPEDIENTE_DEPENDENCY_UNAVAILABLE` |
| Consulta fallida con/sin causa | `RADICACION_EXPEDIENTE_QUERY_FAILED`, contexto seguro y sin escrituras |

El cero del ID dinámico conserva el significado de ausencia opcional. El texto aislado en Campos no permite omitir la validación de identidad. El ID positivo del DTO es la identidad; el alias procede del contexto autenticado. La obligatoriedad no depende de ruta, flujo, modo de envío ni `requiere_respuesta`.

## Funciones y contratos

| Repositorio / archivo relativo | Miembro | Motivo |
|---|---|---|
| MiApp.Services / `Service/Radicacion/Tramite/RegistrarRadicacionEntranteService.cs` | `ValidarExpedienteRelacionadoAntesDelAltaAsync` | Ejecuta la regla después de leer TipoDocEntrante y antes de parámetros, fechas y persistencia; normaliza solo la copia canónica |
| MiApp.Services / mismo archivo | `CrearFalloExpedienteRelacionado` | Retorna y registra un rechazo con el mismo RequestId; un fallo auxiliar de logging no reemplaza el diagnóstico |
| MiApp.Services / `Service/Radicacion/Tramite/Errors/ExpedienteRelacionadoRadicacionErrors.cs` | `CrearRespuestaFalloExpedienteRelacionado` | Catálogo de motivos permitidos y reutilización de `ExpedienteDetailDiagnostic` para proyectar causa tipada |
| MiApp.Repository / `Repositorio/GestorDocumental/Expedientes/ExpedienteRepository.cs` | `IConsultaExpedienteRadicacionConDiagnostico.ConsultarExpedienteParaRadicacionAsync` y su implementación | Consulta mínima de ID/código/estado con `IDapperCrudEngine`; distingue ausencia, consulta fallida y cardinalidad ambigua |
| MiApp.Services / servicio de alta | Constructores existentes | Agregan dependencia opcional de IExpedienteRepository, ya registrada; conservan llamadas anteriores sin expediente. Una selección informada nunca omite validación por falta de dependencia |

No se modifica el GET de detalle ni sus consultas de organigrama. Para un lector anterior sin capacidad mínima se conserva fallback a `GetByIdAsync`. La implementación productiva registrada ofrece la capacidad nueva; no necesita otra inscripción DI ni una tabla nueva.

El POST sigue en `/api/radicacion/registrar-entrante`: éxito 200 y rechazo 400 según controller existente. Conserva `message` funcional, `errors[].Code/UserMessage/Field`, datos nulos en rechazo y `meta.RequestId`. La metadata declara etapa, operación y detalle seguro. No se publica SQL, nombre/código del expediente, rutas, credenciales ni excepción cruda. La causa disponible se conserva en `DatabaseOperationDiagnostics` dentro del contexto HTTP; un resultado fallido sin causa no se transforma en una causa inventada.

## Pruebas y límites

La prueba de regresión reprodujo el defecto antes del cambio: una prueba fallida al aceptar el obligatorio ausente. Después, la versión final aprobó **304 pruebas focales** y **24 pruebas MySQL local**; siete perfiles quedaron omitidos en la ejecución focal y están enumerados en evidencia. Dos de esas omisiones son los tests SQL nuevos, que sí se ejecutaron aprobados en el perfil local con conexión configurada. Las pruebas finales incluyen la ausencia opcional con ID dinámico cero. La compilación final terminó con cero errores y advertencias existentes. LEG verificó **68 miembros**; DOC local contrasta **447 símbolos de 19 archivos, cuatro diagramas y ocho casos**.

Las pruebas SQL recorren política leída realmente desde tipo_doc_entrante, ausente obligatorio, ausencia opcional, selección válida obligatoria/opcional, inexistencia, inactividad y fallo real de columna. Comprueban persistencia canónica y que los rechazos no consuman consecutivo ni creen documento/general/estado/respuesta/auditoría. HTTP Production con SQL usa autenticación de prueba explícita; no se presenta como login real. La prueba con API completa y login real ejecutó cinco POST inválidos: obligatorio ausente, ID negativo, texto sin ID, inexistente obligatorio e inexistente opcional. Todos devolvieron HTTP400 y el código específico esperado con correlación y detalle. La sexta comprobación confirmó que no hubo nuevas altas, incremento de consecutivos ni cambios del fixture0113: estado0 antes/después y cero auditorías de cierre. No había expediente inactivo en la base actual; ese caso se verificó con SQL efímero y HTTP Production con dobles explícitos. No se presenta esta ejecución negativa como E2E positiva de un alta nueva.

No crea expedientes, archivos adjuntos ni índices de almacenamiento; conserva la escritura existente de `Expediente`/`id_Expediente` en la plantilla. No cambia permisos de Expedientes ni introduce reglas de propiedad/área que el selector existente no aplica. La disponibilidad se comprueba antes de la transacción de alta; esta tarea no añade un bloqueo del expediente durante toda la operación. La validación estructural de documentación no demuestra por sí sola fidelidad conductual completa.


## Evidencias y reproducción

| Evidencia | Alcance |
|---|---|
| [Implementación y regresión](Evidencias/expediente-obligatorio-implementado-2026-11-03.json) | Fuentes, bases de commits, hashes, resultados y comandos ejecutados |
| [API completa con login real](Evidencias/e2e-real-expediente-validacion-2026-11-03.json) | Cinco rechazos esperados y comprobación de ausencia de cambios |
| [Configuración consultada](Evidencias/configuracion-obligatoriedad-expediente-2026-11-03.json) | tipo_tramite1: obligatorios292/295 y opcional6, lectura sin modificaciones |
| [LEG](Evidencias/legibilidad-expediente-2026-11-03.json) | 68 miembros con revisión semántica vigente |
| [DOC local](Evidencias/validacion-documental-expediente-2026-11-03.json) | Inventario y diagramas contrastados con código actual |

Comandos desde la raíz del coordinador: `dotnet build tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --no-restore -v:q`; `node .tmp/scrum485-expediente/ejecutar-mysql.cjs`; `node Tools/e2e-agent/run-scrum485-expediente-validation.cjs --live --current-test-db`. El filtro exacto de regresión, arnés ejecutado y contadores se conservan en la evidencia de implementación. La conexión solo se transmite internamente al proceso de pruebas, sin publicarla.

Las sobrecargas nuevas conservan compatibilidad de llamadas de código fuente mediante el argumento opcional; se reconstruyeron Repository, Services, API y pruebas. Los hashes de binarios ejecutados se registran en la E2E; no se afirma compatibilidad binaria con ensamblados antiguos no reconstruidos.

La matriz completa de trámites, SCRUM-487 y revisión/publicación integral siguen como pendientes globales. No se registraron nuevas subtareas Jira ni se publicó o fusionó Git en esta ampliación: las tareas26 pertenecen al cambio OpenSpec local autorizado.


Evidencia adicional posterior: [E2E real negativa y positiva del trámite295](27-E2E-Real-Expediente-Obligatorio-295.md), nueva alta 2600456700114 asignada0 con expediente647;22 comprobaciones aprobadas y0113 conservado pendiente. La ejecución negativa anterior se mantiene como antecedente de su propio alcance.
