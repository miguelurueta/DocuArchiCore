# SCRUM-485 — Propietario inicial Workflow de Radicación

Alcance vigente por instrucci?n del usuario ?react no?: continuar ?nicamente el cierre backend. React queda como seguimiento externo no resuelto y no bloquea ese cierre; no se declara aceptaci?n frontend. [Decisi?n de alcance](Evidencias/alcance-cierre-backend-sin-react.json). Persisten20.5/10.5/10.6 por integraci?n en ramas/PR can?nicas y revisi?n final del backend;156/159. Las observaciones anteriores conservan su contexto hist?rico.

Preparaci?n de integraci?n: [ocho commits en cinco bundles Git](51-Traspaso-Versionado-De-Commits.md), importados y contrastados en repositorios locales nuevos; manifiesto y documentaci?n separados. Esta comprobaci?n valida transporte, no ejecuci?n ni aceptaci?n funcional. El consumidor React sigue sin correcci?n observada;20.5/10.5/10.6 pendientes y156/159.

Seguimiento vigente: [captura302 y bloqueo del consumidor](50-Captura-302-Y-Bloqueo-Consumidor-React.md). GET200 confirmado por el usuario; incompatibilidad PascalCase/camelCase reproducida con el parser actual, sin editar React.13pruebas directas del GET aprobadas y separadas de las873previas. Aceptación integrada20.5 pendiente; progreso156/159 y publicación detenida. La implementación externa de modalidad30.8–30.11 conserva su cierre.

Estado vigente 2026-11-06: [integración compatible y paquete QA49](49-Integracion-Compatible-Y-Paquete-QA.md). Candidato conjunto SCRUM-485 + SCRUM-487 fijado en commits locales, Release y empaquetado aprobados; 873 pruebas aprobadas, cero fallos y una omitida, LEG133. La procedencia local del consumidor está resuelta. Falta adoptar las versiones en ramas/PR reales y cerrar aceptación funcional. Progreso 156/159; pendientes 20.5, 10.5 y 10.6. React permanece completado externamente según confirmación del usuario. Las notas siguientes son antecedentes de sus respectivos alcances.

Antecedente 2026-11-06: [revisión incremental y preparación de publicación48](48-Revision-Incremental-Y-Preparacion-Publicacion.md). La ejecución técnica30.13 y revisión incremental backend30.16 están completas; React30.8–30.11 fue realizado externamente según confirmación del usuario. Progreso156/159: quedan integración/aceptación final20.5, publicación10.5 y entrega10.6.

El alcance aislado compiló en Release con restore locked y obtuvo312pruebas aprobadas/una omitida, LEG93 y validación DOC del inventario517/cuatro diagramas/once casos. Hay tres checkpoints locales revisados y parches conservados. Falta vincular la procedencia del consumidor compatible SCRUM-487 e incorporar las versiones/artefactos a las ramas/PR reales antes de levantar la detención de publicación. Las notas siguientes conservan sus fechas, fuentes y límites históricos.

Integración local realizada2026-11-05: [SCRUM-487 — envío de0128 con la API principal corregida](../../../../Workflow/Terminar/Core/SCRUM-487-envio-inicial-radicacion-manual/11-Integracion-Principal-Y-Flujo-0128.md). POST200,DA300→2,estadoWorkflow2796cerrado/nuevo2797enSUPERVISOR,usuario179/auxiliardos.contratacion. Se conservaron485y27archivos ajenos;792pruebas únicas aprobadas. Los diagnósticos anteriores de503y«traspaso pendiente» son históricos y no describen este resultado posterior. No se modifica el parser React ni se publica/mergea.

Viabilidad local del traspaso: [40 — Integración SCRUM-487/.NET10](40-Viabilidad-Traspaso-SCRUM487-NET10.md). Runtime y dependencias declaradas compatibles;14archivos productivos de cuatro repositorios pasan apply --check sobre la principal, sin aplicar cambios. Falta integrar fuentes y recompilar un conjunto coherente; no hay impedimento de .NET10 ni requisito de publicar para probar localmente. El estado de las pruebas históricas no se amplía por esta revisión.

Rectificación de la última prueba: [39 — SCRUM-487 está implementado/probado parcialmente en otro worktree](39-Rectificacion-Version-Probada-SCRUM487.md). E2E histórica0126/tarea1112 Ruta Normal pasó200; el POST0128 usó DLL distintas de la carpeta principal485. No demuestra fallo de487. Se conservaron evidencias y se añadió comparación SHA256; flujo0128 con runtime487 y aceptación integral siguen pendientes.

Terminación autorizada de0128: [38 — POST real rechazado en preparación](38-E2E-Terminacion-Front-0128-Rechazo-Preparacion.md). Un POST de tarea1114/conector258 respondió503/WORKFLOW_TERMINATION_PREPARATION_UNAVAILABLE; ocho colecciones objetivo sin cambios, sin estado sucesor/idempotencia/auditoría nuevos. El marcador1 sigue siendo incompatible con las guardas manuales vigentes, pero el diagnóstico HTTP genérico no identifica la guarda exacta recorrida. No se forzó el envío ni se implementó SCRUM-487.

Segunda consulta real del radicado0128: [37 — E2E transiciones de tarea1114](37-E2E-Transiciones-Front-0128-Tarea-1114.md). GET200, conector258/Flujo hacia actividadSUPERVISOR130/nodo179;16comprobaciones aprobadas y parser React compatible. Radicado/tarea/configuración comprobados sin cambios, sin envío ni navegador. La incompatibilidad del parser de la primera API permanece separada.

Consulta real posterior sobre el radicado del frontend0128: [36 — E2E política de terminación](36-E2E-Politica-Terminacion-Front-0128.md). GET del estado300 respondió200/WorkflowConnectorSelection para tarea1114, con diez comprobaciones backend aprobadas y seis tablas objetivo sin cambios; el parser React rechazó la respuesta real por casing. No certifica navegador, ejecución de terminación ni otros trámites y no implementa RQ-28.

Ampliación planificada el 2026-11-05: [35 — Política Nuevo/Anexo/Relacionado](35-Politica-Nuevo-Anexo-Relacionado.md), D-28/RQ-28 y tareas30.1..30.16 pendientes. Ambos vínculos se conservan como Relacionado3. [Prompt React](PromptFront/01-separar-clasificacion-y-modalidad-radicacion.md) preparado para separar Interna/Externa y retirar casillas. No acredita implementación ni nuevas E2E ni sincronización Jira.

Evidencia adicional posterior: [E2E real negativa y positiva del trámite295](27-E2E-Real-Expediente-Obligatorio-295.md), nueva alta 2600456700114 asignada0 con expediente647;22 comprobaciones aprobadas y0113 conservado pendiente. La ejecución negativa anterior se mantiene como antecedente de su propio alcance.


Actualización vigente de expediente relacionado: el alta exige selección si obliga_exp_radicado=1, valida cualquier ID informado y persiste el código resuelto desde DA. Conserva ausencia opcional, cero dinámico, modos de envío y contrato HTTP. Resultado final: 304 focales y 24 SQL local aprobadas; API completa con login real valida cinco rechazos sin altas ni cambios del0113. LEG68 y DOC447 símbolos/cuatro diagramas/ocho casos. [Detalle, evidencia y límites](26-Expediente-Relacionado-Obligatorio-Y-Validado.md).

Las ejecuciones anteriores se conservan como antecedentes de sus respectivas fuentes y alcances.


Preparación vigente para revisión conjunta: la prueba debe conservar asignado en estado 0 para agregar documentos; pendiente solo cuando se solicite explícitamente. El cierre de 0112 documentado abajo es una ejecución histórica; no deja un fixture disponible para esta revisión. [Corrección del arnés y fixture asignado](25-Punto-Revision-Documental-Sin-Cierre-Automatico.md).


Actualización vigente de soporte documental, 2026-11-03: modalidad backend 3 omite solicitud y auditoría de respuesta, confirma plantilla 7 atómicamente y emite advertencia no bloqueante si requiere_respuesta=1. Código probado con 234 focales y 22 MySQL local; cinco omisiones de entorno explícitas. E2E 2600456700112 comparada con 0110: alta, pendiente, toma, política, cierre y replay, estado final 2 sin tarea ni respuesta. La política se habilitó solo en el proceso temporal de prueba. Inventario: 380 símbolos/17 archivos, cuatro diagramas/siete casos; LEG: 63 miembros. [Detalle, comandos, evidencias y límites](24-Implementacion-Soporte-Sin-Solicitud-Respuesta.md).

Los resultados anteriores que siguen son antecedentes de sus respectivas ejecuciones; no sustituyen esta validación vigente.


Analisis de regresion de politica modalidad 3: simulacion aislada aprobada, 214 comprobaciones/144 combinaciones/nueve escenarios MySQL; la aplicacion no fue modificada. Baseline actual: 58 PASS y un fallo de host por Azure.Communication.Email ausente. No se certifica cero regresion ni el parche futuro. [Alcance, riesgos y condiciones](23-Revision-Regresion-Politica-Soporte-Sin-Respuesta.md).


E2E adicional modalidad 3, 2026-11-03: legacy 2600456700110 frente a moderno 2600456700111, sin tarea Workflow y con respuesta/auditoria. Resultado: 28 comprobaciones aprobadas, una fallida por Flag_Flow 7 frente a 2. Referencia 0110 paso de activo a pendiente mediante la API como preparacion explicita; nuevo 0111 queda activo. No se declara paridad completa ni se reparan los datos. [Hallazgo, preparacion y limites](22-E2E-Soporte-Documental-Legacy-0110.md).


E2E adicional de ruta, 2026-11-03: legacy 2600466700108 frente a moderno 2600466700109, tarea 1100. Registro y conectores HTTP 200; 23 comprobaciones aprobadas. Se conserva una diferencia literal de flujo 0 frente a NULL en RAD_GESTION, revisada sin fallo funcional demostrado. [Resultado y limites](21-E2E-Ruta-Sin-Flujo-Legacy-0108.md).


Actualización vigente 2026-11-03: nodo inicial corregido en alta y pendientes; respuesta opcional validada desde backend; marcador 1 limitado a gestión de Radicación, modalidad 2. Resultado: 212 focales, 18 MySQL local y 21 comprobaciones E2E reales aprobadas; radicado nuevo 2600466700107, tarea 1098. Inventario: 371 símbolos; LEG: 60 miembros. [Detalle, evidencia y límites](20-Correcciones-Nodo-Respuesta-Y-Marcador.md). SCRUM-487 y la matriz restante conservan la aceptación integral pendiente. Las ejecuciones anteriores que siguen abajo son antecedentes, no la verificación de esta retoma.


Actualización 2026-11-02: las ocho correcciones se implementaron en 14 archivos de Services/Repository y se reconstruyeron sus consumidores con cero errores. Las fuentes finales pasan 153 pruebas focales y 11 casos MySQL local, sin omisiones. El inventario ampliado contiene 370 símbolos de 16 archivos, cuatro diagramas y seis casos de uso. La revisión LEG cubre 57 miembros nuevos/modificados. La E2E real creó 2600456700101/0102 y aprobó 37 comprobaciones, con siete diferencias residuales frente a 0100; véase [comparación ejecutada](13-E2E-Real-Comparacion-Legacy.md). La matriz restante de trámites y la revisión integral siguen pendientes; publicación y merge permanecen detenidos. Véanse [ampliación](10-Ampliacion-Correcciones-Alta-Radicacion.md), [auditoría](11-Auditoria-Regresion-Ampliacion.md) y [pruebas finales](Evidencias/verificacion-fuentes-finales-2026-11-02.json).

El antes/después y los resultados originales siguientes corresponden a la corrección inicial de propietario. No sustituyen la aceptación de toda la ampliación.

La preparación de una tarea nueva tomaba `Relacion_Workflow` del destinatario. Ahora utiliza la estructura del actor Gestión ya consultada, exige una identidad Workflow única por `Relacion_Gestion`, contrasta ambas relaciones y comprueba cuenta, grupo, actividad y ruta antes de persistir. El destinatario conserva su responsabilidad de respuesta y el radicador conserva su relación con el actor.

| Responsabilidad | Antes | Después |
|---|---|---|
| Propietario y actividad inicial Workflow | Destinatario y su grupo | Actor autenticado y su grupo validado |
| Destinatario de gestión/respuesta | Destinatario del request canónico | Se conserva |
| Radicador | Relación del actor Gestión | Se conserva |
| Usuario específico del flujo | Configuración de inicio | Se conserva si es cero o compatible; otro propietario se rechaza |

La corrección afecta nuevas altas del endpoint existente. Mantiene módulo 3, tareas reutilizadas, INSERT parametrizado, selección, marcadores y transacciones actuales. No repara tareas históricas ni implementa envío o terminación.

## Antecedentes

Especificación de origen: [BE-12](../../../../Architecture/Radicacion/Core/PROMPT-12-BE-CORRECCION-PROPIETARIO-INICIAL-TAREA-WORKFLOW.md). Contexto histórico: [SCRUM-92](../../SCRUM-92-Integracion-Backend.md), [SCRUM-93](../../SCRUM-93-Integracion-Backend.md), [SCRUM-95](../../SCRUM-95-Integracion-Backend.md), [SCRUM-98](../../SCRUM-98-Integracion-Backend.md) y [SCRUM-329](../../../../Architecture/Radicacion/Core/BE-06-fuente-tipo-modulo-envio-radicacion/01-Resumen.md). Contratos posteriores: [SCRUM-417](../../../Terminar/Core/SCRUM-417-gateway-politica-workflow/01-Resumen.md), [SCRUM-418](../../../../Workflow/Terminar/Core/SCRUM-418-terminar-tarea-completar-gestion/01-Resumen.md) y [SCRUM-421](../../../../Workflow/Terminar/Core/SCRUM-421-unificar-resolucion-ruta-flujo/). No se cambian sus controles de propietario.

## Alcance de la validación local

`documentation-local.json` enumera tres archivos productivos modificados: servicio de alta, catálogo/factory focal y repositorio de grupo. Se inventarían todos sus símbolos, incluidos miembros históricos intactos. La API, DTOs, modelos, autenticación, resolvedor canónico y frontend son contexto referenciado y se contrastan además mediante código y pruebas; no se declara inventario estructural de esos repos completos. Los diagramas representan la preparación afectada y sus llamadas dentro del alcance, sin clasificar clases fuera del alcance como actores ficticios.

La prueba documental acredita correspondencia estructural dentro del alcance; no demuestra cobertura completa del negocio ni sustituye E2E. El estado de ejecución figura en [07-Pruebas.md](07-Pruebas.md).


Actualización de auditoría posterior: se confirmaron dos problemas de compatibilidad con consumidores legacy, marcador inicial en Workflow ENLASE y fecha de auditoría incompleta. Los 37 PASS originales no los cubrían; no declarar que todos los registros quedaron correctos. Véase [14-Auditoria-Tablas-Legacy-Vs-Moderno.md](14-Auditoria-Tablas-Legacy-Vs-Moderno.md) y su reporte por columna. La revisión integral y la publicación permanecen detenidas.


Corrección posterior aplicada: [fecha completa de auditoría](15-Correccion-Fecha-Auditoria-Legacy.md), con 59 pruebas focales aprobadas y 20 comprobaciones reales sobre 0103/tarea 1094. La [dependencia del marcador con terminación](16-Dependencia-Marcador-Con-Terminacion.md) queda explícita; no se ha aplicado el marcador 1 ni resuelto ese hallazgo. Los resultados históricos anteriores no se reescriben.


Nuevo caso de matriz ejecutado: [flujo 22/trámite 298](17-E2E-Flujo-22-Factura-Contratacion-Servicio.md), HTTP 400 con alta parcial 0105/tarea 1096; inspección posterior 16 PASS/5 FAIL y preview 409. Se mantienen abiertos los dos defectos nuevos del alta y el marcador previo. No se modificó lógica de aplicación para este caso.


Actualización RQ-26 implementada: [29 — traspaso automático modalidad1](29-Implementacion-Traspaso-Automatico-Workflow.md). Incluye contrato de fallo parcial con identidad DA, recuperación idempotente, E2E real2600456700115/tarea1102, regresión y limitaciones. Las conclusiones de la revisión previa se conservan como antecedente.
