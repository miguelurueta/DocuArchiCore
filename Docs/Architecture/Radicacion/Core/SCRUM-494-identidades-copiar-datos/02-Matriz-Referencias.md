# Matriz inicial de referencias — SCRUM-494

Estado: contraste estático de escritores/lectores/consumidor. La acreditación contra esquema y datos reales permanece pendiente; no es una inversión universal para cualquier plantilla o dirección.

| Rol en el alta entrante inspeccionada | Fuente tipada | Columna física escrita | Lectura defectuosa actual | Clave lógica pública que conserva React |
|---|---|---|---|---|
| Remitente externo | Remitente.id_Dest_Ext | Remit_Dest_Interno_id_Remit_Dest_Int | La interpreta como interno del destinatario | Destinatario_Externo_id_Dest_Ext |
| Destinatario interno | Destinatario.id_Remit_Dest_Int | Destinatario_Externo_id_Dest_Ext | La interpreta como externo del remitente | Remit_Dest_Interno_id_Remit_Dest_Int |

NombreCampoIdDestino pertenece al formulario/contrato del consumidor; no identifica automáticamente la columna SQL que originó el ID. Se mantienen rol/tipo/clave lógica; se corrige la procedencia acreditada del valor. No inferir identidad por etiqueta ni coincidencia numérica en otro catálogo.

Una variante no acreditada o referencia ausente/inactiva/corrupta se representa sin Referencia y como sugerencia no automática. Un fallo de proveedor no es ausencia y debe producir diagnóstico seguro. El detalle de fuentes y hashes está en [la inspección](Evidencias/inspeccion-fuentes-planificacion.json).

Para saliente e históricos: contrastar escritor/configuración/datos del contexto antes de aprobar mapeo; no heredar una exclusión ni un PASS de SCRUM-492/493. El contrato previo conserva tipos compatibles y no habilita copia cruzada. La prueba del consumidor se separa de una E2E visual; no se edita React.
