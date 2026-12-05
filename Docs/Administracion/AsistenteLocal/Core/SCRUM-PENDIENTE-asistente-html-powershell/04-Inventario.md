# Inventario revisado de fuentes

No se incorpora C# productivo. LEG-01..08 no exige XML/Roslyn para PowerShell o JavaScript; se revisan nombres y ayudas de estos lenguajes. No hay renombrado histórico.

## PowerShell

| Archivo | Función y parámetros | Responsabilidad |
|---|---|---|
| ConsultasRbac.ps1 | `Leer-ConfiguracionAsistente([string]$Ruta)` | Lee configuracion explicita sin importar secretos de la API ni de E2E. |
| ConsultasRbac.ps1 | `Comprobar-ProveedorAsistente($Configuracion)` | Comprueba runtime y hash/version del DLL aprobado sin instalar ni buscar reemplazos. |
| ConsultasRbac.ps1 | `Obtener-ConexionConfigurada($Estado, [string]$Identificador)` | Resuelve un identificador conocido y verifica aislamiento fisico declarado. |
| ConsultasRbac.ps1 | `Convertir-FalloProveedor([Exception]$Excepcion, [string]$Operacion, [switch]$Apertura)` | Traduce numeros/tipos conocidos sin extraer causas de mensajes potencialmente sensibles. |
| ConsultasRbac.ps1 | `Abrir-ConexionLectura($Estado, $Perfil)` | Abre solo el DSN externo del perfil y compara host/base, sin aceptar cambios del cliente. |
| ConsultasRbac.ps1 | `Leer-FilasCatalogo($Conexion, [string]$Sentencia, $Parametros = @{}, $Transaccion = $null)` | Ejecuta una sentencia SELECT interna y parametrizada, liberando lector y comando aun ante fallo. |
| ConsultasRbac.ps1 | `Leer-TablaRbac($Conexion, [string]$Tabla, $Transaccion)` | Lee por paginas internas unicamente tablas y columnas fijadas por el servidor. |
| ConsultasRbac.ps1 | `Leer-MetadatosLectura($Conexion, $Perfil, $Estado, $Transaccion)` | Acredita base/version y privilegios propios sin consultar contrasenas ni SHOW GRANTS. |
| ConsultasRbac.ps1 | `Leer-EsquemaRbac($Conexion, [string]$Base, $Transaccion)` | Contrasta columnas, claves y motores existentes sin crear ni reparar estructura. |
| ConsultasRbac.ps1 | `Obtener-SnapshotRbac($Estado, [string]$ConexionId, [long[]]$Identidades = @(), [string]$LoginExacto = '')` | Materializa lecturas coherentes y acotadas dentro de una transaccion breve sin locks de escritura. |
| ConsultasRbac.ps1 | `Seleccionar-PaginaRbac([object[]]$Filas, [int]$Pagina = 1, [int]$Tamano = 100)` | Devuelve una pagina con total real sin confundirla con el conjunto completo. |
| ConsultasRbac.ps1 | `Consultar-CatalogoRbac($Estado, $Solicitud)` | Valida la operacion publica y devuelve solo su proyeccion de lectura permitida. |
| Diagnostico.ps1 | `Lanzar-FalloAsistente([string]$Codigo, [string]$Etapa = '', [string]$Operacion = '', [Exception]$Causa = $null)` | Crea un fallo controlado conservando la causa solo en memoria. |
| Diagnostico.ps1 | `Obtener-FalloControlado([Exception]$Excepcion)` | Busca la causa controlada entre envoltorios sin examinar mensajes del proveedor. |
| Diagnostico.ps1 | `Agregar-FalloSecundario([Exception]$Principal, [Exception]$Secundario)` | Conserva una causa de limpieza separada de la causa principal, sin registrarla cruda. |
| Diagnostico.ps1 | `Convertir-AObjetoSimple($Valor)` | Normaliza JSON y valores de proveedor a diccionarios y arrays sin perder null o booleanos. |
| Diagnostico.ps1 | `Convertir-AJsonAsistente($Valor)` | Serializa el contrato local o el snapshot con orden estable. |
| Diagnostico.ps1 | `Obtener-HuellaAsistente($Valor, [switch]$Bytes)` | Calcula SHA256 de bytes o de JSON canonico para ligar revision y evidencia. |
| Diagnostico.ps1 | `Obtener-SecretoAsistente()` | Genera un secreto criptografico de 256 bits para una sesion local. |
| Diagnostico.ps1 | `Comparar-SecretoAsistente([string]$Esperado, [string]$Recibido)` | Compara secretos sin detener la comparacion en el primer caracter distinto. |
| Diagnostico.ps1 | `Comprobar-ClavesAsistente($Objeto, [string[]]$Permitidas, [string[]]$Obligatorias = @())` | Rechaza campos desconocidos y ausencias sin imprimir datos del solicitante. |
| Diagnostico.ps1 | `Obtener-NumeroAsistente($Valor, [long]$Minimo = 1, [long]$Maximo = 2147483647)` | Valida enteros JSON reales dentro del rango del contrato. |
| Diagnostico.ps1 | `Obtener-TextoAsistente($Valor, [int]$Maximo, [switch]$Vacio)` | Valida texto acotado sin controles y conserva su significado funcional. |
| Diagnostico.ps1 | `Crear-RespuestaAsistente($Datos, [string]$SolicitudId, [string]$Etapa, [string]$Operacion, [Exception]$Excepcion = $null)` | Construye exito o error publico usando exclusivamente diagnostico controlado. |
| Diagnostico.ps1 | `Registrar-OperacionAsistente([string]$Archivo, $Respuesta, [double]$DuracionMs, $UsuarioId = $null, [Exception]$Excepcion = $null)` | Registra solo metadatos controlados, nunca parametros, SQL o mensajes de excepcion. |
| InformesHtml.ps1 | `Crear-InformeHtmlRbac($Plan)` | Produce un reporte estatico autonomo con datos codificados y limites de la verificacion. |
| PaquetesSql.ps1 | `Crear-ReferenciaRbac([ValidateSet('adm_perfil','adm_permiso','ra_menu_principal')][string]$Tabla, [string]$Codigo)` | Representa una FK por codigo estable para resolver IDs autogenerados dentro del SQL. |
| PaquetesSql.ps1 | `Obtener-RegistrosPlan($Plan)` | Compone todas las filas y relaciones del plan sin usar sustituciones de scripts anteriores. |
| PaquetesSql.ps1 | `Convertir-ValorSqlRbac($Valor, [string]$VersionServidor)` | Codifica valores como hex UTF-8 o referencias de servidor, sin depender de escapes SQL. |
| PaquetesSql.ps1 | `Crear-PredicadoFilaRbac($Campos, [string]$VersionServidor, [string[]]$Excluir = @())` | Compara valores exactos y null de una fila usando solo identificadores controlados. |
| PaquetesSql.ps1 | `Crear-CondicionesSnapshotSql($Plan, [object[]]$Registros)` | Protege el estado previo y permite un replay equivalente sin perder auditoria ni tolerar cambios ajenos. |
| PaquetesSql.ps1 | `Crear-SqlEnsayoRbac($Plan)` | Produce un ensayo completo condicionado, idempotente y terminado en ROLLBACK para revision DBA. |
| PaquetesSql.ps1 | `Crear-SqlVerificacionRbac($Plan)` | Genera comprobaciones SELECT de las mismas claves logicas sin DML ni datos privados ajenos. |
| PaquetesSql.ps1 | `Resolver-ValorRegistroActual($Valor, $Snapshot)` | Resuelve referencias de un registro esperado contra el snapshot posterior. |
| PaquetesSql.ps1 | `Comparar-PlanAplicadoRbac($Estado, $Sesion, $Solicitud)` | Distingue datos pendientes/coincidentes/divergentes por lecturas reales, sin declarar funcionalidad E2E. |
| PaquetesSql.ps1 | `Exportar-PaqueteRbac($Estado, $Sesion, $Solicitud)` | Revalida revision/snapshot y publica un paquete atomico en una raiz local, nunca aplica SQL. |
| PlanRbac.ps1 | `Buscar-RegistroCodigo([object[]]$Filas, [string]$Campo, [string]$Codigo)` | Resuelve un codigo inequívoco y detecta diferencias de mayusculas o duplicados. |
| PlanRbac.ps1 | `Comprobar-CodigoRbac($Valor, [ValidateSet('perfil','permiso','nodo')][string]$Tipo)` | Valida identificadores de perfil, permiso o nodo sin permitir SQL arbitrario. |
| PlanRbac.ps1 | `Comprobar-TextoDestino($Snapshot, [string]$Tabla, [string]$Columna, [string]$Texto)` | Comprueba longitud y representabilidad del valor en la columna real antes de generar SQL. |
| PlanRbac.ps1 | `Crear-NodoMenuPropuesto($Solicitud, $Snapshot)` | Construye los veinte campos del nodo usando solo valores validados y constantes de servidor. |
| PlanRbac.ps1 | `Comprobar-PadreAdministrativo([object[]]$Menu, [string]$Codigo)` | Exige un contenedor ADM bajo Administrador y detecta ciclos sin deducir permisos del cliente. |
| PlanRbac.ps1 | `Agregar-PermisoPlan($Modelo, $Snapshot, [string]$Codigo, [string]$Origen, [string]$Nombre, [switch]$Preset)` | Reutiliza un permiso activo o propone un codigo nuevo de menu sin inventar autorizacion API. |
| PlanRbac.ps1 | `Crear-ModeloPlanRbac($Solicitud, $Snapshot)` | Normaliza los cuatro recorridos y compara sus relaciones con el snapshot real. |
| PlanRbac.ps1 | `Crear-PlanRbac($Estado, $Sesion, $Solicitud)` | Liga una propuesta validada a snapshot, sesion y vencimiento, sin escribir en la base. |
| PlanRbac.ps1 | `Obtener-PlanPublico($Plan)` | Proyecta un plan explicable sin exponer el snapshot completo ni rutas del servidor. |
| PlanRbac.ps1 | `Obtener-PlanSesion($Estado, $Sesion, [string]$PlanId, $Revision, [switch]$PermitirVencido)` | Rechaza planes ajenos, vencidos o de revision diferente sin revelar su contenido. |
| PlanRbac.ps1 | `Releer-SnapshotPlan($Estado, $Plan)` | Consulta los mismos actores y catalogos para detectar cambios antes de exportar o verificar. |
| ServidorLocal.ps1 | `Leer-CuerpoAsistente($Peticion)` | Lee JSON UTF-8 acotado antes de consultar datos o crear paquetes. |
| ServidorLocal.ps1 | `Obtener-SesionAsistente($Estado, $Peticion)` | Resuelve una cookie opaca y expira la sesion tras treinta minutos de inactividad. |
| ServidorLocal.ps1 | `Resolver-PeticionAsistente($Estado, $Contexto)` | Despacha un contrato cerrado despues de comprobar Host, origen, sesion y CSRF. |
| ServidorLocal.ps1 | `Iniciar-ServidorAsistente($Estado)` | Mantiene un listener exclusivo loopback y lo cierra incluso ante interrupcion. |

## Interfaz JavaScript

El único archivo es `Tools/administracion-local/asistente.html`, sin compilador. `solicitar` valida HTTP/envelope; `ejecutar` evita doble envío; `invalidar` descarta revisión; `construirSolicitud` limita campos por recorrido; `cargarCatalogos` pagina hasta el total; `pintarPlan` y `textoArbol` usan textContent y nodos DOM para datos variables. Los controladores de buscar, preparar, exportar y verificar consumen el contrato local. No hay innerHTML con datos, almacenamiento local ni eval.

### Funciones principales del asistente guiado

| Función | Parámetros | Declaración |
|---|---|---|
| `solicitar` | `ruta,datos` | Asíncrona; retorno dinámico |
| `construirSolicitud` | `Sin parámetros` | Retorno dinámico |
| `agregarOpcion` | `destino,valor,texto` | Retorno dinámico |
| `actualizarAyudaCaso` | `Sin parámetros` | Retorno dinámico |
| `actualizarAyudaCambios` | `Sin parámetros` | Retorno dinámico |
| `instalarAyudasCampos` | `Sin parámetros` | Retorno dinámico |
| `secuenciaPasos` | `Sin parámetros` | Retorno dinámico |
| `actualizarControles` | `Sin parámetros` | Retorno dinámico |
| `mostrarError` | `error` | Retorno dinámico |
| `ejecutar` | `accion` | Asíncrona; retorno dinámico |
| `pintarNavegacion` | `Sin parámetros` | Retorno dinámico |
| `mostrarPaso` | `foco=false` | Retorno dinámico |
| `invalidar` | `Sin parámetros` | Retorno dinámico |
| `actualizarContexto` | `Sin parámetros` | Retorno dinámico |
| `consultarTodo` | `operacion,parametros={}` | Asíncrona; retorno dinámico |
| `cargarCatalogos` | `Sin parámetros` | Asíncrona; retorno dinámico |
| `buscarIdentidad` | `operador=false` | Asíncrona; retorno dinámico |
| `pintarUbicacion` | `Sin parámetros` | Retorno dinámico |
| `comprobarCamposPaso` | `clave` | Retorno dinámico |
| `consultarAsignacion` | `Sin parámetros` | Asíncrona; retorno dinámico |
| `avanzar` | `Sin parámetros` | Asíncrona; retorno dinámico |
| `textoArbol` | `nodos` | Retorno dinámico |
| `pintarPlan` | `datos` | Retorno dinámico |
| `mostrarArchivo` | `archivo` | Asíncrona; retorno dinámico |
| `exportarPaquete` | `Sin parámetros` | Asíncrona; retorno dinámico |

`secuenciaPasos` calcula las etapas; `mostrarPaso` y `pintarNavegacion` conservan los controles DOM. `comprobarCamposPaso` valida antes de avanzar; `consultarAsignacion` determina la pregunta de revocación. `mostrarArchivo` obtiene los archivos generados por IDs y muestra texto; `exportarPaquete` abre sus pestañas. Los callbacks y las funciones locales del árbol se revisan en la fuente. No se presenta esto como inventario semántico Roslyn.

## Límites de la revisión

El manifiesto registra hashes de las fuentes efectivamente revisadas. Los casos de navegador y HTTP se ejecutan sobre servidor PowerShell real. ComputeFilesToPublish valida exclusión de publicación con NoBuild; no equivale a una compilación integral. Los cuatro diagramas representan componentes, secuencia, decisiones y relaciones de esta implementación, sin modificar documentación histórica.
