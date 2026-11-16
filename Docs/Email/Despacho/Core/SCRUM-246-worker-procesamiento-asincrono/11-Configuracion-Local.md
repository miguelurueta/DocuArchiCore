# Configuración de dependencias locales — 2026-11-13

Se preparó el equipo del usuario como entorno de pruebas. La configuración privada está en `.local/email-tests/email.local.json`, ignorada por Git. Contiene credenciales nuevas del MySQL local; no copiar su contenido a documentación, chat, PRs ni OneDrive. No se cambiaron appsettings habituales y la API no carga este perfil automáticamente.

| Dependencia | Estado verificado |
|---|---|
| ClamAV/ClamD | Portable 1.4.6 LTS, en 127.0.0.1:33310; no instalado como servicio de Windows. |
| Paquete | Descargado del sitio oficial, firma PGP válida y huella de la clave contrastada con la publicada en la página oficial. Huella: 5BADCA2665EF59DCF8A23D8B707F0DB480836771. |
| Firmas antivirus | FreshClam descargó y validó daily/main/bytecode. Requiere actualizar de nuevo antes de sesiones futuras; no se configuró un actualizador automático. |
| Prueba limpia | El adaptador ClamAvEmailAttachmentScanner analizó correctamente un PDF sintético en memoria. |
| Control de detección | ClamD detectó el patrón inofensivo estándar EICAR enviado en memoria por INSTREAM; no se escribió un archivo EICAR en disco ni se usaron documentos reales. |
| Almacenamiento | Carpeta exclusiva `.local/email-tests/attachments`; escritura, flush y lectura comprobadas con un archivo propio, eliminado tras verificarlo. No se acredita un volumen distribuido ni backup. |
| MySQL | Instancia independiente 8.0.45 en 127.0.0.1:33460, base email_s246_local, alias email_local, usuario con permisos de datos sobre esa base. |
| Esquema | Fixtures sintéticos, incluida empresa mínima de pruebas, tablas Email y migración de adjuntos. Metadatos verificados con el usuario local. DA y MySQL51 no se modificaron. |
| Flags | Adjuntos y broker deshabilitados. Retención pendiente y borrado automático desactivado. |

El binario MySQL reutilizado reside en la instalación temporal de pruebas existente. Si se elimina esa carpeta temporal, hay que reprovisionarlo; no se afirma una instalación de Windows permanente. Los dos procesos permanecen iniciados para las pruebas locales. Tras reiniciar el equipo deben arrancarse con el script proporcionado.

## Uso

Desde la raíz de DocuArchiCore:

```powershell
& ./Tools/email-attachments-ops/Start-LocalEmailDependencies.ps1

dotnet Tools/email-attachments-ops/bin/Debug/net10.0/EmailAttachmentOps.dll --config .local/email-tests/email.local.json --alias email_local --check-db --check-scanner

& ./Tools/email-attachments-ops/Stop-LocalEmailDependencies.ps1
```

El script de inicio es idempotente y fue ejecutado con los procesos ya iniciados. El de parada verifica PID, ejecutable y fecha de inicio para rechazar procesos ajenos; su sintaxis se validó. No se ejecutó la parada al terminar esta configuración. Ambos scripts evitan registrar servicios o habilitar envíos.

Para actualizar firmas antes de otra sesión, usar el freshclam.exe portable con `--quiet --config-file=.local/email-tests/freshclam.conf`. Las rutas de los archivos de configuración ClamAV usan el formato nativo de Windows.

## Evidencia y límites

[Preflight sanitizado](Evidencias/local-configuration/preflight.json), [manifiesto](Evidencias/local-configuration/manifest.json), [verificación de instalación](Evidencias/local-configuration/clamav-installation.json), [regresión scanner](Evidencias/local-configuration/scanner-regression.trx): 5 aprobadas, 0 fallidas. La herramienta operativa compila; se corrigió una llamada del fixture nativo para pasar CancellationToken explícitamente.

No se declaró readyToActivate: faltan Azure Service Bus/ACS exclusivos de pruebas y secretos configurados de forma privada, política de conservación/limpieza, validación de la API/consumidores con el nuevo perfil y destinatario autorizado. La integración documental por trámite sigue diferida. Estas verificaciones no representan recepción real ni detección exhaustiva de malware.

La configuración local avanza 9.10/10.4/10.5, pero sus criterios operativos completos siguen abiertos. No se incrementa artificialmente el número de tareas terminadas.

Fuentes oficiales del paquete y configuración: [ClamAV](https://www.clamav.net/downloads), [configuración](https://docs.clamav.net/manual/Usage/Configuration.html), [actualización de firmas](https://docs.clamav.net/manual/Usage/SignatureManagement.html).
