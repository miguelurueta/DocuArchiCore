# SCRUM-485 — Regresión final E2E con aprobación por caso

Estado posterior de revisión y tareas: [34 — revisión integral y pendientes](34-Revision-Integral-Y-Pendientes-De-Publicacion.md). Los estados de pendientes que aparecen abajo corresponden al momento de cada ejecución y se conservan como historia.

Esta ronda complementa las pruebas incrementales de [20 — flujo corregido](20-Correcciones-Nodo-Respuesta-Y-Marcador.md), [29 — continuidad Workflow](29-Implementacion-Traspaso-Automatico-Workflow.md) y [32 — relacionados](32-Implementacion-Y-E2E-Radicacion-Relacionada.md). El usuario solicitó ejecutar una prueba a la vez, con su aprobación. No modifica lógica productiva ni representa cierre global del SCRUM. Corresponde al avance de19.4/RQ-15, con cinco pendientes globales conservados.

## Prueba1: alta con flujo22

El usuario aprobó la ejecución con el mensaje literal «aprobada», después de presentar los parámetros consultados en la base actual. La aprobación autoriza esta alta y su verificación; el usuario aprobó después el resultado y confirmó «la tarea se envio por el flujo». Una lectura posterior observó el estado DA292 en2. Evidencia separada: [aceptación del caso1](Evidencias/regresion-final-01-aceptacion-usuario.json). El agente no ejecutó ese envío.

| Dato | Resultado comprobado |
|---|---|
| Referencia legacy confirmada previamente | 2600466700106 |
| Trámite / plantilla | 298 FACTURA CONTRATACION SERVICIO /67 |
| Modalidad backend |2, continuidad en Radicación |
| Fecha documental / vencimiento / folios |2023-04-22 /2026-12-14 /2, valores guardados en la referencia actual |
| Flujo / nodo / actividad |22 /170 /91 |
| Nuevo radicado |**2600466700119** |
| Documento / estado DA / tarea Workflow |1012 /292 /1106 |
| Estado final conservado |**Asignado0**, sin envío a pendiente ni terminación |
| Propietario Workflow / radicador |137 /27 |
| Marcador Workflow / selección inicial |1 /presente |
| Respuesta y auditoría de respuesta |Ausentes, conforme a requiere_respuesta0 |
| HTTP registro / preview de conectores |200 /200 |
| Comprobaciones funcionales |21 aprobadas,0 fallidas |
| Comparación de tablas |8 grupos,100 columnas de6 filas presentes; las2 tablas de respuesta permanecen sin filas |
| Comparación exacta de columnas |71 iguales,29 diferencias explicadas,0 sin explicar |
| Referencia legacy |Hash anterior y posterior idénticos |

El flujo22 se selecciona explícitamente: no se presenta como ID_WF_FLUJOS_TRABAJO configurado en el trámite, cuyo campo esNULL. PLACA y TipoRadicado conservan las diferencias modernas declaradas antes de ejecutar. Las demás diferencias corresponden a identidades/consecutivos nuevos, instante operativo, selección moderna y estado legacy pendiente frente al nuevo asignado. Cada diferencia queda clasificada por tabla y columna en la evidencia; no se normalizan silenciosamente campos documentales.

El primer intento falló en el arranque de la API por EventLog de Windows bajo aislamiento, antes del POST de negocio; no se le atribuye creación de radicado. El segundo intento fuera del aislamiento terminó correctamente. Ambos reportes originales y las instantáneas completas permanecen en.tmp; la evidencia pública conserva hashes y resultados sanitizados.

Comando ejecutado: node Tools/e2e-agent/run-scrum485-flow-corrected.cjs --live --current-test-db. Usa API completa enProduction, autenticación real y las bases DA/WF del equipo; fuentes y ensamblados se contrastan por hashes. No repetir este comando para inspeccionar0119: genera una nueva alta si el contexto está libre.

Evidencias: [E2E real](Evidencias/regresion-final-01-flujo-e2e-real.json) y [comparación completa](Evidencias/regresion-final-01-flujo-comparacion-columnas.json).

## Continuidad con aprobación

| Caso | Estado de esta ronda |
|---|---|
|1 Flujo |Automático y usuario aprobados; envío por flujo confirmado por el usuario |
|2 Ruta |Automático y usuario aprobados; envío por ruta confirmado por el usuario |
|3 Continuación desde Workflow |Automático y usuario aprobados; aceptación en el contexto de revisión en Workflow |
|4 Solo soporte documental |Automático y usuario aprobados; aceptación en el contexto de revisión del radicado asignado |
|5 Expediente y obligatoriedad |Automático y usuario aprobados; usuario confirmó envío a Gestión |
|6 Radicado relacionado |Automático y usuario aprobados, con verificación adicional en BD; usuario confirmó envío al usuario |
|7 Alta normal sin relaciones |Resultado técnico aceptado al aprobar la ronda; sin comprobación UI explícita |
|8 Pendiente y retoma |Automático y usuario aprobados |

Cada caso debe conservar sus entradas, versión comprobada, resultado HTTP, persistencia y diferencias. Los negativos se preparan con el caso correspondiente. Un defecto que obligue a cambiar código requiere revisar qué pruebas previas quedaron afectadas. Esta ronda no afirma pruebas UI automatizadas, carga documental ni terminación completa; el consumo del marcador1 por terminación conserva su aceptación separada enSCRUM-487/22.4. Validación documental local acredita correspondencia estructural, no fidelidad completa de comportamiento.

## Prueba 2: alta por ruta sin flujo

El usuario aprobó el caso 1 y autorizó continuar con la siguiente prueba. El preflight no encontró otro radicado activo del mismo actor y plantilla; el estado 292 del caso 1 ya estaba en 2. El agente no ejecutó la transición del caso 1 ni liberó estados para preparar el caso 2.

| Dato | Resultado comprobado |
|---|---|
| Referencia legacy |2600466700108 |
| Trámite / plantilla |296 FACTURA SERVICIOS PUBLICOS /67 |
| Fecha documental / vencimiento / folios |2023-04-25 /2026-11-06 /2 |
| Modalidad / ruta / flujo / nodo |2 /9 /0 /0 |
| Nuevo radicado |**2600466700120** |
| Documento / estado DA / tarea Workflow |1013 /293 /1107 |
| Estado conservado |Asignado 0, marcador Workflow 1 y selección inicial presente |
| Propietario / actividad |137 /91 |
| Respuesta / auditoría de respuesta |Ausentes, conforme a requiere_respuesta=0 |
| HTTP registro / preview de conectores |200 /200 |
| Comprobaciones funcionales |23 aprobadas, 0 fallidas |
| Comparación |8 grupos, 100 columnas; 70 iguales, 30 diferencias explicadas, 0 sin explicar |
| Referencia legacy |Hash anterior y posterior idénticos |

Se conservaron las diferencias modernas declaradas de PLACA y TipoRadicado. La ausencia de flujo en RAD_GESTION sigue representada por NULL moderno frente a 0 legacy: es la diferencia documentada en [21 — ruta](21-E2E-Ruta-Sin-Flujo-Legacy-0108.md). Las tablas Workflow mantienen flujo/nodo 0 y el GET real de conectores devuelve éxito. Este resultado no demuestra compatibilidad de todos los consumidores con ambas representaciones. Las demás diferencias se clasificaron por columna; no se ocultan diferencias de valores mediante normalización general.

Comando ejecutado: node Tools/e2e-agent/run-scrum485-route.cjs --live --current-test-db. API completa en Production, login real y bases DA/WF actuales; fuentes y ensamblados contrastados por hashes. No se modificaron código productivo, configuraciones ni históricos; tampoco se enviaron documentos a pendiente o terminación desde este arnés.

Evidencias: [E2E real caso 2](Evidencias/regresion-final-02-ruta-e2e-real.json) y [comparación de columnas](Evidencias/regresion-final-02-ruta-comparacion-columnas.json). El usuario aprobó el resultado con «aprobada se envio a ruta». Evidencia separada: [aceptación del caso2](Evidencias/regresion-final-02-aceptacion-usuario.json). La lectura posterior del estado DA293 obtuvo 2. Posteriormente el usuario autorizó y aprobó el caso3, documentado a continuación; el agente no ejecutó el envío por ruta del caso2. Las pruebas actuales no cierran 19.4, 22.4 ni los demás pendientes globales.

## Prueba 3: SOLICITUD con continuación desde Workflow

El usuario autorizó expresamente esta prueba con «autorizado», después de presentar la configuración y las verificaciones esperadas. Se ejecutó una sola alta con API completa en Production, login real y las bases DA/WF actuales. No se modificaron código productivo, configuraciones ni registros anteriores para preparar el caso.

| Dato | Resultado comprobado |
|---|---|
| Trámite / plantilla / modalidad |2 SOLICITUD /67 /1 |
| Nuevo radicado / documento |**2600456700121** /1014 |
| Nueva tarea Workflow |**1108** |
| Propietario / actividad / ruta |137 /91 /9 |
| Flujo / nodo |0 /0 |
| Marcador Workflow / selección inicial |**0 /NULL** |
| Estados en ra_rad_estados_modulo_radicacion |**0 filas** |
| Marcador plantilla / registro general |1 /0 |
| Respuesta requerida / expediente obligatorio |Sí /no |
| Solicitud y auditoría de respuesta |Una fila de cada una; solicitud vinculada a tarea1108/ruta9 y auditoría ligada a esa solicitud |
| Registro HTTP |200, success=true |
| Comprobaciones |21 aprobadas,0 fallidas |
| Consecutivos |Un solo incremento, documento y código de barras |
| Captura inicial de comparación |Moderno2600456700115/tarea1102, previamente aprobado |
| Comparación completa |8 grupos,159 columnas de7 filas presentes; 131 iguales,28 diferencias explicadas,0 sin explicar |
| Referencia0114 |Estado288 intacto por hash anterior/posterior |

La ausencia de estado DA, el marcador0 y la selecciónNULL corresponden a la modalidad1; la gestión posterior continúa desde Workflow. La prueba verifica persistencia inicial y conserva la tarea para revisión manual. No afirma que se haya consultado automáticamente la interfaz Workflow ni ejecutado selección, carga documental o terminación.

La comparación usa la **captura inicial moderna0115**, conservada desde su ejecución original y aceptada por el usuario. No se presenta como referencia legacy ni como estado actual de0115. Las diferencias se limitan a identidades y vínculos nuevos, consecutivo, instante operativo, marcador de asunto único de cada ejecución y auditoría del propio radicado. Todos los valores restantes se contrastaron exactamente. La fecha documental usa el día de la base y el vencimiento proviene de la API existente para SOLICITUD; los campos restantes proceden del fixture moderno previamente ejecutado. Las entradas completas permanecen privadas con hash.

Comando ejecutado: node Tools/e2e-agent/run-scrum485-workflow-transfer.cjs --live --current-test-db. Antes y después de ejecutar se contrastaron las24 fuentes del review vigente; el arnés también verificó identidad autenticada y coincidencia de ensamblados entre API, repos hermanos y pruebas. Repetir el POST crearía otro radicado: esta ejecución no es una operación de recuperación.

Evidencias: [E2E real caso3](Evidencias/regresion-final-03-workflow-e2e-real.json) y [comparación con captura0115](Evidencias/regresion-final-03-workflow-comparacion-columnas.json). El usuario respondió «aprobado» a la solicitud de confirmar la tarea1108 en Workflow. Se registra su aceptación del resultado en ese contexto, sin atribuir una descripción de pantalla, carga, selección o terminación no confirmadas. Evidencia: [aceptación del caso3](Evidencias/regresion-final-03-aceptacion-usuario.json). Posteriormente el usuario autorizó y aprobó el caso4, documentado a continuación. Los cinco pendientes globales permanecen abiertos.

## Prueba 4: DEMANDAS, solo soporte documental

El usuario autorizó esta ejecución con «autorizado» después de presentar el alcance: alta asignada, sin Workflow ni solicitud de respuesta. Se reutilizó el arnés existente en su rama por defecto; no se pasaron opciones de pendiente ni de cierre. La consulta previa del arnés descartó otro activo del mismo actor y plantilla; no se liberó automáticamente ningún radicado.

| Dato | Resultado comprobado |
|---|---|
| Trámite / plantilla / modalidad |6 DEMANDAS /67 /3 |
| Referencia legacy |2600456700110 |
| Fecha documental / vencimiento / folios |2026-11-01 /2026-11-10 /20 |
| Nuevo radicado / documento |**2600456700122** /1015 |
| Estado DA / estado conservado |294 /**asignado0** |
| Propietario radicador |27, actor autenticado Gestión141 |
| id_tarea_workflow |**0** |
| Cabecera / estados / datos Workflow del nuevo radicado |0 /0 /0 filas |
| Solicitud / auditoría de respuesta |0 /0 filas |
| requiere_respuesta configurado / efectivo |1 /0, exclusión aprobada de modalidad3 |
| Marcador plantilla / registro general |7 /0 |
| Registro HTTP |200, success=true |
| Comprobaciones |21 aprobadas,0 fallidas |
| Comparación común de filas presentes |8 grupos,60 columnas de3 filas presentes en ambos registros; 42 iguales,18 diferencias explicadas,0 sin explicar |
| Referencia legacy |Hash anterior y posterior idénticos |
| Transiciones adicionales |Ninguna; no ejecutó pendiente, toma ni cierre |

La referencia legacy conserva una solicitud y una auditoría de solicitud aunque no tiene Workflow. En el nuevo radicado se omiten ambas por la política aprobada de [24 — soporte sin respuesta](24-Implementacion-Soporte-Sin-Solicitud-Respuesta.md). No se consideran errores de regresión ni se eliminan las filas del legado. Sus columnas no se cuentan como comparadas porque no existe fila moderna equivalente. Los tres grupos Workflow permanecen vacíos; sus conteos globales anteriores y posteriores coinciden.

Las diferencias de las filas comunes corresponden a identidades/consecutivos nuevos, instante operativo, estado legacy pendiente frente al nuevo asignado, representación de ausencia de error, ausencia de flujo0/NULL y los valores modernos de PLACA/TipoRadicado previamente declarados. Cada diferencia queda identificada por tabla y columna. La prueba observó una advertencia no bloqueante RADICACION_SOPORTE_RESPUESTA_OMITIDA con RequestId y valores configurado=true/efectivo=false; el aviso no impidió el alta ni modificó la configuración.

Comando ejecutado: node Tools/e2e-agent/run-scrum485-support-policy.cjs --live --current-test-db. API completa en Production, autenticación real y bases DA/WF del equipo; fuentes y ensamblados contrastados por hashes. El radicado permanece asignado para que el usuario revise su disponibilidad y agregue documentos si lo desea. **Esta ejecución no cargó documentos** ni demuestra por sí sola esa operación.

Evidencias: [E2E real caso4](Evidencias/regresion-final-04-soporte-e2e-real.json) y [comparación con0110](Evidencias/regresion-final-04-soporte-comparacion-columnas.json). El usuario respondió «aprobado» a la solicitud de confirmar el radicado asignado en Radicación. Evidencia separada: [aceptación del caso4](Evidencias/regresion-final-04-aceptacion-usuario.json). No confirma carga documental, pendiente ni cierre. Posteriormente el usuario autorizó y aprobó el caso5, documentado a continuación. Los cinco pendientes globales continúan abiertos.

## Prueba 5: expediente obligatorio, rechazo y alta válida

El usuario autorizó ambos casos con «autorizado» después de presentar el trámite295 y confirmar el expediente647 abierto. El arnés volvió a consultar configuración, apertura del expediente y ausencia de otro activo antes de escribir. No movió otros radicados ni reparó la referencia0113, que sigue pendiente1.

| Caso | Resultado comprobado |
|---|---|
| Sin expediente |HTTP400, RADICACION_EXPEDIENTE_REQUIRED |
| Snapshot después del rechazo |Idéntico: máximo ID documental, consecutivos documental/código de barras, estadoDA287 y maestro del expediente647 |
| Con expediente647 abierto |HTTP200, success=true; código canónico backend persistido |
| Nuevo radicado / documento |**2600456700123** /1016 |
| Estado DA / tarea Workflow |295 /1109 |
| Estado conservado |**Asignado0**, sin pendiente ni terminación |
| Trámite / plantilla / modalidad |295 TUTELAS CAMARA /67 /2 |
| Expediente |**647**, estado abierto1 |
| Fecha documental / vencimiento |2026-11-03 /2026-11-12, vencimiento resuelto por la API existente |
| Propietario / actividad / ruta / flujo / nodo |137 /91 /9 /0 /0 |
| Marcador Workflow / selección inicial |1 /presente |
| Solicitud y auditoría de respuesta |Una fila de cada una, vinculadas a la nueva tarea y entre sí |
| Auditorías de cierre del nuevo estado |0 |
| Comprobaciones |22 aprobadas,0 fallidas |
| Comparación con captura inicial moderna0114 |8 grupos/171 columnas; 137 iguales,34 diferencias explicadas,0 sin explicar |

La lectura del código vigente confirma que la validación de expediente devuelve REQUIRED antes de invocar la persistencia del alta: RegistrarRadicacionEntranteService.cs, validación en303 y persistencia desde536. El digest negativo compara los elementos declarados arriba; no se presenta como auditoría exhaustiva de todas las tablas. El positivo creó una única identidad documental y conserva ID647/código backend en el radicado.

Las ocho agrupaciones contienen una fila cada una. Las diferencias respecto de la **captura inicial moderna0114**, previamente aprobada, corresponden a nuevas identidades y vínculos, consecutivo, instante operativo/selección inicial, asunto único de cada ejecución y auditoría de su propio consecutivo. Se contrastaron exactamente los demás valores. La captura es histórica: no se afirma que describa el estado actual de0114 ni se presenta como una referencia legacy nueva. Las fuentes y los ensamblados se verificaron por hashes.

El hash del estado de referencia0113 y el hash de ID/código/estado del maestro647 coinciden antes y después. Esa lectura del maestro no cubre todas sus columnas. El arnés no cargó archivos ni ejecutó pendiente, toma o terminación; tampoco modificó el estado del expediente para simular un rechazo por cierre.

**Límite vigente:** esta prueba valida el vínculo del **radicado** con el expediente. El hallazgo posterior a la carga de0114 en [27 — E2E de expediente y revisión de almacenamiento](27-E2E-Real-Expediente-Obligatorio-295.md) describe una propagación documental incompleta. No se corrigió ni se verificó mediante esta alta; una aprobación de este resultado no certifica la relación del archivo cargado con el inventario/expediente.

Comando ejecutado: node Tools/e2e-agent/run-scrum485-expediente-required-registration.cjs --live --current-test-db. API completa en Production, login real y bases DA/WF actuales; sin cambios de lógica productiva.

Evidencias: [E2E real caso5](Evidencias/regresion-final-05-expediente-e2e-real.json) y [comparación con captura0114](Evidencias/regresion-final-05-expediente-comparacion-columnas.json). El usuario confirmó «aprobado enviado a gestion». Evidencia separada: [aceptación del caso5](Evidencias/regresion-final-05-aceptacion-usuario.json). La lectura posterior observó estado DA2; el envío a Gestión se atribuye a su confirmación, no a un POST del agente. El hallazgo de propagación documental sigue separado. Posteriormente el usuario autorizó el caso6 y delegó la comprobación adicional de su relación, documentadas a continuación. Los cinco pendientes globales permanecen abiertos.

## Prueba 6: TUTELAS relacionada con radicado existente

El usuario autorizó los dos negativos y una sola alta positiva con «autorizado». El arnés consultó las identidades del legacy0116 y del hijo0082, la configuración de relacionado3 y la ausencia de otro activo. No movió registros para liberar el contexto. Se verificaron las24 fuentes vigentes antes y después de ejecutar; el arnés también contrastó los ensamblados y la identidad autenticada.

| Caso / dato | Resultado comprobado |
|---|---|
| Referencia inexistente |HTTP400, RADICACION_RELACION_NOT_FOUND |
| Consecutivo válido con identificadores cruzados |HTTP400, RADICACION_RELACION_INCONSISTENT |
| Ambos rechazos |Con RequestId y snapshots de consecutivos, documentos y relaciones sin cambios |
| Alta válida |HTTP200, success=true |
| Nuevo radicado / documento |**2600576700124** /1017 |
| Estado DA / tarea Workflow / relación |296 /1110 /4 |
| Estado conservado |**Asignado0**, marcador Workflow1 y selección inicial presente |
| Trámite / modalidad / tipo documental |3 TUTELAS /2 /3 relacionado |
| Fecha documental / vencimiento / folios |2026-10-29 /2026-11-04 /1, valores persistidos del legacy0116 |
| Hijo relacionado |**2600576700082**, documento975/plantilla67 |
| Identificadores del hijo recibidos / resueltos |0/0 en entrada;975/67 confirmados por backend |
| Propietario / actividad / ruta / flujo / nodo |137 /91 /9 /0 /0 |
| Solicitud y auditoría de respuesta |Vinculadas con la tarea nueva y entre sí |
| Consecutivo / nuevas relaciones |Un solo incremento /una relación nueva |
| Comprobaciones |37 aprobadas,0 fallidas |
| Comparación con legacy2600576700116 |9 grupos/178 columnas;130 iguales,48 diferencias explicadas,0 sin explicar |
| Referencias protegidas |Hash anterior y posterior idénticos |

El padre conserva su consecutivo completo y la identidad documental nueva. El hijo975 y las filas históricas no se modificaron. La captura compara exactamente las columnas y distingue los nuevos IDs/fechas, selección moderna, actor explícito y vínculo de respuesta, ID hijo canónico frente al0 legacy, estado nuevo asignado frente a referencia pendiente, representación0/NULL, recorte de espacios del responsable, auditoría/IP y las diferencias PLACA/TipoRadicado ya declaradas. Los IDs físicos de remitente/destinatario, área y modo relacionado coinciden con la referencia; no se repite la inversión del fixture0117 documentada en32.

El snapshot de cada negativo contiene consecutivos documental/código de barras, máximo ID y conteo de documentos, y conteo de relaciones; no se presenta como revisión de todas las columnas de toda la base. La comprobación de referencias protegidas tiene su propio digest, que incluye filas de documento, general, relaciones, estados DA y cabeceras/estados Workflow declarados por el arnés.

Comando ejecutado: node Tools/e2e-agent/run-scrum485-related-registration.cjs --live --current-test-db. API completa en Production, login real y bases DA/WF actuales. Sin cambios de código productivo o configuración. El nuevo radicado queda asignado para revisión, sin carga documental, pendiente ni terminación.

Evidencias: [E2E real caso6](Evidencias/regresion-final-06-relacionado-e2e-real.json) y [comparación con0116](Evidencias/regresion-final-06-relacionado-comparacion-columnas.json). El usuario solicitó «confirma por mi». Una lectura independiente confirmó relación4, padre1017/2600576700124 e hijo975/2600576700082, plantilla67 en ambos y sin duplicados. Estado DA observado=0, tarea1110. Evidencia: [verificación delegada](Evidencias/regresion-final-06-verificacion-delegada.json). Esa comprobación fue del agente, sin observación UI. Posteriormente el usuario confirmó «aprobada enviada al usuario»; la nueva lectura DA observó estado2. Evidencia independiente: [aprobación posterior del usuario](Evidencias/regresion-final-06-aceptacion-usuario.json). El envío no lo ejecutó el agente ni se atribuye a esta lectura la comprobación del receptor final. Caso7 pendiente de autorización. Los cinco pendientes globales siguen abiertos.

## Prueba 7: alta normal sin expediente ni relacionados

El usuario autorizó una sola alta con «autorizado» después de presentar TUTELAS nuevo1, sin expediente ni relacionados, con fecha actual y vencimiento de la API. Se agregó un arnés de regresión en Tools/e2e-agent que reutiliza el arranque, autenticación y lector SQL existentes. Su ejecución contiene exactamente un POST de registro y no incluye pasos de pendiente, toma o terminación. El chequeo node --check pasó antes de ejecutarlo; no se modificó código productivo.

| Dato | Resultado comprobado |
|---|---|
| Nuevo radicado / documento |**2600456700125** /1018 |
| Estado DA / tarea Workflow |297 /1111 |
| Estado conservado |**Asignado0** |
| Trámite / plantilla / modalidad |3 TUTELAS /67 /2 |
| Tipo documental solicitado y guardado |**Nuevo1**; no se transformó en relacionado3 |
| Expediente |ID0 y texto vacío |
| Relaciones del nuevo padre |**0 filas**; conteo global de relaciones sin cambios |
| Fecha documental / vencimiento |2026-11-04 /2026-11-05, día de la base y API existente |
| Folios |20, conservados de la referencia |
| Propietario / actividad / ruta / flujo / nodo |137 /91 /9 /0 /0 |
| Marcador Workflow / selección inicial |1 /presente, sin fecha de cierre |
| Solicitud / auditoría de respuesta |Una fila cada una y vínculos coherentes con la nueva tarea |
| Marcador plantilla / general |7 /0 |
| Fecha límite API / registro HTTP |200 /200 |
| Comprobaciones |29 aprobadas,0 fallidas |
| Consecutivos y documentos |Un incremento documental y de código de barras; un documento nuevo |
| Comparación con captura inicial legacy0100 |8 grupos/171 columnas;119 iguales,52 diferencias explicadas,0 sin explicar |
| Referencia actual0100 |Hash anterior y posterior idénticos |

La lista relacionada vacía y el expediente ausente son válidos para este trámite y conservan nuevo1. La comparación utiliza los archivos históricos DA-legacy/WF-legacy de0100: no infiere su estado actual desde esa captura. La referencia actual se consulta por separado para verificar que esta ejecución no la modifica.

Las fechas actuales y el vencimiento API difieren de los valores históricos2026-11-01/2026-11-03; esa política fue presentada antes de autorizar. El asunto único identifica la única solicitud. PLACA y TipoRadicado conservan las diferencias modernas previamente declaradas. Las demás diferencias se clasifican por columna: nuevos IDs/vínculos/consecutivo, instante operativo y auditoría con fecha/hora completas, selección moderna, actor y vínculo de solicitud, formato puntual de textos equivalentes y representaciones0/NULL o NULL/cadena vacía. No se normalizan indiscriminadamente los demás valores.

Comando ejecutado: node Tools/e2e-agent/run-scrum485-normal-registration.cjs --live --current-test-db. API completa en Production, login real y bases DA/WF actuales; fuentes y ensamblados contrastados por hashes. Evidencias: [E2E real caso7](Evidencias/regresion-final-07-normal-e2e-real.json), [comparación completa](Evidencias/regresion-final-07-normal-comparacion-columnas.json) y [copia exacta del arnés ejecutado](Evidencias/regresion-final-07-arnes-normal.cjs.txt).

El radicado queda asignado para revisión. Puede reutilizarse para el caso8 de pendiente y retoma si el usuario autoriza esas transiciones y el contexto sigue siendo válido; no se ejecutaron en este caso ni se presupone esa autorización. Los cinco pendientes globales siguen abiertos.

## Prueba 8: pendiente y retoma del mismo radicado125

Después de presentar el caso7 y proponer reutilizar su radicado, el usuario respondió «autorizado». Se ejecutó únicamente0→1→0 mediante las APIs existentes, sobre el estado297 y la tarea1111. No se creó otro radicado ni se alteró un activo distinto. Se registra [continuidad autorizada del caso7](Evidencias/regresion-final-07-continuidad-autorizada.json), sin atribuir a esa palabra una descripción de pantalla no suministrada.

| Dato | Resultado comprobado |
|---|---|
| Radicado / documento / estado DA / tarea |**2600456700125** /1018 /297 /**1111** |
| Estado inicial / pendiente / retomado |**0 →1 →0** |
| Enviar a pendiente / tomar |HTTP200 /200 |
| Identidad devuelta al retomar |Mismos radicado, documento, estado y tarea |
| WorkflowFueCreado |false |
| Nuevos radicados / nuevas tareas |0 /0 |
| Cambios en pendiente |Solo el campo estado de la fila DA,0→1 |
| Comparación final |8 grupos/171 columnas: **idénticas al inicio**,0 cambios |
| Workflow |Mismo propietario137, actividad91, marcador1, selección/fechas/vínculos completos sin sobrescrituras |
| Documento / general / respuesta / auditoría |Filas y valores completos sin cambios |
| Consecutivos, relaciones y conteos declarados |Hash anterior y posterior idénticos |
| Comprobaciones |20 aprobadas,0 fallidas |
| Estado final conservado |**Asignado0**, sin carga ni cierre |

Se capturaron ocho agrupaciones completas antes, en pendiente y retomado. La comparación intermedia normaliza únicamente el estado DA para demostrar que todos los demás valores quedaron intactos; las capturas originales se conservan sin modificar. La comparación final no normaliza campos: el digest es idéntico al inicial. Los171 campos por checkpoint no se presentan como342 campos únicos. Los contadores declarados incluyen máximos/conteos documentales, consecutivos, relaciones, cierre del estado propio y conteos Workflow; no son una auditoría completa de toda la base.

Antes de las transiciones se comprobaron la procedencia del fixture7, estado0/propietario/plantilla/tarea exactos, selección existente, actividad abierta y ausencia de otro activo. La toma usa tarea1111 y devuelve WorkflowFueCreado=false. La prueba cubre la conservación de fechas existentes; no simula históricas con selección ausente, rechazo de otro propietario ni carreras concurrentes con otra alta.

Se agregó un arnés de pruebas que reutiliza arranque/API/login/lector SQL existentes; node --check pasó antes de ejecutarlo. No se cambió lógica productiva. Comando: node Tools/e2e-agent/run-scrum485-pending-roundtrip.cjs --live --current-test-db. API completa enProduction y bases DA/WF actuales, con fuentes y ensamblados contrastados por hashes.

Evidencias: [E2E real caso8](Evidencias/regresion-final-08-pendiente-retoma-e2e-real.json), [comparación de las tres capturas](Evidencias/regresion-final-08-pendiente-retoma-comparacion.json) y [arnés exacto ejecutado](Evidencias/regresion-final-08-arnes-pendiente-retoma.cjs.txt). El usuario respondió «aprobado» al resultado del caso8 y al resumen de la ronda. Evidencia: [aprobación del usuario](Evidencias/regresion-final-08-aceptacion-usuario.json). Se acepta el resultado técnico presentado; no se inventa una comprobación UI de cada caso.

Los ocho escenarios previstos en esta ronda tienen resultado automático aprobado con límites declarados. Esto no cierra por sí solo19.4 ni los otros cuatro pendientes globales: no cubre todos los trámites/configuraciones ni reemplaza la revisión integral, aceptación coordinada de terminación, autorización de publicación y entrega por repositorio. El hallazgo de propagación del expediente durante almacenamiento documentado en27 permanece separado; ninguna de estas altas prueba su corrección.

## Cierre de esta ronda aprobada

El usuario aprobó el caso8 y los resultados técnicos presentados de los ocho escenarios. La ronda reúne194 comprobaciones aprobadas en las ocho ejecuciones finales, sin fallos en esas ejecuciones. La verificación independiente adicional del caso6 queda separada; los intentos históricos y sus límites permanecen intactos.

| Escenario | Radicado | Tarea Workflow | Comprobaciones | Resultado técnico |
|---|---|---|---|---|
| 1 — Flujo | 2600466700119 | 1106 | 21 | Aprobado |
| 2 — Ruta | 2600466700120 | 1107 | 23 | Aprobado |
| 3 — Continuación Workflow | 2600456700121 | 1108 | 21 | Aprobado |
| 4 — Soporte documental | 2600456700122 | No aplica | 21 | Aprobado |
| 5 — Expediente obligatorio | 2600456700123 | 1109 | 22 | Aprobado |
| 6 — Radicado relacionado | 2600576700124 | 1110 | 37 | Aprobado |
| 7 — Alta normal sin relaciones | 2600456700125 | 1111 | 29 | Aprobado |
| 8 — Pendiente y retoma | 2600456700125 | 1111 | 20 | Aprobado |

Se crearon siete radicados durante esta ronda; el caso8 reutilizó125, que quedó asignado0 con la misma tarea1111 y171 columnas finales idénticas al inicio. Los estados de los demás casos se conservan según sus capturas y confirmaciones posteriores, sin presentar capturas históricas como lecturas actuales.

[Resumen trazable de la ronda](Evidencias/regresion-final-ronda-aprobada.json). La aceptación técnica agregada no implica observación UI individual del caso7 ni carga/terminación no confirmadas. Permanecen abiertos10.5,10.6,19.4,20.5 y22.4; esta aprobación no autoriza publicación ni merge. El hallazgo documental de27 y la matriz completa de configuraciones conservan sus límites.
