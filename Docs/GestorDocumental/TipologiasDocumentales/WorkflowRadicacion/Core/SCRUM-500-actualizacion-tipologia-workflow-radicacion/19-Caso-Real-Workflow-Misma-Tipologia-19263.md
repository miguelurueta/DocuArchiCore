# Caso real Workflow de misma tipología — Contabil / 19263

Estado: **REAL-WF-02 ejecutado y verificado — PASS técnico**. El usuario pidió continuar después de proponer la prueba de misma tipología sobre el radicado 2600496700167. Se preparó un caso y un marcador de intento propios, conservando intactas las evidencias y marcadores del [cambio positivo anterior](18-Caso-Real-Workflow-19263-Con-Expediente.md). Se envió una sola petición supervisada, con login real de Melbaa y sin reintentos automáticos.

## Resultado esperado y observado

HTTP **200 OK**, success=true y **CambioAplicado=false**, en **469 ms**. RequestId **0HNQ9HSOPDJ4D:00000001**, correlacionado con el log persistence/ok, actor Gestión 32 y cambioAplicado=false. Se acreditaron Workflow 63, alias DA/WF y capacidad wf.documentos.cambiar-tipologia, tarea 1149, ruta 9 y actividad 92 AUXILIARCONTABLE.

| Representación | Antes | Después independiente |
|---|---|---|
| Documento 19263 | Factura 44 | Factura 44; todos sus campos comparados conservados |
| Inventario 26393 | Factura 44 | Factura 44; todos sus campos comparados conservados |
| Clasificación completa | Área 49 ADMINISTRACION / serie 5 COMPROBANTES / sin subserie | Idéntica, conforme a regla 369 |
| Índice 7986 / expediente 575 | Factura | Idéntico en todos los campos |
| XML de expediente 575 | 700 documentos, nodo 26393 con Factura | **Mismos bytes SHA256 y 700 documentos** |
| Auditorías de actualización, inventario | 2 | **2**, mismos IDs y payloads hash |
| Auditorías de actualización, documento | 2 | **2**, mismos IDs y payloads hash |

La prueba exige igualdad completa de clasificación en gabinete/inventario/índice/XML antes de enviar; no interpreta la coincidencia de ID de tipología como suficiente. La respuesta HTTP serializada también coincide con los ocho campos canónicos de clasificación. Se comparan 41 campos ajenos a clasificación del documento y 45 del inventario, además de los campos de clasificación explícitos, los índices completos y todos los metadatos del expediente.

## Ausencia de auditorías de cambio y preservación

Se consultan las auditorías del recurso con la descripción de actualización de tipología usada por el escritor inspeccionado. Se conservan sus PK y hashes del payload/columnas seleccionadas antes y después. Así se comprueba que no se agregaron ni eliminaron esas auditorías y que los valores comparados permanecen idénticos. Las entradas ajenas que puedan aparecer por otras operaciones no se confunden con una actualización de tipología. No se insertó una auditoría de cambio ficticia y no se restablecieron contadores.

La lectura posterior del runner y otra lectura independiente coinciden con el estado anterior. El hash del XML completo no cambia: esto es más estricto que comparar solamente el DOM excluyendo la tipología, utilizado en el caso positivo anterior. Los 699 documentos restantes y el documento seleccionado mantienen su contenido. No se agregaron documentos, índices ni expedientes ni se ejecutó compensación o restauración automática.

La API completa se ejecutó en Production local con fuentes y ensamblados comprobados y login productivo. Las 20 fuentes de almacenamiento contrastadas conservan sus hashes. No hubo cambios C# productivos, DLL nuevas ni modificaciones persistidas de configuración durante esta prueba. Tras verificar el resultado se detuvo exclusivamente el host temporal PID 39668, conservando Factura.

## Evidencias y límites

- [194: preflight del caso con estado SQL/XML y auditorías](Evidencias/194-preflight-real-workflow-misma-factura.json).
- [195: host real Production](Evidencias/195-host-real-workflow-misma-factura-arranque.json).
- [196: login acreditado, único PATCH, HTTP y comparación posterior](Evidencias/196-e2e-real-workflow-misma-factura-resultado.json).
- [197: lectura independiente, igualdad de auditorías y correlación](Evidencias/197-e2e-real-workflow-misma-factura-verificacion.json).
- [198: host temporal detenido después de verificar](Evidencias/198-host-real-workflow-misma-factura-detenido.json).

El runner específico es Tools/e2e-agent/run-scrum500-real-workflow-noop.cjs; preflight y verify solo leen. execute exige --supervised y un marcador nuevo exclusivo del caso REAL-WF-02. No se borraron ni reutilizaron los marcadores anteriores. Las credenciales, tokens, cadenas de conexión, contenido y rutas absolutas XML no se guardaron en el informe.

Este resultado completa el escenario real de misma tipología Workflow. La tarea 6.14 continúa abierta por los demás escenarios de su matriz y la revisión del usuario. No se ejecutaron automáticamente los casos de retirada, otras clasificaciones, acceso ajeno o restricciones ni se publicó o cerró SCRUM-500.
