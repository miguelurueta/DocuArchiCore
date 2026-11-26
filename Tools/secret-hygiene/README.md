# Prevención de credenciales versionadas

El hook analiza únicamente cambios staged con Gitleaks y oculta los valores detectados. Incluye reglas para contraseñas de conexión, claves JWT de JSON/IIS y PermissionTest, además de las reglas predeterminadas.

Ejecutar Install-SecretGuard.ps1 con -Repository y -Scanner para indicar el repositorio y gitleaks.exe. La instalación usa configuración Git local y conserva hooks previos: si existe uno distinto, se detiene. No afecta configuración Git global. Cada colaborador debe instalar el guard; un hook local no garantiza protección en GitHub.

Para auditar el historial, usar Gitleaks con --log-opts=--all, --redact=100, --ignore-gitleaks-allow y este gitleaks.toml. Revisar las coincidencias: fixtures, canarios, identificadores y hashes pueden ser falsos positivos. No desactivar reglas globalmente para ocultar hallazgos reales ni añadir valores sensibles a reportes, diffs, ejemplos o argumentos.

Una ejecución sin hallazgos no sanea forks, referencias de PR o cachés. La retirada de secretos y la rotación de credenciales son operaciones diferentes. Mantener privados los repositorios hasta completar las verificaciones.
