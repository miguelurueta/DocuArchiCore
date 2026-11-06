# SCRUM-485 — E2E real de Relacionado con2600576700082

Fecha: 2026-11-05. Trazabilidad: D-28/RQ-28, avance parcial de30.13. Estado:37 comprobaciones automáticas aprobadas; nuevo radicado asignado para revisión del usuario. Falta la E2E de ambos vínculos y no se declara aprobación global de RQ-28.

Actualización posterior: el usuario informó «lo envie a pendiente». La verificación de solo lectura confirmó0137/DA309en1, documento1030/tarea1122 y relación5 hacia2600576700082 conservados; modalidad3, clasificaciónINTERNA2 y expediente ausente. Diez controles aprobados, cero activos del radicador27/plantilla67, hash de los ocho grupos DA/WF idéntico al alta y único cambio `estado` en DA. Ver [evidencia posterior](Evidencias/rq28-e2e-03-pendiente-verificado.json). El agente no ejecutó el envío a pendiente; la tabla del alta conserva la captura original en estado0.

## Autorización y alcance

El usuario respondió literalmente «autorizado» a una única alta Relacionado con TUTELAS3, sin expediente y vinculada a2600576700082, conservando el nuevo registro asignado y sin modificar React. Ver [autorización previa](Evidencias/rq28-e2e-03-autorizacion.json). No incluye otro caso, carga documental, pendiente, toma ni terminación.

Antes de esta ejecución, el usuario envió0136 a pendiente. La [verificación de solo lectura](Evidencias/rq28-e2e-02-pendiente-verificado.json) confirmó DA308en1, documento1029/tarea1121/expediente647 conservados y cero activos del radicador27/plantilla67. El arnés no liberó ese registro ni repitió su alta.

Antecedentes: [regla35](35-Politica-Nuevo-Anexo-Relacionado.md), [implementación y Nuevo41](41-Implementacion-Modalidad-Documental-Y-E2E-Nuevo.md) y [Anexo42](42-E2E-Anexo-Expediente-647.md). Esta ejecución utiliza las mismas fuentes, assemblies y bytes del arnés, contrastados por hash. No se hicieron cambios de lógica, configuración, React ni nuevas compilaciones; no se repitieron suites generales sin cambios que lo justificaran.

## Ejecución real

```powershell
node Tools/e2e-agent/run-scrum485-modalidad-documental.cjs --case relacionado --current-test-db --live --authorize-one-registration
```

Login y JWT reales, API completa con DI original en Production, bases DA/WF actuales del equipo y API temporal propia detenida al finalizar. No se utilizó Docker, mocks ni navegador. El [preflight previo](Evidencias/rq28-e2e-03-preflight-relacionado.json) verificó8 condiciones sin POST; el preflight de la ejecución volvió a consultar configuración, identidades y ausencia de activo antes del alta.

La solicitud envió modalidad Nuevo1, clasificación INTERNA2, expediente ausente y una referencia por consecutivo2600576700082 con `idregistroradicadohijo=0` e `idplantillahijo=0`. El backend debía resolver las identidades del documento existente, determinar Relacionado3 y conservar el dato independiente de Interna/Externa.

Los campos documentales provienen del fixture documentado en41, con asunto único y fechas actuales; el vencimiento se obtuvo de la API existente. Esa preparación no se presenta como una captura nueva de la interfaz legacy ni como paridad exhaustiva de todas sus tablas.

## Resultado observado

| Dato | Resultado |
|---|---|
| Radicado nuevo | **2600456700137** |
| Trámite | **3 — TUTELAS** |
| Documento nuevo | **1030** |
| Estado Radicación | **309**, asignado0 al radicador27 |
| Actor Gestión / propietario Workflow | **141 /137**, Luz |
| Tarea / estado Workflow | **1122 /2810** |
| Actividad / ruta / flujo | **91 /9 /sin flujo** |
| Modalidad recibida → persistida | **Nuevo1 → Relacionado3** |
| Clasificación persistida | **INTERNA2**, independiente de modalidad3 |
| Expediente |Ausente, ID0 |
| Relación creada | **ID5**, un único vínculo al hijo informado |
| Marcador Workflow / selección |1 /presente; tarea abierta |
| Marcadores plantilla / general |7 /0 |
| GET vencimiento / POST registro |HTTP200 /HTTP200; un solo intento de POST,331ms |
| Verificación |**37 controles aprobados, cero fallidos** |
| Aceptación del usuario |Pendiente; se conserva asignado para revisión |

Resultado sanitizado: [rq28-e2e-03-relacionado.json](Evidencias/rq28-e2e-03-relacionado.json). El [contraste de entrada/persistencia](Evidencias/rq28-e2e-03-contraste-entrada-persistencia.json) contiene la referencia enviada y las identidades resueltas sin exponer remitentes, identificaciones ni contenido documental.

## Relación persistida

La tabla `ra_entr_relacion_radicados` usa los nombres históricos padre/hijo; en este recorrido el padre es el nuevo radicado y el hijo es la referencia existente. No se invierte el vínculo para ajustarlo a una interpretación de esas etiquetas.

| Campo | Valor verificado |
|---|---|
| ID_RELACION |5 |
| ID_PLANTILLA_RADICACION_PADRE |67 |
| ID_RADICADO_PLANTILLA_PADRE |1030 |
| ID_RADICADO_GENERAL_PADRE |2600456700137 |
| ID_PLANTILLA_RADICACION_HIJO |67 |
| ID_RADICADO_PLANTILLA_HIJO |975 |
| ID_RADICADO_GENERAL_HIJO |2600576700082 |

Los IDs positivos del hijo se resolvieron en servidor a partir del consecutivo informado; no se exigieron al cliente para completar el alta. Se comprobó una relación para la única referencia enviada. Este caso no introduce duplicados deliberados para volver a acreditar deduplicación, ni fuerza un fallo de Q04 para probar rollback: esas comprobaciones pertenecen a las pruebas automatizadas anteriores.

## Integridad comprobada

- Modalidad3 determinada por la referencia validada, Interna2 conservada y expediente ausente.
- Documento, registro general, estado DA, solicitud/auditoría de respuesta y cabecera/estado/datos dinámicos Workflow con identidades y cardinalidades coherentes. La tarea nueva1122 no sustituye a1121 del caso anterior.
- Propietario inicial137 y actividad91 conservados, con remitente y destinatario en sus campos independientes. Estado DA0, marcador Workflow1, selección inicial presente y tarea abierta.
- Fechas documentales/vencimiento respetados, instante operativo compartido y auditoría con fecha y hora completas. Asunto, folios y PLACA preservados según la entrada; PLACA no se infiere desde Interna/Externa.
- Consecutivos y documento incrementan una unidad; relaciones incrementan exactamente una. El radicador/plantilla mantiene solo el nuevo activo propio.
- Las filas documentales de referencias legacy0100/0082 y el expediente maestro647 conservan los hashes antes/después. La evidencia protege esos registros concretos; no representa una comparación integral de todas las tablas Workflow de los históricos.

La configuración funcional usada por el código del alta es módulo1/RADICACION; la modalidad documental3 no se usa como clave de Radicación Interna. El respaldo es el código/pruebas previamente contrastados y la configuración leída por el preflight. No se atribuye a esta E2E una traza SQL del servidor no capturada.

## Control de reenvíos y límites

La [intención durable](Evidencias/rq28-e2e-03-intencion-completada.json) quedó COMPLETED con un intento de POST y las identidades creadas. La autorización literal se conserva separada del texto genérico del guard.

Se repitió únicamente el comando de preflight del mismo caso para comprobar el bloqueo: `MOD485_CASO_YA_INTENTADO_NO_REPETIR_POST`, cero POST, cero HTTP y ninguna segunda alta. Su exit1 esperado está en [evidencia de reenvío bloqueado](Evidencias/rq28-e2e-03-reenvio-bloqueado.json), sin reemplazar el reporte original. Se conserva la [copia de los bytes del arnés ejecutado](Evidencias/rq28-e2e-harness-ejecutado.cjs.txt).

No se cargaron documentos, imprimieron rótulos ni terminaron tareas. React sigue sin modificaciones y esta prueba no acredita interfaz ni propagación documental. El éxito observado no incorporó `meta.RequestId` en el resumen capturado; no se inventa correlación ni se presenta como certificación del estándar de errores.30.7 y la revisión integral ERR/LEG/DOC siguen pendientes.

Al cerrar este caso quedaba la E2E Ambos. Después de que el usuario liberara0137 por el envío a pendiente y autorizara individualmente la siguiente alta, se ejecutó [el caso combinado](44-E2E-Ambos-Vinculos-Y-Matriz-Backend.md). Su [preflight](Evidencias/rq28-e2e-04-preflight-ambos.json) había pasado9controles sin POST. Los casos anteriores se conservan como evidencia histórica y no se repiten; la aceptación y revisión integral siguen separadas.

No se ejecutaron commits, publicación, merge ni Jira. La revisión local de enlaces/hashes verifica esta entrega documental y no sustituye el gate completo, la aceptación del usuario ni una garantía universal de ausencia de regresiones.
