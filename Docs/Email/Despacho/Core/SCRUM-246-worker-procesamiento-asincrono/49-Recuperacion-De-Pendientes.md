# Recuperacion de herramientas pendientes de SCRUM-246

Se revisaron 561 archivos preservados durante la reconciliacion del workspace. 415 coinciden con main publicado ignorando LF/CRLF. Las diferencias restantes no se reincorporan masivamente: el inventario de decisiones conserva su trazabilidad sin copiar configuracion privada ni evidencias locales crudas.

## Cambios recuperados

- ProductionConsumerProbe: la llamada antigua pasaba ProcesadorMensajeCorreo al consumidor, que ahora recibe IServiceScopeFactory. Se recupera un ServiceProvider con handlers scoped; el consumidor crea su scope como en produccion. No cambia el contrato ni el codigo del Worker.
- Secret guard: se recuperan instalador, configuracion, hook y README; .gitattributes conserva las reglas actuales y agrega LF para el hook. No se instala automaticamente en colaboradores ni se modifica Git global.
- La configuracion local que apuntaba al hook se conserva funcional mediante una copia privada verificada durante el cambio entre ramas. La publicacion del guard no implica proteccion de GitHub ni saneamiento del historial.

## Verificacion ejecutada

Antes: dotnet build Tools/e2e-agent/azure-servicebus-probe/AzureServiceBusProbe.csproj --no-restore -v quiet falla con CS1503 en ProductionConsumerProbe.cs por incompatibilidad del argumento 2. Despues de recuperar el adaptador: exit code 0, 0 errores. Solo compilacion; no se ejecuto la sonda ni se conecto a Azure.

Guard probado con Gitleaks 8.30.1 y git staged en repositorio temporal: fixture limpia aceptada, canario sintetico de credencial bloqueado y hook previo distinto preservado por el instalador. No se utilizaron credenciales reales. Una prueba negativa del instalador finaliza con error deliberadamente; no representa fallo de la herramienta.

## Revision del codigo historico

Se mantiene la implementacion ACS de SCRUM-247 con mapper, timeout, validaciones y salud pasiva; recuperar el adaptador antiguo eliminaria esos cambios. Se conservan compatibilidad EMAIL_COMPANY_REQUIRED y sus overloads, diagnostico interno del repositorio y las pruebas nuevas. Los registros DI antiguos de Program.cs estan cubiertos en GestorDocumentalServiceCollectionExtensions. Los workflows actuales incluyen correcciones posteriores de autenticacion y rutas largas.

La documentacion y estados de tickets cerrados se conservan como referencias, sin sustituir las versiones publicadas ni sus diagramas. Los perfiles de configuracion, pruebas manuales dependientes del entorno y evidencias locales permanecen respaldados. Esto no afirma que toda referencia historica sea correcta ni publica automaticamente herramientas operativas pendientes de revision.

## Alcance de arquitectura

Delta de tooling backend; no modifica API, DTOs, proveedor, Worker, base de datos ni contratos HTTP. ERR-01..08: not_applicable para este delta. LEG-01..08 de produccion no introduce miembros afectados; el cambio de C# esta dentro de la sonda existente. DOC-01..08 se aplica con alcance de esta nota de herramientas y evidencia de compilacion; no se modifican diagramas protegidos ni se declara cierre nuevo del motor Email.

El inventario sanitizado esta en Evidencias/recuperacion-20261120/decisiones.json. Los respaldos completos permanecen privados y no se incluyen en el PR.
