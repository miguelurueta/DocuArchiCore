# Evidencia de revisión del paquete

## Estado vigente tras separar preparación y confirmación — 2026-10-24

Última ampliación de 05-BE: evaluación y selección de HTML a PDF/A, primera candidata iText/pdfHTML comercial y alternativa Syncfusion, con licencia verificada, pruebas de fidelidad, aislamiento de recursos y validación independiente antes/después de firma. No se seleccionó ni compró motor. Se repitió prompt-review: PASS, 0 BLOCKER/MAJOR/MINOR y 1 INFO; reporte y SHA256 actualizados. La conversión, licencia y cumplimiento PDF/A quedan pendientes de evidencia durante implementación.

Actualización posterior: 05-BE incorpora tarea explícita de grafo visible obligatorio, nombre/cargo del firmante autorizado, bloque HTML persistente, adaptación de borradores y PDF fiel antes de certificación digital. Revisión textual repetida: PASS, 0 BLOCKER/MAJOR/MINOR y 1 INFO; reporte y hash renovados. Se distingue omisión válida de certificación digital de omisión no permitida del grafo. Pendiente implementación y evidencia del PDF real; los resultados siguientes de la separación se conservan como historial.

Paquete actual: 15 prompts, 12 backend y 3 React. Agregados 06A-BE y 11A-FE para carga inicial independiente de 02–05/06. Actualizados 01, 06, 11, guía, exploración y verificación transversal 13. El correo principal queda solo lectura, su corrección corresponde a la gestión autorizada externa y no se duplica listado/cantidad de adjuntos en preparación. Esta decisión sustituye la corrección por notificación descrita en la revisión histórica inferior.

Se ejecutó nuevamente prompt-review para 01, 06A, 06 y 13: todos PASS con 0 BLOCKER/MAJOR/MINOR y 1 INFO MANUAL_REVIEW_RECOMMENDED. Reportes y resumen.json actualizados. Los otros ocho backend conservan sus reportes previos; no se repitió la suite del revisor porque no cambió el tooling. El resumen vigente contiene 12 entradas.

Contraste manual: 01 entrega contrato de lectura; 06A prepara sin escritura de negocio ni dependencia de ejecutores; 11A carga con confirmar deshabilitado; 06 revalida y formaliza sobre 02–05; 11 activa confirmación real sobre 11A. Principal obtenido por servidor, conflicto por cambio externo, firma default distinta de firmante y matriz de casillas contrastada con fuentes reales. La interpretación exacta de política legacy y firma opcional debe acreditarse durante 06A; no se autorizan defaults inventados para acelerar entrega.

Esta revisión es documental. No se implementaron APIs ni React, no se ejecutaron pruebas funcionales/CI y no se acredita cumplimiento runtime por PASS.

## Revisión inicial e historial

Se ejecutó desde la raíz del coordinador:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:test-prompt-review --
```

Resultado observado, exit code 0:

```text
PASS API error prompt review: 27 cases (local AST functions; no network/runtime API).
PASS API implementation evidence: 21 cases, including publication gate (local stubs).
PASS: opsxj:prompt-review validates prompts and exit codes.
```

Este comando ejecuta la suite del revisor, no los archivos del paquete. Adicionalmente se ejecutó, secuencialmente para cada uno de los 11 archivos BackEnd:

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File Tools/jira-open/opsxj.ps1 prompt-review RUTA_DEL_PROMPT
```

[Resumen por archivo y SHA256](resumen.json). Los archivos .review.json y .review.txt conservan el reporte original y salida de cada ejecución, incluidos promptPath y reviewedAtUtc.

Resultado: 11 PASS; 0 BLOCKER, 0 MAJOR y 0 MINOR en cada archivo. Cada reporte contiene INFO MANUAL_REVIEW_RECOMMENDED, que recuerda la necesidad de revisar coherencia semántica. No se ocultaron advertencias mayores ni se modificó el revisor.

## Contraste manual efectuado

Actualización 2026-10-24: se ampliaron 01-BE, 06-BE y 11-FE con preparación real del formulario, selección autorizada de firmante, opciones gobernadas por backend y corrección auditada del correo principal separada de copias. Se repitió `prompt-review` para 01 y 06: ambos PASS, 0 BLOCKER/MAJOR/MINOR y 1 INFO de revisión manual. Se renovaron sus reportes y hashes en resumen.json; los otros nueve reportes corresponden a la revisión anterior y sus hashes se comprobaron sin cambios. No fue necesario repetir la suite del revisor, cuyo código no se modificó.

Contraste de esta actualización: 01 define contrato/permisos, 06 prepara y revalida con auditoría, 11 representa decisiones permitidas sin asumir autoridad. La preparación no exige circularmente un PDF definitivo aún no generado ni dispara efectos documentales. No confundir firmante inicial con certificado default, firma del PDF con correo certificado, ni formalización con entrega. Los escenarios nuevos de compatibilidad y comportamiento quedan exigidos para implementación; el PASS textual no acredita su ejecución.

- Dependencias sin ciclo: 01 fija contratos, 02 introduce puertos y persistencia, 03–06 integran ejecutores; el orquestador incompleto no se activa.
- Separación de alcance: 07 primer despacho; 08 seguimiento/nuevos intentos; 09 autorización y cierre; 10 ejecuta el caso de uso común; 13 verifica, no duplica funcionalidades.
- Conservación de decisiones de expediente, firma propia, inmutabilidad, fechas y autorización real del centro/batch.
- Enviar a gestión no se trata como cierre final; RequiresConfirmation dependiente del actor no se usa como validación universal.
- Correo se conserva diferido sin un prompt de implementación inmediato ni cambios en Jira.
- FE11/FE12 consumen contratos HTTP y no convierten confirmaciones locales en evidencia.
- Documentación técnica y evidencia ERR-01..08 exigidas en cada backend, con traspaso explícito a repos hermanos.
- Enlaces Markdown locales verificados: sin destinos inexistentes.

No se ejecutaron build, pruebas de negocio ni E2E de las funcionalidades, porque se crearon instrucciones documentales. Estos PASS no acreditan seguridad runtime, contratos HTTP efectivos ni implementación del servicio. No se ejecutó CI ni workflow remoto; no hubo publicación, despliegue ni actualización de Jira.
## Revisión del cierre final de Gestión — 2026-10-24

Actualizados BE 01,06,09,10,13 y React 11,12, guía y exploraciones con el recorrido legacy Finalizar_tramite -> actividad_final=1 -> validaciones -> motor Workflow. Se distingue cierre habitual de la política delegada física: estado 2/despacho no son requisitos universales. Se conserva autorización delegada, documento/firma/incorporación y seguimiento posterior sin reapertura.

Reejecutado prompt-review para los cinco backend modificados: PASS textual, cero BLOCKER/MAJOR/MINOR y un INFO de revisión manual por archivo. Reportes y hashes actualizados en resumen.json. Revisión semántica: políticas separadas, response satisfecho con evidencia en Final, destino backend, preservación de formalización al fallar cierre y pruebas de concurrencia. No se ejecutaron APIs ni pruebas runtime, CI o workflows; ERR-01 a ERR-08 siguen siendo obligaciones de implementación, no cumplimiento acreditado por estos reportes.

## Revisión del progreso visible en React — 2026-10-24

Inspeccionados toolbar, modal, confirmación local, rutas, gate de estructura y TanStack Query en React; evidencia y HEAD en Exploracion-Progreso-Formalizacion-React.md. Actualizados BE-01/02/06/09/13, FE-11 y límites de FE-11A/12, guía y exploración. Ubicación: resumen bajo toolbar, Ver progreso y panel compartido, más consulta recuperable independiente del editor/tareas pendientes.

Los cinco backend actualizados pasaron prompt-review: 0 blockers, 0 major, 0 minor y 1 info manual por archivo. Reportes y SHA256 renovados. Se revisó separación entre aceptación/commit/cierre/entrega, recuperación sin navegador y seguridad de consulta/reintento. Sin pruebas runtime ni cambios de código React/backend; no se acredita cumplimiento ejecutado de ERR-01 a ERR-08 ni disponibilidad de API de progreso.

## Aprobación previa visible y bloqueante — 2026-10-24

Actualizados BE-01/02/06A/06/09/13 y FE-11A/11: estado previo sin operationId, solicitud vigente pendiente bloquea API y UI, fecha de decisión no acredita aprobación positiva/version vigente, control de concurrencia y recuperación sin repetir efectos. Se mantiene envío/decisión de aprobación en su corte dueño, sin afirmar que el botón React ya sea operativo.

Los seis backend modificados pasaron prompt-review con cero blockers/major/minor y un info manual por archivo. Reportes y hashes actualizados. Revisión semántica documental: aprobación opcional solicitada, aprobación obligatoria ausente, anulación con fecha, versión anterior, actores y carreras con commit. Pruebas runtime y evidencia ERR-01 a ERR-08 siguen pendientes de implementación; no se ejecutó CI ni workflow.

## Reversión controlada — 2026-10-24

Ubicación actual: [Core/Reversion](../../Reversion/README.md). Reportes y resumen de BE-14 se mantienen en Reversion/Revision; este resumen conserva únicamente los backend del paquete original. Los prompts previamente publicados no cambian de ruta.

Agregados 14-BE y 15-FE con radicado conservado, historia documental/fechas inmutables, tarea abierta, bloqueo por envío ejecutado/incierto y cancelación coordinada de intenciones. Tratamiento físico de FECHA_RESPUETA condicionado a matriz de consumidores; no se da por resuelta compatibilidad de reportes/contexto histórico sin pruebas. Reapertura y corrección posterior al envío fuera de alcance.

14-BE: PASS textual, 0 blockers/major/minor y 1 info de revisión manual. Revisión semántica: se conservan restricciones de aprobación, no se copia autorización por bandera cliente, se exige exclusión con worker y cierre, y progreso recuperable sin transacción global. Reporte y hash registrados; no acredita ejecución de API ni ERR-01..08 runtime. 15-FE revisado contra componentes identificados, integración futura marcada como tal. Paquete actualizado: 17 prompts (13 backend, 4 React). Sin publicación Jira en este corte.

