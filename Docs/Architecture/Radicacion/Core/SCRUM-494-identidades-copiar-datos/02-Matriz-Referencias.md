# Matriz inicial de referencias — SCRUM-494

Estado: contraste estático de escritores/lectores/consumidor. El contraste inicial contra datos reales se añadió al final; la acreditación completa por contexto permanece pendiente; no es una inversión universal para cualquier plantilla o dirección.

| Rol en el alta entrante inspeccionada | Fuente tipada | Columna física escrita | Lectura defectuosa actual | Clave lógica pública que conserva React |
|---|---|---|---|---|
| Remitente externo | Remitente.id_Dest_Ext | Remit_Dest_Interno_id_Remit_Dest_Int | La interpreta como interno del destinatario | Destinatario_Externo_id_Dest_Ext |
| Destinatario interno | Destinatario.id_Remit_Dest_Int | Destinatario_Externo_id_Dest_Ext | La interpreta como externo del remitente | Remit_Dest_Interno_id_Remit_Dest_Int |

NombreCampoIdDestino pertenece al formulario/contrato del consumidor; no identifica automáticamente la columna SQL que originó el ID. Se mantienen rol/tipo/clave lógica; se corrige la procedencia acreditada del valor. No inferir identidad por etiqueta ni coincidencia numérica en otro catálogo.

Una variante no acreditada o referencia ausente/inactiva/corrupta se representa sin Referencia y como sugerencia no automática. Un fallo de proveedor no es ausencia y debe producir diagnóstico seguro. El detalle de fuentes y hashes está en [la inspección](Evidencias/inspeccion-fuentes-planificacion.json).

Para saliente e históricos: contrastar escritor/configuración/datos del contexto antes de aprobar mapeo; no heredar una exclusión ni un PASS de SCRUM-492/493. El contrato previo conserva tipos compatibles y no habilita copia cruzada. La prueba del consumidor se separa de una E2E visual; no se edita React.

## Contraste de base local del 17 de noviembre de 2026

Se ejecutaron seis SELECT de configuración, esquema y muestras existentes, sin escrituras ni llamadas HTTP. En ocho documentos de la plantilla entrante 67, ambos nombres documentales coinciden con los catálogos al usar el mapeo del escritor: externo desde Remit_Dest_Interno_id_Remit_Dest_Int e interno desde Destinatario_Externo_id_Dest_Ext. Los ocho tienen una coincidencia exacta de identidad en el índice y destinatario interno activo. El mapeo del lector actual no coincide con los nombres en ninguna de estas ocho muestras.

Se observaron también IDs presentes en el dominio opuesto en parte de las muestras: la mera existencia numérica no acredita la persona. El nombre se usa sólo como contraste adicional al escritor y al dominio, sin buscar IDs por nombre.

En ocho muestras de la plantilla saliente 69 no coinciden los nombres con ninguno de los dos mapeos evaluados y no hay coincidencia exacta en el índice. No se acredita un mapeo de saliente ni se diagnostica la causa de esas diferencias con esta consulta. El resultado no autoriza corregir datos, excluir casos ni extender automáticamente la inversión de entrante.

[Evidencia sanitizada](Evidencias/contraste-referencias-base-local.json). Los nombres y consecutivos se mantienen en el resultado privado local; el reporte versionable conserva IDs, comprobaciones y hashes. Esta comprobación usa un lector auxiliar MySql.Data 6.9.12: no acredita el proveedor productivo, el endpoint, una implementación nueva ni E2E. La tarea 1.4 permanece pendiente hasta completar la matriz requerida.
