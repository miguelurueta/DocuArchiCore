# Propuesta de invalidación real — CORRESPO/10077

Estado: preparación y baseline ejecutados; reemplazo y borrado de CORRESPO/10077 autorizados explícitamente por el usuario mediante «autorizado» después de presentar este plan. Ejecución y resultados pendientes. Esta autorización es exclusiva para10077 y no procede de la prueba anterior de CONTABIL16166.

## Datos y actores acreditados

- Documento10077/CORRESPO,radicado2600466700160,Workflow9/1142,referencia opcional767. Un documento en el contexto autorizado; límite200respetado.
- PDF1266bytes,SHA256 `ee04845438bd9d8670a3a3f21f53d0dc071f6b6483b235c8e28f45a033d1d299`; XML774bytes,SHA256 `2c2c6eaa305fa6ece61e28af6a0c9d782bc63d4efbddff5c2731787adf7b66bc`.
- Lector/indexador136: consulta real autorizada e inventario completo; el pipeline no le permite borrar por propiedad.
- Operador141: JWT de login normal y12restricciones productivas evaluadas sin errores para este documento. El snapshot no lo marca principal de Workflow ni indica firma,versiones firmadas,compartido activo o expediente cerrado. La API volverá a evaluar las condiciones al ejecutar; el preflight no garantiza el commit.
- Baseline `scrum433-e2ed-2210cbf6d0e6423686ea9d89a54b9a9e`: contexto44ready,intención33completed,padre263/OCR156ready,un fragmento real con página1.4casos/10HTTP,originales intactos y política restaurada.

## Operación propuesta

1. Revalidar hashes,contexto,actores y condiciones del pipeline; respaldar PDF/XML y conservar entradas/salidas/tablas previas.
2. Reemplazar únicamente10077 por la API existente,con un comentario técnico PDF que cambie el hash sin inventar texto/páginas. Usar141para la mutación y136para revalidar el contexto.
3. Acreditar que la intención del ámbito del baseline deja de aceptar el archivo anterior y que una reconciliación real retira su referencia del índice. No confundir un200de reemplazo con esa invalidación ni modificar SQL para producirla.
4. Solicitar el borrado de10077por `DELETE /api/gestor-documental/eliminar-documento/10077?nombreGabinete=CORRESPO&sourceModule=WORKFLOW`,con141. Respetar nuevas restricciones/races; si se rechaza,restituir el original por la API y conservar el rechazo.
5. Si se acepta,verificar la ausencia física/persistida y ejecutar el recorrido real de reconciliación del contexto44. Exigir que no conserve referencias vigentes al documento eliminado; documentar el estado real y la revisión/checkpoint. No presentar una notificación automática de454si el disparador fue interno.

No se incluye modificar permisos de136/141,cuentas194/196,otros documentos,asignaciones,rutas del sistema,reglas de borrado ni DDL. Respaldos,auditoría,artefactos OCR históricos y evidencia se conservan. Un éxito de borrado no promete reinsertar registros automáticamente.

## Evidencia previa y límite

El preflight32acredita condiciones de lectura actuales; la E2E del baseline acredita referencias reales antes de mutar.9701/9702no se seleccionan porque los actores disponibles fallan por propiedad. Los casos de revocación/desvinculación de9.9se mantienen separados y no se cierran por esta autorización.

Verificación independiente completada: baselineSQL/físico PASS,173caracteres,página1yPDF/XML originales sin cambios. Matriz de12reglas/seis evaluaciones y resultados completos en32-Preflight-Invalidacion-Con-Pipeline-Real.md.
