# Alternativas de arquitectura para administración en múltiples destinos

Estado: **análisis y recomendación, sin implementación nueva**. Premisa corregida por el usuario: el asistente y su extensión todavía no se han desplegado en producción. Las decisiones provisionales pueden sustituirse ahora. Esta premisa no demuestra que todas las bases, usuarios y consumidores históricos de DocuArchi sean nuevos o estén vacíos.

Este análisis amplía el [análisis inicial](01-Analisis-Arquitectonico.md). El [diseño de portabilidad inicial](../../../../../openspec/changes/asistente-local-plantillas-portables-rbac/design.md) y sus 24 tareas describen una extensión acotada, no una arquitectura suficiente para el crecimiento ahora declarado. Antes de ejecutar esas tareas debe reformularse su alcance. No se presenta esta recomendación como un contrato nuevo aprobado ni como funcionalidad existente.

## 1. Conclusión arquitectónica

Recomiendo un **motor declarativo de configuración administrativa por módulos**, con catálogo versionado independiente de los destinos, plan calculado sobre cada destino y registro de instalación/verificación por destino. La interfaz HTML y el iniciador PowerShell pueden conservarse. El motor debe poder utilizarse desde comandos y desde la interfaz sin repetir sus reglas.

No se necesita un servicio central para la primera entrega. Un catálogo distribuible y operadores locales permiten instalaciones con redes o credenciales diferentes. La estructura del catálogo y los resultados debe admitir que un coordinador central lo consuma posteriormente, sin convertirse hoy en requisito para instalar cada destino.

No es necesario escribir un motor de migraciones SQL universal: hay que separar la instalación del esquema de las operaciones de configuración RBAC y de las asignaciones de personas.

## 2. Qué se contrastó en el código

Rutas relativas a la raíz del coordinador; `../` identifica repositorios hermanos leídos, sin modificaciones.

| Hallazgo | Fuente contrastada | Consecuencia de diseño |
|---|---|---|
| Perfil y permiso tienen código único e ID autogenerado | `Docs/Architecture/Administracion/Sql/01-admin-rbac-menu-base.sql`, tablas adm_perfil/adm_permiso | Los códigos sirven como identidad portable; los IDs numéricos deben resolverse localmente |
| Menú usa IdMenuPrincipal/IdPadre y conserva ValueNode | Mismo SQL; `Tools/administracion-local/src/ConsultasRbac.ps1`, ColumnasRbac | Es viable usar ValueNode como referencia lógica y traducir al modelo actual sin sustituir la tabla de menú |
| Unicidad ValueNode se comprueba en memoria; no se exige un índice único de esa columna | ConsultasRbac.ps1, Leer-EsquemaRbac/Obtener-SnapshotRbac | Leer sin duplicados no garantiza exclusión concurrente. Hay que cerrar identidad, comparación por mayúsculas y estrategia de escritura antes de automatizar |
| IDs de menú se proponen en rangos y se reservan manualmente | SQL base y `02-admin-menu-procesamiento-documental-ocr.sql`; fixture de aceptación con PK no AUTO_INCREMENT | No se puede asumir autoincremento del menú por observar autoincremento de perfiles/permisos; requiere estrategia explícita por destino |
| El modelo mezcla configuración y personas | PlanRbac.ps1, Crear-ModeloPlanRbac | Extraer tres casos de uso: definir configuración, preparar instalación, asignar personas |
| OCR y sus reordenamientos están dentro del algoritmo | PlanRbac.ps1, rama ocr-completo; asistente.html, construirSolicitud/casosOperacion | OCR debe ser un módulo de catálogo, no una rama que hay que copiar para cada nueva funcionalidad |
| Solo se modela un perfil por plan | PlanRbac.ps1, modelo.profile y assignment | El formato de catálogo debe admitir colecciones de perfiles y relaciones; los límites de protección no deben convertirse en límites de negocio de un único caso |
| Las consultas cargan seis tablas completas, páginas de 200 y tope 20.000 | ConsultasRbac.ps1, Leer-TablaRbac/Obtener-SnapshotRbac | La paginación interna no evita materialización completa. Consultas e impacto deben delimitarse a módulos, dependencias y perfiles afectados |
| Cada consulta del formulario obtiene ese snapshot general | ConsultasRbac.ps1, Consultar-CatalogoRbac | Separar búsquedas/páginas para el formulario de la captura consistente necesaria para un plan |
| Configuración permite máximo 20 conexiones | ConsultasRbac.ps1, Leer-ConfiguracionAsistente | No basta aumentar el número: hacen falta selección y lectura acotadas, resultados independientes y control de concurrencia |
| SQL compara VERSION, esquema y estado global de filas | PaquetesSql.ps1, Crear-CondicionesSnapshotSql | Conservar control de destino/concurrencia, pero reemplazar huella global por lectura de filas/campos/dependencias pertinentes; un cambio ajeno no debería invalidar todo |
| Paquete y estado residen en memoria y archivos locales de la sesión | iniciar-asistente.ps1, estado; PaquetesSql.ps1, Exportar-PaqueteRbac | Los archivos no son historial autoritativo de lo instalado. Se requiere registro persistente del destino y comprobación posterior |
| Ensayo termina en ROLLBACK y el DBA prepara una copia de aplicación | PaquetesSql.ps1, Crear-SqlEnsayoRbac | Generar salidas separadas de ensayo y aplicación evita editar manualmente un artefacto para desplegar en muchos destinos |
| React enlaza los IDs recibidos, sin identificar administración por un ID global en el constructor de árbol | `D:/imagenesda/React/DocuArchiCore.react/src/modules/dashboard/utils/buildMenuTree.ts` y services/menuService.ts | Los nodos administrativos pueden tener IDs distintos por destino. Esto no certifica todos los consumidores históricos de la tabla |
| Backend obtiene relaciones de permiso con IDs locales y códigos de permiso | `../MiApp.Repository/Repositorio/Administracion/Seguridad/Rbac/IRbacPermissionRepository.cs` | Resolver localmente IDs es compatible con la forma del consumidor inspeccionado |
| Visibilidad por múltiples permisos usa ANY, y conserva ancestros autorizados por descendientes | `../MiApp.Services/Service/Home/Menu/MenuL.cs`, ApplyDeclarativeMenuPermissionsAsync | El manifiesto debe reflejar semántica OR actual. No introducir reglas AND como si el backend ya las implementara |
| Menú y acceso a operaciones son ámbitos distintos | PlanRbac.ps1, advertencias; StorageProcessingController y servicio RBAC inspeccionados | Declarar dependencias/capacidades requeridas; no conceder autorización de APIs automáticamente por instalar navegación |
| Herramienta excluida de compile/content/resources/none del proyecto raíz | DocuArchiCore.csproj | Mantener independencia de build/publish de la API principal |

La búsqueda de escrituras literales en los repositorios de backend inspeccionados encontró los scripts administrativos, no un asignador general activo de IDs de menú. Una búsqueda textual no descubre escrituras dinámicas, otros productos, triggers ni procedimientos presentes solo en bases de destino. No certifica exclusividad de escritura.

## 3. Alternativas funcionales

| Alternativa | Qué reutiliza | Ventaja | Límite decisivo | Concepto |
|---|---|---|---|---|
| A. SQL parametrizado por instalación | Scripts actuales y comentarios | Implementación pequeña, revisión DBA directa | Cada nueva versión debe resolver diferencias locales, orden, auditoría y conflictos. El operador termina manteniendo la lógica de adaptación | Útil como salida, insuficiente como arquitectura principal |
| B. Migraciones versionadas con herramienta existente | SQL de bootstrap y cambios estructurales | Orden e historial de cambios de esquema; ecosistema existente | Un historial de scripts no define por sí solo propiedad de campos, diferencias locales, perfiles compartidos o selección de personas; exige validar compatibilidad real del motor/proveedor | Complemento para esquema, no sustituto del dominio administrativo |
| C. Catálogo declarativo + planificación por destino | HTML, diagnóstico, consultas, construcción SQL, fixtures y consumidor RBAC existentes | Una definición para muchos destinos, revisión de diferencias y módulos extensibles; ejecución local posible | Hay que diseñar comparación, propiedad e historial; no basta serializar el modelo actual | **Recomendada** |
| D. Administración central mediante API y portal | Backend RBAC y autenticación existentes como base conceptual | Operación central, usuarios concurrentes y consulta global | Añade servicio, disponibilidad, alcance entre organizaciones, autenticación de operadores y conectividad a destinos; no elimina el motor de comparación | Evolución si se necesita operación remota; no condición inicial |

La documentación vigente de [Flyway](https://documentation.red-gate.com/flyway/getting-started-with-flyway/system-requirements/supported-databases-and-versions) no lista MySQL 5.1 en su matriz actual; [Liquibase Community 5.0](https://docs.liquibase.com/community/integration-guide-5-0/what-support-does-liquibase-have-for-mysql) enumera MySQL verificados 5.7/8.0/8.4. No inferir soporte de MySQL 5.1 a partir de una versión de Connector/J, ni confundir MariaDB 5.1 con MySQL 5.1. Esto no demuestra imposibilidad técnica; impide adoptarlas para ese destino sin prueba específica. La aceptación existente del asistente registra MySQL 5.7.44, PowerShell 5.1 x64 y MySql.Data 6.9.12.0; no certifica todos los motores o versiones.

## 4. Separaciones que deben existir desde la primera entrega

### 4.1 Catálogo del producto

Un módulo declara identificador estable, versión, dependencias, compatibilidad de backend/frontend/esquema, menús, permisos, perfiles de producto y relaciones. Los enlaces usan ValueNode/codigo. El catálogo no contiene responsables, destinatarios, IDs físicos ni secretos.

Cada módulo tiene propietario explícito de sus entidades/campos. Un módulo base puede ser propietario de la raíz Administrador; OCR solo la requiere. Si dos módulos pretenden escribir el mismo campo se rechaza el catálogo: no depende del orden accidental de ejecución. Los órdenes de hermanos también requieren una política declarada: OCR no debe reordenar Terceros e Histórico como efecto oculto.

Usar un contrato [JSON Schema](https://json-schema.org/draft/2020-12) publicado junto con el catálogo. La validación estructural no sustituye reglas de negocio, detección de claves JSON duplicadas ni el contraste con el esquema real. La validación debe funcionar offline, con referencias de esquema distribuidas y sin resolver URLs arbitrarias.

Separar versión de formato, versión del módulo y revisión del plan. Adoptar [SemVer](https://semver.org/spec/v2.0.0.html) para módulos exige definir qué cuenta como contrato público/compatibilidad; no basta añadir tres números. Los planes y paquetes conservan exactamente versiones y hashes resueltos; no aceptan una dependencia «latest» cambiante. Hash identifica contenido; no autentica al editor.

### 4.2 Datos de instalación

Conexión aprobada, identidad del destino y evidencia de aislamiento; mapeos de códigos a IDs; responsable y motivo de la operación. Los actores se resuelven en ese destino, sin transportar personas del origen.

Asignaciones de usuarios son operaciones locales separadas. Un perfil de producto no debe apropiarse silenciosamente de un perfil personalizado. Los perfiles compartidos existentes se requieren o adoptan explícitamente, mostrando sus permisos efectivos y miembros afectados; no se reemplaza su conjunto para ajustarlo al catálogo sin una operación revisada.

### 4.3 Esquema y bootstrap

DDL de tablas e índices se instala por un proceso versionado, separado de los cambios DML de configuración. CREATE TABLE IF NOT EXISTS no confirma que una tabla existente tenga el esquema esperado. El instalador debe inspeccionar y bloquear incompatibilidades, además de ofrecer el SQL de bootstrap apropiado.

Puede haber nuevas tablas auxiliares para estado de módulos, propiedad de recursos y despliegues; no se modifica ahora la base para crearlas. Sus contratos y migraciones deben diseñarse y probarse antes de escribirlas. La auditoría no obliga a crear un usuario ficticio: puede resolverse un responsable real de remit_dest_interno ya existente en la instalación.

## 5. Planificación y actualización

La comparación debe usar **base administrada anterior, estado actual y definición deseada**. Casos mínimos:

| Caso | Resultado esperado |
|---|---|
| Primera instalación, código ausente | Proponer creación y registrar propiedad |
| Código existente equivalente, sin historial del motor | Proponer adopción explícita, sin reclamar propiedad automática de todos sus campos |
| Valor actual coincide con la base administrada anterior y una versión nueva lo cambia | Proponer actualización de campos administrados |
| Valor actual fue modificado localmente en el mismo campo que cambia la versión | Conflicto, no sobrescritura |
| Campo de otro módulo o de personalización local | Preservar y evaluar si afecta una dependencia |
| Relación revocada de usuario | No reactivarla por instalar o actualizar un módulo |
| Permiso retirado en una versión | Operación explícita con análisis de impacto; ausencia en JSON no equivale a borrado |

La protección de concurrencia se limita al conjunto leído para decidir, pero debe incluir dependencias, ausencia de códigos que se crearán y reglas de permisos/impacto. No basta hashear únicamente filas que se van a escribir. El ejecutor verifica precondiciones y bloquea/resuelve carreras en la transacción de cada destino.

### IDs de menú

No transportar IDs ni usar MAX+1 sin exclusión. Perfil/permiso pueden usar autoincremento existente; menú requiere tratamiento específico. La opción conservadora es un rango administrativo formal por destino con asignación serializada en una tabla de control, más detección de colisiones y mapeo por código. Su validez depende de que otros escritores respeten ese rango; esto debe verificarse con inventario de escritores/esquema real antes de cerrar el contrato. Convertir la PK histórica a AUTO_INCREMENT sería otra alternativa, con mayor impacto, y no se justifica solo porque el asistente aún no esté en producción.

No ocultar esta decisión pendiente bajo el requisito «el operador ingresa el ID» si se busca despliegue repetible a muchos destinos. El asistente debe poder resolver la reserva mediante una operación formal del instalador/DBA y reutilizarla, sin pedir números en cada módulo.

## 6. Ejecución y trazabilidad

Un mismo plan semántico debe producir ensayo, aplicación y verificación; no mantener dos algoritmos de cambios. Generar aplicar.sql y ensayo.sql separados, sin pedir reemplazos globales ni edición de ROLLBACK para cada destino. El plan identifica módulos/versiones, huellas, responsable, alcance, precondiciones, impacto y operaciones exactas.

Mantener exportación para DBA. Definir una interfaz de ejecución que permita más adelante un ejecutor local autorizado con otra credencial; habilitarlo requeriría alcance y pruebas nuevos. No convertir el servidor de revisión de solo lectura en una API genérica de SQL. La autorización actual para root local no autoriza una cuenta privilegiada para todos los destinos.

El registro de aplicación confirmada debe quedar en el destino junto con los cambios DML, dentro de la misma transacción cuando el esquema lo permita; una lectura posterior confirma el resultado. Una precondición falsa debe marcar resultado rechazado, nunca «aplicado» por haber terminado sin excepción. El registro de éxito también debe condicionarse a precondiciones y resultado final. Estado local del operador y registros de errores son evidencia adicional, no sustituyen el historial del destino. Cambios DDL se manejan aparte y no se promete que compartan la atomicidad de DML.

Reejecutar la misma versión y contenido debe conservar el resultado sin duplicar relaciones. Reutilizar una versión con distinto hash se rechaza. Una corrección crea nueva versión. Revertir se diseña como una operación compensatoria con precondiciones e impacto, no como un DELETE de todo lo que aparezca en el manifiesto.

Muchos destinos se tratan como unidades independientes: selección por grupos, lectura acotada, concurrencia limitada y resultados por destino. Un destino inaccesible no debe ocultar resultados de los demás. No hay transacción distribuida ni promesa de «todos o ninguno» entre bases; reportar aplicación parcial y permitir continuar desde los pendientes.

## 7. Tecnología: decisión distinta del modelo

| Opción | Concepto en este contexto |
|---|---|
| HTML nativo + núcleo PowerShell modular | Mayor reutilización y menor cambio de despliegue. Extraer lógica pura de negocio; evitar que estado HTTP o DOM sean el motor. Compatible con la preferencia de no depender de React |
| HTML nativo + ejecutable .NET independiente | Candidato para tipado y distribución de un motor más grande. No se compila con la API principal; requiere verificar proveedor contra todos los MySQL objetivo antes de adoptarlo. No asumir que el DLL net45 actual se reutiliza sin cambios |
| Servicio central + frontend | Tiene sentido si el requisito incluye operación remota continua y operadores concurrentes; hoy añade infraestructura sin resolver el modelo de configuración |

Recomendación inicial: conservar interfaz/iniciador y aprovechar el núcleo PowerShell mientras se define un contrato y pruebas independientes del runtime. No elegir una reescritura de lenguaje como sustituto de resolver propiedad, versiones, historial e identidades. Si una prueba de compatibilidad y distribución favorece un ejecutable separado, se puede sustituir el adaptador sin cambiar el catálogo.

## 8. Qué conservar y qué dejar de exigir

Conservar como base: interfaz visual y ayudas, diagnóstico HTTP seguro, sesión local, configuración sin secretos en JSON, consultas parametrizadas, validación de esquema/charset, informes escapados, generación transaccional, descarga privada y pruebas Docker/navegador.

Rediseñar: modelo monolítico de plan, preset OCR dentro del motor, un único perfil, actores obligatorios en autoría, snapshot global, límite fijo de veinte destinos, reserva manual repetida e inexistencia de historial de módulos.

Los cuatro recorridos y ocho rutas locales aún no publicados no deben convertirse en contratos inamovibles. Pueden reagruparse detrás del motor genérico y actualizarse sus pruebas/ayudas. Las pruebas previas conservan valor como casos de comportamiento y seguridad, sin obligar a conservar su forma exacta. Los contratos de los consumidores DocuArchi/React y las bases históricas sí requieren verificar compatibilidad de cualquier modificación que los afecte.

## 9. Verificación que distinguiría una solución escalable

La implementación futura debe demostrar, con fixtures aislados:

1. Mismo catálogo en dos bases con IDs/personas diferentes y destinos parcialmente instalados.
2. Instalar un módulo nuevo sin añadir una rama de negocio en el motor ni modificar los recorridos HTML para ese módulo.
3. Instalar v1 y actualizar a v2; distinguir modificación local concurrente de cambio legítimo del catálogo.
4. Detectar conflicto de propiedad entre módulos y conservar campos ajenos.
5. Reservar IDs sin colisión entre dos operaciones concurrentes y detectar escritores fuera del contrato.
6. Recuperar estado tras cerrar/reiniciar el asistente y tras una aplicación externa; nunca marcar aplicado por descargar un archivo.
7. Fallar en un destino y continuar otros con resumen explícito de resultados parciales.
8. Mantener permisos efectivos, semántica OR de menú, revocaciones y límites de acceso del backend inspeccionado.
9. Verificar HTTP/diagnóstico en Production y revisión documental por código real, sin atribuir E2E de login a un SELECT de tablas.

No se ejecutan pruebas de producto para este documento: el motor propuesto no existe aún. Se registra inspección de fuentes y consulta de documentación primaria. La reformulación de especificaciones/tareas debe resolver los puntos de IDs/escritores y motores objetivo antes de presentarse como lista ejecutable completa.
