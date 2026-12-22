Implementación vigente: [perfiles Office/OCR y resultados reales](26-Resultado-Perfiles-Office-Y-Regresion.md).604 pruebas aprobadas/0fallos/59guardas omitidas,LEG112 y E2E Office/OCR reales aprobadas. Pendientes del SCRUM: multiarchivo mixto, invalidaciones de negocio E2E, revisión visual integral y CI/reconstrucción inmutable. Los documentos previos conservan resultados históricos de sus snapshots.

# SCRUM-433 — Indexación y seguimiento del contexto documental

El indexador lista documentos autorizados, observa su disponibilidad común y persiste asociaciones, versiones, referencias, contadores, auditoría y checkpoint. Reutiliza OCR/Office existentes y solo solicita preparación durable cuando falta resultado y la política lo permite. No extrae texto por sí mismo.

La admisión inicial usa IndexarContextoSolicitudAsync fuera de HTTP. El mismo commit registra seguimiento; los workers OCR/Office existentes revalidan actor y contexto, recuperan leases expirados y reconcilian resultados. La E2E vigente acredita ese seguimiento automático con dos PDFs reales. No se creó endpoint, tabla ni cola OCR.

Resultado real: contexto 30/evento 254, radicado2300466700003, ruta 9/tarea 832 sin respuesta obligatoria; documentos9701/9702 listos, cinco fragmentos y10.906 caracteres recibidos. Las páginas1–4 del OCR141 coinciden con lector común e índice. Originales intactos y limpieza aprobada. [Entradas, salidas, tablas y límites](21-Admision-Y-Reconciliacion.md).

Compilación sin errores;249 regresiones aprobadas/2 guards live separados,53 focales,7 unitarias de hosts/Office y1aceptación MySQL real controlada. Las baterías se solapan. [Resultados](Evidencias/Reconciliacion-Indexador/resultados.json).

Pendientes: aceptación Office/multiarchivo y cambios de negocio/revocación E2E; revisión visual integral y arquitectónica final de commits; CI de todos los repos con código y reconstrucción inmutable. Estado local, sin publicación, merge ni cierre.

Antecedentes [431](../SCRUM-431-base-contratos-contexto-documental/README.md) y [432](../SCRUM-432-persistencia-contexto-documental-solicitud/README.md). Los documentos13/15/18/19/20 conservan evidencia histórica propia; la actualización vigente es21.
