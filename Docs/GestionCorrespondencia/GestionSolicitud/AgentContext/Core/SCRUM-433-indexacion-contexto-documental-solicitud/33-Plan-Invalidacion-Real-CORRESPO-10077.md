# Invalidación real autorizada — CORRESPO/10077

Estado: **reemplazo HTTP 200, borrado HTTP 200 e invalidación del índice comprobada con SQL independiente**. El usuario autorizó explícitamente ambas operaciones sobre CORRESPO/10077 mediante «autorizado», después de presentar este plan. Esta autorización es exclusiva para ese documento.

## Datos y actores acreditados

- Documento10077/CORRESPO,radicado2600466700160,Workflow9/1142,referencia opcional767. Un documento en el contexto autorizado; límite200respetado.
- PDF1266bytes,SHA256 `ee04845438bd9d8670a3a3f21f53d0dc071f6b6483b235c8e28f45a033d1d299`; XML774bytes,SHA256 `2c2c6eaa305fa6ece61e28af6a0c9d782bc63d4efbddff5c2731787adf7b66bc`.
- Lector/indexador136: consulta real autorizada e inventario completo; el pipeline no le permite borrar por propiedad.
- Operador141: JWT de login normal y12restricciones productivas evaluadas sin errores para este documento. El snapshot no lo marca principal de Workflow ni indica firma,versiones firmadas,compartido activo o expediente cerrado. La API volverá a evaluar las condiciones al ejecutar; el preflight no garantiza el commit.
- Baseline `scrum433-e2ed-2210cbf6d0e6423686ea9d89a54b9a9e`: contexto44ready,intención33completed,padre263/OCR156ready,un fragmento real con página1.4casos/10HTTP,originales intactos y política restaurada.

## Operación autorizada

1. Revalidar hashes,contexto,actores y condiciones del pipeline; respaldar PDF/XML y conservar entradas/salidas/tablas previas.
2. Reemplazar únicamente10077 por la API existente,con un comentario técnico PDF que cambie el hash sin inventar texto/páginas. Usar141para la mutación y136para revalidar el contexto.
3. Acreditar que la intención del ámbito del baseline deja de aceptar el archivo anterior y que una reconciliación real retira su referencia del índice. No confundir un200de reemplazo con esa invalidación ni modificar SQL para producirla.
4. Solicitar el borrado de10077por `DELETE /api/gestor-documental/eliminar-documento/10077?nombreGabinete=CORRESPO&sourceModule=WORKFLOW`,con141. Respetar nuevas restricciones/races; si se rechaza,restituir el original por la API y conservar el rechazo.
5. Si se acepta,verificar la ausencia física/persistida y ejecutar el recorrido real de reconciliación del contexto44. Exigir que no conserve referencias vigentes al documento eliminado; documentar el estado real y la revisión/checkpoint. No presentar una notificación automática de454si el disparador fue interno.

No se incluye modificar permisos de136/141,cuentas194/196,otros documentos,asignaciones,rutas del sistema,reglas de borrado ni DDL. Respaldos,auditoría,artefactos OCR históricos y evidencia se conservan. Un éxito de borrado no promete reinsertar registros automáticamente.

## Evidencia previa y límite

El preflight32acredita condiciones de lectura actuales; la E2E del baseline acredita referencias reales antes de mutar.9701/9702no se seleccionan porque los actores disponibles fallan por propiedad. Los casos de revocación/desvinculación de9.9se mantienen separados y no se cierran por esta autorización.

Verificación independiente completada: baselineSQL/físico PASS,173caracteres,página1yPDF/XML originales sin cambios. Matriz de12reglas/seis evaluaciones y resultados completos en32-Preflight-Invalidacion-Con-Pipeline-Real.md.

## Resultado real y tablas modificadas

Ejecución `scrum433-m10077-b1e366f001264046a1dbc3c9f67e6dee` en DocuArchi local, con ocho intercambios HTTP, incluidos dos logins normales. Operador 141 para mutaciones y lector 136 para contexto/indexación. Se reutilizaron el OCR 156 y la referencia previa del baseline documentado en 32, sin nueva extracción.

| Elemento | Antes de la mutación | Tras reemplazo | Tras borrado y verificación corregida |
|---|---|---|---|
| `CORRESPO`, ID 10077 | Una fila | Una fila, PDF con hash nuevo | Sin fila ni PDF/XML físicos |
| `registro_producion_documental`, ID 23367 | Una fila | Una fila | Sin fila |
| `ra_docproc_storage_intent`, ID 33 | completed | obsolete | obsolete |
| `ra_contex_solic_context_index`, ID 44 | ready/revisión 5 | partial/revisión 6 | empty/revisión 8, inventario completo, cero documentos |
| `ra_contex_solic_document_index`, ID 72 | ready, Linked=true, versión/ref vigentes | excluded/policy_disabled, versión/ref null | stale, Linked=false, versión/ref null |
| `ra_contex_solic_document_fragment`, document_context_id 72 | Un fragmento/página 1 | Cero | Cero |
| `ra_contex_solic_checkpoint`, ID 30 | Cursor/revisión 5 | Cursor/revisión 6 | Cursor/revisión 8 |
| `ra_ocr_job` 156 / `ra_ocr_text_chunk` | ready, un chunk/173 caracteres/página 1 | Conservado como histórico | Conservado; ya no referenciado por el índice |
| `logdocuarchi` | Auditoría anterior | Añade 57626 | Añade 57627 por borrado |

La exclusión tras reemplazo se verificó con preparación deshabilitada, sin generar una nueva versión OCR: la intención anterior deja de ser utilizable y se retira su referencia. No acredita extracción del PDF reemplazado. El borrado es efectivo y autorizado; se conservaron los respaldos privados PDF/XML por hash, la auditoría y los archivos ajenos. No se reinsertó el documento ni se modificó SQL para simular la invalidación. Las horas de auditoría se conservan tal como las emitieron los componentes; el registro de borrado usa fecha/hora local y el reemplazo registra otra zona. No se normalizan silenciosamente.

## Fallo del verificador y repetición acotada

El primer frame posterior al borrado falló con InvalidOperationException: usó Single sobre ConsultarContextoAsync.Documentos, pero ese repositorio filtra Linked=false. En ese momento SQL ya mostraba empty/revisión7, asociación72stale/Linked=false y cero fragmentos; la operación productiva había completado. Se conservan resultado.json, TRX, tablas y fuentes originales del intento fallido.

Se corrigió solo el test: consulta la asociación histórica mediante SELECT independiente con contexto/ámbito/documento/gabinete acreditados y exige que el lector productivo devuelva cero asociaciones vigentes. La nueva comprobación llamó al reconciliador productivo sobre su seguimiento durable, sin forzar reloj/lease, sin mocks y sin repetir mutaciones. Procesó una reserva real; quedó empty/revisión8, checkpoint8 y repetición inmediata sin cambio de revisión. No se atribuye una notificación automática a454.

Tres frames aprobados (previo, tras reemplazo y reverificación posterior al borrado); un fallo inicial del verificador conservado. La aceptación consolidada integra las mutaciones reales y su verificación corregida. Compilación con 0 errores y 126 advertencias; 132 regresiones focales aprobadas, 0 fallos y seis guardas de runners. Estas baterías solapan las históricas y no se suman a las 611 anteriores. Las 39 fuentes productivas y la configuración privada de API conservan sus hashes.

## Entradas, salidas, SQL y evidencias

- [Comandos reales](Evidencias/Mutacion-10077/scrum433-m10077-b1e366f001264046a1dbc3c9f67e6dee/comandos-reales.txt), [plan ejecutado](Evidencias/Mutacion-10077/scrum433-m10077-b1e366f001264046a1dbc3c9f67e6dee/plan-ejecutado.md), [entrada binaria por bytes/hash](Evidencias/Mutacion-10077/scrum433-m10077-b1e366f001264046a1dbc3c9f67e6dee/entrada-binaria.json). El archivo entrante fue el PDF real más un comentario final; no se inventaron páginas ni texto OCR.
- [Entradas JSON/HTTP](Evidencias/Mutacion-10077/scrum433-m10077-b1e366f001264046a1dbc3c9f67e6dee/entradas-http.json), [salidas reales](Evidencias/Mutacion-10077/scrum433-m10077-b1e366f001264046a1dbc3c9f67e6dee/salidas-http.json), [intercambios emparejados](Evidencias/Mutacion-10077/scrum433-m10077-b1e366f001264046a1dbc3c9f67e6dee/intercambios-http.json). El chunk binario se acredita por longitud/hash; contraseñas/JWT/rutas privadas se omiten.
- [Tablas antes](Evidencias/Mutacion-10077/scrum433-m10077-b1e366f001264046a1dbc3c9f67e6dee/tablas-antes.json), [tras reemplazo](Evidencias/Mutacion-10077/scrum433-m10077-b1e366f001264046a1dbc3c9f67e6dee/tablas-reemplazo.json), [índice sin la referencia anterior](Evidencias/Mutacion-10077/scrum433-m10077-b1e366f001264046a1dbc3c9f67e6dee/tablas-indice-sin-referencia-anterior.json), [tras borrado](Evidencias/Mutacion-10077/scrum433-m10077-b1e366f001264046a1dbc3c9f67e6dee/tablas-despues-borrado.json).
- [Resultado del índice tras reemplazo](Evidencias/Mutacion-10077/scrum433-m10077-b1e366f001264046a1dbc3c9f67e6dee/Indexador/after-replacement/resultado.json), [fallo inicial conservado](Evidencias/Mutacion-10077/scrum433-m10077-b1e366f001264046a1dbc3c9f67e6dee/Indexador/after-delete/resultado.json), [reverificación aprobada](Evidencias/Mutacion-10077/scrum433-m10077-b1e366f001264046a1dbc3c9f67e6dee/Reverificacion-Postborrado/verificacion-000c9d674cc74c7b83aebcb75de3a651/resultado.json), [tablas finales de reverificación](Evidencias/Mutacion-10077/scrum433-m10077-b1e366f001264046a1dbc3c9f67e6dee/Reverificacion-Postborrado/verificacion-000c9d674cc74c7b83aebcb75de3a651/tablas-despues.json).
- [SQL independiente y comprobación física](Evidencias/Mutacion-10077/scrum433-m10077-b1e366f001264046a1dbc3c9f67e6dee/verificacion-sql-independiente.json), [consultas reutilizables de solo lectura](Sql/consulta-invalidacion-CORRESPO-10077.sql), [aceptación consolidada](Evidencias/Mutacion-10077/scrum433-m10077-b1e366f001264046a1dbc3c9f67e6dee/resultado-aceptacion.json), [TRX de regresión](Evidencias/Mutacion-10077/scrum433-m10077-b1e366f001264046a1dbc3c9f67e6dee/regresion-focal.trx).

El contexto ya no puede utilizarse como baseline ready: 10077 ha sido eliminado. El runner principal exige la baseline original y se detendrá si se intenta repetir sobre este estado. No repetir mutaciones para reproducir la verificación.

## Alcance pendiente

Reemplazo, borrado, duplicados/tardíos y CAS ya tienen aceptación real. **9.9 sigue abierta por desvinculación y revocación reales**; esta autorización no permite alterar permisos ni relaciones de otros documentos/cuentas. Se mantienen 57/65 tareas. Continúan DOC_PENDING por esos casos y la revisión final de commits, CI por repositorio y reconstrucción inmutable. Sin publicación, merge ni cierre.
