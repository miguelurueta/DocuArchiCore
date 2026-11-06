# SCRUM-485 — Revisión integral posterior a la ronda E2E

Actualización RQ-28: [45-Revision-Final-Backend-RQ28.md](45-Revision-Final-Backend-RQ28.md) contiene el contraste vigente. Las secciones siguientes son el dictamen histórico de esta revisión; SCRUM-487 sí existe ahora en el checkout y sus evidencias permanecen separadas. La publicación continúa detenida por los pendientes actuales enumerados en45.

Estado: **no aprobado para publicación**. Continúa la [ronda aprobada](33-Regresion-Final-E2E-Una-A-Una.md) sin reescribir sus resultados históricos. Esta revisión no cambia lógica productiva ni crea radicados.

## Evaluación de tareas pendientes

| Tarea | Dictamen vigente | Evidencia / motivo |
|---|---|---|
|19.4 Matriz conjunta |Completada como conciliación con pendientes explícitos |8 escenarios,6 tipos; cada fila restante conserva No ejecutado. RQ-15 exige esa distinción, no una cobertura universal. |
|22.4 Aceptación coordinada |Pendiente |SCRUM-487 está Por hacer; el resolvedor manual aún rechaza marcador1 en114/191. |
|20.5 Revisión integral |Realizada, todavía no aprobable |La dependencia22.4 y los commits de implementación ampliada siguen pendientes; no se levanta la detención de publicación. |
|10.5 Publicar |Pendiente |Gates anteriores no satisfechos. |
|10.6 Entrega final por repositorio |Pendiente |No hay publicación/commits finales que entregar como completados. |

## Matriz actual y alcance real

Lectura actual:63 filas tipo_tramite1,54 activas. Los tipos explícitamente probados son2,3,6,295,296 y298;57 tipos no fueron ejecutados en la ronda, incluidos32 entrantes estándar activos. La clasificación por flags no declara automáticamente equivalencia de configuración ni compatibilidad funcional.

El caso2 usó296 con util_radicacion_simple1, mediante un POST normal explícitamente aprobado. El catálogo moderno filtra ese flag en TipoDocEntranteR.SolicitaTramiteDefault; la E2E no probó su visibilidad de catálogo ni el subsistema simple. No se interpreta el flag como prohibición de registro ni se ejecutan casos simples/salientes adicionales durante esta revisión. Dirección del catálogo, modalidad backend, tipo nuevo/anexo/relacionado e interna/externa son conceptos distintos.

| Trámite | Plantilla | Activo | Dirección | Simple | Módulo | Respuesta configurada | Expediente obligatorio | Casos E2E de la ronda |
|---|---|---|---|---|---|---|---|---|
| 1 — DERECHOS DE PETECION | 67 | 1 | 1 | 0 | 2 | 1 | 0 | No ejecutado |
| 2 — SOLICITUD | 67 | 1 | 1 | 0 | 1 | 1 | 0 | 3 |
| 3 — TUTELAS | 67 | 1 | 1 | 0 | 2 | 1 | 0 | 6, 7, 8 |
| 4 — DESACATOS | 67 | 1 | 1 | 0 | 1 | 1 | 0 | No ejecutado |
| 5 — IMPUGNACIONES | 67 | 1 | 1 | 0 | 1 | 1 | 0 | No ejecutado |
| 6 — DEMANDAS | 67 | 1 | 1 | 0 | 3 | 1 | 0 | 4 |
| 7 — FACTURAS | 67 | 1 | 1 | 1 | 2 | 0 | 0 | No ejecutado |
| 8 — CUENTA COBRO | 67 | 1 | 1 | 0 | 1 | 1 | 0 | No ejecutado |
| 9 — DERECHOS DE PETICION | 69 | 1 | 2 | 0 | 1 | 1 | 0 | No ejecutado |
| 10 — SOLICITUD DE DOCUMENTOS | 69 | 1 | 2 | 0 | 1 | 1 | 0 | No ejecutado |
| 11 — TUTELAS | 69 | 1 | 2 | 0 | 1 | 1 | 0 | No ejecutado |
| 12 — DESACATOS | 69 | 1 | 2 | 0 | 1 | 1 | 0 | No ejecutado |
| 13 — IMPUGNACIONES | 69 | 1 | 2 | 0 | 1 | 1 | 0 | No ejecutado |
| 14 — DEMANDAS | 69 | 1 | 2 | 0 | 3 | 1 | 0 | No ejecutado |
| 15 — FACTURAS | 69 | 1 | 2 | 0 | 1 | 1 | 0 | No ejecutado |
| 16 — CUENTA COBRO | 69 | 1 | 2 | 0 | 1 | 1 | 0 | No ejecutado |
| 17 — FALLO DE TUTELA | 67 | 1 | 1 | 0 | 1 | 1 | 0 | No ejecutado |
| 18 — OFICIO | 67 | 1 | 1 | 0 | 2 | 1 | 0 | No ejecutado |
| 19 — NOTA INTERNA | 67 | 1 | 1 | 0 | 1 | 1 | 0 | No ejecutado |
| 20 — EXTRACTOS | 67 | 1 | 1 | 0 | 1 | 1 | 0 | No ejecutado |
| 21 — PROPUESTAS | 67 | 1 | 1 | 0 | 1 | 1 | 0 | No ejecutado |
| 22 — INVITACION | 67 | 1 | 1 | 0 | 1 | 1 | 0 | No ejecutado |
| 23 — CITACION | 67 | 1 | 1 | 0 | 1 | 1 | 0 | No ejecutado |
| 24 — OFICIO | 69 | 1 | 2 | 0 | 1 | 1 | 0 | No ejecutado |
| 25 — DERECHOS DE PETICION ENTIDADES OFICIALES | 67 | 1 | 1 | 0 | 1 | 1 | 0 | No ejecutado |
| 26 — MEMORANDO | 67 | 1 | 1 | 0 | 1 | 1 | 0 | No ejecutado |
| 27 — LIQUIDACION NOMINA | 74 | 1 | 1 | 0 | 1 | 1 | 0 | No ejecutado |
| 28 — FEELICITACIONES | 67 | 1 | 1 | 0 | 2 | 1 | 0 | No ejecutado |
| 29 — RECURSOS | 67 | 1 | 1 | 0 | 1 | 1 | 0 | No ejecutado |
| 30 — COMPARAS | 67 | 0 | 1 | 0 | 1 | 1 | 0 | No ejecutado |
| 31 — COMPARAS2 | 67 | 0 | 1 | 0 | 1 | 0 | 0 | No ejecutado |
| 32 — QUEJAELECTRONICA | 67 | 1 | 1 | 0 | 1 | 1 | 0 | No ejecutado |
| 33 — QUEJAFISICA | 67 | 1 | 1 | 0 | 1 | 1 | 0 | No ejecutado |
| 34 — QUEJAFISICA | 69 | 1 | 2 | 0 | 1 | 1 | 0 | No ejecutado |
| 35 — QUEJAELECTRONICA | 69 | 1 | 2 | 0 | 1 | 1 | 0 | No ejecutado |
| 36 — SERVICIOS PUBLICOS | 67 | 1 | 1 | 0 | 1 | 0 | 0 | No ejecutado |
| 37 — CREDIRENTA LIBRAZA | 67 | 1 | 1 | 0 | 1 | 1 | 0 | No ejecutado |
| 38 — CREDITO EXPRES | 67 | 1 | 1 | 0 | 1 | 1 | 0 | No ejecutado |
| 39 — PETICION | 67 | 1 | 1 | 0 | 2 | 1 | 0 | No ejecutado |
| 40 — QUEJA | 67 | 1 | 1 | 0 | 1 | 1 | 0 | No ejecutado |
| 41 — RECLAMO | 67 | 1 | 1 | 0 | 2 | 1 | 0 | No ejecutado |
| 42 — SUGERENCIA | 67 | 1 | 1 | 0 | 2 | 1 | 0 | No ejecutado |
| 43 — SUGERENCIA | 69 | 1 | 2 | 0 | 1 | 1 | 0 | No ejecutado |
| 44 — QUEJA | 69 | 1 | 2 | 0 | 1 | 1 | 0 | No ejecutado |
| 45 — RECLAMO | 69 | 1 | 2 | 0 | 1 | 1 | 0 | No ejecutado |
| 46 — RADICACION INTERNA | 67 | 1 | 1 | 0 | 1 | 1 | 0 | No ejecutado |
| 47 — OTROS TEMAS | 67 | 1 | 1 | 0 | 1 | 1 | 0 | No ejecutado |
| 48 — TRAMITE | 67 | 1 | 1 | 0 | 2 | 1 | 0 | No ejecutado |
| 49 — RADICADO INT RUTA | 67 | 1 | 1 | 0 | 1 | 1 | 0 | No ejecutado |
| 292 — RUTACERRADA | 67 | 1 | 1 | 0 | 1 | 0 | 1 | No ejecutado |
| 293 — FACTURA INTERNA | 67 | 1 | 1 | 0 | 1 | 0 | 0 | No ejecutado |
| 294 — RADICACION INTERNA | 69 | 0 | 2 | 0 | 1 | 0 | 0 | No ejecutado |
| 295 — TUTELAS CAMARA | 67 | 1 | 1 | 0 | 2 | 1 | 1 | 5 |
| 296 — FACTURA SERVICIOS PUBLICOS | 67 | 1 | 1 | 1 | 2 | 0 | 0 | 2 |
| 297 — DEFAULT_DIGITALIZACION | 67 | 0 | 1 | 0 | 0 | 0 | 0 | No ejecutado |
| 298 — FACTURA CONTRATACION SERVICIO | 67 | 1 | 1 | 0 | 2 | 0 | 0 | 1 |
| 299 — MIGRA MERCANTIL | 67 | 0 | 1 | 0 | 0 | 0 | 0 | No ejecutado |
| 300 — MIGRA RUP | 67 | 0 | 1 | 0 | 0 | 0 | 0 | No ejecutado |
| 301 — MIGRA ESAL | 67 | 0 | 1 | 0 | 0 | 0 | 0 | No ejecutado |
| 302 — SOLICITUD DE AFILIACION | 67 | 1 | 1 | 0 | 2 | 0 | 0 | No ejecutado |
| 303 — ACTIVO UNO | 67 | 0 | 1 | 0 | 1 | 0 | 0 | No ejecutado |
| 304 — MATRICULA PRUEBA | 67 | 0 | 1 | 0 | 1 | 0 | 0 | No ejecutado |
| 306 — SOLICITUD DE INGRESO | 67 | 1 | 1 | 1 | 2 | 0 | 0 | No ejecutado |

## Dependencia de terminación manual

Consulta Jira: [SCRUM-487 — ACTUALIZAR-TERMINAR-RADICACION-MANUAL](https://contasoftcompany.atlassian.net/browse/SCRUM-487), estado Por hacer en la lectura documentada. No se encontró un cambio OpenSpec487 en este checkout. [Prompt18](../../../../Architecture/Workflow/Terminar/Prompt/BackEnd/18-corregir-envio-inicial-radicacion-terminacion-manual.md) pide retirar los dos rechazos automáticos y preparar DA0→2 solo con contexto inicial confiable, tanto Ruta como Flujo, Normal/Final. No basta borrar las condiciones.

El código actual conserva ambos rechazos en WorkflowTerminationPreparationResolver.cs:114 y191. Las28 pruebas actuales pasaron y una prueba manual con marcador1 espera PreparationUnavailable: corroboran el comportamiento bloqueante, no la aceptación del Prompt18. ManagedDestination tiene preparación distinta y sus casos no sustituyen a ManualConnector. Se preguntó al usuario qué módulo realizó los envíos previos; la respuesta permanece pendiente en esta revisión. No se ejecutó otro POST de terminación ni se modificó este componente ajeno a485.

## Revalidación y estado de hallazgos

Legibilidad:92 miembros verificados,0 hallazgos, reutilizando la revisión semántica existente contra hashes vigentes. Proveedor de toma:8 pruebas pasadas,0 omitidas. Fuente actual de creación desde pendiente entrega IdRegistroActividadFlujoTrabajo como nodo; caso8 verifica reutilización, no reemplaza una E2E de creación histórica. Los hashes de24 fuentes y de las24 referencias ERR(código/prueba/resultado de8 requisitos) siguen vigentes; no se afirma que se hayan reejecutado hoy todos los HTTP Production anteriores.

Los hallazgos históricos de nodo91 frente a170, ausencia legítima de respuesta y fecha incompleta de auditoría quedaron resueltos para altas nuevas según código y evidencias actuales; no se reparan filas históricas. El productor de marcador1 está corregido para modalidad2. Su consumidor manual sigue pendiente y se conserva como bloqueo separado. La selección de primera ruta activa y las representaciones0/NULL siguen como límites explícitos. El hallazgo de propagación del expediente durante carga documental del documento27 permanece separado.

Los cambios ampliados de Services/Repository están en ramas485 con bases2577b980/4976ad4b, sin commits nuevos que los contengan. DocuArchi.Api conserva cambios existentes de logger, archivo.user y configuración local; no se incorporan por esta revisión. No se ejecutó git add/commit/push, publicación, merge ni escritura Jira.

Evidencias: [dictamen integral](Evidencias/revision-integral-posterior-ronda-e2e.json), [matriz completa](Evidencias/revision-integral-matriz-tipo-tramite1.json), [pruebas focales](Evidencias/revision-integral-pruebas-focales.json), [legibilidad](Evidencias/revision-integral-legibilidad-verificada.json), [lectura Jira](Evidencias/revision-integral-jira-scrum487.json) y [estado global anterior preservado](Evidencias/revision-integral-estado-global-anterior.json). La validación documental seguirá siendo exclusivamente local; su PASS estructural no modifica este dictamen de publicación.
