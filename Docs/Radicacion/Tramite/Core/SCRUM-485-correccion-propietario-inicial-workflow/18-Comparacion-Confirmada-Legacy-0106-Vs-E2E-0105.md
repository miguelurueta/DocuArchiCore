# SCRUM-485 — Comparación confirmada: legado 0106 frente a E2E 0105

El usuario proporcionó expresamente **2600466700106** como radicado recién registrado con el repositorio viejo. Esta es la referencia confirmada para contrastar la prueba moderna **2600496700105**. Sustituye la procedencia no confirmada de 0104 como base del contraste formal, sin reescribir sus reportes históricos.

Captura de solo lectura: 2026-11-03T00:06:33.827Z. Se comprobaron ocho grupos de tablas principales: seis con una fila y dos legítimamente vacíos; **100 columnas de filas presentes**. Se consultaron además once tablas auxiliares por consecutivo/identificador. No se ejecutaron POST, envíos, terminaciones ni reparaciones durante esta comparación.

**Dictamen: se confirma el nodo de flujo incorrecto y el problema de confirmación sin respuesta en la API moderna. Los registros actuales ya están vinculados, pero la captura del fallo demuestra que 0105 fue actualizado después. Las entradas no son idénticas y sus diferencias no se presentan como errores de código.**

## Entradas: coincidencias y diferencias

Ambos registros usan trámite 298 FACTURA CONTRATACION SERVICIO, plantilla 67, flujo 22, propietario Workflow 137, actividad 91 y vencimiento 2026-12-14. La configuración requiere_respuesta=0 y activo_modulo_respuesta=0 explica la ausencia de solicitud/auditoría de respuesta. El flujo tiene un único inicio: registro/nodo 170, actividad 91, usuario específico 0.

| Dato de entrada | Legado 0106 | E2E 0105 | Interpretación |
|---|---|---|---|
| Fecha documental | 2023-04-22 | 2019-10-07 | Entradas distintas; no defecto de fecha probado por este contraste. |
| Folios | 2 | 1 | Entradas distintas. |
| Destinatario interno, ID | 136 | 32 | Entradas distintas; no se confunde con propietario Workflow 137. |
| Área del destinatario, ID | 46 | 49 | Explica la diferencia del prefijo de los consecutivos. |
| Asunto, anexos y medio de recepción | Diferentes | Diferentes | Contenido privado omitido; no se atribuye la diferencia al mapeo del código. |
| TipoRadicado | NO DEFINIDO / 0 | INTERNA / 2 | Diferencia del contrato moderno declarada en la entrada de la E2E. |
| PLACA | Sin valor | Valor del fixture previo | Campo dinámico moderno obligatorio, independiente de interna/externa. |

El cuerpo moderno del consecutivo usa año de dos cifras, área con cuatro posiciones, plantilla con dos y contador con cinco. Por eso 26 + 0046 + 67 + 00106 y 26 + 0049 + 67 + 00105 son coherentes con áreas y contadores diferentes. No se declara un defecto del generador por esos prefijos. Se requiere una nueva reproducción con entradas idénticas para evaluar igualdad de campos documentales/destinatario; los errores de nodo y ausencia de respuesta sí pueden contrastarse con esta configuración común.

## Identificadores y estado actual

| Dato | Legado 0106 | E2E 0105 actual |
|---|---|---|
| Registro documental | 999 | 998 |
| Registro general | 1172 | 1171 |
| Estado DA | 280 | 279 |
| Estado operativo DA | 1 — pendiente | 1 — pendiente |
| Tarea vinculada desde DA | 1097 | 1096 |
| Estado Workflow | 2768 | 2767 |
| Datos dinámicos Workflow | 878 | 877 |
| Propietario Workflow | 137 | 137 |
| Actividad del actor | 91 | 91 |
| Flujo | 22 | 22 |
| Nodo del flujo | **170** | **91 — incorrecto** |
| Marcador estado Workflow | 1 | 0 — hallazgo abierto |
| Fecha de selección | NULL | Con fecha, política moderna previamente conservada |
| Flag_Flow de plantilla | 7 | 7 |

Hay una sola tarea y un solo estado Workflow por cada radicado en la captura actual. No se encontró un duplicado dentro de estos grupos.

## Qué cambió en 0105 después de la API fallida

| Campo | Captura al fallar el POST | Captura actual |
|---|---|---|
| RAD_GESTION.Flag_Flow | 2 | 7 |
| ra_rad_estados_modulo_radicacion.estado | 0 | 1 |
| ra_rad_estados_modulo_radicacion.id_tarea_workflow | 0 | 1096 |

Son exactamente los tres cambios de valores encontrados entre ambas capturas de 0105. Su tarea sigue siendo 1096 y conserva el nodo erróneo 91. No se ha establecido actor, mecanismo ni momento exacto de la intervención posterior. La revisión actual es de lectura y no produjo esos cambios. **El vínculo actual no convierte en exitoso el POST original**, cuyo HTTP 400, vínculo cero y Flag_Flow 2 permanecen acreditados en los reportes originales.

## Contraste tabla por tabla

| Tabla | Legado / moderna, filas | Resultado |
|---|---|---|
| RAD_GESTION | 1 / 1 | Datos de cada entrada e IDs propios; Flag_Flow 7 en ambas actualmente. Fechas documentales/folios/destinatario distintos se separan como entradas. |
| ra_registro_general_radicacion | 1 / 1 | Cada registro apunta a su propia fila documental, plantilla 67, consecutivo correspondiente y Flag_Flow 0. |
| ra_respuesta_radicado | 0 / 0 | Ausencia legítima en ambos casos: el trámite no requiere respuesta. |
| ra_rad_estados_modulo_radicacion | 1 / 1 | Actualmente ambos pendientes y vinculados a sus tareas respectivas; el vínculo de 0105 era cero al fallar la API. |
| ra_log_respuesta_radicado | 0 / 0 | Ausencia coherente con que no existe solicitud de respuesta. Este caso no prueba el formato de fecha de auditoría corregido en el caso anterior. |
| INICIO_TAREAS_WORKFLOW | 1 / 1 | Cabeceras con tarea propia, ruta 9 e instante de cada registro. |
| ESTADOS_TAREA_WORKFLOW | 1 / 1 | Propietario 137, actividad 91 y flujo 22 coinciden. Nodo 170 frente a 91 y marcador 1 frente a 0 mantienen los defectos. Selección moderna se conserva como diferencia previamente acordada. |
| DAT_ADIC_TARCONTABILIDADCCV | 1 / 1 | IDs/tarea/consecutivo propios y flujo 22 coherentes; el asunto y otros datos mapeados se contrastan con su entrada correspondiente. |

Las once tablas auxiliares revisadas son ra_entr_relacion_radicados, ra_relacion_radicados_respuestas, ra_registro_pqr, ra_anexos_respuesta, ra_log_radicados, ra_relacion_radicado_externo_expediente, ra_cierre_radicacion_auditoria, wf_log_estados_workflow, wf_log_workflow, tarea_pendiente y wf_gestion_tarea_usuario. Todas presentan cero filas asociadas a estos dos casos, igual en ambos. Es una comparación por conteos acotados, no una revisión de toda la base.

## Conclusiones sobre los defectos

1. **Nodo inicial: confirmado con el legado indicado por el usuario.** La configuración y 0106 guardan 170 en ID_ACTIVIDAD_FLUJO_TRABAJO; 0105 guarda 91, que es la actividad general. RegistrarTareaWorkflowInternaAsync utiliza IdActividadFlujoTrabajo cuando ese argumento requiere IdRegistroActividadFlujoTrabajo. La consulta de nodo de preview usa la PK del registro de actividad. El HTTP 409 de la tarea 1096 fue observado en la ejecución anterior; no se repitió aquí un GET ni se modificó la selección del legado.
2. **Confirmación con respuesta opcional: confirmado.** El legado 0106 tiene cero filas de respuesta/auditoría y aun así vínculo a 1097 y Flag_Flow 7. La API de 0105 falló porque el confirmador exige una respuesta única incondicionalmente. Los cambios posteriores del fixture no corrigen esa condición del código. Permitir ausencia debe depender de configuración backend, conservando rechazo de duplicados/vínculos cruzados; no crear una respuesta ficticia.
3. **Marcador: vuelve a confirmarse la diferencia funcional ya abierta.** Legado 1 y moderno 0. Su corrección conserva la dependencia con terminación documentada en [16-Dependencia-Marcador-Con-Terminacion.md](16-Dependencia-Marcador-Con-Terminacion.md); no se altera por este análisis.

Los textos, fechas de negocio y destinatario diferentes no constituyen defectos demostrados. El siguiente E2E equivalente debe construir su entrada desde 0106, después de corregir los defectos del alta; no se vuelve a ejecutar un POST con el código conocido como fallido para consumir otro consecutivo sin necesidad.

## Evidencias y alcance

[Comparación completa sanitizada](Evidencias/comparacion-confirmada-0106-vs-0105-2026-11-02.json): procedencia confirmada, inventario de 100 columnas, diferencias por campo, estado original/actual, configuración y conteos auxiliares. Snapshot completo privado: .tmp/scrum485-flujo/106-vs-105-snapshot-privado.json. Captura original fallida y HTTP del caso anterior: [17-E2E-Flujo-22-Factura-Contratacion-Servicio.md](17-E2E-Flujo-22-Factura-Contratacion-Servicio.md).

Se usaron consultas SELECT, sin modificaciones a lógica, configuración o datos. La matriz de configuraciones, correcciones pendientes y revisión integral siguen abiertas; este contraste no habilita publicación ni merge. La referencia 0104 continúa sin procedencia confirmada y queda excluida de esta aceptación.
