# SCRUM-485 — E2E real y comparación del alta con el legado

Ejecución real: 2026-11-02. Se usó la API completa en Production, autenticación/JWT reales y las bases DA/WF actuales del equipo, sin Docker ni dobles de persistencia. **37 comprobaciones funcionales aprobadas, cero fallidas**, más dos búsquedas reales por consecutivo. El informe original conserva el estado passed_core_checks_with_comparison_differences: ejecutar y aprobar esas comprobaciones no declara equivalencia completa con el legado.

## Registros creados y conservados

| Radicado | ID registro | ID estado DA | Tarea Workflow | Estado DA al finalizar |
|---|---|---|---|---|
| 2600456700101 | 994 | 275 | 1092 | 1 — pendiente |
| 2600456700102 | 995 | 276 | 1093 | 0 — activo |

Referencia legacy: **2600456700100**, registro 993, estado 274 y tarea 1091. Su captura al momento del alta se comparó con el primer registro nuevo. El hash de sus ocho grupos de tablas antes/después de la prueba coincide: no se modificó el histórico. La segunda alta se verificó con las mismas aserciones de persistencia; el contraste exhaustivo de columnas con legacy corresponde a la primera.

## Entrada y alcance de comparación

Se conservaron trámite 3 TUTELAS, plantilla 67, actor Gestión 141, radicador 27, remitente externo 7, destinatario interno 144, fecha documental 2026-11-01, vencimiento 2026-11-03, anexos, folios 20 y campos comunes del formulario de referencia. Se reutilizaron del E2E moderno 2600456700098 el TipoRadicado INTERNA (2) y el valor existente de PLACA, que la plantilla actual exige. Esta elección del fixture la realizó el agente para ejecutar la prueba solicitada; no se presenta como selección explícita del usuario. No se inventó una placa ni se alteró metadata. **PLACA permanece independiente de interna/externa**. Son dos diferencias de entrada declaradas respecto del legacy; no se afirma igualdad para ellas.

El contraste comprende ocho grupos y 171 columnas: plantilla RAD_GESTION (41), ra_registro_general_radicacion (7), ra_respuesta_radicado (59), ra_rad_estados_modulo_radicacion (12), ra_log_respuesta_radicado (12), INICIO_TAREAS_WORKFLOW (5), ESTADOS_TAREA_WORKFLOW (18) y DAT_ADIC_TARCONTABILIDADCCV (17). Los nuevos identificadores, instantes operativos, origen HTTP y texto de auditoría se distinguen de diferencias funcionales. Se comprobó su coherencia por separado; no se exige igualdad de identificadores de altas distintas.

## Secuencia y resultados HTTP

| Operación | HTTP | Resultado |
|---|---|---|
| Primera alta | 200 | Registro persistido en DA y WF |
| Otra alta mientras el mismo contexto tiene activo | 400 | RADICACION_REGISTRO_ACTIVE_EXISTS; sin alta ni consumo persistido adicional |
| Enviar únicamente el primer registro nuevo a pendientes | 200 | Estado DA 0 a 1 |
| Alta después de liberar el activo | 200 | Segundo registro persistido, estado DA 0 |

Se verificaron propietario Workflow 137 y actividad 91 del actor; responsable interno 144 conservado; remitente como DESTINATARIO de respuesta; requiere_respuesta; TipoRadicado persistido; consecutivo real en datos dinámicos y vínculos DA/Workflow; marcadores plantilla 7/general 0; fecha documental y vencimiento recibidos; coherencia del instante operativo y auditoría. La búsqueda adicional invocó SolicitaExistenciaRadicadoRutaWorkflowRepository.SolicitaExistenciaRadicadoRutaWorkflowAsync contra MySQL real con alias WF: encontró 1092 para 0101 y 1093 para 0102. No se contabiliza esa invocación como parte de las 37 aserciones originales.

El nombre WORKFLOW_LOOKUP_BY_RADICADO del arnés original verifica vínculo dinámico y cabecera, no ejecuta por sí mismo la consulta del repositorio. La evidencia suplementaria cubre expresamente esa diferencia. Los rollback Q03/Q07 se acreditan con los 11 casos MySQL focales ya ejecutados; no se forzó un fallo sobre las tablas históricas de negocio.

## Siete diferencias residuales observadas

| Tabla/grupo | Campo | Legacy 0100 | Alta nueva al crear | Diagnóstico basado en código |
|---|---|---|---|---|
| plantilla | id_tipo_flujo_workflow | 0 | NULL | Representación moderna previa a la ampliación: ausencia de flujo se escribe NULL. El lector legacy Class_plantillas_radicacion.vb lo normaliza a cero; eso no demuestra equivalencia en todos los consumidores SQL. |
| respuesta | ID_RUTA_WF | NULL | 9 | La confirmación moderna del vínculo ya completaba la ruta 9 antes de la ampliación. No es una nueva escritura de esta ampliación. |
| respuesta | id_usuario_gestion_propietario | NULL | 141 | El builder moderno anterior ya registraba al actor Gestión 141; no confundir con propietario Workflow 137 ni destinatario interno 144. |
| estado_DA | estado | 1 | 0 | La captura legacy tiene estado 1; el alta moderna previa ya crea estado 0. Se verificó la exclusión y el paso propio 0 a 1. No se atribuye una causa no observada al estado legacy. |
| estado_DA | log_error_wf_asing | NULL | "" | El builder moderno anterior ya escribía texto vacío sin error; la fila legacy tiene NULL. |
| estado_workflow | Duracion_Inicio_Seleccion | NULL | 0 | El repositorio Workflow previo ya inicializaba cero, mientras el legacy conserva NULL. La selección moderna no nula se mantiene por decisión previa; no se normalizan tareas históricas. |
| estado_workflow | ESTADO_ACTIVIDA_MODULO_RAD | 1 | 0 | El alta moderna ya pasaba cero al repositorio Workflow. El legacy observado tiene uno. Se conserva el comportamiento moderno previo; este caso no certifica bandejas ni terminación legacy. |

El análisis de fuentes previas del commit Repository 4976ad4b255550b42249c58f4b270d1a0724e281 acredita esos productores modernos anteriores a la ampliación. No se detecta en esos siete campos una nueva regresión introducida por las ocho correcciones; esto no demuestra equivalencia de todos sus consumidores. La diferencia de marcador Workflow requiere conservarse visible al evaluar bandejas y terminación. La lectura de NULL como cero se comprobó únicamente en Class_plantillas_radicacion.vb; no se extiende a toda consulta SQL.

## Reproducción y evidencias

Comando ejecutado:

```powershell
node Tools/e2e-agent/run-scrum485-positive.cjs --live --current-test-db --positive --verify-active-release
```

También existe el wrapper npm e2e:scrum485:positive. El arnés requiere configuración local privada, snapshots originales y .tmp/scrum485-implementation/entrada-positiva-privada.json; falla si faltan. La preparación exacta se conserva como texto en Evidencias/preparacion-entrada-positiva-2026-11-02.cjs.txt. El payload, placa, credenciales y contenido CAMPOS no se publican. Repetir el comando crea nuevos registros si el contexto está libre; actualmente 0102 queda activo deliberadamente. No se debe liberar un histórico para repetir la prueba.

- [Resultado original sanitizado](Evidencias/e2e-positivo-comparacion-2026-11-02.json): HTTP, comprobaciones, diferencias, fuentes y hashes de DLL.
- [Análisis separado](Evidencias/analisis-comparacion-positiva-2026-11-02.json): valores residuales controlados y fuentes del commit base; no altera el resultado original.
- [Búsqueda real por consecutivo](Evidencias/busqueda-consecutivo-real-2026-11-02.json) y [programa ejecutado](Evidencias/busqueda-consecutivo-real-2026-11-02.cs.txt).
- [153 pruebas focales y 11 MySQL](Evidencias/verificacion-fuentes-finales-2026-11-02.json).

La procedencia de la ejecución identifica fuentes aplicadas aún sin commit y ensamblados coincidentes con los repositorios hermanos reconstruidos. No se volvió a modificar C# para hacer pasar este caso. Esta es una E2E de API/persistencia; no prueba navegador, terminación/envío completo, todas las configuraciones ni selección general de ruta. La ruta del fixture es 9 y coincide con la única habilitada; el resolvedor general sigue tomando la primera activa. La matriz restante se continúa con el usuario y la revisión integral permanece abierta. Publicación y merge continúan detenidos.


## Auditoría posterior de consumidores

La revisión posterior de los registros actuales y consumidores confirmó dos problemas que estas 37 aserciones no cubrían: marcador inicial que habilita los predicados base de Workflow ENLASE y HORA_REGISTRO sin fecha para la proyección legacy. Véase [14-Auditoria-Tablas-Legacy-Vs-Moderno.md](14-Auditoria-Tablas-Legacy-Vs-Moderno.md). Se conservan los resultados originales y la clasificación inicial; no se debe interpretar ausencia de regresión nueva como ausencia de defecto funcional preexistente.
