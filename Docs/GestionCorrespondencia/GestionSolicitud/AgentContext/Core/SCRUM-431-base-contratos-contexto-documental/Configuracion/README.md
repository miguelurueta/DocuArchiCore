# Identidad común de la base — decisión pendiente

[BaseScopes.propuesta.json](BaseScopes.propuesta.json) es una propuesta revisable. No fue aplicada al host permanente ni aceptada automáticamente como decisión del usuario. Falta confirmar `docuarchi-principal` o indicar la clave estable usada en otros equipos.

`StorageProcessingIdentityResolver.ResolveAsync` exige exactamente un mapeo del alias acreditado a una clave de base estable. Esa clave participa en `StorageProcessingCanonicalIdentity.Document`; no es un identificador adicional que deba enviar el cliente y no reemplaza la autorización. Aliases que apuntan a la misma base deben compartirla. Cambiarla después cambia las identidades opacas: debe conservarse al replicar la configuración en otros equipos.

El E2E inspeccionó la configuración existente: falta `BaseScopes:DA`. Las políticas encontradas usan dos ámbitos de pruebas SCRUM-509; no se adoptaron como identidad de DocuArchi. No hay intención común de CONTABIL que permita acreditar una configuración única para ese gabinete. El intento real conserva login, request, respuesta 500 y comparación de tablas en `Evidencias/E2E-Datos-Existentes/2026-12-18T02-01-40.593Z-db9e9f/resultado.json`.

Una vez confirmada la clave, el runner admite `--scope-key <clave-confirmada>` y la configura exclusivamente en su host propio para repetir el E2E. Esto no escribe SQL, no crea tablas, no modifica documentos y no activa OCR. La configuración de despliegue permanente debe conservar la misma clave aceptada. Las configuraciones personales protegidas siguen intactas.
