# SCRUM-485 — E2E de ambos vínculos y matriz backend de RQ-28

Fecha: 2026-11-05. Estado: cuarta alta real verificada,38 controles aprobados. Las cuatro combinaciones tienen resultado automático correcto por API/persistencia y sus envíos manuales a pendiente quedaron verificados. La revisión y aceptación integral del SCRUM siguen pendientes; no se declara su cierre ni aprobación arquitectónica.

Actualización posterior: el usuario informó «enviado a pendiente». La verificación de solo lectura confirmó0138/DA310en1, documento1031/tarea1123, expediente647 y relación6 conservados. Once controles aprobados, hash de los ocho grupos DA/WF idéntico al alta y único cambio `estado` en DA. Una lectura conjunta confirmó los cuatro casos0135..0138 pendientes1 con sus mismos documentos/tareas; cero activos del radicador27/plantilla67. Ver [evidencia posterior](Evidencias/rq28-e2e-04-pendiente-verificado.json). El agente no ejecutó esos envíos. La tabla de resultado individual y su reporte conservan el estado0 observado al crear0138; la matriz siguiente registra la lectura actualizada.

## Autorización y alcance

El usuario respondió literalmente «autorizado» a una única alta con TUTELAS CAMARA295, expediente647 y referencia2600576700082 simultáneamente, conservando el nuevo radicado asignado y sin modificar React. Ver [autorización previa](Evidencias/rq28-e2e-04-autorizacion.json). No incluye enviar a pendiente, tomar, cargar documentos, terminar tareas, repetir altas ni publicar.

Antes de ejecutar, el usuario había enviado0137 a pendiente. La [verificación SELECT](Evidencias/rq28-e2e-03-pendiente-verificado.json) confirmó DA309en1, documento1030/tarea1122 y relación5 conservados; cero activos del radicador27/plantilla67. El arnés no realizó esa transición.

Antecedentes: [decisión35](35-Politica-Nuevo-Anexo-Relacionado.md), [implementación/Nuevo41](41-Implementacion-Modalidad-Documental-Y-E2E-Nuevo.md), [Anexo42](42-E2E-Anexo-Expediente-647.md) y [Relacionado43](43-E2E-Relacionado-Radicado-0082.md). El caso combinado corresponde a la regla actual aprobada; no se atribuye al legado una persistencia simultánea no demostrada.

## Ejecución

```powershell
node Tools/e2e-agent/run-scrum485-modalidad-documental.cjs --case ambos --current-test-db --live --authorize-one-registration
```

Se reutilizaron fuentes, assemblies y arnés de la ejecución anterior, verificando sus hashes. Login/JWT reales, API completa en Production con DI original, DA/WF actuales del equipo y API temporal detenida al finalizar. No hubo nuevos cambios de lógica, compilaciones, modificaciones React, Docker, mocks ni navegador. No se repitieron suites generales sin cambios que lo justificaran.

El [preflight previo](Evidencias/rq28-e2e-04-preflight-ambos.json) pasó9 condiciones sin POST. La ejecución volvió a comprobar trámite295 habilitado, plantilla67, envío2, respuesta requerida, expediente647 abierto, referencia0082/documento975 existente, ruta9 sin flujo y ausencia de otro activo antes del alta. El vencimiento se obtuvo de la API existente; se usaron datos del fixture documentado en41, fechas actuales y asunto único.

La solicitud declaró Anexo2, INTERNA2, expediente647 y una referencia por consecutivo2600576700082 con IDs de hijo omitidos/cero. El backend debía resolver las identidades, priorizar Relacionado3 y conservar ambos vínculos en la misma alta. No se creó modalidad4 ni se envió un código negativo.

## Resultado observado

| Dato | Resultado |
|---|---|
| Radicado nuevo | **2600456700138** |
| Trámite | **295 — TUTELAS CAMARA** |
| Documento nuevo | **1031** |
| Estado Radicación | **310**, asignado0 al radicador27 |
| Actor Gestión / propietario Workflow | **141 /137**, Luz |
| Tarea / estado Workflow | **1123 /2811** |
| Actividad / ruta / flujo | **91 /9 /sin flujo** |
| Modalidad recibida → persistida | **Anexo2 → Relacionado3** |
| Clasificación persistida | **INTERNA2**, independiente de modalidad3 |
| Expediente | **647**, abierto; conservado en el registro documental |
| Código de expediente persistido | `SCRUM427-1792625687804-ca9c97-8-renamed` |
| Relación creada | **ID6**, un único vínculo a2600576700082 |
| Marcador inicial Workflow |1, selección presente y tarea abierta |
| Marcadores plantilla / general |7 /0 |
| GET vencimiento / POST alta |HTTP200 /HTTP200; un solo intento de POST,331ms |
| Controles |**38 aprobados, cero fallidos** |
| Revisión del usuario |Pendiente; se conserva asignado |

Resultado: [rq28-e2e-04-ambos.json](Evidencias/rq28-e2e-04-ambos.json). El [contraste entrada/persistencia](Evidencias/rq28-e2e-04-contraste-entrada-persistencia.json) muestra los campos relevantes sin publicar remitente, identificaciones ni contenido documental. El registro guarda simultáneamente `id_Expediente=647`, su código canónico y `Tipo_radicado_plantilla=3`.

La relación6 conserva las seis identidades requeridas:

| Campo | Valor |
|---|---|
| ID_PLANTILLA_RADICACION_PADRE |67 |
| ID_RADICADO_PLANTILLA_PADRE |1031 |
| ID_RADICADO_GENERAL_PADRE |2600456700138 |
| ID_PLANTILLA_RADICACION_HIJO |67 |
| ID_RADICADO_PLANTILLA_HIJO |975 |
| ID_RADICADO_GENERAL_HIJO |2600576700082 |

En la nomenclatura histórica de la tabla, padre corresponde al nuevo radicado e hijo a la referencia existente. La selección de un expediente no eliminó esa relación y la presencia de relacionados no vació el expediente.

## Integridad y control de reenvíos

Se comprobaron las cardinalidades y vínculos entre documento, registro general, estado DA, solicitud/auditoría de respuesta y cabecera/estado/datos dinámicos Workflow. Se conservaron propietario inicial137/actividad91, remitente y destinatario independientes, fechas documentales/vencimiento, instante operativo compartido y auditoría de fecha/hora completa. La tarea nueva1123 no reutiliza la1122 anterior.

Documento y consecutivos incrementaron una unidad; relaciones incrementaron una. El radicador/plantilla quedó con el único activo propio. Las filas documentales legacy0100/0082 y el expediente maestro647 conservaron sus hashes antes/después; no se declara una comparación integral de todas las tablas históricas ni reparación de sus registros.

La [intención durable](Evidencias/rq28-e2e-04-intencion-completada.json) quedó COMPLETED con un solo intento de POST. Se conserva la autorización individual separada del texto genérico del guard. El preflight posterior del mismo caso se bloqueó al inicio con `MOD485_CASO_YA_INTENTADO_NO_REPETIR_POST`: cero POST, cero operaciones HTTP y ninguna segunda alta. Ese exit1 esperado está en [evidencia del bloqueo](Evidencias/rq28-e2e-04-reenvio-bloqueado.json). No se borraron intenciones ni se repitieron casos anteriores.

Se reutilizan los [bytes archivados del arnés](Evidencias/rq28-e2e-harness-ejecutado.cjs.txt). La configuración funcional consultada por el código sigue siendo módulo1/RADICACION; la modalidad3 no selecciona la configuración de Radicación Interna. El respaldo son código/pruebas y lectura de configuración, no una traza SQL del servidor no capturada.

## Matriz de las cuatro altas

La tabla reúne la última lectura documentada de cada caso; los tres primeros se enviaron a pendiente por acción del usuario y su conservación se verificó por SELECT. Los reportes originales del alta permanecen inmutables en estado0.

| Caso | Radicado | Modalidad recibida → persistida | Vínculos | Controles | Última lectura |
|---|---|---|---|---|---|
| Nuevo |2600456700135 |2 →1 |Sin expediente ni relacionados |35 correctos |Pendiente1; DA307/WF1120 |
| Anexo |2600456700136 |1 →2 |Expediente647 |36 correctos |Pendiente1; DA308/WF1121 |
| Relacionado |2600456700137 |1 →3 |Referencia2600576700082, relación5 |37 correctos |Pendiente1; DA309/WF1122 |
| Ambos |2600456700138 |2 →3 |Expediente647 y referencia2600576700082, relación6 |38 correctos |Pendiente1; DA310/WF1123 |

El [manifiesto de la matriz](Evidencias/rq28-e2e-matriz-cuatro-casos.json) vincula resultados, autorizaciones y verificaciones posteriores. Las cuatro altas fueron individuales, autorizadas y por API real. Los controles compartidos entre casos no se presentan como pruebas únicas ni se suman a las suites anteriores.

Las cuatro E2E utilizaron INTERNA2, trámites3/295, módulo de envío2 y ruta9 sin flujo. La variación Interna/Externa1/2 se cubrió en la matriz automatizada anterior, no mediante una E2E Externa de esta ronda. Tampoco se afirma cobertura de todos los trámites, rutas, flujos o módulos de envío por estas cuatro altas.

## Pendientes y límites

- Revisión integral y aceptación funcional que correspondan al cierre del SCRUM. El usuario ya envió0138 a pendiente y la conservación quedó verificada; las cuatro altas positivas y sus transiciones manuales a pendiente están documentadas. No se ordena otra alta ni se interpreta la notificación de pendiente como aprobación arquitectónica o autorización de publicación.
- React30.8..30.11 sigue como traspaso sin implementación aquí. No se acredita interfaz, impresión, selección en navegador, carga documental ni propagación de archivos al expediente.
- No se terminaron tareas. El estándar documental obligatorio pertenece a su implementación independiente, no a esta aceptación del alta.
- El resumen exitoso no incorporó `meta.RequestId`; no se inventa ese dato ni se usa este resultado para certificar el estándar de errores.30.7 y la revisión incremental ERR/LEG/DOC siguen pendientes.
- El éxito combinado acredita persistencia positiva. El rollback inducido de Q04 se verificó anteriormente en MySQL aislado; no se forzó un fallo sobre los datos de negocio en esta E2E.
- Las cuatro ejecuciones positivas están completas;30.13 y la revisión global conservan pendientes de aceptación/alcance que no se resuelven por un PASS automático.30.14..30.16 y20.5 siguen sin aprobación final.
- No se ejecutaron commits, publicación, merge ni Jira. La validación local de enlaces/hashes no sustituye el gate documental completo ni una garantía universal de ausencia de regresiones.
