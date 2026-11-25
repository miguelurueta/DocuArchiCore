# Caso real Workflow sin permiso de módulo — Contabil / 19263

Estado: **REAL-WF-03-PERMISO ejecutado y verificado — PASS técnico del rechazo esperado**. El usuario pidió continuar con el rechazo de acceso Workflow usando las cuentas existentes. Se eligió la cuenta que ya había pasado las pruebas de Radicación, sin cambiar sus permisos ni fabricar un token. El [caso positivo Workflow](18-Caso-Real-Workflow-19263-Con-Expediente.md) y la [misma selección autorizada](19-Caso-Real-Workflow-Misma-Tipologia-19263.md) conservan sus propias evidencias y marcadores.

## Resultado esperado y observado

HTTP **403**, success=false, código **TIPDOC-UPD-ACCESS-DENIED**, duración **119 ms**. Una sola petición PATCH supervisada, sin reintentos. RequestId **0HNQ9LLU88NM5:00000001**, correlacionado con un log auth/error y actor 141. La respuesta no contiene data documental.

| Comprobación | Resultado real |
|---|---|
| Identidad autenticada | Gestión **141**, radicador **27**, Workflow **137** |
| Login / destino | Login productivo, alias DA/WF y destinos físicos comprobados |
| Capacidad RA en JWT | **Presente**: ra.documentos.cambiar-tipologia |
| Capacidad Workflow en JWT | **Ausente**: wf.documentos.cambiar-tipologia |
| Perfil WF 137 en SQL | UTIL_WF_UPDATE_TIPOLOGIA **0**, conservado antes/después |
| Documento / inventario | CONTABIL / **19263** / **26393**, Factura 44 conservada |
| Tarea solicitada | **1149**, ruta **9**, actividad 92, asignada a Workflow **63** |
| Índice / expediente | **7986 / 575**, campos comparados intactos |
| XML | **700 documentos**, mismos bytes SHA256 y demás valores comparados |
| Auditorías de actualización, inventario | **2 → 2**, mismos IDs y hashes |
| Auditorías de actualización, documento | **2 → 2**, mismos IDs y hashes |

El permiso de Radicación acreditado por el login real no autoriza la petición explícita WORKFLOW. La consulta previa 208 y el preflight 209 encontraron la falta de permiso WF de forma natural; no se desactivó un perfil para fabricar el negativo. Los IDs de Gestión y de módulos no se intercambiaron ni se tomaron del cuerpo como autoridad.

La tipología solicitada ya estaba asignada y coincidía con la clasificación completa. El rechazo comprueba que la misma selección también exige autorización; no se devuelve un no-op exitoso antes de comprobar el permiso.

## Diagnóstico HTTP y correlación

La respuesta serializada contiene errors[].Code/UserMessage y meta.RequestId. Metadata.Stage=**auth**, Operation=**AutorizarActualizacionTipologia**, TechnicalCode=null y TechnicalDetail controlado: **No se acreditó el permiso de módulo o el acceso al recurso.**. La ausencia de código técnico de proveedor se conserva como null; no se inventa una causa SQL para un rechazo de autorización. Se comprobaron ausencia de los secretos configurados evaluados y de SQL, rutas absolutas o stackTrace en la respuesta. Tokens, contraseñas y cadenas de conexión nunca se guardaron en el informe ni en la petición registrada.

El logger registra el mismo RequestId, etapa auth, operación AutorizarActualizacionTipologia, errorCode TIPDOC-UPD-ACCESS-DENIED, metaStatus=error y usuario 141. La inspección de AutorizacionActualizacionTipologiaService y CurrentUserService confirma que la capacidad se exige antes de resolver el contexto y que HasPermission compara las capacidades existentes del principal; no se introdujeron mecanismos alternativos de permisos.

La tarea también pertenece a otro usuario, 63. Este caso comprueba el rechazo temprano por ausencia de capacidad WF; **no aísla la autorización de propietario para una cuenta que sí tenga permiso WF**. Se registra este límite y no se amplía el resultado a todas las variantes de acceso ajeno ni al negativo de permisos de Radicación.

## Lecturas posteriores y cierre

La lectura posterior del runner y otra lectura independiente confirman que no cambian documento, inventario, índice, todos los metadatos del expediente ni los bytes del XML. Se conservan también el contexto protegido Workflow, el propietario de la tarea y las relaciones/permisos del actor 137. Ninguna auditoría funcional de actualización se agregó o desapareció; los payloads/columnas seleccionadas conservan sus hashes. El log del rechazo es diagnóstico, no una auditoría ficticia de cambio documental.

La API completa se ejecutó temporalmente en Production local con las fuentes y ensamblados comprobados. Las 20 fuentes de almacenamiento cotejadas conservan sus hashes. No hubo cambios C# productivos ni modificaciones de permisos, esquema o configuración persistida para esta prueba. El host temporal PID **19624** se detuvo tras verificar. **Factura 44 permanece aplicada**.

## Evidencias

- [208: descubrimiento del perfil WF 137 y tarea](Evidencias/208-descubrimiento-actor-workflow-para-rechazo.json).
- [209: preflight real y estado anterior](Evidencias/209-preflight-real-workflow-sin-permiso.json).
- [210: host completo Production](Evidencias/210-host-real-workflow-sin-permiso-arranque.json).
- [211: login, único PATCH, 403 y lecturas antes/después](Evidencias/211-e2e-real-workflow-sin-permiso-resultado.json).
- [212: lectura independiente y correlación](Evidencias/212-e2e-real-workflow-sin-permiso-verificacion.json).
- [213: host temporal detenido](Evidencias/213-host-real-workflow-sin-permiso-detenido.json).

El runner específico es Tools/e2e-agent/run-scrum500-real-workflow-denied.cjs, con lector src/scrum500RealWorkflowDeniedCase.cjs y marcador propio. preflight/verify solo leen; execute exige supervisión. Se completa el caso propuesto REAL-WF-03 en su variante de cuenta sin permiso WF. Los demás escenarios y la revisión del usuario mantienen abierta 6.14; este caso no certifica por sí solo ERR-01..08 ni autoriza publicar o cerrar SCRUM-500.
