# Reemplazo y borrado autorizados — CONTABIL/16166

El usuario respondió «autorizado» a la pregunta concreta de reemplazar y eliminar únicamente CONTABIL16166, conservando respaldo y auditoría. Amplía el límite de originales de solo lectura para este documento. No autoriza cambiar otras filas documentales, permisos, cuentas194/196, reglas de eliminación, asignaciones ni esquema.

Se reutilizan login/HTTP/oráculo MySQL y host Production de las E2E existentes. Documento acreditado por SCRUM-243: una página, PDF231bytes/SHA256 `16eef7e6bb5d83119424fc3fc468d07872c4e763d504038e24dbe002b3474467`, XML772bytes y expediente575abierto. Antes de escribir se vuelven a comprobar fila, ruta activa, PDF/XML y hashes; se copia respaldo privado.

La entrada de reemplazo conserva el PDF existente y añade al final un comentario PDF de prueba con la identidad de ejecución. Cambia realmente el hash sin copiar contenido de otro documento ni inventar páginas/texto OCR. Upload temporal por init/chunk/complete y POST de reemplazo existentes; actor141 con login normal. Luego se envía DELETE con gabinete CONTABIL y sourceModule PRODUCCION. No se reintentan automáticamente las mutaciones.

Si el borrado es rechazado por restricciones de negocio, se conserva ese resultado y se repone el original mediante la misma API de reemplazo; se verifica su hash y el XML. No se retira el radicado/inventario, no se cambia de módulo para eludir reglas ni se activa un override. Si el borrado es aceptado, se comprueba ausencia del documento y filas afectadas conforme al resultado; el respaldo/auditoría se retienen.

Preflight actual: el radicado2600466700019 está en ra_rad_estados_modulo_radicacion, plantilla67, radicador27 y tarea944; no hay respuesta opcional asociada. El gabinete contiene muchos documentos con ese radicado. Se conserva el total real y no se fuerza el presupuesto del indexador200 ni una página como inventario completo. No hay intenciones ni asociaciones del índice previas para16166: no se afirmará invalidación de referencias OCR antiguas inexistentes.

Se observó en código `DeleteProductionRadicadoRule`: producción con radicado puede devolver DEL-BIZ-PRODUCTION-RADICADO-ACTIVE. El reemplazador llama RevalidateAfterMutationAsync; su no-op cuando no existe intención no equivale a invalidación acreditada. La ejecución distinguirá resultado HTTP, cambio físico, persistencia e indexación; un rechazo real no se transforma en eliminación exitosa.

Comando: `node Tools/e2e-agent/run-scrum433-mutacion16166-real.cjs --live --authorized-existing-document`.

Estado inicial: preparado, sin mutaciones ejecutadas por este plan. Resultados y limitaciones se incorporarán tras ejecutar.
