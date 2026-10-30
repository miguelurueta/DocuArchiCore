# Revision arquitectonica vigente SCRUM-242

Revision sobre la implementacion ya mergeada y la conciliacion documental del 2026-10-29. Los bloqueos anteriores se resolvieron mediante SCRUM-245: publicador Azure, recuperacion real y dependencias remotas. La revision ligada al commit y las ocho evidencias ERR se registran en architecture-review.json del cambio.

No se modifica la logica de aplicacion. Se documenta la evolucion efectiva: empresa obligatoria, rechazo de toda lista con destinatario invalido y registro del servicio por AddEmailDispatchEngine. La sobrecarga obsoleta rechaza sin efectos. La transaccion/publisher conservan identidades y el fallo post-commit mantiene recuperacion pendiente.

Evidencia local actual: MySQL 142 correctas / 2 optativas omitidas; contratos documentales 14 correctos. Incluye Kestrel Production, errores reales MySQL, propagacion de causa primaria/secundaria, sanitizacion y correlacion. La autenticacion HTTP del fixture es sintetica y el rollback secundario fallido es inyectado; no se afirma equivalencia a todo el despliegue.

El control documental usa metadatos compilados y Mermaid real. No demuestra por si solo fidelidad funcional completa ni cobertura universal. No hay nuevo endpoint. El consumidor HTTP real y la documentacion compartida de clases/DTOs pertenecen a SCRUM-244/245.

La publicacion propia requiere CI verde sobre el SHA de su PR. No activar Workers, enviar correo real ni modificar las bases habituales para este cierre. Ver 09-Riesgos-Y-Compatibilidad.md y 11-Cierre-Y-Trazabilidad.md.
