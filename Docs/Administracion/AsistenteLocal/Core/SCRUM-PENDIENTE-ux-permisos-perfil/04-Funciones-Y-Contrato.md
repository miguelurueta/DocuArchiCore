# Contrato e inventario incremental

## POST /local/perfiles/catalogo

Nueva ruta del mismo HttpListener. Mismas restricciones loopback/Host/origen, sesión, CSRF, JSON y límites de cuerpo. No autentica al responsable como usuario del producto. Autorización de DB y aislamiento se verifican por conexión aprobada. No acepta host, DSN, tablas, columnas ni SQL del cliente.

Todos los campos son obligatorios; cadenas vacías expresan ausencia de filtro:

```json
{"connectionId":"destino","perfilCodigo":"ADMINISTRADOR","page":1,"pageSize":25,"buscar":"consulta","modulo":"","estado":"activo"}
```

| Campo | Validación / significado |
|---|---|
| connectionId | Identificador aprobado, texto hasta60 |
| perfilCodigo | Código existente administrable, hasta80; vacío explora para crear perfil y todas las relaciones son ausentes; ADMIN_SEGURIDAD_RBAC excluido |
| page / pageSize | Enteros1..100000 /1..200, UI25 |
| buscar | Hasta120, una línea; búsqueda por código/nombre/módulo/descripción; sin distinguir mayúsculas/acentos mediante utf8_general_ci, `%`, `_` y `=` literales escapados |
| modulo | Hasta80, vacío todos; coincidencia binaria del valor de catálogo |
| estado | activo, ausente o inactivo: estado de relación, separado de activo del catálogo |

HTTP200 conserva `success/message/data/errors/meta` y RequestId. data contiene items(codigo,nombre,descripcion,modulo,activo,estado), total filtrado, page/pageSize, perfil o null, conteos globales por estado, modulos globales, auditoriaDisponible y limiteCambios100. El catálogo incluye solo prefijo ADM_ y excluye ADM_RBAC_; permisos del catálogo inactivos permanecen visibles pero no seleccionables. Conteos muestran estado consultado, no descuentan la propuesta sin aplicar. Pendientes se calcula en navegador con un Map de hasta100 registros.

SELECTs parametrizados usan perfil local, LEFT JOIN de relaciones, agregaciones y LIMIT/OFFSET con orden binario por código. RepeatableRead breve cubre perfil/conteos/módulos/total/página. La comprobación de esquema de auditoría posterior usa lector existente y no descarga eventos; es informativa y vuelve a comprobarse en el plan. No se consultan membresías ni se materializa snapshot completo para explorar permisos. El listado de perfiles aún reutiliza /local/perfiles/consultas: su comportamiento y contrato previos se conservan.

Errores:400 entrada/estado/página/campo ajeno inválido,403 sesión/CSRF/origen/capacidad reservada,405 método,409 perfil inexistente o conflicto del plan,503 proveedor/configuración/esquema según catálogo existente,504 timeout,500 fallo desconocido. `message` conserva significado funcional; errores[].Code/UserMessage y meta.RequestId/Metadata(Stage,Operation,TechnicalCode,TechnicalDetail) reutilizan Diagnostico. Desconocido no inventa causa ni expone mensaje crudo; cierres secundarios no reemplazan la primaria. Auditoría ausente genera borrador no aplicable en planes y exportación409, no un éxito de escritura.

## Inventario

Repositorio DocuArchiCore; clase/interfaz/constructores: No aplica. No C# productivo modificado, LEG-01..08 no aplica. Tipos JS describen ejecución, no un contrato de DTO compilado. Se contrasta manualmente código PS/JS, casos y diagramas; no se declara validación Roslyn.

| Repo | Tipo | Ruta relativa | Clase/interfaz | Nombre exacto | Parámetros/tipos | Retorno | Descripción y dependencias |
|---|---|---|---|---|---|---|---|
| DocuArchiCore | Nueva PS | Tools/administracion-local/src/PerfilesRbac.ps1 | No aplica | Consultar-CatalogoPermisosPerfil | Estado:objeto, Solicitud:objeto | Objeto paginado | Validación cerrada, conexión aprobada, lector/esquema/versión/privilegios, transacción y SELECT de página; Leer-AuditoriaPerfil, Convertir-FalloProveedor, Agregar-FalloSecundario |
| DocuArchiCore | Modificada PS | Tools/administracion-local/src/ServidorLocal.ps1 | No aplica | Resolver-PeticionAsistente | Estado:objeto, Contexto:objeto | Escribe HTTP en Contexto | Ruta POST de catálogo con etapa perfiles/operación explorar-permisos y mismo envelope |
| DocuArchiCore | Modificada JS | Tools/administracion-local/perfiles.js | No aplica | ejecutar, actualizarCondiciones | tarea:function; ninguno | Promise; undefined | Busy/error/controles de todas las vistas, sin doble solicitud concurrente |
| DocuArchiCore | Nuevas/modificadas JS | Misma | No aplica | confirmarDescarte, limpiarConsulta, consultar, cargarPerfil, consultarPagina | Ninguno | boolean; undefined; Promise | Descarte explícito, cargas de contexto, consulta paginada sin descargar catálogo entero |
| DocuArchiCore | Nuevas JS | Misma | No aplica | normalizar, filasPendientes, filasVisibles, administrable | t:string; ninguno; ninguno; p:objeto | string; objeto[]; objeto[]; boolean | Búsqueda local de pendientes, proyección de página y elegibilidad |
| DocuArchiCore | Nuevas/modificadas JS | Misma | No aplica | actualizarControles, renderizarPermisos, actualizarResumen, prepararLote | Ninguno | undefined | Tabla con textContent, contadores, checkbox de página, lote100 atómico local, deshacer |
| DocuArchiCore | Nueva JS | Misma | No aplica | cambiarVista | nueva:string | Promise | Reinicia página/selección; conserva Map de cambios y filtros |
| DocuArchiCore | Modificada JS | Misma | No aplica | preparar | Ninguno | Promise | Proyecta únicamente permisoCodigo/accion/estadoEsperado, sin datos de presentación en contrato previo |
| DocuArchiCore | Estado/eventos JS | Misma | No aplica | vista, pagina, total, conteos, seleccionados, operacionCargada, tamanoPagina, limiteCambios; handlers DOM | string/number/objeto/Set; eventos | Estado/DOM | Navegación, búsqueda Enter, filtros/lotes/deshacer/descarte y beforeunload; Map cambios ahora conserva permiso para revisión local |

Contexto: ConsultasRbac/Diagnostico/PaquetesSql/PlanRbac/InformesHtml y DDL existente. Sin cambios a modelos C#, catálogos globales ni ejecución SQL. Ayuda HTML actualizada en su sección existente. Funciones de revisión/exportación permanecen como estaban: el inventario anterior documenta su contrato completo.
