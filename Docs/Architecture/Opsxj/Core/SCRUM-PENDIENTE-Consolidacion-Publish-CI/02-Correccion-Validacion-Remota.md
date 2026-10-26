# Corrección de validación remota y ventana pública

El PR #740 se integró inicialmente con validación local porque Actions rechazó los jobs por facturación. El usuario aclaró que se debe usar el comando de visibilidad: abrir ventana pública, aprobar CI remoto, mergear y devolver a privado. Las pruebas locales no sustituyen ese paso.

Primera ventana posterior al merge: `repo-visibility.ps1 -Visibility public -Repos miguelurueta/DocuArchiCore -ConfirmVisibilityChange`, con restauración a privado en `finally`. El intento 2 de `opsxj-tooling-tests` (run 40315566983) ejecutó y detectó una aserción previa en `test-jira-batch.cjs`: PowerShell expandía la ruta temporal `C:\Users\RUNNER~1\...` a `C:\Users\runneradmin\...`, mientras Node conservaba la forma abreviada. Se comparaban cadenas distintas que representan la misma carpeta.

La corrección compara `fs.realpathSync.native` de ambas rutas. Conserva las verificaciones de flags, proyecto, autenticación y ausencia del secreto de fixture, sin cambios en el wrapper de producción. Verificación focal: las 38 pruebas de jira-batch. El PR de corrección debe aprobar CI remoto durante la ventana pública antes del merge; restaurar PRIVATE y verificarlo al finalizar, incluso ante fallo.

Esta evidencia complementa [la implementación](README.md) y conserva [la validación local original](validation.json); no la presenta como aprobación remota. ERR-01..08 sigue sin aplicar: no cambia APIs ni sus contratos de errores. La carpeta continúa pendiente de número SCRUM.

El primer intento del PR #741 aprobó tooling (run 40319567427), pero falló la unidad inmutable (run 40319567622). La resolución automática había elegido `openspec/changes/scrum-241-dapper-repositorio-email-service/build-manifest.json`, ajeno a esta ampliación. La prueba compilada de documentación encontró `CS2001` porque esa versión de API no contiene `Controllers/Email/Despacho/ControladorCorreo.cs`. No se interpreta ese fallo como regresión del colector.

Se incorpora un manifiesto propio en el change de observabilidad: Core fija el commit funcional `21e208c928c61db73116c4db8076001cf1f46a51`, que contiene tanto la ampliación como la corrección Windows. Los otros seis commits conservan la base integrada y documentada en el manifiesto final de SCRUM-472. Perfiles `backend`, `docs` y `opsxj`; el pipeline conserva sus gates. El manifiesto cambiado selecciona explícitamente la unidad de este PR y evita depender del primer change activo encontrado. No se altera el manifiesto histórico de SCRUM-241 o SCRUM-472 ni los repositorios satélite.
