# Candidata de SCRUM-509 para aprobación OpenSpec

> Registro histórico previo a la aprobación. El usuario aprobó después; publicación, archivo y Jira ya completados. Véase [cierre verificado](../10-Cierre.md).

Estado: revisión técnica local aprobada; aprobación explícita del responsable pendiente. Avance: 76/81. No se atribuye aprobación OpenSpec por las autorizaciones de ejecución anteriores.

Commit funcional Core: `96a353076dc57118b0729c157c8be9270bbc3b07`. Services: `176877f353dc478750f35cb213b90ca859b10f37`. API: `63429a2030f8311455fb74122f11fa2d19b06c0b`. Las cuatro dependencias intactas están fijadas en [build-manifest.json](../../../../../../openspec/changes/archive/2026-12-17-scrum-509-migrar-nueve-apis-administrativas-de-sto/build-manifest.json). Es una candidata local; los SHA fusionados finales se fijarán después de integrar los satélites.

La implementación exige CONSULTAR/CONFIGURAR/OPERAR en las nueve APIs administrativas existentes y conserva la ACL documental en las dos consultas. SQL de permisos y concesiones aplicado y verificado; no hay cambios nuevos de contrato, DTO, tablas de procesamiento o workers productivos.

| Evidencia | Resultado y alcance |
|---|---|
| Regresión .NET vigente | 439 aprobadas, cero fallos/omisiones; integridad de código/pruebas/resultados comprobada, incluida HTTP Production y ERR. |
| SQL aislado | 21 casos reales, incluidos idempotencia, COMMIT independiente y concurrencia/rollback. |
| E2E-R reutilizado | Once casos/175 HTTP con proveedores reales; JWT/documentos sintéticos identificados. |
| E2E-A | Seis escenarios/98 HTTP/diez logins normales, asignación API RBAC→login→StorageProcessing→revocación. |
| E2E-D | Siete escenarios/106 HTTP/tres logins normales sobre PROTOCOLO existente, política/pausa, replay, checkpoint/reinicio, resume, timeout nativo/retry con jobs 230/130 conservados y texto ready/búsqueda/ACL de 5009. |
| Protección del inyector | Cuatro pruebas aprobadas; selección restringida por runtime propio, PID/padre, hashes y proveedor. |
| Documentación y revisión | DOC/LEG/ERR y control arquitectónico oficial aprobados; contrato de manifiesto válido para siete repos. |

[Entradas/salidas y tablas reales del E2E-D](E2E/D/scrum509-e2ed-751992b03c8c47d08336f555411d89f5/README.md). Los originales y las huellas agregadas de las filas previas de 29 tablas coincidieron; se conservaron derivados y auditoría, y la política propia volvió a inherit/sin pausa/revisión 5. Host detenido.

Observaciones revisadas:

- El backfill terminó con uno procesado y tres fallos de formato por componentes .00000. La extracción real acreditada corresponde a 5009; no se afirma éxito de los cuatro documentos. No se modifica ese comportamiento ni se convierte en una dependencia Jira nueva.
- El worker selecciona por alias DA. La prueba usó ventana autorizada y controles de trabajos ajenos; no se promete aislamiento permanente por scope.
- La tabla creada por el usuario conserva comentario vacío, con estructura operativa y consulta HTTP verificadas. No se ejecutó ALTER.

La aprobación solicitada corresponde a OpenSpec y esta candidata para continuar publicación Services/API, integración, reconstrucción final y cierre conforme al flujo. No acredita por adelantado merges, full_reconstruct, entrega final o cierre Jira. Esas etapas siguen pendientes y requieren sus resultados efectivos.