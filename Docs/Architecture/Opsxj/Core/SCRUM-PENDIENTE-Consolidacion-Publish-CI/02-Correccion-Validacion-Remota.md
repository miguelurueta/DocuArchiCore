# Corrección de validación remota y ventana pública

El PR #740 se integró inicialmente con validación local porque Actions rechazó los jobs por facturación. El usuario aclaró que se debe usar el comando de visibilidad: abrir ventana pública, aprobar CI remoto, mergear y devolver a privado. Las pruebas locales no sustituyen ese paso.

Primera ventana posterior al merge: `repo-visibility.ps1 -Visibility public -Repos miguelurueta/DocuArchiCore -ConfirmVisibilityChange`, con restauración a privado en `finally`. El intento 2 de `opsxj-tooling-tests` (run 40315566983) ejecutó y detectó una aserción previa en `test-jira-batch.cjs`: PowerShell expandía la ruta temporal `C:\Users\RUNNER~1\...` a `C:\Users\runneradmin\...`, mientras Node conservaba la forma abreviada. Se comparaban cadenas distintas que representan la misma carpeta.

La corrección compara `fs.realpathSync.native` de ambas rutas. Conserva las verificaciones de flags, proyecto, autenticación y ausencia del secreto de fixture, sin cambios en el wrapper de producción. Verificación focal: las 38 pruebas de jira-batch. El PR de corrección debe aprobar CI remoto durante la ventana pública antes del merge; restaurar PRIVATE y verificarlo al finalizar, incluso ante fallo.

Esta evidencia complementa [la implementación](README.md) y conserva [la validación local original](validation.json); no la presenta como aprobación remota. ERR-01..08 sigue sin aplicar: no cambia APIs ni sus contratos de errores. La carpeta continúa pendiente de número SCRUM.
