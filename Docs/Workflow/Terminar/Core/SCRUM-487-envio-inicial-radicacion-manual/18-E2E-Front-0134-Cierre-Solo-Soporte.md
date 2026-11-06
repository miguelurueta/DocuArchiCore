# SCRUM-487 — Cierre de soporte documental 2600456700134

Fecha: 2026-11-05. Control E2E de la modalidad sin Workflow dentro de la matriz local, autorizado por el usuario para terminar el radicado registrado desde React. Antecedentes: [soporte sin solicitud de respuesta](../../../../Radicacion/Tramite/Core/SCRUM-485-correccion-propietario-inicial-workflow/24-Implementacion-Soporte-Sin-Solicitud-Respuesta.md), [fixture sin cierre automático](../../../../Radicacion/Tramite/Core/SCRUM-485-correccion-propietario-inicial-workflow/25-Punto-Revision-Documental-Sin-Cierre-Automatico.md) y [pruebas de esta revisión](07-Pruebas.md).

## Resultado

**Cierre confirmado: 17 controles aprobados, cero fallidos y un único POST real.** Se siguió CloseRadication sin recurrir al POST de terminaciones Workflow ni crear un receptor.

| HTTP real | Resultado | Duración |
|---|---|---|
| GET /api/radicacion/estados/306/politica-terminacion | 200, success=true, CloseRadication, versión1.0 | 61 ms |
| POST /api/radicacion/estados/306/cierre | 200, success=true | 154 ms |

El cuerpo fue policyVersion=1.0 y confirmed=true, con una nueva Idempotency-Key. El resultado canónico confirmó IdEstadoRadicado306, PreviousState0, CurrentState2, Replayed=false, ClosedAtUtc informado y AuditId3. RequestId del POST: 0HNPRGONPE3PL:00000001. La clave real se conserva solo en la intención privada.

## Persistencia comprobada

| Registro | Resultado posterior |
|---|---|
| RAD_GESTION1027, trámite6 DEMANDAS | Fila completa conservada, incluido Flag_Flow7 |
| ra_registro_general_radicacion1200 | Sin cambios |
| ra_rad_estados_modulo_radicacion306 | Estado0 a2; el resto de sus campos se conservó |
| id_tarea_workflow | Permanece0 |
| ra_cierre_radicacion_idempotencia | Una fila, ID3, COMPLETED, vinculada a auditoría3 |
| ra_cierre_radicacion_auditoria | Una fila, ID3, CLOSE_RADICATION, transición0 a2, Gestión141/radicador27 y RequestId correlacionado |
| ra_respuesta_radicado / ra_log_respuesta_radicado | Cero filas antes/después |
| Datos Workflow y cabeceras/estados vinculados por radicado | Cero filas antes/después en las tres consultas de la ruta9 |
| Relaciones, expediente y documentos CORRESPO | Sin cambios; conteo de documentos0 |

El arnés comparó hashes completos de las filas del documento, registro general, respuesta/auditoría de respuesta, documentos y relaciones. La fila del estado DA cambió únicamente estado a2. No se consumió un estado Workflow ni se generó sucesor: corresponde al soporte documental de modalidad3. La ausencia de respuesta es coherente con la prioridad de modalidad3 sobre requiere_respuesta=1 ya implementada en SCRUM-485.

El radicado quedó cerrado en el módulo de Radicación. No se ejecutó una reapertura ni se modificaron datos para devolverlo a asignado. La aceptación del resultado por el usuario permanece separada de las comprobaciones automáticas.

## Ejecución y controles

Comando realmente ejecutado:

    node Tools/e2e-agent/run-scrum487-front0134-close.cjs --current-test-db --execute-authorized

Se verificaron propietario/identidad del objetivo, modalidad backend3, ausencia de cierre previo, Workflow y respuesta, DLL de Services/Repository coincidentes con sus salidas compiladas, login real, política completa y snapshots sin cambios antes del POST. Después se comprobaron resultado HTTP canónico, transición DA, unicidad/correlación de intención y auditoría, preservación documental y ausencia de Workflow/respuesta nuevos.

Se ejecutó API completa en Production sobre las bases DA/WF actuales del equipo. El proceso propio habilitó RADICACION_TERMINATION_POLICY y desactivó el despacho externo de correo. No se cambió configuración persistida ni se certificó entrega de correo o la configuración del proceso que atiende al frontend. El reporte registra hashes de binarios, fuentes y arnés; no representa el árbol local como un nuevo commit.

La intención privada .tmp/cierre-0134-306-intencion.json impide otra ejecución accidental. La prueba del guard terminó con código1 esperado, postAttempts=0, sin consultas/API y sin cambiar el hash del informe original. No se hizo otro POST ni replay. Ante incertidumbre, reconciliar primero la intención y las filas; no borrar la intención ni generar otra clave para eludirla.

node --check aprobó la sintaxis y se conservaron los bytes del arnés ejecutado, cuyo hash coincide con el reporte.

## Evidencias y límites

- [HTTP, registros y 17 controles](Evidencias/e2e-front0134-cierre-soporte.json).
- [Arnés ejecutado](Evidencias/front0134-harness-ejecutado.cjs.txt).
- [Bloqueo de repetición](Evidencias/front0134-bloqueo-repeticion.json).

Solo se añadieron prueba, documentación, evidencia y trazabilidad local; no se modificaron el cierre existente de SCRUM-422 ni la lógica productiva de soporte de SCRUM-485. No hubo alta, carga de documentos, navegador, selección SQL, reparación o envío adicional. La política documental pendiente SCRUM-489 queda fuera de aceptación. Matriz4.3 y revisión integral4.5 siguen abiertas. Sin publicación, merge o actualización Jira.
