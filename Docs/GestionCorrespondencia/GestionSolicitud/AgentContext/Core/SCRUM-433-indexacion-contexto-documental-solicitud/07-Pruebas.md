# Pruebas vigentes — SCRUM-433

## Estado de aceptación e integración

E2E reales aprobadas: OCR multipágina (21), Office (26), multiarchivo (27), duplicados/tardíos y CAS (30), reemplazo/borrado (33), desvinculación/revocación con restitución (35). Última batería focal: 132 aprobadas/0 fallos; tres guardas del runner aprobadas. Las baterías anteriores se solapan y no se suman.

DOC local aprobado (851 símbolos/121 diagramas/243 artefactos visuales), LEG Verify 117 miembros y 56 referencias ERR vigentes. Models #158, Repository #242 y Services #352 integrados con CI aprobada de reconstrucción/restauración/compilación; pruebas de solución omitidas por configuración. Api #279 tiene CI en ejecución; reconstrucción final inmutable de Core y aprobación global pendientes. [Entradas, salidas, SQL, tablas y restitución del caso 35](35-Aceptacion-Desvinculacion-Y-Revocacion-DotNet.md); [evidencia CI](36-Integracion-Y-CI.md).

## Resultados históricos de la base de reconciliación (documento 21)

La tabla siguiente conserva los resultados y límites de aquel snapshot. Las validaciones posteriores indicadas arriba la complementan; no representa el estado actual de CI o de revisión documental.

| Validación | Resultado | Evidencia |
|---|---|---|
| Build Api y referencias |0 errores,309 advertencias existentes|[Salida](Evidencias/Reconciliacion-Indexador/compilacion.log.txt)|
| Focal indexación/reconciliación |53 aprobadas|[TRX](Evidencias/Reconciliacion-Indexador/focal.trx)|
| Regresión contexto/persistencia/OCR/contrato HTTP Production |249 aprobadas,0fallos,2 guards live omitidos|[TRX](Evidencias/Reconciliacion-Indexador/regresion.trx)|
| Hosts y Office unitarios |7 aprobadas, sin atribuir E2E Office|[TRX](Evidencias/Reconciliacion-Indexador/hosts-office-unitarios.trx)|
| MySQL existente: leases/fencing/rollback/reintentos/stale |1 aprobada, proyecciones controladas, sin permisos de negocio modificados|[Resultado](Evidencias/Reconciliacion-Indexador/MySQL/resultado.json)|
| E2E datos existentes con reconciliación automática OCR |5 casos,16 HTTP,3 frames aprobados|[Resultado](Evidencias/E2E-Completo-Datos-Existentes/scrum433-e2ed-7c9aa4955fe244d8be7f3d1511a0c76a/resultado.json)|
| LEG semántica/estructura |78 miembros revisados por hash, verificador sin hallazgos|[Revisión](Evidencias/Reconciliacion-Indexador/revision-legibilidad.json)|
| Mermaid/renderer/visor |71 vistas renderizadas, selección/zoom/ajuste aprobados|[Renderer](Evidencias/Diagramas/renderizado.json)|
| DOC local integral |bloqueado por pendientes explícitos, sin PASS completo|[Revisión](Evidencias/Revision-Calidad-Documental.md)|
| CI remota/reconstrucción inmutable |pendiente en todos los repos con código|orchestration-state.json|

Los dos guards live omitidos en la regresión corresponden al frame E2E y a la aceptación MySQL. Se ejecutaron por separado en el recorrido real y en su batería dedicada. No se omiten errores silenciosamente.

Comandos registrados de build/regresión y hashes de fuentes/runtime: [comandos](Evidencias/Reconciliacion-Indexador/comandos.json), [manifiesto](Evidencias/Reconciliacion-Indexador/fuentes-y-runtime.json). Runner reutilizado:

```powershell
node Tools/e2e-agent/run-scrum509-existing-data.cjs --live --authorized-shared-test --scrum433 --multipagina
```

Escenario: login normal→contexto autorizado→admisión interna→reserva abandonada→worker OCR existente→recuperación automática→dos documentos ready antes de otra llamada manual→lectura común de todos sus fragmentos→replay/reutilización con política desactivada→restauración. Contexto30, evento 254, OCR141;404+10.502 caracteres recibidos y cinco referencias iguales al índice. [Detalle, entradas/salidas y tablas](21-Admision-Y-Reconciliacion.md).

No ejecutado/acreditado: Office/multiarchivo real de esta entrega; reemplazo/borrado/desvinculación/revocación mediante sistemas de negocio reales; lectura preparada de434/435;CI remota y reconstrucción. Las pruebas con dobles/proyecciones controladas no se denominan E2E de revocación real. No se cambian permisos ni originales para fabricar un positivo.

Evidencia histórica preservada: [inventario reutilizable](11-Inventario-E2E-Reutilizacion.md), [primer E2E completo](13-Resultado-E2E-Completo-Datos-Existentes.md), [página OCR](15-Resultado-Correccion-Pagina-OCR.md), [campos válidos de respuesta](18-Campos-Validos-Respuesta.md), [multipágina hasta índice](19-Resultado-E2E-Multipagina-Hasta-Indice.md) y [observabilidad](20-Observabilidad-Indexador.md). Sus resultados corresponden a snapshots anteriores y no sustituyen la ejecución vigente.

Actualización: [E2E Office ejecutada y bloqueada por perfil común](24-Resultado-E2E-Office-Bloqueado.md). El indexador admitió8019, pero backfill20 quedó pausado con STORAGE_PROCESSING_PROFILE_INVALID; no hubo extracción. Originales intactos y limpieza aprobada.

## Incremento autorizado de perfiles

[Resultados y comandos vigentes](Evidencias/Perfiles-Office/resultados.json), [TRX604](Evidencias/Perfiles-Office/regresion.trx), [revisión LEG112](Evidencias/Perfiles-Office/revision-legibilidad.json). Las59guardas omitidas no se cuentan como aceptación ejecutada. E2E Office:5casos/10HTTP; OCR multipágina:5casos/16HTTP. Ambas con SQL independiente, inputs/outputs reales, restore de política y originales intactos. No sumar las focales a604 porque se solapan. Evidencia y límites en26.

CI de Core: primer intento bloqueado por tamaño de outputs antes de reconstruir; tarea 9.15 y corrección local documentadas en [transporte del plan](37-Correccion-Transporte-Plan-CI.md). Estado actual: 64/66 tareas; unidad de código aprobada; validación del snapshot de cierre pendiente.

[Entrega y validación final](38-Entrega-Y-Validacion-Final.md): unidad de código Core y cuatro satélites aprobados; snapshot de cierre en preparación.
