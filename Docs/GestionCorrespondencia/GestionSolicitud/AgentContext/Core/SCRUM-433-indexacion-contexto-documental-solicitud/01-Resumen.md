# SCRUM-433 — Indexación y seguimiento del contexto documental

El indexador lista documentos autorizados, consulta su disponibilidad común y persiste asociaciones, versiones, referencias, cobertura, eventos y checkpoints. La admisión inicial es interna mediante IndexarContextoSolicitudAsync, fuera de la consulta HTTP. Los workers OCR/Office existentes recuperan el seguimiento durable y revalidan actor, permisos, vínculo, inventario y versión antes de confirmar.

La preparación reutiliza el núcleo común cuando falta resultado y la política lo permite. El índice conserva referencias al texto compartido; no crea una copia autoritativa ni ejecuta otro extractor. Se conserva el contrato HTTP de SCRUM-431 e IdRespuestaRadicado opcional. De ra_respuesta_radicado se usan exclusivamente ID_RESPUESTA_RADICADO, RADICADO, ID_REMIT_DEST_INT e ID_AREA. No se añade API, tabla o cola OCR.

La corrección de procedencia conserva la página acreditada desde el productor OCR hasta chunks, lector común e índice; mantiene null cuando se desconoce. Los perfiles de procesamiento distinguen Office y OCR sin modificar los bytes ni la identidad histórica de los perfiles OCR. Rutas y funciones: [resumen](04-Funciones-Resumen.md), [detalle](04-Funciones.md), [recorrido textual](Diagramas/Flujo-Tecnico-Operacion.txt).

## Aceptación real acreditada

- [OCR multipágina hasta el índice](21-Admision-Y-Reconciliacion.md): contexto 30/evento 254, documentos 9701/9702, cinco fragmentos y 10.906 caracteres; reconciliación automática, SQL independiente, replay y originales intactos.
- [Office y regresión OCR](26-Resultado-Perfiles-Office-Y-Regresion.md), [multiarchivo real](27-Validacion-Multiarchivo-Real.md): contexto 42 partial, dos documentos, cuatro referencias y 1.051 caracteres. Se conserva cobertura parcial cuando la extracción común no es completa.
- [Duplicados, eventos tardíos y CAS](30-Aceptacion-Eventos-Duplicados-Y-Tardios.md), [reemplazo y borrado efectivos](33-Plan-Invalidacion-Real-CORRESPO-10077.md), [desvinculación y revocación](35-Aceptacion-Desvinculacion-Y-Revocacion-DotNet.md). El caso 35 confirmó HTTP 403 al revocar, retirada de referencias y recuperación de las cuatro originales al restituir; precondiciones SQL revertidas y seis archivos intactos.

Las entradas/salidas HTTP, parámetros SQL y tablas antes/durante/después están enlazadas en cada resultado. La regresión amplia de 611 pruebas y la focal posterior de 132 se solapan y no se suman. No se presenta una prueba con dobles como E2E ni el estado partial como extracción completa. [Pruebas](07-Pruebas.md).

## Integración y controles pendientes

Models, Repository, Services y Api contienen 39 fuentes productivas; Core contiene pruebas, runners y documentación. DTOs y Abstractions mantienen su código. Models #158, Repository #242 y Services #352 están integrados con CI aprobada para sus commits; Api #279 también está integrada con CI aprobada. Los pasos de pruebas de solución de esas CI aprobadas se omitieron por configuración; las pruebas funcionales/E2E están acreditadas por separado.

DOC local pasó con 851 símbolos, 121 diagramas y 243 artefactos visuales vigentes; LEG Verify aprobó 117 miembros y las 56 referencias ERR verificadas conservan su integridad. La revisión arquitectónica global sigue bloqueada hasta completar manifiesto y reconstrucción final inmutable de Core. Estado: 64/66 tareas. [Integración y evidencia por repositorio](36-Integracion-Y-CI.md).

Antecedentes: [SCRUM-431](../SCRUM-431-base-contratos-contexto-documental/README.md) y [SCRUM-432](../SCRUM-432-persistencia-contexto-documental-solicitud/README.md). Las evidencias anteriores conservan el alcance y los límites de su ejecución; los resultados posteriores no reescriben sus snapshots.

CI de Core: primer intento bloqueado por tamaño de outputs antes de reconstruir; tarea 9.15 y corrección local documentadas en [transporte del plan](37-Correccion-Transporte-Plan-CI.md). Estado actual: 64/66 tareas; unidad de código aprobada; validación del snapshot de cierre pendiente.

[Entrega y validación final](38-Entrega-Y-Validacion-Final.md): unidad de código Core y cuatro satélites aprobados; snapshot de cierre en preparación.
