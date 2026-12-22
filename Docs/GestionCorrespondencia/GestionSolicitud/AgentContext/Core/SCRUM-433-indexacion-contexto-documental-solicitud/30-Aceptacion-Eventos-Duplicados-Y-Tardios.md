# Aceptación de eventos duplicados, tardíos y revisión obsoleta

Continuación de la tarea9.9. Se extienden el runner509/433 y su driver de integración existentes con `--verificar-eventos`, sobre los documentos reales CORRESPO8258/8259 y login normal. Se repite la extracción/reconciliación real y, con los workers propios detenidos y la preparación deshabilitada, se reproducen dos eventos actuales y dos eventos antiguos `pending` del mismo contexto. Los originales y permisos se conservan.

Las aserciones exigen devolver la revisión/estado vigentes sin modificar contexto, documentos, fragmentos, eventos, checkpoints o trabajos existentes. Además se intenta una proyección con revisión antigua, construida desde referencias reales: debe rechazarse con `SOLICITUD_CONTEXTO_REVISION_CONFLICTO`, sin evento confirmado ni checkpoint avanzado. Se guardan entrada, salida y tablas anteriores/posteriores.

El replay invoca el caso de uso productivo con JWT real validado; la comprobación CAS llama directamente al repositorio productivo y se identifica como aceptación de persistencia dentro del recorrido. No es una notificación recibida automáticamente desde un productor de454. No se inventa una versión de documento ni se modifica un original para forzar el conflicto.

Comando previsto: `node Tools/e2e-agent/run-scrum509-existing-data.cjs --live --authorized-shared-test --scrum433 --multiarchivo --verificar-eventos`.

Estado: **aceptación ejecutada y aprobada**. E2E `scrum433-e2ed-3669a2ee26ff4bb59d365952eb5b1573`,6casos/11HTTP,contexto43. Dos replays actuales y dos del evento antiguo devolvieron revisión5partial, sin mutar las tablas comparadas. La escritura con revisión1 recibió SOLICITUD_CONTEXTO_REVISION_CONFLICTO, sin persistir evento ni avanzar checkpoint5. Conservó dos documentos y cuatro referencias reales.

Esto completa únicamente duplicados/tardíos y rechazo CAS de9.9; reemplazo, borrado, desvinculación y revocación reales siguen pendientes.

## Resultados y evidencia real

La extracción/reconciliación de8258/8259 volvió a aprobar: cuatro archivos,cuatro fragmentos/1051caracteres,estado partial por calidad; lease abandonado recuperado por el host existente. Después se detuvieron sus workers para la comparación exacta. Política restaurada,host propio detenido,filas anteriores y originales intactos.

- [Comando/plan de la ejecución](Evidencias/E2E-Completo-Datos-Existentes/scrum433-e2ed-3669a2ee26ff4bb59d365952eb5b1573/commands.json); [plan conservado con el hash ejecutado](Evidencias/Eventos-Reales/plan-ejecutado.md).
- [Entradas HTTP](Evidencias/E2E-Completo-Datos-Existentes/scrum433-e2ed-3669a2ee26ff4bb59d365952eb5b1573/entradas-http.json), [salidas HTTP](Evidencias/E2E-Completo-Datos-Existentes/scrum433-e2ed-3669a2ee26ff4bb59d365952eb5b1573/salidas-http.json) y [entrada interna del driver](Evidencias/E2E-Completo-Datos-Existentes/scrum433-e2ed-3669a2ee26ff4bb59d365952eb5b1573/entrada-indexador-eventos-tardios.json).
- [Salida de los cuatro replays y CAS](Evidencias/E2E-Completo-Datos-Existentes/scrum433-e2ed-3669a2ee26ff4bb59d365952eb5b1573/Indexador/eventos-tardios/revision-eventos.json) y [salida completa](Evidencias/E2E-Completo-Datos-Existentes/scrum433-e2ed-3669a2ee26ff4bb59d365952eb5b1573/Indexador/eventos-tardios/resultado.json).
- [Tablas antes](Evidencias/E2E-Completo-Datos-Existentes/scrum433-e2ed-3669a2ee26ff4bb59d365952eb5b1573/Indexador/eventos-tardios/tablas-antes-eventos.json), [tablas después](Evidencias/E2E-Completo-Datos-Existentes/scrum433-e2ed-3669a2ee26ff4bb59d365952eb5b1573/Indexador/eventos-tardios/tablas-despues-eventos.json) y [entrada real rechazada por CAS](Evidencias/E2E-Completo-Datos-Existentes/scrum433-e2ed-3669a2ee26ff4bb59d365952eb5b1573/Indexador/eventos-tardios/entrada-cas-obsoleto.json). La comparación incluye contexto,documentos,fragmentos,eventos,checkpoints e intenciones/despachos/trabajos; los JSON son idénticos.
- [SQL independiente](Evidencias/E2E-Completo-Datos-Existentes/scrum433-e2ed-3669a2ee26ff4bb59d365952eb5b1573/verificacion-sql-eventos.json) y [consultas de solo lectura](Sql/consulta-eventos-tardios-contexto43.sql).
- [Resultados/comandos y límites](Evidencias/Eventos-Reales/resultados.json), [fuentes/runtime](Evidencias/Eventos-Reales/fuentes-y-runtime.json), [TRX focal](Evidencias/Eventos-Reales/regresion-focal.trx).

Build sin errores;68focales aprobadas/0fallos y7modos del runner verificados sin conexiones ni escrituras. Los68casos solapan la regresión611 anterior: no se suman como679pruebas únicas. Este incremento modifica runner y pruebas, sin cambios productivos/API/SQL; los39archivos productivos conservan sus hashes y la revisión LEG117. Las121vistas no requieren regenerarse por código de prueba.

Las cuentas194/196 permanecieron intactas. Para reemplazo/borrado deCONTABIL16166 se solicitó autorización explícita con alcance acotado; el runner usado aquí mantiene originales read-only y rbacChanges=false. No se interpreta la aprobación de estos replays como cumplimiento de esas otras pruebas.
