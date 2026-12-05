# Verificación de la implementación

La aceptación usa MySQL real dentro de un contenedor exclusivo con datos sintéticos.
No se consultan datos productivos ni credenciales de la API. El esquema RBAC se
provisiona desde el SQL 01 existente; el arnés crea las dos tablas históricas mínimas.
La matriz principal utiliza la cuenta SELECT. Un caso adicional comprueba root
con y sin autorización local, los metadatos reales de su cuenta y el rechazo de
SQL recibido por HTTP. El cliente DBA del arnés
es otro proceso y otra cuenta; sus escrituras no pertenecen al runtime del asistente.

## Comandos

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File Tools/administracion-local/tests/validar-sintaxis.ps1
powershell.exe -NoProfile -ExecutionPolicy Bypass -File Tools/administracion-local/tests/diagnostico-componentes.ps1
powershell.exe -NoProfile -ExecutionPolicy Bypass -File Tools/administracion-local/tests/exportacion-componentes.ps1
node Tools/administracion-local/tests/errores-http.mjs
node Tools/administracion-local/tests/aceptacion.mjs
node Tools/administracion-local/tests/verificar-aislamiento-sdk.mjs
node Tools/administracion-local/tests/inicio-predeterminado.mjs
node Tools/administracion-local/tests/ayudas-campos.mjs
node Tools/administracion-local/tests/ayudas-casos.mjs
```

Node y Docker solo pertenecen a QA. El arnés conserva las políticas del equipo:
`Bypass` solo aplica al proceso hijo de pruebas. Requiere permiso para abrir un
listener loopback y acceder al motor Docker. Las carpetas de ejecución temporales
se escriben bajo `.tmp`; los contenedores propios se eliminan incluso ante fallo.
No se modifica la configuración de los repositorios hermanos.

Para incluir el navegador real, instalar Playwright como herramienta de QA en una
carpeta externa y establecer `ASISTENTE_QA_PLAYWRIGHT` al módulo y, opcionalmente,
`ASISTENTE_QA_CHROME` al ejecutable Chromium aprobado. No se añade package.json ni
una instalación de Node/React como requisito del operador. El comando de aceptación
registra el caso de navegador solo si esas variables se proporcionaron.

`ASISTENTE_QA_PROVIDER` permite seleccionar el DLL previamente aprobado. El arnés
registra hash y versión exactos. Su conexión a Docker usa TLS deshabilitado solo
para el fixture loopback desechable, no cambia las opciones TLS del producto.

## Cobertura y evidencia

| Alcance | Prueba/evidencia |
|---|---|
| Runtime y proveedor aprobado/rechazado | `aceptacion.mjs`: doctor positivo, hash/runtime/DLL negativos |
| Catálogo SELECT y timeout de 15 s | Lectura real, inyección como dato y `consulta-timeout.ps1` |
| Root local autorizado | Sin opt-in retorna 503; con autorización consulta y muestra readOnly false/queryOnly true; no recibe SQL libre |
| Esquema e identidad | Columna ausente, tipo incompatible, ValueNode duplicado y login ambiguo |
| Seguridad HTTP | Host/origen/CSRF, bootstrap repetido, anónimo, 64 KiB y content type |
| ERR-01..08 | `errores-http.mjs`: HttpListener real, cuatro causas y logs bajo Production |
| Causalidad interna | `diagnostico-componentes.ps1`: excepción original y secundaria separadas |
| Cadena RBAC y reservas | Plan y SQL completo con IDs aprobados; borrador en navegador |
| Ensayo y aplicación | ROLLBACK observado desde otra conexión, copia COMMIT y repetición auditada |
| Aborto del cliente | Error intermedio sin `--force`, desconexión y ausencia de escrituras confirmadas |
| Perfil compartido | Total 251 y muestra 200; exportación bloqueada sin confirmación |
| Asignación revocada | Conservación o reactivación explícita del par elegido |
| Estado posterior | Pendiente antes, coincidente después y snapshot cambiado con 409 |
| Codificación | Comillas/backslashes, NO_BACKSLASH_ESCAPES, latin1 y emoji rechazado |
| Exportación | SHA256 real, replay, traversal, staging parcial y límite de paquete |
| HTML | Cuatro recorridos por pasos, regreso/edición, revocación condicional, pestañas SQL reales, doble clic, conflicto, teclado, XSS, 320 px y estilos de la maqueta |
| Ayudas por campo | `ayudas-campos.mjs`: cobertura de campos, lectura con teclado, reservas OCR, ausencia de cambios/envíos y reflujo a 320 px |
| Guías de casos | `ayudas-casos.mjs`: cuatro operaciones, seis tipos de cambio presentes sin duplicación, estados explicados, respuestas conservadas, teclado y 320 px; prueba aislada sin HTTP/BD |
| Independencia API | Arranque con MySql.Data externo y manifiesto real ComputeFilesToPublish |

Los resultados vigentes están en `evidencias/`. El manifiesto de revisión vincula
fuentes y pruebas por hash; la revisión API está también en `architecture-review.json`
del cambio OpenSpec. Un resultado FAIL no se convierte en aprobación por existir
este documento. Consultar el resultado y los límites de cada ejecución.

`inicio-predeterminado.mjs` comprueba el arranque sin `-Configuracion`, con una
copia aislada de los scripts y configuración de ejemplo. Evita depender de
`$PSScriptRoot` durante el enlace inicial de parámetros de PowerShell 5.1.
El doctor devuelve JSON controlado sin conectarse a una base. Esta regresión
es adicional a la matriz de aceptación con configuración explícita.

La aceptación local no certifica una pantalla React, autenticación del producto,
autorización de sus APIs, otro runtime/proveedor/motor ni un ambiente de producción.
No se añaden jobs a CI. La revisión documental cubre PS/HTML/JS: no se presenta
un PASS Roslyn para esos lenguajes ni se afirma una compilación integral de la API.
