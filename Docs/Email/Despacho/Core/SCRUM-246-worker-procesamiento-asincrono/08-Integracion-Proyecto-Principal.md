# Integración al proyecto principal — 2026-11-05

El código de adjuntos se incorporó a los checkouts principales de DocuArchiCore, MiApp.Models, MiApp.DTOs, MiApp.Repository, MiApp.Services y DocuArchi.Api. Ya no se necesita el workspace aislado para compilar esta funcionalidad. La copia original permanece como referencia histórica.

Se conservaron los cambios locales existentes, el código público EMAIL_EMPRESA_REQUIRED, el CancellationToken obligatorio y la operación transaccional existente para correos sin adjuntos. El contrato de transacción se amplió en su ubicación existente, evitando interfaces y métodos duplicados. Los diagramas e inventarios compartidos se actualizaron a las firmas compiladas.

Validación en el proyecto principal:

- Compilación de DocuArchiCore y DocuArchi.Api: sin errores; advertencias existentes en dependencias y código.
- Suite Email con MySQL 8.0.45 temporal: 164 aprobadas, 0 fallidas y 2 omitidas de 166. Incluye persistencia, integridad y rollback de adjuntos, HTTP Production y contratos documentales.
- Las dos omitidas requieren host/base externos: Scrum244ApiE2eTests.EnviarCorreo_EndpointReal_PropagaTrazabilidad y Scrum245LiveDatabaseTests.VerifyPersistedSenderAndNoDuplicateOutbox.
- Cuatro diagramas de adjuntos procesados correctamente con el parser Mermaid.

El resultado histórico de 178 aprobadas pertenece al workspace aislado; no se suma ni sustituye el resultado actual del principal.

Evidencia: [resultados TRX](Evidencias/integracion-proyecto-principal/email-mysql.trx), [manifiesto y hashes](Evidencias/integracion-proyecto-principal/integration-manifest.json). Los registros conservan las ejecuciones de build y suite. Las modificaciones anteriores a la integración se respaldaron en `.tmp/scrum246-integration/backup`; los ajustes adicionales, en `compatibility-backup`.

Esta integración local no activa adjuntos, consumidores ni correo real; no aplica DDL a DA ni publica commits. Continúan pendientes scanner operativo, almacenamiento compartido, retención/limpieza, migración del entorno destino, despliegue coordinado y recepción de correo real. La integración documental por trámite sigue diferida. Los criterios originales W01–W10 y la revisión arquitectónica completa conservan su estado pendiente.
