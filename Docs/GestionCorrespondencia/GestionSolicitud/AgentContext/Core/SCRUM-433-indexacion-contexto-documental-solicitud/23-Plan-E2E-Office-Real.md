# E2E Office sobre documento real existente

Caso confirmado por login normal y HTTP200 en [22-Seleccion-Office-Real.md](22-Seleccion-Office-Real.md): lector136, documento8019/CORRESPO, radicado1700456703153, ruta9/tarea505, modoWORKFLOW_INBOX. Archivo DIG00008019.DOC,292.864bytes, SHA256`3d9348d3bbdfc1a24da1f1c2c5054e963690f704ff3a4c7412f4ab9867e599cd`. El inventario completo incluye el XML existente FXL00008019.xml,1000bytes, hash33d5fd0971a3fa3b77ff1db87b4593dd611c0decca55fa5d1df3247bd6626e4f. No se crea ni modifica. PAG=1 es metadata legacy, sin afirmar una página física Office.

Reutiliza el runner509 y su extensión433, login/HTTP, frame nativo del indexador, snapshots SQL, hashes de originales, restauración y host propio. Se agrega selecciónOffice con un único documento y scope nuevo; no cambia la producción C# para preparar un positivo.

```powershell
node Tools/e2e-agent/run-scrum509-existing-data.cjs --live --authorized-shared-test --scrum433 --office
```

Recorrido esperado: contexto autorizado→política propia→IndexarContextoSolicitudAsync→demanda durable exacta8019→worker Office existente con dispatcher/backfill comunes→texto/artefactos/referencias→reconciliación automática del índice→replay y reutilización con política desactivada. La admisión inicial usa el frame interno con JWT de login normal validado. No se crea otro endpoint ni extractor.

El perfil Office existente legacy-office-conversion-default usa engine3/LibreOfficeHeadless, con extracción/conversión habilitadas; ejecutable instalado. El núcleo común valida políticas mediante ra_ocr_profile_config: el runner conserva un perfil común existente aprobado (pdf-scanned-or-corrupt-default/engine1) y declara esta dependencia. Ese perfil no convierte DOC en PDF ni sustituye la selección Office por extensión. No se crea un perfil OCR para DOC ni se modifica configuración global.

StorageProcessingBackfillPreparation requiere XML y después solicita un perfil OCR que coincida con la extensión. El XML existe; la primera inspección parcial no lo incluyó en el fixture y el guard de originales detuvo el primer intento antes del login. Se corrigió solo ese inventario. No existe perfil OCR para DOC, aunque el perfil Office es válido. Se ejecuta el recorrido para observar la respuesta real; no se alteran originales, se omiten validaciones productivas ni se denomina PASS a una extracción que no ocurrió. Un fallo de preparación se conserva con sus tablas/código y detiene la espera sin dejar un supuesto pending infinito.

Límites: un documento, lote1, máximo15minutos, hostOffice/aliasDA y scope propio; hostOCR deshabilitado. Comprobar colas ajenas vacías antes de arrancar y durante el recorrido. No consumir trabajos Office de otro scope. Políticas y pausa se restauran; host propio se detiene; fingerprints de filas previas y hashes de originales deben coincidir. Se conservan auditoría y filas derivadas propias, sin DDL ni cambios de negocio/permisos/asignaciones.

Evidencias: carpeta nueva en Evidencias/E2E-Completo-Datos-Existentes, comandos y fuentes vigentes, entrada/salida del indexador y HTTP reales sanitizados, tablas antes/después y demanda/backfill observados. El texto privado no se publica. Este caso valida Office de un archivo; no acredita la variante multiarchivo ni las invalidaciones de negocio E2E.
