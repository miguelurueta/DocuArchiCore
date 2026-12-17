# Ejecuciones reales de SCRUM-509

E2E-R aprobado: [resultado íntegro](R/scrum453-live-f4234324-dc29-4ff0-b2f8-ea2e820f34db/resultado.json), [comando y hashes](R/scrum453-live-f4234324-dc29-4ff0-b2f8-ea2e820f34db/manifiesto.json), [entradas](R/scrum453-live-f4234324-dc29-4ff0-b2f8-ea2e820f34db/entradas-http.json), [salidas](R/scrum453-live-f4234324-dc29-4ff0-b2f8-ea2e820f34db/salidas-http.json), [tablas antes](R/scrum453-live-f4234324-dc29-4ff0-b2f8-ea2e820f34db/tablas-antes.json), [tablas después](R/scrum453-live-f4234324-dc29-4ff0-b2f8-ea2e820f34db/tablas-despues.json) y [matriz de capacidades observada](R/scrum453-live-f4234324-dc29-4ff0-b2f8-ea2e820f34db/cobertura-capacidades.json).

Once casos y tres flujos aprobados, 175 intercambios: 97 HTTP 200, nueve 202, once 401, 36 403, ocho 400, siete 404 y siete 409. Host externo Production, MySQL 5.1.37, workers y OCR/Office nativos. Cada una de las nueve APIs administrativas tiene al menos una respuesta exitosa con su única capacidad requerida. El lector documental sin ADM obtiene 200/ready. Se probó timeout real mediante suspensión acotada de un hijo proveedor del proceso API propio y recuperación con los mismos jobs/configuración. La comprobación de revocación documental reutiliza el JWT constante del runner.

JWT firmados por el runner y documentos sintéticos en bases propias: esta ejecución no demuestra emisión desde login normal ni documentos de negocio existentes. La autenticación, el transporte, SQL y motores son reales; no hay dobles DI ni workers invocados manualmente. Las bases y archivos temporales se eliminaron tras capturar evidencia.

| Tabla de la base aislada | Filas antes | Filas después, antes de limpiar |
|---|---:|---:|
| permisos_usuarios_gabinetes | 1 | 2 |
| ra_docproc_job | 0 | 4 |
| ra_docproc_storage_admin_operation | 0 | 5 |
| ra_docproc_storage_backfill | 0 | 1 |
| ra_docproc_storage_dispatch | 0 | 4 |
| ra_docproc_storage_dispatch_attempt | 0 | 32 |
| ra_docproc_storage_extraction_link | 0 | 8 |
| ra_docproc_storage_intent | 0 | 4 |
| ra_docproc_storage_manifest | 0 | 4 |
| ra_docproc_storage_manifest_file | 0 | 4 |
| ra_docproc_storage_policy | 1 | 2 |
| ra_docproc_storage_policy_audit | 0 | 9 |
| ra_docproc_storage_retention_reference | 0 | 0 |
| ra_ocr_job | 0 | 3 |
| ra_office_job | 0 | 1 |

Primera ejecución FALLIDA conservada: [141 intercambios y diez casos observados](R/scrum453-live-fc30855d-9071-40b6-a140-27d0a7e58b9d/resultado.json). El inyector exigía la ruta antigua del binario; no se produjo el timeout y no se aprobó el recorrido de recuperación. Se corrigió el ejecutor exigiendo hash, directorio permitido y proceso padre del runner. Las [tres pruebas negativas del inyector](guardas-inyector.json) aprobaron. No se alteraron estados de jobs para obtener el resultado.

Diagnóstico sobre datos existentes: [35 intercambios con dos logins normales](Diagnostico-Existente/scrum509-existing-probe-77e636c8-c1e8-4a08-b31f-7ff261ff476c/resultado.json), sin JWT fabricados, clones, instalación SQL o concesiones. Ambos actores obtienen 403 en las nueve rutas; 141 conserva solo el permiso histórico de configuración. D10/D11 devuelven 500/STORAGE_PROCESSING_SCOPE_MISSING para ambas cuentas. Las filas de procesamiento seleccionadas permanecieron iguales y el host propio se detuvo. Se conserva también el [intento de preparación fallido](Diagnostico-Existente/scrum509-existing-probe-39035ef7-74de-46a0-9af6-dc9edab13beb/resultado.json): la carga global de configuración exigía perfiles ajenos; cero intercambios HTTP. Se corrigió la resolución a las dos cuentas seleccionadas.

La cadena asignación API → login normal → consumo → revocación ya aprobó: [E2E-A, 6 escenarios/98 HTTP/10 logins](A/scrum509-e2ea-a3698b57483d4b7c/README.md), con 17 eventos RBAC y 8 de política. Se preservaron los recursos propios inactivos, el override en inherit/sin pausa y los datos anteriores inspeccionados. La aceptación positiva sobre documentos existentes sigue pendiente del [plan](../../Pruebas/Plan-Datos-Existentes.md) y de evaluar los casos aptos bajo el contrato vigente; las [limitaciones observadas](../../Pruebas/Hallazgos-E2E-D.md) no añaden funcionalidades ni una dependencia nueva al ticket. El diagnóstico no se declara E2E-D completo. Contraseñas, JWT y configuración privada están omitidos; los cuerpos de prueba binarios se conservan bajo entradas/ con SHA256.

## E2E-D ejecutado — 2026-12-17

[Resultado real de PROTOCOLO](D/scrum509-e2ed-751992b03c8c47d08336f555411d89f5/README.md): siete escenarios/106 HTTP/tres logins normales. Backfill/replay/reinicio/checkpoint/resume y timeout nativo/retry completados; jobs 230/130 conservados, intentos 1→2, mismo snapshot de configuración. Texto 5009 ready y búsqueda positiva con 141/136; 140 recibe 404 por ACL. Backfill completed con uno procesado y tres fallos de formato ya identificados en los conjuntos .00000; no se afirma extracción de los cuatro documentos ni se amplía el contrato. Política propia restaurada a inherit/sin pausa/revisión 5; cinco eventos auditados, huellas de filas previas y originales iguales, host detenido y derivados conservados. Los dos intentos previos de preflight se conservan separados, con cero HTTP y ninguna escritura.

Los E2E-R/A/D ya tienen ejecución; aprobación OpenSpec, publicación, integración y full_reconstruct final permanecen pendientes.
