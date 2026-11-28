# Publicación local con configuración Production

Continuación de [la configuración de Development](08-Configuracion-Local-Jwt.md). Conserva como antecedente el [mecanismo privado de SCRUM-246](../../../../Email/Despacho/Core/SCRUM-246-worker-procesamiento-asincrono/12-Configuracion-Privada-IIS.md); esta corrección usa la carga JSON estándar de ASP.NET Core y no cambia ese mecanismo.

## Causa comprobada

El commit API `3518804d76e181da03aaa0a2452e2dd0190a46e2`, del 16 de noviembre de 2026, retiró JWT y las tres conexiones MySQL de appsettings y web.config. El paquete anterior y la instalación IIS contenían los valores vacíos. La corrección con User Secrets resolvía Development; Production no carga automáticamente ese almacén. El arranque Program.cs y su extensión de configuración no habían cambiado respecto del baseline anterior a SCRUM-488.

## Corrección autorizada

Se creó `DocuArchi.Api/appsettings.Production.json` con seis parámetros privados: Jwt:Key, Jwt:Issuer, Jwt:Audience y ConnectionStrings:MySqlConnection_DA/WF/WFR. Se tomaron del almacén local ya verificado, conservando su clave y sin recuperar credenciales históricas ni generar otra clave. Si existía un perfil, el procedimiento conservaba sus valores no vacíos. Se respaldó .gitignore antes del cambio; la ubicación queda en la evidencia sanitizada.

La API usa su carga estándar para Production. El SDK Web incluye el perfil en la publicación sin cambios a Program.cs, csproj, web.config ni appsettings existentes. El único cambio versionable en API de esta corrección es `/appsettings.Production.json` en .gitignore; se verificó su exclusión. El perfil contiene credenciales y permanece únicamente en el equipo y en el paquete de despliegue. No se debe agregar a Git ni adjuntar a evidencias. Una clonación nueva necesitará su propia configuración privada.

Comando ejecutado con salida cero:

```powershell
dotnet publish D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api\DocuArchi.Api.csproj -c Release -o C:\publis\publis
```

El paquete queda preparado en `C:\publis\publis`. Para el reemplazo de IIS se debe copiar el contenido completo, incluido `appsettings.Production.json`, deteniendo previamente la aplicación para evitar archivos bloqueados. Este trabajo no realizó la copia, ni modificó ni recicló IIS. El mismo comando volverá a incluir el perfil local mientras exista en el proyecto. Los tokens emitidos con una clave anterior a la corrección local de Development requieren iniciar sesión nuevamente.

## Evidencia y límites

- [Preparación sanitizada](evidencias/configuracion-production.json): seis parámetros completados, exclusión de Git, preservación de archivos existentes y copia previa.
- [Prueba del paquete](evidencias/prueba-production-publicada.json): Production, perfil fuente/publicado idéntico y seis DLL del host idénticos a los publicados. JWT configurado, HTTP 401 sin token, SELECT 1 satisfactorio en DA/WF/WFR y GET real de empresas HTTP 200 con una empresa.
- Comando de comprobación local: `dotnet run --project .tmp/scrum488-production-check/ProductionCheck.csproj -c Release --no-restore -p:WarningLevel=0 -p:NuGetAudit=false -- D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore C:\publis\publis`. El harness y su salida se conservan en .tmp, excluido de Git. No es una tarea nueva de CI.

El host de comprobación ejecutó Program real en Kestrel con ContentRoot del paquete y Environment Production, sin reemplazos JWT/MySQL ni carga de User Secrets. Desactivó únicamente jobs ajenos al diagnóstico y redirigió rutas de ejecución a .tmp para evitar procesamiento de fondo. No creó filas ni documentos ni envió correos. No acredita identidad/permisos del AppPool, funcionamiento de todos los módulos ni ejecución real en IIS. La publicación conserva advertencias NuGet de dependencias existentes.

No se modificaron métodos C# de producción, contratos HTTP ni manejo de errores en esta corrección: LEG y las pruebas de cambios de contrato ERR no agregan alcance. La evidencia documental es esta comparación de configuración y ejecución; no acredita por sí sola DOC-01 a DOC-08 del conjunto SCRUM-488. Tampoco completa las modalidades de datos reales pendientes ni el cierre/revisión/manifiesto/checkpoint final de la implementación principal.
