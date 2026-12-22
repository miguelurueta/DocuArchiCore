# Admisión y reconciliación del índice de solicitud

Estado vigente: implementación aplicada, compilada y probada localmente. La E2E existente acredita recuperación automática por el worker OCR sobre dos documentos reales. Continúan pendientes Office/multiarchivo, E2E de invalidaciones de negocio, CI remota y revisión final de commits. Sustituye la elección pendiente entre comando/eventos del documento 20: el alcance exige seguimiento durable, sin imponer un host exclusivo.

## Decisión y límites

Reutilizar `OcrWorkerHostedService` y `OfficeWorkerHostedService`. El servicio de indexación admite un seguimiento del contexto autorizado en la misma transacción que confirma asociaciones, referencias, auditoría y checkpoint. La reconciliación consume ese seguimiento desde los ciclos de los workers existentes. La admisión inicial continúa siendo el contrato interno `IndexarContextoSolicitudAsync`, destinado a consumidores de fondo; no se conecta a la lectura HTTP ni inicia un barrido histórico implícito. La integración transversal de productores/lectores conserva su alcance en SCRUM454.

Se reutiliza `ra_contex_solic_document_event`, con `event_type=solicitud-reconcile`, payload tipado, fecha de próxima ejecución y campos de lease existentes. No se crea otra tabla ni cola OCR. El índice referencia resultados comunes y solo pide preparación al mecanismo existente si corresponde. El usuario aplica cualquier SQL necesario; este incremento no ejecuta DDL.

El seguimiento conserva identificadores mínimos de actor/empresa/módulo y referencias del origen acreditado. No guarda JWT, claims, permisos, credenciales, texto, bytes ni rutas. El worker consulta nuevamente configuración del módulo y cuentas relacionadas, y el indexador vuelve a autorizar contexto, listado e inventario. Los cuatro campos descartados de `ra_respuesta_radicado` siguen excluidos.

Cada ciclo reserva hasta cinco contextos por alias. Un lease dura 120 segundos y se compara con el reloj MySQL; finalización y próximo ciclo se confirman junto al índice. Tras éxito se programa otra observación a 60 segundos, incluso con el OCR listo. La revocación acreditada o cinco fallos invalidan referencias activas, marcan contexto stale/cobertura incompleta y detienen el seguimiento, conservando auditoría. El motivo distingue access_revoked de reconciliation_failed. Una nueva proyección autorizada puede reactivar ese seguimiento. La cancelación no cuenta como fallo: la reserva queda recuperable al vencer.

El fencing se comprueba al final de GuardarLoteAsync, después de preparar asociaciones/auditoría/checkpoint y antes de confirmar. Propietario, ciclo o vencimiento incompatibles provocan rollback de toda esa transacción. La admisión de preparación física común conserva su propia transacción idempotente; no se promete atomicidad entre ambos commits.

## Seguridad del actor de fondo

ActorIndexacionSolicitudRepository consulta módulo documental activo/empresa/alias configurado y relaciones bidireccionales Gestión↔DocuArchi; cuando hay Workflow, también módulo y cuenta relacionados. Comprueba estados activos, vigencia de acceso de Gestión y permiso actual de Gestión de respuesta. El resolutor de dominio vuelve a validar contexto, ruta, tarea, asignación, listado y ACL documental. La fecha de login directo del módulo Workflow no se traslada a esta operación delegada desde Gestión. Esto conserva la semántica del acceso existente; no modifica fechas, cuentas, asignaciones ni permisos.

El seguimiento es por identidad de contexto autorizada, que incluye actor documental. Conserva IDs mínimos y referencias de entrada; no es una autorización retenida. ReconciliacionIndexacionSolicitudService rechaza ejecutarse dentro de un HttpContext previo y limpia el contexto asíncrono temporal en finally. Los códigos internos no crean respuestas HTTP nuevas.

## Traspaso obligatorio a repos hermanos

Aplicar explícitamente `AGENTS.md` del coordinador y estas normas; no se heredan automáticamente:

- [LEG-01..08](../../../../../Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md): métodos nuevos/modificados, interfaces y constructores con nombres descriptivos en español, XML útil y revisión semántica por miembro/hash. Conservar nombres impuestos por framework únicamente con excepción justificada. No renombrar código histórico ajeno.
- [DOC-01..08/radiografia-v1](../../../../../Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md): actualizar inventario, funciones, diagramas y recorrido contra implementación final; validación solo local, sin tareas nuevas en CI.
- [ERR-01..08](../../../../../Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md): conservar causa, cancelación, sanitización y correlación. No cambia el contrato HTTP en este incremento; reejecutar compatibilidad/Production al tocar servicios compartidos. Registrar alcance y evidencia vigente por requisito en `architecture-review.json.apiErrorReview`.

Models recibe tipos internos y extensión compatible de proyección; Repository mantiene transacción/leases/lecturas parametrizadas con DapperCrudEngine y QueryOptions; Services orquesta revalidación y reconciliación; Api incorpora DI modular y llamadas desde los hosts existentes. Core mantiene pruebas, runners reutilizados y documentación propia. Exigir CI remota por cada repo con código, commits revisados y reconstrucción inmutable antes de merge/cierre.

## Resultados ejecutados

Compilación de Api y sus referencias: cero errores y 309 advertencias existentes. Baterías: 53 focales aprobadas; regresión 249 aprobadas y dos guards live omitidos; siete unitarias adicionales de hosts/Office; una aceptación MySQL real aprobada. Las baterías se solapan y no deben sumarse como casos distintos. TRX, fuentes y hashes: [Evidencias/Reconciliacion-Indexador](Evidencias/Reconciliacion-Indexador/resultados.json). LEG verificó 78 miembros afectados sin hallazgos estructurales; inventario documental: 493 símbolos, 26 fuentes, cuatro repositorios y 71 vistas exportadas. Esto no certifica por sí solo fidelidad funcional integral.

E2E reutilizada:

```powershell
node Tools/e2e-agent/run-scrum509-existing-data.cjs --live --authorized-shared-test --scrum433 --multipagina
```

Ejecución vigente: [scrum433-e2ed-7c9aa4955fe244d8be7f3d1511a0c76a](Evidencias/E2E-Completo-Datos-Existentes/scrum433-e2ed-7c9aa4955fe244d8be7f3d1511a0c76a/resultado.json): cinco casos, 16 intercambios HTTP y tres frames nativos. Login normal; actor lector 136, radicado 2300466700003, Workflow ruta 9/tarea 832, IdRespuestaRadicado ausente. El actor de administración de política es 141; ambos papeles constan por intercambio.

1. El driver interno admite el contexto 30 y reserva el evento 254 durante 120 segundos; termina sin completar la reserva.
2. El host existente procesa OCR y recupera el lease vencido. Antes de otra llamada manual, el contexto 30 queda ready, versión2, dos documentos listos y cero pendientes/fallidos. El evento 254 queda pending para el próximo ciclo, sin propietario/lease y con processed_at confirmado.
3. El lector común consulta ambos documentos y compara versiones, fragmentos y páginas con el índice. El documento 9701 devuelve un fragmento/página1 y 404 caracteres;9702 devuelve cuatro fragmentos/páginas1–4 y 10.502 caracteres. Total: cinco fragmentos y 10.906 caracteres UTF-16 recibidos. No equivale a garantizar reconocimiento de cada palabra ni documentos fuera del límite del productor.
4. Los frames posteriores verifican idempotencia y reutilización con política desactivada sin otra extracción. La consulta HTTP de solicitud sigue siendo metadata partial; la lectura preparada de434/435 no se simula.
5. La verificación SQL independiente acredita contexto 30, asociación52, OCR141 y páginas1–4. Limpieza aprobada: política restaurada/revisión4, host propio detenido, originales y filas preexistentes preservados; evidencia derivada y auditoría retenidas.

Entradas/salidas reales sanitizadas, tablas antes/después, manifiesto y fuentes están en esa carpeta. Resultados directos: [reconciliación automática](Evidencias/E2E-Completo-Datos-Existentes/scrum433-e2ed-7c9aa4955fe244d8be7f3d1511a0c76a/reconciliacion-automatica.json), [OCR de todos los documentos](Evidencias/E2E-Completo-Datos-Existentes/scrum433-e2ed-7c9aa4955fe244d8be7f3d1511a0c76a/ocr-todos-los-documentos.json) y [SQL final](Evidencias/E2E-Completo-Datos-Existentes/scrum433-e2ed-7c9aa4955fe244d8be7f3d1511a0c76a/verificacion-sql-final.json). El texto privado no se publica en los artefactos.

La [aceptación MySQL](Evidencias/Reconciliacion-Indexador/MySQL/resultado.json) utiliza tablas reales y proyecciones derivadas controladas: reserva concurrente de propietario único, rechazo de propietario/ciclo obsoletos, rollback, avance atómico, recuperación, cinco reintentos e invalidación stale. No cambia permisos ni originales y declara realPermissionRevocationE2E=false; no es una revocación real de negocio.

Dos intentos anteriores fallaron con limpieza aprobada y conservan su recibo:7a8588e5798945cf86e1b95298119413 por fragmento RawConditions sin AND, corregido en el consumidor sin modificar Dapper;2e0554d965ab45498a089c209b5e34c1 por aplicar indebidamente la vigencia de login directo Workflow al actor de Gestión, corregido sin alterar la base. No se reinterpretan como PASS.

## Pendientes para cierre

Office y un documento multiarchivo real; reemplazo/borrado/desvinculación/revocación a través de productores y autorizadores reales; revisión semántica/documental final; commits/PR y CI de cada repositorio con código y reconstrucción inmutable. No se crean tablas ni hay SQL pendiente de aplicar para este incremento. No se publica, mergea ni cierra SCRUM-433 con estos pendientes.

## Preflight Office sobre datos existentes

Se consultaron los trabajos stored-document Office existentes y sus contextos, sin ejecutar otro extractor ni modificar negocio. Los resultados históricos docproc79/Office50 del documento 9987 están ready, pero no existen intenciones comunes para9987 ni7571. Esto no demuestra que el núcleo no pueda prepararlos; demuestra que no hay resultado común vigente reutilizable ya acreditado.

Documento9987: radicado2200466700018, tarea 748. La fila del Workflow139 relacionado con el lector136 tiene selección/fin registrados; la fila sin selección/fin corresponde al Workflow135. No se encontró fila de Radicación para ese radicado. Documento7571: radicado150048067002827, tarea 181; las filas observadas tienen selección registrada y no acreditan tarea vigente para ese lector. Son preflight SQL y contraste de filtros canónicos, no respuestas HTTP403 ejecutadas ni una prueba de inexistencia global de otros casos.

Se mantienen intactas cuentas, fechas y asignaciones. La búsqueda ampliada localizó y confirmó por HTTP el documento8019 accesible al lector136; ver22-Seleccion-Office-Real.md. No fue necesario cambiar asignaciones ni permisos. Consultas y resultados: [Office-Preflight](Evidencias/Reconciliacion-Indexador/Office-Preflight/office-otros.json). La E2E OCR ya aprobada no acredita este requisito.

Actualización: [E2E Office ejecutada y bloqueada por perfil común](24-Resultado-E2E-Office-Bloqueado.md). El indexador admitió8019, pero backfill20 quedó pausado con STORAGE_PROCESSING_PROFILE_INVALID; no hubo extracción. Originales intactos y limpieza aprobada.
