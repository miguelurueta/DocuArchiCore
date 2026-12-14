# Auditoria integral y relacion del modulo Email

Fecha: 2026-11-23. Resultado: **integracion completa pendiente de validar**. El trabajo activo esta respaldado en Git; eso no equivale a CI aprobado, merge o cierre de SCRUM-248.

## Resultado comprobado

- Siete repositorios principales sin cambios ni commits pendientes en sus ramas activas al iniciar esta auditoria.
- Seis manifiestos historicos revisados: sus 42 referencias de repositorio existen y son alcanzables desde referencias remotas. Todos los manifiestos anteriores a SCRUM-248 apuntan a commits contenidos en main. Los dos commits de SCRUM-248 permanecen correctamente en sus ramas borrador.
- Seis commits exclusivamente locales en ramas historicas: cuatro Core, uno API y uno Repository. Se inspeccionaron sus diferencias; la funcionalidad de los dos commits de codigo ya esta incorporada y ampliada. Los cuatro commits documentales son antecedentes sustituidos, no actualizaciones que deban aplicarse sobre main.
- Respaldos: 561/561 archivos conservan su SHA256; 415/415 archivos previamente clasificados como publicados siguen coincidiendo con main, normalizando unicamente LF/CRLF.
- Build de la solucion: cero errores, 310 advertencias en esta ejecucion completa. No confundir con las 38 advertencias del build incremental anterior.
- Suite completa actual: **335 casos: 317 correctos, 13 fallidos documentales y 5 omitidos**. Las cinco omisiones corresponden a MySQL/Docker o HTTP/base viva optativos; sus escenarios no se presentan como aprobados por esta ejecucion. El TRX y su hash se conservaron.
- Las 102 pruebas focales del incremento anterior siguen siendo evidencia de ese alcance; no sustituyen la suite completa actual.
- GitHub Actions de los PR #793, #231 y #794: fallo operativo antes de iniciar pasos. Las anotaciones oficiales indican pagos fallidos o limite de gasto; no hay resultado de compilacion remota aprobado para estos HEAD.

## Cadena funcional y repositorios

El flujo normal publicado conecta Controller HTTP, servicio de despacho, persistencia Outbox/reserva/estado, publicacion Azure Service Bus, consumidor/Worker, resolver y proveedor ACS. Los adjuntos tienen su propio almacenamiento y validacion. La preparacion certificada nueva es una capacidad de Repository todavia desconectada del Worker.

| Repositorio | Responsabilidad y referencia |
|---|---|
| DocuArchi.Api | Controllers/Email/Despacho/ControladorCorreo.cs y Infrastructure/DependencyInjection/EmailServiceCollectionExtensions.cs: entrada HTTP, contexto autorizado y composicion. |
| MiApp.DTOs | DTOs/Email: contratos de solicitud/respuesta; se mantienen los contratos publicados. |
| MiApp.Models | Models/Email: Outbox, estados, idempotencia y evidencia; campos PDF/XML existentes no acreditan recepcion del acuse. |
| MiApp.Repository | Repositorio/Email y Repositorio/DataAccess: persistencia y transacciones. La preparacion de SCRUM-248 esta en PR #231. |
| MiApp.Services | Service/Email y Service/Email/Queue: casos de uso, broker, Worker y proveedores. CertimailEmailProvider mantiene CERTIMAIL_INTEGRATION_BLOCKED. |
| DocuArchiCore.Abstractions | Abstracciones transversales existentes; sin delta Email actual. |
| DocuArchiCore | Solucion, tests, documentos y coordinacion OpenSpec. PR #793 fija la dependencia Repository y conserva el alcance parcial. |

## Estado por SCRUM y prueba de integracion

| SCRUM | Funcion | Jira consultado | Git / referencia de cierre |
|---|---|---|---|
| 242 | Servicio orquestador y persistencia atomica | Finalizado | Core [#755](https://github.com/miguelurueta/DocuArchiCore/pull/755) mergeado; reutiliza implementacion integrada con 245. |
| 244 | Controller HTTP | Finalizado | Core [#715](https://github.com/miguelurueta/DocuArchiCore/pull/715) mergeado. |
| 245 | Cola y remitente empresarial | Finalizado | Core [#752](https://github.com/miguelurueta/DocuArchiCore/pull/752) y seis repositorios integrados segun closure-evidence.json. |
| 246 | Worker, Outbox durable y adjuntos | Finalizado | Core [#756](https://github.com/miguelurueta/DocuArchiCore/pull/756) mergeado. Recuperacion de herramientas separada en borrador [#794](https://github.com/miguelurueta/DocuArchiCore/pull/794). |
| 247 | Mapper, validacion, diagnostico y salud ACS | Finalizado | Core [#787](https://github.com/miguelurueta/DocuArchiCore/pull/787) mergeado. |
| 248 | Certimail: preparacion local parcial | En revision | Core [#793](https://github.com/miguelurueta/DocuArchiCore/pull/793) y Repository [#231](https://github.com/miguelurueta/MiApp.Repository/pull/231), ambos borrador. 21/43 tareas; sin transporte. |

Los seis issues no tienen relaciones explicitas en issuelinks y el campo parent consultado esta vacio. No se consultaron campos personalizados de epica ni se modifico Jira. Falta relacionar los issues conforme a la convencion del proyecto; no inferir dependencias bloqueantes solo por el orden numerico.

## Hallazgos y trabajo que falta

| Prioridad | Hallazgo | Accion concreta |
|---|---|---|
| Alta | 13 fallos de contrato documental al incorporar SCRUM-248 | Actualizar la composicion de los validadores historicos y el alcance del delta sin desactivar comprobaciones ni regenerar ciegamente inventarios antiguos. Ver detalle debajo. Repetir la suite completa. |
| Alta | CI no iniciado por facturacion/limite de gasto | El titular debe restablecer la capacidad de Actions. Despues ejecutar y verificar checks sobre los commits reales de cada PR. Sin overrides, merges ni cambios automaticos de gasto/visibilidad. |
| Media | Validacion local 247 no reproducible en esta carpeta principal | El comando falla con DOC_PATH por faltar .local/documentation-247/Azure.Communication.Email.dll; tambien hay referencias bin/Release ausentes. 248 utiliza referencias locales preparadas manualmente. Falta documentar o automatizar esos prerrequisitos para una copia limpia, sin subir DLL ni configuracion privada. La evidencia historica de 247 conserva su alcance. |
| Media | Estados historicos parecen estados vigentes | 245/tasks.md conserva un parrafo de CI bloqueado/borradores junto a tareas de merge completadas; 246/41 y 28 son instantaneas previas al cierre; 242/orchestration-state conserva pr_created aunque #755 esta mergeado. Consultar tabla y evidencias de cierre antes de interpretar esos textos. Reconciliar su estado administrativo sin reabrir implementaciones finalizadas. |
| Media | Falta vinculacion explicita entre issues Jira | Crear relaciones de trazabilidad acordes al proyecto y enlazar este mapa y los PR. Esta auditoria es de lectura; no se enviaron comentarios ni se modificaron issues. |
| Media | Dos herramientas operativas siguen solo locales | Revisar Prepare-EmailManual.ps1 y Start-EmailManual.ps1 por separado: perfiles y rutas especificos, posible activacion de Worker. No son una dependencia ausente del backend publicado; no se ejecutaron. |
| Resuelto en auditoria | Dos enlaces locales rotos por archivo de SCRUM-246 | Actualizados en 28-Reconstruccion-Remota-Final.md a la ruta archive/2026-11-18-...; se conserva el contenido historico. |
| Pendiente del contrato | Transporte y resultado Certimail | Confirmar transporte, autenticacion, sufijo, limites, identificadores y resultados; preparar destinatarios/roles, revisar escritores y unicidad, integrar Worker y recuperacion. Acuse PDF/XML requiere especificacion y alcance propios. |

### Causa concreta de los 13 fallos

Diez pruebas de EmailArchitectureDocumentationDiagramsContractTests fallan porque su compilacion Roslyn incluye RepositorioCorreo.PreparacionCertificada.cs pero omite el nuevo parcial DapperCrudEngine.PreparacionCertificada.cs. QueryOptions queda resuelto simultaneamente desde fuente y assembly y no compila ese modelo de revision. No es un error del build productivo.

Otras tres comprobaciones (SCRUM-244, SCRUM-245 y Worker SCRUM-246) comparan sus inventarios historicos con la interfaz/repositorio actuales y detectan los miembros nuevos de preparacion certificada fuera de esos inventarios. El contrato local de SCRUM-248 si los documenta. Hace falta definir una composicion documental estricta que cubra el delta y mantenga verificadas las referencias historicas. Los nueve diagramas de SCRUM-246 deben conservarse; no se cambiaron durante esta auditoria.

## Que falta subir y que falta integrar

No falta subir codigo del trabajo activo revisado: sus dos ramas estan publicadas. Falta resolver validacion completa y CI antes de integrar #793/#231; #794 sigue separado y requiere revision/CI para integrarse. Los seis objetos de commit historicos y las dos herramientas manuales siguen locales por decision de preservacion/revision; no se presentan como totalmente respaldados en GitHub ni se mezclan con 248.

Los 561 archivos preservados incluyen 82 referencias historicas, 25 evidencias locales y cinco configuraciones privadas/especificas. Eso no constituye una lista de archivos que deban subirse indiscriminadamente. Las cinco referencias descartadas de cambios 248 anteriores estan sustituidas por el cambio canonico actual. Los seis archivos recuperados para 246 ya tienen PR separado y los 21 cambios de codigo divergente conservan la version publicada revisada.

## Evidencia y limites

El [JSON de auditoria](Evidencias/20261123-auditoria-integral-email.json) conserva SHAs, PRs, estados Jira, resumen CI, pruebas, clasificacion de respaldos y hashes de los diagramas protegidos. Logs, TRX y diffs completos estan privados en .local/r/email-complete-audit/. No contiene credenciales, cuerpos o destinatarios reales.

Se inspeccionaron las carpetas principales y las ramas locales registradas; se verificaron los respaldos de reconciliacion conocidos. No es un inventario de cualquier carpeta externa o de OneDrive. No se ejecutaron envios, escrituras en DA, migraciones, cambios de Jira, reescritura de historia ni merges. No se declaran aprobados los escenarios omitidos, el entorno productivo, la entrega externa ni Certimail.
