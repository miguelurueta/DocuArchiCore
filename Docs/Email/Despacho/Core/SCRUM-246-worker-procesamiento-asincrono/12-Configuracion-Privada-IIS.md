# Configuración privada e IIS — SCRUM-246

La API admite un perfil JSON privado indicado mediante `DOCUARCHI_EMAIL_CONFIG_FILE`. Sin esta variable conserva su configuración habitual. La ruta debe ser absoluta y el archivo debe existir; un perfil inválido detiene el arranque con `EMAIL_PRIVATE_CONFIGURATION_UNAVAILABLE`, sin mostrar contenido ni credenciales.

## Equipo local

El perfil preparado está en `C:\imagenesda\GestorDocumental\DocuArchiCore\.local\email-tests\email.local.json`. Git ignora esta carpeta. Contiene las credenciales de MySQL de pruebas; los valores Azure siguen vacíos. No compartir ni agregar este archivo al repositorio. Su protección depende también de los permisos de Windows: no es una bóveda cifrada.

Desde la raíz de DocuArchiCore, para una sesión de PowerShell:

```powershell
$env:DOCUARCHI_EMAIL_CONFIG_FILE = (Resolve-Path .local/email-tests/email.local.json).Path
# Ejecutar únicamente cuando se hayan revisado las dependencias y el perfil:
dotnet run --project ../DocuArchi.Api/DocuArchi.Api.csproj --no-launch-profile
```

La carga aplica esta prioridad, de menor a mayor: configuración habitual, perfil privado, variables de entorno y argumentos de ejecución. El perfil puede reemplazar cualquier sección que contenga; revisar especialmente el alias de base de datos. No se configuró una variable permanente ni se inició la API durante esta verificación.

## IIS

En `DocuArchi.Api/web.config` se agregaron 18 parámetros públicos de Email conservando todos los elementos y valores anteriores. Broker, servicio de despacho y adjuntos quedan deshabilitados en ese archivo. `web.config` se aplica cuando IIS inicia la API; `dotnet run` no carga esas variables.

Guardar las credenciales nuevas en variables privadas del proceso/grupo de aplicaciones del servidor o en el perfil privado con permisos restringidos:

- `EmailDispatch__Broker__ConnectionString`: conexión de Azure Service Bus.
- `EmailDispatch__AzureAcs__ConnectionString`: conexión de Azure Communication Services; alternativamente usar su `Endpoint` y `EmailDispatch__AzureAcs__AccessKey`.

No se agregaron secretos Azure a `web.config`. Los secretos preexistentes de ese archivo se conservaron; esta modificación no los migra ni los cifra. No se implementó Azure Key Vault. Los parámetros públicos definidos por IIS tienen prioridad sobre los mismos valores del perfil privado: su activación requiere revisar también `web.config`.

## Límites y validación

`DocuArchiCore/appsettings.json` sigue siendo una plantilla central; la API no lo lee automáticamente. `Testing:SenderEmail` y `Testing:RecipientEmail` son datos de planificación. El remitente real se obtiene de `ra_email_configuracion_empresa` para la empresa autenticada.

Se aprobaron 12 pruebas de carga, prioridad, diagnóstico y registro del Worker; la API compiló con cero errores y advertencias existentes. No se inició consumo Azure ni se enviaron correos. Faltan los valores reales Azure y la validación controlada del entorno antes de activar. Las 49 tareas completas y 14 pendientes se mantienen.

Evidencia sanitizada: [preservación de configuración](Evidencias/private-configuration/configuration-separation-check.json) y [pruebas](Evidencias/private-configuration/private-configuration.trx).
