# SCRUM-485 — E2E real de Anexo con expediente647

Fecha: 2026-11-05. Trazabilidad: D-28/RQ-28, avance parcial de30.13. Estado:36 comprobaciones automáticas aprobadas; radicado conservado asignado para revisión del usuario. No se declara aprobación de la matriz completa ni de la interfaz React.

Actualización posterior: el usuario informó «enviado a pendiente». La verificación de solo lectura confirmó0136/DA308en1, documento1029/tarea1121 y expediente647 conservados, cero activos del radicador27/plantilla67. Nueve controles aprobados; los ocho grupos documentales/Workflow conservan el hash de la captura inicial y en DA solo cambió `estado`. Ver [evidencia posterior](Evidencias/rq28-e2e-02-pendiente-verificado.json). El agente no ejecutó el envío a pendiente. La tabla y los reportes del alta mantienen sus valores originales del estado0.

## Autorización y alcance

El usuario respondió literalmente «autorizado» a una única E2E de Anexo con TUTELAS CAMARA295 y expediente647, conservando el nuevo radicado asignado y sin modificar React. La autorización se registró [antes de ejecutar](Evidencias/rq28-e2e-02-autorizacion.json). No incluye enviar a pendiente, tomar, cargar documentos, terminar tareas ni ejecutar los casos Relacionado/Ambos.

Antecedentes: [política aprobada35](35-Politica-Nuevo-Anexo-Relacionado.md) y [implementación backend/primer caso41](41-Implementacion-Modalidad-Documental-Y-E2E-Nuevo.md). El anterior radicado2600456700135 quedó pendiente por acción del usuario; su verificación previa de solo lectura confirmó documento1028/tarea1120 conservados y cero activos del radicador27/plantilla67. No se volvió a ejecutar su alta ni se liberó desde el arnés.

Esta entrega agrega evidencia y documentación, sin cambios de lógica de aplicación, configuración de trámites ni React. Reutiliza exactamente el arnés y las fuentes/binarios del caso anterior, contrastados por hash antes de ejecutar. No se repitieron las suites generales porque no hubo cambios de código que lo justificaran.

## Ejecución

```powershell
node Tools/e2e-agent/run-scrum485-modalidad-documental.cjs --case anexo --current-test-db --live --authorize-one-registration
```

Se ejecutó login real, API completa con DI original en Production y conexión a las DA/WF de prueba del equipo. El proceso de API temporal se detuvo al finalizar. No se utilizó Docker, autenticación ficticia, respuestas mock ni navegador.

El preflight verificó trámite habilitado, plantilla67, módulo de envío2, requiere_respuesta1, expediente647 abierto, ruta9 sin flujo, ausencia de otro activo y correspondencia de assemblies con el proyecto/pruebas. Se consultó el vencimiento con la API existente antes del alta. El cuerpo reutilizó datos del fixture documentado en41, con asunto único y fechas actuales.

La entrada declaró `TipoPlantillaRadicado.IdTipoPlantillaRdicado=1` y un expediente válido. El backend debía resolver Anexo2 por el vínculo validado. `TipoRadicado.IdTipoRadicado=2`, INTERNA, se mantuvo independiente; los dos códigos2 resultantes pertenecen a campos y conceptos distintos. No se enviaron radicados relacionados.

## Resultado observado

| Dato | Resultado |
|---|---|
| Radicado | **2600456700136** |
| Trámite | **295 — TUTELAS CAMARA** |
| Documento RAD_GESTION | **1029** |
| Estado Radicación | **308**, estado0 asignado al radicador27 |
| Actor Gestión / propietario Workflow | **141 /137**, Luz |
| Tarea / estado Workflow | **1121 /2809** |
| Actividad / ruta / flujo | **91 /9 /sin flujo** |
| Modalidad documental enviada → persistida | **Nuevo1 → Anexo2** |
| Clasificación enviada y persistida | **INTERNA2** |
| Expediente relacionado | **647**, abierto |
| Código del expediente persistido | `SCRUM427-1792625687804-ca9c97-8-renamed` |
| Relaciones con otros radicados | **Cero** |
| Marcador inicial Workflow |1, selección presente y tarea abierta |
| Marcadores plantilla / general |7 /0 |
| GET vencimiento |HTTP200, success=true |
| POST registro |HTTP200, success=true; un único intento,386ms |
| Comprobaciones |**36 aprobadas, cero fallidas** |
| Revisión del usuario |Pendiente; registro conservado asignado |

El [resultado completo sanitizado](Evidencias/rq28-e2e-02-anexo.json) conserva checks, tablas, hashes de fuentes/binarios, tiempos y contadores. El [contraste de entrada y persistencia](Evidencias/rq28-e2e-02-contraste-entrada-persistencia.json) identifica los campos relevantes sin publicar remitente, identificaciones ni contenido documental. Los datos completos del fixture permanecen en `.tmp`.

## Qué se comprobó

- Identidad/código del expediente en RAD_GESTION coinciden con el maestro647 abierto; la modalidad se calcula como Anexo2 a pesar del valor1 recibido.
- La clasificación INTERNA2, el remitente, destinatario y propietario conservan sus fuentes separadas.
- Documento, registro general, estado DA, solicitud/auditoría de respuesta y cabecera/estado/datos dinámicos Workflow tienen cardinalidad y vínculos coherentes. La tarea es1121, no la anterior1120.
- La radicación queda asignada0, con marcador Workflow1 y selección inicial existente. No se cerró ni se envió al siguiente usuario.
- Se conservan fechas documentales y de vencimiento; las escrituras operativas comparten el instante del alta y la auditoría tiene fecha/hora completa.
- Documento y consecutivos incrementan una unidad; la tabla de relaciones no incrementa. Solo existe el nuevo activo propio del radicador/plantilla.
- Los hashes de referencias legacy0100/0082 y del expediente maestro647 antes/después son iguales. El arnés no modificó configuración ni expediente maestro.

La tabla real de configuración se contrastó antes del POST: la clave1 significa RADICACION del módulo funcional. La elección de esa clave está respaldada por código y pruebas previas; esta E2E no instrumenta ni pretende mostrar una traza SQL del servidor. No se confunde con Anexo2 ni con INTERNA2.

## Intención durable y reenvío

La [intención de esta operación](Evidencias/rq28-e2e-02-intencion-completada.json) quedó COMPLETED con un solo intento de POST y las identidades del registro. Se conserva la autorización individual en un artefacto independiente; el texto genérico del guard no sustituye el mensaje literal del usuario.

Tras el éxito se ejecutó únicamente el preflight del mismo caso. Fue bloqueado al inicio con `MOD485_CASO_YA_INTENTADO_NO_REPETIR_POST`: cero POST, cero operaciones HTTP, sin login ni otra alta. Ese exit1 es esperado y se conserva en [evidencia del bloqueo](Evidencias/rq28-e2e-02-reenvio-bloqueado.json); no reemplaza la ejecución exitosa original. No se elimina el guard para repetir altas.

## Límites y continuación

Esta E2E verifica el vínculo del radicado al expediente; no carga un archivo ni acredita propagación documental hacia el expediente. El hallazgo previo de almacenamiento documental sigue separado. Tampoco prueba selección de expediente en React, impresión, envío o terminación de la tarea.

La respuesta exitosa observada no incorporó `meta.RequestId` en el resumen capturado. No se inventa ese dato ni se presenta este éxito como prueba del estándar de errores. La revisión30.7/ERR y la revisión integral LEG/DOC siguen pendientes.

Al cerrar este caso quedaban Relacionado y Ambos. Después de que el usuario liberara0136 por el envío a pendiente y autorizara individualmente la siguiente alta, se ejecutó [Relacionado](43-E2E-Relacionado-Radicado-0082.md). Solo Ambos sigue pendiente de autorización/ejecución. El arnés no movió0136 y la aceptación del usuario no se presume por el PASS automático.

No se ejecutaron commits, publicación, merge, Jira ni cambios React. La revisión local de enlaces/hashes de esta evidencia no sustituye el gate documental completo ni certifica cobertura universal o ausencia de regresiones.
