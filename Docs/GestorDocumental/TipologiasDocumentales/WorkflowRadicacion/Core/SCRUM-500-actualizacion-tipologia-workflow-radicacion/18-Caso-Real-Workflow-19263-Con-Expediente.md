# Caso real Workflow con expediente — Contabil / 19263

Estado: **caso positivo real ejecutado y verificado — PASS técnico**. El usuario eligió el radicado 2600496700167 para cambiar Cuenta De Cobro a Factura desde Workflow, asignó la tarea a Melbaa y habilitó el permiso. También ejecutó el SQL 08 solicitado y configuró su credencial privada. Se presentó la operación concreta antes de enviar **un único PATCH**, sin reintentos automáticos. La preparación y sus obstáculos históricos están en [17-Preparacion-E2E-Real-Workflow-19263.md](17-Preparacion-E2E-Real-Workflow-19263.md), y el cambio previo mediante Radicación se conserva en [16-Caso-Real-RA-19263-Con-Expediente.md](16-Caso-Real-RA-19263-Con-Expediente.md).

## Resultado observado

| Representación | Antes | Después |
|---|---|---|
| Documento CONTABIL / 19263 | 45 / Cuenta De Cobro | **44 / Factura** |
| Inventario 26393 | 45 / Cuenta De Cobro | **44 / Factura** |
| Índice 7986, expediente 575 | Cuenta De Cobro | **Factura** |
| XML del expediente 575, nodo Id=26393 | Cuenta De Cobro | **Factura** |
| Área / serie / subserie | 49 / 5 / NULL | **49 / 5 / NULL**, clasificación canónica de la regla 369 |
| Documentos existentes en el XML | 700 | **700**, sin incorporación de documentos |
| Campos ajenos a clasificación | Documento: 41; inventario: 45 | Hashes conservados |
| Metadatos completos de expediente 575 | Estado disponible / electrónico | Conservados |

HTTP **200 OK**, success=true, CambioAplicado=true, duración observada **700 ms**. RequestId **0HNQ9G98LCEMF:00000001**. Login real: **Gestión 32 / Workflow 63**, alias **DA/WF** y capacidad wf.documentos.cambiar-tipologia acreditada. Tarea **1149**, ruta **9**, actividad **92 AUXILIARCONTABLE**, estado activo 2853 seleccionado y propietario directo 63. No se reutilizó la identidad de Radicación ni se fabricaron claims o JWT. Tokens y contraseña no se guardaron en las evidencias.

La selección se resolvió desde el trámite Workflow **307 FACTURA FLUJO**, dirección entrante, y su regla **369**: Factura 44, área 49 ADMINISTRACION, serie 5 COMPROBANTES, sin subserie. La clasificación previa ya coincidía con esa regla; el resultado conserva sus valores canónicos. ID_USUARIO_GESTION=141 del documento se conserva como campo ajeno al cambio; la auditoría de la nueva operación identifica al actor autenticado 32.

## Verificación independiente y auditoría

La lectura posterior independiente confirma clasificación completa, nombres, tipología y existencia de las representaciones. Auditorías de la operación: **12711** en ra_log_inventario y **57383** en logdocuarchi. Ambas contienen exactamente el mismo payload y el ID de operación **dd960130-07ac-419a-bc60-a5959a62e0f7**. Contexto WORKFLOW, actor 32, regla 369, anterior 45 y destino 44; en la auditoría documental ID_TAREA_WF=1149 e ID_RUTA_WF=9. Se verifica globalmente **una fila de esa operación en cada tabla**. El log correlacionado muestra persistence/ok, usuario 32 y cambioAplicado=true.

El recuento inmediatamente posterior al PATCH subió en una fila por tabla. En las lecturas posteriores aparecen otras entradas documentales ajenas con payload NULL; por eso la prueba independiente no confunde el total histórico de auditorías con el número de escrituras de esta operación. La primera versión del verificador asumía objetos JSON y falló al recorrer esos NULL. Se corrigió exclusivamente el tooling de lectura para reconocer formas de payload y filtrar por contexto, actor, tarea/ruta e ID de operación. La incidencia está preservada en [190](Evidencias/190-incidencia-verificador-workflow-solo-lectura.json) y las formas de payload en [191](Evidencias/191-formas-payload-auditoria-workflow-solo-lectura.json). No se borraron ni modificaron auditorías y no se repitió el PATCH.

La comparación SQL conserva los **41 campos** del documento y **45 del inventario** ajenos a clasificación, todos los campos del índice excepto su tipología y todos los metadatos del expediente. El lector XML identifica un único nodo 26393 y una tipología única, con DTD prohibida. Se compara todo el DOM excluyendo únicamente el texto de Tipologia_Documental de ese nodo: **los otros 699 documentos y todos los demás nodos/atributos/valores se conservan**. El informe no contiene el XML ni su ruta absoluta.

La API completa corrió en Production local con las fuentes y ensamblados comprobados en 150/151. Las 20 fuentes de almacenamiento contrastadas conservan sus hashes, incluido el worktree API. Sin cambios C# productivos ni configuración persistida de almacenamiento durante esta ejecución. La conversión de los dos catálogos fue solicitada y ejecutada manualmente por el usuario; el agente la verificó mediante SELECT. Tras comprobar el resultado se detuvo exclusivamente el host temporal PID 30036, conservando **Factura** en los datos reales y XML.

## Evidencias

- [189: preflight SQL/XML listo con credencial disponible](Evidencias/189-preflight-workflow-63-listo-con-credencial.json).
- [182: host completo Production](Evidencias/182-host-real-workflow-arranque.json).
- [183: login real y revalidación previa](Evidencias/183-login-real-workflow-19263-expediente.json).
- [184: único PATCH, respuesta HTTP y lectura SQL/XML](Evidencias/184-e2e-real-workflow-19263-expediente-resultado.json).
- [185: verificación independiente por operación y correlación](Evidencias/185-e2e-real-workflow-19263-expediente-verificacion.json).
- [186: host temporal detenido después de verificar](Evidencias/186-host-real-workflow-detenido-tras-verificacion.json).

El runner es Tools/e2e-agent/run-scrum500-real-workflow-expediente.cjs y el verificador es Tools/e2e-agent/verify-scrum500-real-workflow-expediente.cjs. El check no cambia datos; execute requiere supervisión y marcador exclusivo de intento. No volver a ejecutar la mutación sobre este caso completado. Los otros escenarios de la matriz real y la revisión del usuario mantienen abierta **6.14**; este PASS técnico positivo no acepta la suite Workflow completa ni autoriza publicar o cerrar SCRUM-500.
