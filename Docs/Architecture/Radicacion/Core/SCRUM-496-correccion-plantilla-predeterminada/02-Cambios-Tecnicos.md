# SCRUM-496 — Cambios técnicos en curso

Estado parcial: implementación en los checkouts aislados registrados en `implementation-checkouts.json`. No entregada todavía a IIS ni publicada. Antecedente funcional: [BE-06](../AutocompleteRadicadosYDetalleDocumental/prompt/Backend/BE-06-correccion-plantilla-predeterminada.md).

## Selección por dirección

El contrato interno exige `DireccionPlantillaRadicacion.Entrante` o `Saliente`. Consulta como máximo dos filas activas de esa dirección, normalizando espacios exteriores y mayúsculas del tipo persistido. Rechaza cero o más de una antes de comprobar que la única activa tenga `util_default_radicado=1`. No usa el mayor ID, una selección global ni una tabla de respaldo. Comprueba identidad y nombre de tabla antes de devolver la configuración.

La consulta reutiliza `IDapperCrudEngine`. Su implementación agrega `RawConditions` literalmente después del WHERE, por lo que la condición parametrizada debe incluir `AND`. La primera ejecución con proveedor real detectó la omisión de ese conector; el resultado fallido se conserva y la segunda ejecución verifica la corrección. No se modificó el constructor SQL compartido.

La consulta histórica por ID explícito conserva su implementación. Una prueba con proveedor real confirma que sigue devolviendo una plantilla histórica inactiva; ese resultado no concede autorización para transiciones documentales.

## Proveedor y fixtures locales autorizados

El usuario autorizó utilizar la base local el 11 de noviembre de 2026. Se reutilizan las credenciales de configuración en memoria, sin copiarlas a documentación, argumentos, resultados ni código. Se exige un servidor local y opt-in explícito. Docker no forma parte de estos casos.

La inspección de solo lectura, registrada en [proveedor-local.json](Evidencias/proveedor-local.json), observó MySQL `5.1.37-community`, `REPEATABLE-READ` y `lower_case_table_names=1`. Las tablas de plantilla, consecutivo y estados son InnoDB con collation `latin1_swedish_ci`. La tabla de plantilla tiene PRIMARY sobre `id_Plantilla` y UNIQUE sobre `Nombre_Plantilla_Radicado`; no se observó un índice de estado/dirección. No se leyeron filas documentales ni se alteraron tablas fuente.

Cada prueba de integración crea dos esquemas propios con identificador aleatorio `scrum496_da_<id>` y `scrum496_otra_<id>`. El fixture contiene únicamente las cinco columnas que necesita el selector: ID, nombre de tabla, tipo, estado y marca. Usa InnoDB y los mismos dos tipos de índice; su collation `utf8_bin` es deliberadamente sensible a mayúsculas para comprobar que la normalización de la consulta funciona sin depender del collation local. No se presenta como copia íntegra del esquema productivo ni como prueba de alta completa.

La limpieza elimina exclusivamente los esquemas creados por la instancia de prueba, tras comprobar el prefijo y el identificador exacto de propiedad. No copia filas existentes, no rebobina secuencias y no cambia configuración ni tiempos de espera globales del servidor. Los errores de infraestructura hacen fallar los casos; no retornan anticipadamente como PASS.

## Revalidación y concurrencia

La variante transaccional recibe conexión/transacción abiertas del llamador y no las confirma, revierte ni cierra. Repite los criterios del selector con `FOR UPDATE`, además de contrastar el ID esperado. El alta establece explícitamente `RepeatableRead`, conserva Q01 como primera lectura/bloqueo de secuencia y revalida antes de consumo y escrituras Q02/Q03. El contraste de nombre de tabla evita usar metadata sustituida entre prevalidación y transacción.

La prueba real de concurrencia abre conexiones independientes: mantiene la selección protegida y solicita activar otra fila. Observa `LOCK WAIT` correspondiente al thread competidor en el monitor InnoDB; libera la transacción y comprueba que la activación termina y la consulta posterior rechaza la duplicidad. El monitor se examina solo en memoria porque puede contener consultas ajenas; no se publica su contenido. El sondeo espera una condición observada, con límite de duración, sin alterar el timeout global de MySQL 5.1.

Con los índices observados la lectura puede bloquear un conjunto amplio al recorrer las plantillas. El resultado demuestra el comportamiento del fixture InnoDB/MySQL indicado. No certifica otros motores, otros índices, exclusividad administrativa permanente ni todos los escenarios del alta y Workflow. La transacción y Workflow aplicables se acreditan posteriormente con las E2E reales y barreras de 05-Pruebas.md.

## Normas y alcance de aprobación

Aplican [LEG-01..08](../../../Core/REGLA-LEGIBILIDAD-METODOS.md), [ERR-01..08](../../../Core/REGLA-DIAGNOSTICO-ERRORES-API.md) y [DOC-01..08](../../../Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md). Las pruebas aquí descritas no constituyen por sí solas una aprobación arquitectónica ni la aceptación HTTP/E2E de SCRUM-496.

## Proyección de selección por consumidor

La matriz siguiente procede de respuestas HTTP ejecutadas en Production con dependencias de datos controladas. Los controllers, servicios y selector son productivos. Los tres consumidores que antes ocultaban el fallo como éxito vacío son token, fecha y listado; ahora rechazan la selección fallida. Con selección válida conservan el vacío de negocio, probado por separado. Los restantes mantienen sus códigos funcionales de rechazo.

| Verbo y ruta | Código público observado | message observado |
|---|---|---|
| GET `/api/PlantillaRadicado/listaPlantilla` | `PLANTILLA_RADICACION_DEFAULT_NOT_FOUND` | No se pudo encontrar la plantilla de radicación por defecto. Por favor, contacte a su administrador. |
| GET `/api/PlantillaRadicado/plantilla-default` | `PLANTILLA_RADICACION_DEFAULT_NOT_FOUND` | No se pudo encontrar la plantilla de radicacion por defecto. |
| GET `/api/radicacion/pendientes/contador` | `RADICACION_CONTADOR_VALIDATION` | No fue posible resolver la plantilla default de radicacion. |
| GET `/api/radicacion/pendientes/estado-activo` | `RADICACION_ACTIVO_VALIDATION` | No fue posible resolver la plantilla default de radicacion. |
| GET `/api/tramite/tramites/apListaRadicadosPendientes` | `PLANTILLA_RADICACION_DEFAULT_NOT_FOUND` | No fue posible validar la plantilla de radicación. |
| GET `/api/tramite/tramites/solicitaFechaLimiteRespuesta` | `PLANTILLA_RADICACION_DEFAULT_NOT_FOUND` | No fue posible validar la plantilla de radicación. |
| POST `/api/PlantillaRadicado/solicitaAutoCompleteTokenRadicado` | `PLANTILLA_RADICACION_DEFAULT_NOT_FOUND` | No fue posible validar la plantilla de radicación. |
| POST `/api/radicacion/pendientes/99/enviar-pendiente` | `RADICACION_ENVIAR_PENDIENTE_VALIDATION` | No fue posible resolver la plantilla default de radicacion. |
| POST `/api/radicacion/pendientes/99/tomar` | `RADICACION_TOMAR_PENDIENTE_VALIDATION` | No fue posible validar la plantilla de radicacion. |
| POST `/api/radicacion/registrar-entrante` | `PLANTILLA_RADICACION_DEFAULT_NOT_FOUND` | No se pudo encontrar la plantilla de radicación por defecto. Por favor, contacte a su administrador. |
| POST `/api/tramite/tramites/apListaRadicadosPendientes` | `PLANTILLA_RADICACION_DEFAULT_NOT_FOUND` | No fue posible validar la plantilla de radicación. |

Las once combinaciones devolvieron HTTP 400 ante los cinco fallos controlados y HTTP 401 sin JWT. No se uniformó el status de otros errores históricos. Cada rechazo del selector conserva causa disponible en DatabaseOperationDiagnostics, publica diagnóstico seguro separado de message y comparte requestId con el log. Los wrappers previos TomarDatabaseCall de esa selección se sustituyeron para evitar que ThrowIfFailed reemplazara el rechazo por un error genérico; las otras lecturas de Workflow permanecen en su mecanismo existente.

La consulta de días distingue internamente una fila con cero días de un trámite sin pertenencia a la plantilla. El servicio histórico TotalDiasVencimientoTramiteService reconstruye su respuesta y no copia esa metadata interna; FechaLimiteRespuestaService la utiliza para validar pertenencia y tampoco la publica en respuestas válidas.

## Evidencia final de concurrencia

Las barreras externas observaron un LOCK WAIT Q01, un INSERT Q03 bloqueado, una actualización administrativa de plantilla esperando el commit y dos SELECT de tomar esperando la fila de exclusión. El cambio previo a revalidar rechazó sin efectos; Q05 revirtió filas y secuencias; un alta válida confirmó antes de cambiar metadata y solo una de dos tomas simultáneas quedó activa. La exclusión y coordinación Workflow previas se conservaron, sin transacción distribuida nueva. Ver e2e-concurrencia.json.


## Corrección incremental REAL-02 — 2026-11-12

Hallazgo de metadatos resuelto en MiApp.Services `44e36128a77e8bb584fcbbaa0aae546ff0f67141`: destinos con nombre diferente al origen conservan su relación. El helper privado `ConstruirMetadataDestinosValidacionDinamicaAsync` tiene XML y sufijo Async; su llamada se actualizó sin cambiar la firma pública. [Resultado real consolidado](Evidencias/Validacion-Datos-Reales/02-Resultado-Consolidado.md): mismo arnés antes/después, HTTP200, 13 controles, 34 comprobaciones, script794 y metadatos completos; configuración, relaciones, consecutivos y conteos sin cambios durante la prueba.

Pendiente FE-REAL-02 en `tasks.md`: navegador del checkout `D:/imagenesda/React/DocuArchiCore.react` para asignación/bloqueo y limpieza/desbloqueo con datos reales. La lectura estática observa que los destinos empiezan editables y el formulario bloquea campos aplicados por asignación; no depende únicamente del flag soloLectura recibido. Las pruebas existentes ejecutadas en ese checkout produjeron 30 PASS y 1 fallo de etiqueta por mayúsculas sin aplicar cambios frontend; no se presenta ese resultado como E2E real. Véase [traspaso y normas](Traspaso-REAL-02.md).


## REAL-09 — Alta única y rectificación del mapeo físico

[Resultado consolidado](Evidencias/Validacion-Datos-Reales/09-Resultado-Consolidado.md):radicado2600466700158, documento1050, estado328=0, tarea1140/ruta9. Una sola llamada POST HTTP200/415ms; documento/estado/general/respuesta/tarea+1, consecutivos157→158, salientes436 y pendientes131 estables. Se conserva el registro marcado como prueba para REAL-10/11.

Se retira el supuesto dato faltante del ID136 y el fallo de remitente en REAL-09: la interpretación del arnés era incorrecta. RegistroPlantillaBuilder conserva desde antes de SCRUM-496 el mapeo físico histórico: Destinatario_Externo_id_Dest_Ext guarda destinatario interno; Remit_Dest_Interno_id_Remit_Dest_Int guarda remitente externo. El radicado anterior2600466700157 tiene remitente externo7 y destinatario interno136, ambos existentes, con identificación y nombre coherentes. No se repararon datos ni se cambió producción.

La fuente inicial y el fallo del arnés se preservan. La continuación de lectura aprobó40 comprobaciones sin otra alta. La identificación fue obtenida por asignación dinámica real y comparada sin guardar su contenido. Se completó REAL-05 positiva mediante el activo328/contexto/trámite1/ruta9. Pendientes:calendario2026, interacción visual FE-REAL-02 y siguientes transiciones. El contexto conserva gabinete0 configurado; esta prueba no certifica carga de documentos.

Comando de alta ejecutado una vez: RUN_SCRUM496_REAL_REGISTER=1/RUN_SCRUM496_REAL_REGISTER_WRITE=1 node Tools/e2e-agent/src/scrum496RealRegistrarEntrante.cjs. Verificación posterior: RUN_SCRUM496_REAL_REGISTER_VERIFY=1 node Tools/e2e-agent/src/scrum496RealVerificarRegistroEntrante.cjs.


## Aceptación posterior de REAL-04 por el usuario

REAL-04 queda **aprobada** por instrucción expresa del usuario, conservando el calendario actual y el resultado2026-11-26 observado en React. REAL-04.2 se cierra por dispensa, sin carga de festivos ni nueva ejecución. Las referencias cronológicas anteriores al calendario pendiente describen el estado histórico; el estado vigente está en [la aceptación consolidada](Evidencias/Validacion-Datos-Reales/04-Resultado-Consolidado.md). No se certifica actualización ni corrección normativa del calendario. La batería tiene11 casos aprobados en sus alcances, uno por aceptación expresa de la limitación. La revisión final y publicación conservan sus controles propios.
