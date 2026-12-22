# Reemplazo y borrado autorizados — CONTABIL/16166

El usuario respondió «autorizado» a la pregunta concreta de reemplazar y eliminar únicamente CONTABIL16166, conservando respaldo y auditoría. Amplía el límite de originales de solo lectura para este documento. No autoriza cambiar otras filas documentales, permisos, cuentas194/196, reglas de eliminación, asignaciones ni esquema.

Se reutilizan login/HTTP/oráculo MySQL y host Production de las E2E existentes. Documento acreditado por SCRUM-243: una página, PDF231bytes/SHA256 `16eef7e6bb5d83119424fc3fc468d07872c4e763d504038e24dbe002b3474467`, XML772bytes y expediente575abierto. Antes de escribir se vuelven a comprobar fila, ruta activa, PDF/XML y hashes; se copia respaldo privado.

La entrada de reemplazo conserva el PDF existente y añade al final un comentario PDF de prueba con la identidad de ejecución. Cambia realmente el hash sin copiar contenido de otro documento ni inventar páginas/texto OCR. Upload temporal por init/chunk/complete y POST de reemplazo existentes; actor141 con login normal. Luego se envía DELETE con gabinete CONTABIL y sourceModule PRODUCCION. No se reintentan automáticamente las mutaciones.

Si el borrado es rechazado por restricciones de negocio, se conserva ese resultado y se repone el original mediante la misma API de reemplazo; se verifica su hash y el XML. No se retira el radicado/inventario, no se cambia de módulo para eludir reglas ni se activa un override. Si el borrado es aceptado, se comprueba ausencia del documento y filas afectadas conforme al resultado; el respaldo/auditoría se retienen.

Preflight actual: el radicado2600466700019 está en ra_rad_estados_modulo_radicacion, plantilla67, radicador27 y tarea944; no hay respuesta opcional asociada. El gabinete contiene muchos documentos con ese radicado. Se conserva el total real y no se fuerza el presupuesto del indexador200 ni una página como inventario completo. No hay intenciones ni asociaciones del índice previas para16166: no se afirmará invalidación de referencias OCR antiguas inexistentes.

Se observó en código `DeleteProductionRadicadoRule`: producción con radicado puede devolver DEL-BIZ-PRODUCTION-RADICADO-ACTIVE. El reemplazador llama RevalidateAfterMutationAsync; su no-op cuando no existe intención no equivale a invalidación acreditada. La ejecución distinguirá resultado HTTP, cambio físico, persistencia e indexación; un rechazo real no se transforma en eliminación exitosa.

Comando: `node Tools/e2e-agent/run-scrum433-mutacion16166-real.cjs --live --authorized-existing-document`.

Estado: **ejecutado; reemplazo aceptado, borrado rechazado y original restituido**. La aceptación completa del índice permanece pendiente. No se reescriben como éxito las restricciones reales.

## Resultado real ejecutado

Ejecución `scrum433-m16166-ef8141fd116748dda2bb6ecac5061699`,12intercambios HTTP con login normal y base/original reales. No hubo dobles,clon ni DDL. El primer intento `scrum433-m16166-dea74a77a7654e6dad7702fd1b9c9f48` se detuvo antes del reemplazo: el runner esperaba camelCase,pero el upload existente devuelve RutaTemporalId/ArchivoTemporalId. Se corrigió solo el runner y se repitió; se conserva el fallo histórico.

| Operación | HTTP | Efecto comprobado |
|---|---|---|
| Reemplazo autorizado | 200 | PDF231→310bytes; hash nuevo coincide con el upload y respuesta |
| Borrado solicitado | 409 | DELETE_RADICADO_INVENTORY_BLOCKED; sin cambios en filas ni archivos del dominio |
| Restitución por la misma API | 200 | PDF original231bytes/SHA inicial; XML idéntico al respaldo |

El rechazo observado corresponde a DeleteRadicadoInventarioRule: consulta ID_INVENTARIO_DOCUMENTAL=22983 y RADICADO_DOCUMENTO=2600466700019. La respuesta conserva errors[].Code y UserMessage. Se respetó la regla; no se cambió el inventario,el radicado,el módulo de entrada ni permisos para forzar el borrado. No se borró físicamente el documento.

La regla de producción mencionada en el preflight era una condición posible por inspección; el código efectivamente devuelto fue DELETE_RADICADO_INVENTORY_BLOCKED. La autorización del usuario permite solicitar la operación,pero no modifica las decisiones del servicio.

## Tablas y hashes

CONTABIL16166,registro_producion_documental22983 y expediente_archivo575 conservaron los valores anteriores. No existían ni se crearon intenciones/asociaciones para este documento. logdocuarchi añadió dos filas legítimas por reemplazo y restitución: [auditoría exacta](Evidencias/Mutacion-16166/scrum433-m16166-ef8141fd116748dda2bb6ecac5061699/auditoria-real.json). Los archivos ajenos de la carpeta conservaron sus hashes. Respaldos privados y auditoría retenidos,host propio detenido,sin mutación pendiente.

[Entrada binaria acreditada por bytes/hash](Evidencias/Mutacion-16166/scrum433-m16166-ef8141fd116748dda2bb6ecac5061699/entrada-binaria.json), [entradas HTTP](Evidencias/Mutacion-16166/scrum433-m16166-ef8141fd116748dda2bb6ecac5061699/entradas-http.json), [salidas HTTP](Evidencias/Mutacion-16166/scrum433-m16166-ef8141fd116748dda2bb6ecac5061699/salidas-http.json), [intercambios](Evidencias/Mutacion-16166/scrum433-m16166-ef8141fd116748dda2bb6ecac5061699/intercambios-http.json), [comando y autorización](Evidencias/Mutacion-16166/scrum433-m16166-ef8141fd116748dda2bb6ecac5061699/commands.json). El binario del caso es el PDF real más el comentario documentado; no se acredita OCR ni contenido extraído nuevo. Se omiten rutas privadas/credenciales en evidencia pública.

[Tablas antes](Evidencias/Mutacion-16166/scrum433-m16166-ef8141fd116748dda2bb6ecac5061699/tablas-antes.json), [tras reemplazo](Evidencias/Mutacion-16166/scrum433-m16166-ef8141fd116748dda2bb6ecac5061699/tablas-reemplazo.json), [antes del borrado](Evidencias/Mutacion-16166/scrum433-m16166-ef8141fd116748dda2bb6ecac5061699/tablas-antes-borrado.json), [tras rechazo](Evidencias/Mutacion-16166/scrum433-m16166-ef8141fd116748dda2bb6ecac5061699/tablas-despues-borrado.json), [finales](Evidencias/Mutacion-16166/scrum433-m16166-ef8141fd116748dda2bb6ecac5061699/tablas-final.json). [Originales antes](Evidencias/Mutacion-16166/scrum433-m16166-ef8141fd116748dda2bb6ecac5061699/originales-antes.json), [originales finales](Evidencias/Mutacion-16166/scrum433-m16166-ef8141fd116748dda2bb6ecac5061699/originales-despues.json), [SQL/verificación física independiente](Evidencias/Mutacion-16166/scrum433-m16166-ef8141fd116748dda2bb6ecac5061699/verificacion-sql-y-fisica-final.json) y [consultas de solo lectura](Sql/consulta-mutacion-CONTABIL-16166.sql).

## Límite de esta aceptación

El contexto tiene645documentos. La consultaHTTP devolvió200con inventoryComplete=false,authorizedDocumentsEvaluated=200 ydocumentsReturned=20. Un HTTP200no acredita inventario completo ni autoriza indexar solo esa página. No se invocó el indexador ni se amplió su presupuesto200. Tampoco existían referencias OCR previas para16166que pudieran invalidarse.

Este caso acredita sustitución física por API,protección contra borrado y restitución,con12HTTP,SQL real y3guardas del runner aprobadas. **No completa9.9**: quedan invalidación de referencias tras reemplazo y borrado efectivo,desvinculación y revocación reales sobre un contexto apto. Los replays/CAS ya aprobados en30 se conservan por separado. No se cambia producción para hacer eliminable este documento ni se afirma cierre/CI/merge.
