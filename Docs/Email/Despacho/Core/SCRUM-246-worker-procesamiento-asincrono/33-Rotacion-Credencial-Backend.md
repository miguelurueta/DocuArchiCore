# Rotación de la credencial del backend

Verificación completada el 17 de noviembre de 2026 (UTC). El usuario confirmó que la cuenta es exclusiva de este backend.

Se rotó la contraseña MySQL de las conexiones DA, WFR y WF y se actualizó el perfil privado `.local/email-tests/sanitization/private-api/appsettings.Development.private.json`. Se actualizaron las dos entradas de cuenta/host que compartían la credencial anterior.

Las conexiones nuevas, sin reutilizar el pool, aceptaron la contraseña nueva y rechazaron la anterior para las tres configuraciones. Esto verifica autenticación al servidor: las bases DA y WF existen, mientras que la base configurada para WFR ya estaba ausente antes de la rotación. No se creó esa base ni se acredita funcionamiento de consultas WFR.

Se probó previamente la rotación y reversión con una cuenta temporal, que fue eliminada. No se modificaron datos de negocio ni la base aislada de pruebas del correo en el puerto 33460.

La API principal arrancó con la configuración privada actualizada. Sin autenticación respondió 401; con el JWT anterior, 401; con el nuevo y una solicitud inválida, 400. El proceso terminó ordenadamente. No se enviaron correos durante esta validación.

Los respaldos originales permanecen privados. Esta carpeta de evidencias no contiene contraseñas, perfiles privados ni verificadores de contraseña.

Los repositorios siguen privados. Esta rotación no completa la revisión histórica, la integración del cambio de seguridad, CI remota, merge ni las cinco tareas pendientes del Scrum.

Evidencias: [aplicación](Evidencias/backend-credential-rotation/apply-report.json), [prueba de reversión](Evidencias/backend-credential-rotation/self-test-report.json), [API](Evidencias/backend-credential-rotation/runtime-working.json).
