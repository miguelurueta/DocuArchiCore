# SCRUM-485: E2E real de expediente obligatorio, trámite 295

Continuación autorizada por el usuario después de confirmar que envió el radicado 2600456700113 a pendiente. Implementación y evidencia previa: [validación del expediente](26-Expediente-Relacionado-Obligatorio-Y-Validado.md). Punto de revisión que se debe conservar: [radicado asignado](25-Punto-Revision-Documental-Sin-Cierre-Automatico.md).

## Caso acordado

Trámite **295 — TUTELAS CAMARA**, plantilla67, tipo_tramite1, obliga_exp_radicado1, modalidad2, requiere_respuesta1, ruta9 sin definición de flujo. Expediente **647**, código `SCRUM427-1792625687804-ca9c97-8-renamed`, estado1 abierto. Actor Gestión141 / radicador27, sesión real de luz.aguilera.

Primero debe rechazarse una solicitud sin expediente con HTTP400 y RADICACION_EXPEDIENTE_REQUIRED, sin consumir consecutivo ni crear registros. Después se ejecuta una sola solicitud equivalente con expediente647, reteniendo el nuevo radicado **asignado0**, sin POST de pendiente ni terminación.

El arnés verifica antes de escribir que el0113 esté pendiente1 y no haya otro activo del mismo radicador/plantilla. No mueve ni termina el0113. Obtiene el vencimiento mediante la API existente para el trámite295 y prepara un asunto sintético identificable; conserva otros datos válidos del fixture previo en archivos privados. Si el POST falla después de crear parcialmente el documento, busca ese asunto único, registra los IDs propios y no reintenta el alta automáticamente.

## Alcance de comprobación

Consulta las ocho agrupaciones de tablas de DA y Workflow para la nueva alta: documento de plantilla, general, respuesta, estadoDA, auditoría de respuesta, cabecera de tarea, estado de tarea y metadatos dinámicos. Comprueba expediente/código, vínculos, ruta sin flujo, propietario del actor, marcador inicial de Radicación, selección y fechas, estadoDA0 y ausencia de auditoría de cierre.

Esta ejecución valida contrato y persistencia actuales contra entrada/configuración; no compara con una nueva radicación del mismo trámite en el repositorio legado. Tampoco carga un archivo ni ejecuta conectores o envío final. Se conserva la dependencia de SCRUM-487 y la matriz restante.

## Resultado

**Las dos pruebas pasaron**, con **22 comprobaciones aprobadas**. Sin expediente: HTTP400, RADICACION_EXPEDIENTE_REQUIRED y digest idéntico de consecutivo/documentos/referencias antes y después del rechazo. Con expediente647: HTTP200 y nueva alta **2600456700114**, documento **1007**, estadoDA **288**, tareaWorkflow **1101**. Se conserva **asignado0** y no se llamó a pendiente ni terminación. El0113 quedó pendiente1 como lo había dejado el usuario.

| Dato observado | Resultado |
|---|---|
| Expediente guardado | ID647 y código backend exacto |
| Trámite de plantilla | 295 |
| Estado de Radicación | 0, propietario radicador27, plantilla67 |
| Propietario Workflow | 137, actividad91, ruta9 |
| Flujo/nodo | 0, recorrido por ruta |
| Marcador inicial de Radicación | ESTADO_ACTIVIDA_MODULO_RAD=1 |
| Selección Workflow | Fecha_Seleccion presente |
| Solicitud/auditoría de respuesta | Una fila de cada una, porque el trámite requiere respuesta |
| Plantilla/general | Flag_Flow7 / Flag_Flow0 |
| Fecha documento/vencimiento | 2026-11-03 / 2026-11-12, resuelto por la API existente |
| Auditoría de cierre | 0 |

Las ocho tablas contienen una fila correspondiente a esta nueva alta y los vínculos comprobados coinciden. El hash del registro de estado0113 permanece igual, en pendiente1. La identidad/código/estado del expediente647 conservan su hash; esta comparación del maestro cubre esos tres campos, no una lectura de todas sus columnas.

El primer intento se detuvo durante preparación porque el arnés usó una URL de vencimiento incorrecta (HTTP404). No ejecutó POST de alta y no creó registros. Se corrigió a /api/tramite/tramites/solicitaFechaLimiteRespuesta, se repitió el caso y la ejecución definitiva pasó; se conservan ambos reportes/arneses como evidencia separada.

## Evidencias

- [Reporte definitivo sanitizado](Evidencias/e2e-real-expediente-295-negativo-positivo-2026-11-03.json).
- [Arnés exacto ejecutado](Evidencias/arnes-e2e-expediente-295-negativo-positivo-2026-11-03.cjs.txt).
- [Preparación fallida, sin alta](Evidencias/e2e-expediente-295-preparacion-ruta-404-2026-11-03.json).
- [Validación documental local](Evidencias/validacion-documental-e2e-expediente-295-2026-11-03.json).

Comando ejecutado: node Tools/e2e-agent/run-scrum485-expediente-required-registration.cjs --live --current-test-db. La ejecución verifica hashes de fuentes y coincidencia de binarios de API/Services/Repository/pruebas; usa Production y login real. Las entradas, respuesta completa y ocho agrupaciones de filas permanecen privadas en .tmp; no se publican nombres, documentos, credenciales ni tokens.

No se modificó código productivo en este caso; no se repitieron las 304 pruebas C# ni las24 SQL de la implementación anterior. Esta E2E positiva amplía la evidencia de RQ-25 y la matriz19.4, sin declararla completa ni acreditar carga de archivos o envío/terminación de SCRUM-487.

## Revisión posterior a la carga manual del documento, 2026-11-03

Después de que el usuario informó la carga, se consultaron las tablas en modo de solo lectura. La carga existe, pero la vinculación del documento al expediente queda incompleta:

| Tabla y registro | Resultado observado |
|---|---|
| RAD_GESTION, id_Radicado=1007 | id_Expediente=647 y código correcto; conserva la relación del alta. |
| CORRESPO, ID=10054 | ID_INVENTARIO_DOCUMENTAL=23304 y NUMERORADICA=2600456700114; EXPEDIENTE contiene el código de647, pero ID_EXPEDIENTE=NULL e ID_TIPO_EXPEDIENTE=NULL. |
| registro_producion_documental, ID_REGISTRO_PRODUCION_DOCUMENTAL=23304 | ID_DOCUMENTO_DOCUARCHI_ALMACEN=10054 y RADICADO_DOCUMENTO=2600456700114; EXPEDIENTE_ARCHIVO_ID_EXPEDIENTE=NULL y EXPEDIENTE=NULL. |
| ra_detalle_indice_expediente | Cero registros para el inventario23304. Esta ausencia no demuestra por sí sola el fallo: el índice electrónico tiene condiciones adicionales. |
| ra_rad_estados_modulo_radicacion, id_estado_radicado=288 | Conserva estado0 y tarea1101. |

El expediente647 está abierto1; NUMERO_ELECTRONICO_CONTENIDO=0 y NUMERO_DIGITALIZADO_CONTENIDO=0 en la lectura actual. No se dispone de una lectura previa de esos contadores para atribuir su variación a esta carga. El estado de expediente electrónico observado es2; no se interpreta aquí como estado de apertura/cierre.

Conclusión de esta revisión: el nombre del expediente llegó al gabinete, pero falta su identificador y la relación en inventario. Las22 comprobaciones anteriores acreditan el alta del radicado, no esta carga posterior. Queda pendiente investigar y corregir la propagación del expediente durante el almacenamiento; esta lectura no permite atribuir aún la causa al frontend o al backend. No se modificaron datos ni lógica de aplicación. Consultas y resultados de esta revisión permanecen en .tmp/scrum485-expediente, archivos consultas-*-114.json y *documento-114.json.
