# FE-REAL-02 — Ciclo del remitente validado manualmente

Resultado: **APROBADO en el ciclo observado**, mediante dos grabaciones proporcionadas por el usuario.

| Interacción | Resultado observado |
|---|---|
| Seleccionar un solicitante existente | Se completa la identificación correspondiente. |
| Intentar editar tras la asignación | El campo está bloqueado. |
| Quitar el solicitante | La identificación se borra. |
| Enfocar el campo después de quitarlo | Se permite escribir un valor nuevo. |

Los otros controles visibles conservan sus valores vacíos. La inspección de RadicacionForm confirma limpieza por idScriptOrigen y retirada de los destinos del conjunto bloqueado. El alcance aceptado es este ciclo; no se afirma regresión visual de todos los scripts ni un cambio a un segundo remitente.

Los videos no muestran DevTools/red ni identifican versión o despliegue. La evidencia API complementaria de REAL-02/REAL-09 se conserva separada: no se afirma que sea una captura de red de estas sesiones. Las pruebas unitarias React anteriores mantienen30 PASS/1 fallo de expectativa de mayúsculas de aria-label, sin cambios de frontend en este SCRUM.

El [manifiesto](12-frontend-validacion-manual.json) conserva nombres, tamaños y hashes de los videos originales locales y de las evidencias API. No se copian videos ni fotogramas con datos personales al repositorio. Esta prueba no acredita alta desde UI, carga de archivos, consola o IIS.
