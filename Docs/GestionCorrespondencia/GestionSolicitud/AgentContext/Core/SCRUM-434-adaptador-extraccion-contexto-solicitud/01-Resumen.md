# SCRUM-434 — Adaptador de resultados documentales preparados

Implementado el adaptador interno y lector común OCR/Office, con preparación de referencias dentro del indexador existente y lectura online autorizada sin OCR, originales ni escrituras. Sin tabla nueva ni cambios al contrato público. El endpoint vigente sigue consultando metadata; integración HTTP preparada pendiente de SCRUM-435.

Pruebas: regresión201 aprobadas/1 guarda omitida; cinco E2E reales aprobadas, dos contextos compartiendo cinco fragmentos OCR y revocación restaurada. [Entradas/salidas/tablas reales](07-Pruebas.md), [funciones con rutas](04-Funciones-Resumen.md), [contrato/frontend](06-Documento-Tecnico-Frontend.md), [flujo textual completo](Diagramas/Flujo-Tecnico-Operacion.txt), [visor SVG/PNG con zoom](Diagramas/Visor.html).

Antecedentes y trazabilidad conservados: [SCRUM-431](../SCRUM-431-base-contratos-contexto-documental/01-Resumen.md), [SCRUM-432](../SCRUM-432-persistencia-contexto-documental-solicitud/01-Resumen.md), [SCRUM-433](../SCRUM-433-indexacion-contexto-documental-solicitud/01-Resumen.md). Esta carpeta documenta únicamente el incremento434 y el alcance de colaboradores declarado en documentation-local.json.

Revisiones documentales/arquitectónicas y CI se completan antes de publicación. No se declara cierre del SCRUM ni aprobación de integración por los resultados locales.
