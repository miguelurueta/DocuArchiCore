# SCRUM-487 — Actividad efectiva del responsable y continuidad del flujo

Fecha: 2026-11-05. Ampliación autorizada por el usuario: registrar tareas, implementar y comprobar con E2E. Decisión D-07 y requisito RQ-06. Antecedentes: [integración principal](11-Integracion-Principal-Y-Flujo-0128.md) y [revisión anterior](12-Revision-Local-Integracion.md).

## Incidente confirmado

Radicado2600496700128, tarea1114, estado2797: Id_Usuario179, Id_Actividad130, flujo22, nodo179. Usuario179 pertenece al grupo85, cuya actividad es128. El nodo179 refiere actividad130/SUPERVISOR, de tipo USUARIORESPONSABLE. La igualdad entre usuario179 y nodo179 es una coincidencia entre dominios diferentes.

La consulta de bandeja normal del legado exige actividad del grupo autenticado y propietario; la consulta equivalente para tarea1114/usuario179/actividad128 devuelve cero filas. Los demás predicados comprobados se cumplen: abierto, Estado_Tarea0, selección nula, ESTADO_ACTIVIDA_MODULO_RAD0 y DAT.estado_modulo_radicado0. No se atribuye a caché ni a filtros no inspeccionados.

Fuentes legado, relativas a D:/imagenesda/DocuachiNet/DocuArchiNet: workflow/Classselecciotarea.vb, Determina_Tipo_Actividad_Usuario (consulta grupo/actividad); workflow/ClassListandoTareas.vb, Listar_tareas_workflow (actividad/usuario, marcador, DAT); workflow/ClassWorkflow.vb, Terminar_Tarea_Workflow y Terminar_Tarea_Workflow_Bacth (destino USUARIORESPONSABLE resuelve actividad del responsable).

La prueba anterior acreditó persistencia/atomicidad, no aceptación funcional de bandeja. Una prueba unitaria esperaba incorrectamente la actividad virtual130. Se conserva la evidencia histórica íntegra y no se reejecuta el POST de0128.

## Traspaso normativo y alcance

Repos principales afectados: MiApp.Services/Service/Workflow/Terminar y DocuArchi.Api/Infrastructure/DependencyInjection. Pruebas y documentación en DocuArchiCore. Los repositorios existentes se reutilizan, sin cambiar tablas, modelos públicos, request ni casing. No cambiar bandejas, React, fechas iniciales, alta, permisos ni selección global.

Este traspaso aplica explícitamente [AGENTS](../../../../../AGENTS.md), [ERR-01 a ERR-08](../../../../Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md), [LEG-01 a LEG-08](../../../../Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md) y [DOC-01 a DOC-08](../../../../Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md). Los hermanos no heredan AGENTS automáticamente. Aplicabilidad ERR: existing_api_errors para GET transiciones y POST existentes, preservando categorías, propagación tipada, sanitización, correlación y Production; no migración general ni API nueva. Métodos nuevos en español descriptivo/XML; compatibilidad de métodos existentes justificada por miembro. Documentación y pruebas locales, sin cambios CI.

## Corrección prevista

Separar actividad efectiva para crear el sucesor del destino configurado del conector. En flujo virtual, conservar reglas y nodo del conector; guardar la actividad del responsable resuelto. En Ruta conservar el contexto de requisitos previamente implementado. Validar la diferencia de origen con política virtual y relaciones backend; mantener comparaciones estrictas en origen ordinario y sobre identidad, estado, versión y nodo.

La excepción virtual no equivale a ignorar discrepancias: debe acreditar usuario, grupo, actividad y ruta desde los repositorios existentes. Dependencia DI obligatoria en host real; consumidores antiguos que no la registren rechazan la diferencia.

## Validación pendiente

Tareas6.2..6.7 pendientes al registrar este diagnóstico. Se requieren pruebas focales y HTTP Production, regresión y una E2E propia que compruebe la consulta de bandeja y continuación. No se modifica2797 ni se confunde consulta SQL de bandeja con navegación UI. Cualquier preparación directa de selección debe limitarse a un estado nuevo propio y declararse. No prometer cero regresiones; registrar lo ejecutado y sus límites.

Resultado posterior: implementaci?n y E2E finalizadas en [14](14-E2E-Actividad-Virtual-Y-Continuidad.md). El409intermedio llev? a reutilizar el plan virtual tambi?n en la validaci?n bajo bloqueo. Se conservaron los snapshots del rechazo y el hist?rico0128.
