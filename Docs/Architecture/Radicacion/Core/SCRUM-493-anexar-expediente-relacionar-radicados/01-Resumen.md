# SCRUM-493 — Anexar expediente y relacionar radicados

Estado: diseño y plan refinados; implementación y aceptación pendientes. Este documento no certifica transacciones ni E2E.

El cambio corregirá los dos POST existentes de Consulta Previa para adoptar la resolución compartida de [SCRUM-491](../SCRUM-491-resolucion-documental-compartida/01-Resumen.md), complementando las lecturas de [SCRUM-492](../SCRUM-492-consultas-consulta-previa/01-Resumen.md). La documentación de acciones original se conserva en [el prompt de Consulta Previa](../../ConsultaPrevia/PROMPT-BE-06-ANEXAR-EXPEDIENTE-RELACIONAR-RADICADOS.md).

Rutas: `POST /api/radicacion/consulta-previa/anexar-expediente` y `POST /api/radicacion/consulta-previa/relacionar`. Se conservan contratos, confirmación, modos agrega/remplaza y permisos. No se implementa React ni la corrección de copiar-datos de SCRUM-494.

[Inspección de fuentes](Evidencias/inspeccion-fuentes-planificacion.json), [plan trazado](Evidencias/mapa-tareas-planificacion.json) y [traspaso explícito](Traspaso-Implementacion.md). Los hallazgos estáticos son tabla fija, actualización por consecutivo, duplicados fuera de transacción y rollback silencioso. Se deben contrastar esquema y persistencia real antes de acreditar su corrección.
