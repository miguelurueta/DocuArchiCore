# Contrato HTTP e inventario incremental

## Contrato aditivo

POST /local/paquetes conserva `{planId,revision,fingerprint,confirmaciones}` y HTTP201/envelope vigente. Validaciones, snapshot/relectura, impacto, sesión/CSRF/origen y límites10MiB siguen activos. Cada plan guarda un paquete inmutable; reintento equivalente conserva packageId y eventos. files agrega `{fileId:"aplicacion",nombre:"02-aplicacion.sql",mediaType:"text/plain",sha256,bytes}` a los cinco anteriores. manifiesto.json declara templateVersion3 y5 entradas de contenido (el propio manifiesto es el sexto archivo y no se incluye a sí mismo).

GET /local/paquetes/{packageId}/archivos/{fileId} admite ahora aplicacion además de prevalidacion/resumen/ensayo/verificacion/manifiesto. Conserva Host/origen/loopback, cookie de sesión propietaria, hash antes de descarga, Content-Disposition attachment, text/plain UTF-8 y X-Request-Id. No exige CSRF en GET, pero POST sí. No acepta rutas o SQL arbitrarios. Archivo no listado (incluido paquete legado sin aplicacion)404; sin sesión401; origen ajeno403; método405; hash distinto409; fallo IO desconocido500 sanitizado. No existe endpoint de ejecutar/aplicar DML.

ERR-01..08 aplica por cambio explícito al contrato HTTP y a la resolución de ausencia de archivo. Se conserva significado de message, Code/UserMessage, meta.RequestId y Metadata(Stage,Operation,TechnicalCode,TechnicalDetail). Causa conocida usa catálogo controlado; desconocidos null sin ex.Message ni datos sensibles. Cierres/staging secundarios se distinguen de causa primaria. Evidencia observa HTTP Production, logs correlacionados y exportación real, no solo listas de campos.

## Inventario

Repo DocuArchiCore. Clase/interfaz/constructores: No aplica. No C# nuevo/modificado: LEG no aplica. Contraste manual PS/JS/HTML con los símbolos siguientes; no inventario Roslyn.

| Repo | Tipo | Ruta relativa | Clase/interfaz | Nombre exacto | Parámetros/tipos | Retorno | Descripción y dependencias |
|---|---|---|---|---|---|---|---|
| DocuArchiCore | Nueva PS | Tools/administracion-local/src/PaquetesSql.ps1 | No aplica | Crear-SqlOperacionRbac | Plan:objeto, Modo:string ValidateSet ensayo/aplicacion | string | DML común por Obtener-RegistrosPlan, predicados/literales tipados, identidad del plan; terminador controlado |
| DocuArchiCore | Nueva PS | Misma | No aplica | Crear-SqlAplicacionRbac | Plan:objeto | string | Delega modo aplicacion; termina COMMIT |
| DocuArchiCore | Modificada PS | Misma | No aplica | Crear-SqlEnsayoRbac | Plan:objeto | string | Wrapper compatible modo ensayo; termina ROLLBACK |
| DocuArchiCore | Modificada PS | Misma | No aplica | Crear-SqlPrevalidacionRbac | Plan:objeto | string | Misma validación e inicio de transacción; instrucciones para una alternativa02 |
| DocuArchiCore | Modificada PS | Misma | No aplica | Exportar-PaqueteRbac | Estado, Sesion, Solicitud:objetos | objeto paquete | Revalida y publica ambos modos con hash/tamaño y manifiesto3; conserva staging, límites y errores primarios/secundarios |
| DocuArchiCore | Modificada PS | Tools/administracion-local/src/ServidorLocal.ps1 | No aplica | Resolver-PeticionAsistente | Estado, Contexto:objetos | Escribe respuesta HTTP | Enum aplicacion y chequeo descriptor único antes de leer; ausencia404 incluso en paquete legado |
| DocuArchiCore | Modificada PS | Tools/administracion-local/src/InformesHtml.ps1 | No aplica | Crear-InformeHtmlRbac | Plan:objeto | HTML string | Instrucciones de ambas alternativas y repetición de00; sin edición manual |
| DocuArchiCore | Contenido/DOM JS | Tools/administracion-local/perfiles.js,plantillas.js | No aplica | perfilPaquete, portablePaquete | No aplica | DOM | Instrucciones visibles; bucles de archivos existentes aceptan nuevo descriptor sin alterar peticiones |
| DocuArchiCore | Modificada JS | Tools/administracion-local/asistente.html | No aplica | exportarPaquete | Ninguno | Promise | Etiquetas de prevalidacion/aplicacion en recorrido local; descarga con mostrarArchivo existente |
| DocuArchiCore | Ayuda JS/HTML | Tools/administracion-local/ayuda-campos.js,ayuda-perfiles.html | No aplica | archivos; sección archivos | array de pares texto; DOM | texto/DOM | Inventario de seis archivos, pasos para ensayo/aplicación y selección explícita |

Fuentes documentadas: los archivos anteriores y README operativo. Contexto sin modificación: PlanRbac, AlcancePlanRbac, PerfilesRbac, ConsultasRbac, Diagnostico y DDL anterior. Excluidos métodos no tocados/repo hermanos/C#/producto: contratos previos enlazados y regresión, sin afirmar cobertura completa.

Revisión semántica: mismos registros/guardas/eventos se serializan por cada modo sin regex de reemplazo; la marca se borra antes de ROLLBACK/COMMIT, por lo que el ensayo no habilita aplicación sin nuevo00. El terminador no evade DML condicionado a la prevalidación. Error SQL requiere disciplina cliente; no se introduce handler/DDL incompatible con motores antiguos. No cambia privilegios ni instala auditoría.
