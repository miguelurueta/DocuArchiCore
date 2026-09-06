# Exploración de estrategia multi-motor

## Estado del documento

- Tipo: exploración arquitectónica.
- Alcance: infraestructura de acceso a datos y adaptación progresiva del código existente.
- Restricción operativa: cada despliegue utilizará un solo motor de base de datos.
- Cobertura inicial obligatoria de V2: MySQL 5.1, MySQL 8 y SQL Server 2022.
- Motores demostrados por SCRUM-377: MySQL y SQL Server 2022.
- Propósito: facilitar la incorporación futura de otros motores sin reescribir servicios, controladores ni reglas de negocio.
- Dirección acordada: construir primero la infraestructura multi-motor V2, impedir
  nuevo acoplamiento y migrar el legado progresivamente.
- Este documento no implementa cambios productivos.

## Contexto

La aplicación tiene una cantidad importante de funcionalidad desarrollada inicialmente
para MySQL 5.1. La necesidad no es conectar una misma ejecución a motores diferentes,
sino permitir que el producto sea desplegado, según el ambiente, sobre uno de varios
motores certificados.

La distinción es importante:

```text
Objetivo
  Un artefacto de aplicación
            |
            +-- despliegue A --> MySQL 5.1
            +-- despliegue B --> MySQL 8
            +-- despliegue C --> SQL Server 2022
            +-- despliegue D --> PostgreSQL (futuro)

Fuera de alcance
  Una misma transacción --> MySQL + SQL Server + PostgreSQL
```

No se requieren transacciones distribuidas, sagas ni selección de motor por petición.
Sí se requiere que la lógica de negocio sea independiente del proveedor y que las
diferencias SQL estén aisladas.

## Pregunta de exploración

¿Existe una estrategia para adaptar lo ya implementado sobre MySQL 5.1 y permitir nuevos
motores con poco esfuerzo, sin una reescritura masiva?

## Decisión de dirección

No se migrará todo el legado como condición previa. Se construirá una infraestructura de
datos V2 extensible y se permitirá su convivencia temporal con el acceso legacy basado en
MySQL 5.1.

Desde la entrada en operación de V2:

1. toda funcionalidad nueva deberá utilizar V2;
2. no se permitirán nuevos consumidores del CRUD legacy;
3. el código nuevo no podrá contener tipos ni SQL específicos de un proveedor fuera de
   adaptadores autorizados;
4. el legado continuará funcionando sin una migración masiva y deberá caracterizarse
   tanto en MySQL 5.1 como en MySQL 8 según el módulo habilitado;
5. la migración se realizará por módulo y, cuando exista atomicidad, por límite
   transaccional completo;
6. cualquiera de los tres objetivos iniciales sólo podrá habilitarse para un despliegue
   cuando todos los módulos requeridos estén certificados en ese motor y versión.

```text
                           APLICACIÓN
                               |
                 +-------------+-------------+
                 |                           |
                 v                           v
       Funcionalidad nueva          Funcionalidad legacy
                 |                           |
                 v                           v
      Infrastructure.Data V2       DapperCrudEngine actual
      Multi-motor obligatoria       Legado conservado
                 |                           |
                 +-------------+-------------+
                               v
                    MySQL 5.1 o MySQL 8
```

Esta convivencia es una transición, no el estado final. La protección contra nueva deuda
es parte obligatoria del primer incremento.

## Conclusión ejecutiva

La ruta de menor impacto es implementar primero una capa V2 pequeña y reutilizable,
mantener el legado estable y migrarlo según prioridad. El CRUD declarativo será el camino
principal y se extraerán adaptadores únicamente para operaciones con semántica propia de
un motor.

No es realista agregar cualquier motor sin trabajo. La meta sostenible es que un nuevo
proveedor no obligue a modificar lógica de negocio y que sólo requiera:

1. implementar sus primitivas de conexión, dialecto, transacción y clasificación de errores;
2. aportar las migraciones del motor;
3. implementar las consultas excepcionales que no puedan expresarse de forma portable;
4. superar una batería contractual y pruebas físicas por módulo.

La infraestructura actual ya contiene una parte sustancial de este camino. SCRUM-377
funciona como prueba del patrón, pero todavía hay decisiones de proveedor dispersas y SQL
MySQL incrustado en repositorios legacy. Estos componentes no se migrarán todos en la
primera entrega.

## Evidencia obtenida del repositorio

La revisión estática de `MiApp.Repository` arrojó este inventario aproximado:

| Indicador | Resultado |
|---|---:|
| Archivos C# analizados | 172 |
| Clases con patrón Repository | 110 |
| Archivos que consumen `IDapperCrudEngine` o su contrato transaccional | 121 |
| Archivos que consumen `IDbConnectionFactory` | 22 |
| Archivos con acoplamiento detectable a proveedor | 25 |
| Adaptadores multi-motor ya pertenecientes a `Workflow/Terminar` | 5 |
| Archivos legacy acoplados fuera de `Workflow/Terminar` | 18 |
| Superficie conjunta de los 18 archivos legacy | aproximadamente 6.716 líneas |
| Fixtures de integración PostgreSQL encontradas | 0 |

Las cifras son un límite inferior: una consulta puede depender del motor sin usar una
palabra clave detectada por la búsqueda estática.

### Capacidades existentes que deben reutilizarse

`DbConnectionFactoryImpl` ya centraliza la apertura de conexiones por alias y reconoce:

- MySQL mediante `MySqlConnection`;
- SQL Server mediante `SqlConnection`;
- PostgreSQL mediante `NpgsqlConnection`.

`DapperCrudEngine` ya contiene soporte parcial por proveedor para:

- delimitación de identificadores;
- obtención de identidad generada;
- paginación con `TOP`, `LIMIT` y `OFFSET`;
- inserciones y actualizaciones dentro de una conexión y transacción recibidas;
- validación entre el proveedor configurado y el tipo real de conexión.

Esto permite que gran parte de los repositorios basados en `QueryOptions` conserve su
estructura.

### Acoplamientos encontrados

Los principales indicadores de dependencia de MySQL son:

- `LIMIT` escrito directamente en consultas;
- `LAST_INSERT_ID()`;
- `FOR UPDATE`;
- consultas a `information_schema` con semántica específica de MySQL;
- uso directo de tipos y excepciones `MySql.*`;
- decisiones `switch` o `if` por proveedor repetidas en infraestructura;
- SQL colocado en `RawSelect`, `RawConditions`, `Joins`, `SubQuery` u otros escapes de `QueryOptions`.

Se encontraron ejemplos en Editor, Radicación, Workflow/RutaTrabajo, Consulta Previa,
Gestión de Respuesta, Plantillas y metadata de almacenamiento.

## Aprendizaje de SCRUM-377

SCRUM-377 implementó portabilidad de `TerminarTarea` entre MySQL 5.1 y SQL Server 2022.
Su diseño aporta patrones valiosos:

- `IWorkflowDatabaseDialect` encapsula primitivas propias del motor;
- cada proveedor posee su fábrica y sesión transaccional;
- una sola `IDbConnection` y una sola `IDbTransaction` recorren las escrituras atómicas;
- los stores CRUD se comparten cuando la operación es portable;
- los lectores que requieren locks tienen implementaciones por proveedor;
- existe validación de topología, esquema, privilegios e idempotencia;
- hay pruebas físicas de commit, rollback, replay y concurrencia para ambos motores.

SCRUM-377 debe considerarse un piloto de dominio, no la abstracción global definitiva.
Su composición DI repite condiciones por motor y su dialecto contiene conceptos propios
de Workflow.

También debe mantenerse explícito que el módulo acepta actualmente sólo `mysql` y
`sqlserver`. Aunque la fábrica general reconoce PostgreSQL, el registro de
`Workflow/Terminar` lo rechaza durante el arranque.

## Estrategia recomendada

### 0. Construir V2 sin reescribir el legado

La primera entrega debe crear una ruta nueva y estrecha. No debe trasladar a V2 toda la
superficie de 1.937 líneas de `DapperCrudEngine` ni replicar todas sus operaciones.

Alcance mínimo de V2:

- proveedor seleccionado una sola vez durante el arranque;
- fábrica de conexiones por alias;
- sesión y unidad de trabajo neutrales;
- executor Dapper mínimo para consulta, inserción con identidad, actualización exacta,
  eliminación exacta y paginación;
- primitivas separadas de quoting, identidad, locks y errores;
- proveedor MySQL certificado físicamente en MySQL 5.1 y MySQL 8;
- proveedor SQL Server certificado físicamente en SQL Server 2022;
- detección validada de versión y perfil de capacidades MySQL;
- pruebas contractuales;
- reglas automáticas que impidan nueva deuda;
- un repositorio sencillo migrado como implementación de referencia.

El contrato legacy debe conservarse como fachada. Sus consumidores sólo se migrarán
cuando su módulo sea priorizado.

### 1. Crear un núcleo de proveedor transversal

Extraer las primitivas comunes repartidas entre `DbConnectionFactoryImpl`,
`DapperCrudEngine` e `IWorkflowDatabaseDialect` hacia contratos pequeños:

```text
IDatabaseProvider
  +-- nombre canónico del motor
  +-- fábrica de conexiones
  +-- dialecto SQL básico
  +-- fábrica de transacciones
  +-- clasificador de errores
  +-- lector de capacidades y metadata
```

Implementaciones iniciales:

- `MySqlDatabaseProvider`, con perfiles certificados `MySql51` y `MySql8`;
- `SqlServerDatabaseProvider`, inicialmente certificado en SQL Server 2022;
- `PostgreSqlDatabaseProvider`, cuando se priorice ese motor.

El proveedor se seleccionará una sola vez durante el arranque porque el despliegue usará
un único motor. En MySQL, el proveedor deberá leer y validar la versión efectiva del
servidor; no se confiará únicamente en una cadena de configuración.

MySQL 5.1 y MySQL 8 compartirán proveedor y primitivas cuando su comportamiento sea
equivalente. Cuando una capacidad difiera, el proveedor resolverá un perfil de versión.
No se duplicarán repositorios completos por versión.

### 2. Mantener delgado el dialecto global

El dialecto transversal debe contener sólo diferencias repetibles:

- citar identificadores simples o calificados;
- producir paginación;
- retornar una identidad insertada;
- expresar un bloqueo de fila;
- normalizar booleanos y fechas cuando sea necesario;
- consultar existencia de tabla, columna e índice;
- identificar violaciones únicas, deadlocks, timeouts y fallos de conexión.

No debe convertirse en una colección de consultas de negocio.

### 3. Usar CRUD declarativo como ruta principal

Las operaciones simples deben seguir expresándose con `QueryOptions`. La infraestructura
genera SQL con el proveedor seleccionado:

```text
Servicio
   |
Repositorio
   |
QueryOptions
   |
IDapperCrudEngine
   |
IDatabaseDialect
   +-- MySQL
   +-- SQL Server
   +-- PostgreSQL
```

Debe reducirse progresivamente el uso de campos SQL libres. Cuando sean necesarios, deben
quedar sujetos a revisión o aislados como consulta específica.

`QueryOptions` y las sesiones Dapper son detalles de infraestructura. No deben exponerse
en servicios, casos de uso, entidades, DTO ni contratos de dominio.

### 4. Extraer adaptadores por caso para SQL complejo

Una consulta compleja no debe resolverse agregando ramas por proveedor en el repositorio:

```text
Evitar
  if mysql      SQL A
  if sqlserver  SQL B
  if postgres   SQL C
```

La alternativa es un puerto pequeño asociado al caso de uso:

```text
EditorDocumentRepository
           |
           v
IEditorDocumentStatements
     +-- MySqlEditorDocumentStatements
     +-- SqlServerEditorDocumentStatements
     +-- PostgreSqlEditorDocumentStatements
```

El puerto consumido por aplicación debe expresar una operación funcional, no devolver
cadenas SQL. Las sentencias y estrategias de proveedor permanecen detrás de la
implementación de infraestructura. No es necesario duplicar un repositorio completo
cuando sólo difiere una operación.

### 5. Introducir capacidades explícitas

Cada proveedor debe publicar una matriz de capacidades:

| Capacidad | Propósito |
|---|---|
| `ReturningIdentity` | Retornar claves generadas de forma segura. |
| `RowLock` | Bloquear una fila durante la transacción. |
| `SkipLocked` | Procesar colas concurrentes cuando aplique. |
| `Schemas` | Usar namespaces o esquemas separados. |
| `CrossSchemaTransaction` | Escribir atómicamente entre esquemas del mismo motor. |
| `TransactionalDdl` | Determinar garantías para migraciones. |
| `Json` | Usar funciones o tipos JSON cuando un módulo lo requiera. |
| `FullText` | Declarar búsquedas especializadas. |

Los módulos deben declarar sus capacidades obligatorias. Una combinación incompatible
debe rechazarse en el arranque, antes de procesar solicitudes o abrir transacciones.

### 6. Registrar paquetes de proveedor

Debe evitarse que cada módulo acumule ramas `if (engine == ...)`. La composición debería
registrar un paquete cohesivo:

```text
Database provider package
  +-- connection factory
  +-- dialect
  +-- transaction session
  +-- exception classifier
  +-- metadata reader
  +-- adaptadores específicos disponibles
```

Agregar un motor consistiría en registrar otro paquete y sus adaptadores, no en editar
todos los módulos existentes.

### 7. Mantener aislados los dos caminos durante la transición

La convivencia se regirá por estas dependencias:

```text
Application
    |
    +--> puertos funcionales nuevos
             |
             v
       Infrastructure.Data V2

Legacy repositories
    |
    v
DapperCrudEngine / IDbConnectionFactory actuales
```

V2 puede adaptar internamente componentes actuales que hayan sido caracterizados, pero
la nueva aplicación no debe depender de contratos legacy. Inversamente, no se modificará
el legado únicamente para ajustarlo a V2 si no existe una necesidad funcional o una fase
de migración aprobada.

### 8. Prohibir nuevas dependencias de proveedor

La primera entrega debe incorporar una regla verificable en CI. Fuera de paquetes de
proveedor, migraciones y pruebas físicas autorizadas, el código nuevo no podrá introducir:

- `MySqlConnection`, `MySqlTransaction` o `MySqlException`;
- `SqlConnection` o `NpgsqlConnection`;
- `LAST_INSERT_ID`, `SCOPE_IDENTITY` o `RETURNING` manual;
- `LIMIT`, `TOP`, `FOR UPDATE`, `UPDLOCK` o consultas de metadata específicas;
- lecturas de `DbEngine` o decisiones por nombre del proveedor;
- acceso directo a cadenas de conexión;
- nuevos consumidores de `IDapperCrudEngine` legacy.

La regla debe trabajar sobre el diff para no exigir la limpieza inmediata de los archivos
existentes, y complementarse con un inventario base que no pueda aumentar.

## Migración progresiva del legado

No se recomienda una conversión total en un solo cambio:

```text
Estado inicial
  CRUD común + SQL MySQL incrustado

Paso por módulo
  1. inventariar operaciones
  2. crear pruebas de caracterización MySQL
  3. convertir CRUD simple a QueryOptions
  4. extraer SQL complejo a puertos específicos
  5. crear pruebas contractuales
  6. certificar los tres objetivos iniciales

Estado final
  lógica común + adaptadores mínimos por proveedor
```

### Unidad correcta de migración

La unidad de migración no siempre será un archivo ni un repositorio. Si varias operaciones
deben confirmar o revertir juntas, se migrará el límite transaccional completo.

Debe evitarse:

```text
Caso de uso atómico
  +-- operación V2     --> conexión/transacción A
  +-- operación legacy --> conexión/transacción B
```

Las alternativas válidas son:

1. migrar conjuntamente todas las operaciones del límite transaccional; o
2. encapsular temporalmente la operación legacy mediante un adaptador capaz de participar
   en la sesión V2 existente, con evidencia de commit y rollback conjunto.

No se debe introducir doble commit accidental durante la convivencia.

Orden sugerido:

1. caracterizar MySQL 5.1, MySQL 8 y SQL Server 2022 y fijar un inventario base de deuda;
2. construir el núcleo V2 y certificar inicialmente los tres objetivos;
3. bloquear nuevo acoplamiento y nuevos consumidores legacy;
4. migrar un repositorio sencillo como referencia;
5. adaptar `Workflow/Terminar` a las primitivas V2, aprovechando SCRUM-377;
6. abordar módulos con pocas consultas especiales;
7. dejar para fases posteriores Editor y Radicación entrante, donde existen identidades,
   locks y consultas de metadata;
8. agregar y certificar proveedores posteriores, como PostgreSQL;
9. habilitar cada motor para un despliegue sólo cuando todos sus módulos requeridos hayan aprobado.

### Estados de adopción

| Estado | Significado |
|---|---|
| Legacy | Conserva infraestructura actual; su compatibilidad se registra por versión MySQL. |
| En migración | Posee caracterización y un límite de migración definido. |
| V2 MySQL parcial | Usa V2, pero sólo una versión MySQL está certificada. No cumple la cobertura inicial. |
| V2 MySQL completo | Usa V2 y está certificado físicamente en MySQL 5.1 y MySQL 8. |
| V2 SQL Server | Usa V2 y está certificado físicamente en SQL Server 2022. |
| V2 cobertura inicial completa | El módulo aprueba MySQL 5.1, MySQL 8 y SQL Server 2022. |
| V2 multi-motor ampliado | Añade motores certificados posteriores a la cobertura inicial. |

Una corrección urgente puede realizarse sobre legacy sin obligar a migrar todo el módulo.
Una capacidad nueva deberá usar V2, salvo que deba compartir atomicidad con un flujo
legacy; en ese caso se deberá migrar primero el límite transaccional o justificar un
adaptador temporal.

## Estrategia de pruebas

La unidad de certificación debe ser módulo por motor, no solamente el motor global.

### Suite contractual del proveedor

Cada implementación debe aprobar las mismas pruebas. La suite completa se ejecutará
independientemente contra MySQL 5.1, MySQL 8 y SQL Server 2022:

- abre una conexión por alias;
- diferencia aliases inexistentes;
- cita identificadores y rechaza identificadores inválidos;
- inserta y retorna una identidad;
- pagina de forma determinista;
- ejecuta commit y rollback;
- aplica lock de fila y resuelve concurrencia;
- clasifica clave duplicada, timeout y deadlock;
- inspecciona tabla, columna, índice y privilegios.

### Suite por repositorio o módulo

- mismos datos de entrada;
- mismo resultado canónico;
- mismos efectos persistentes;
- mismo número esperado de filas;
- rollback completo ante error;
- comportamiento concurrente equivalente;
- pruebas físicas mediante contenedores o una instancia descartable.

### Control automático de regresión

Agregar una regla de arquitectura que detecte SQL o tipos específicos fuera de carpetas
de adaptadores aprobadas:

- `LAST_INSERT_ID`;
- `LIMIT`;
- `FOR UPDATE`;
- `information_schema`;
- `SCOPE_IDENTITY`;
- `UPDLOCK`;
- imports o construcciones directas `MySql.*`, `SqlClient.*` y `Npgsql.*`.

La regla debe admitir excepciones explícitas para adaptadores de proveedor y migraciones.

## Matriz de certificación propuesta

No debe utilizarse una afirmación global de soporte mientras existan módulos sin probar.

| Módulo | MySQL 5.1 | MySQL 8 | SQL Server | PostgreSQL |
|---|---|---|---|---|
| Conexión y CRUD común V2 | Por consolidar evidencia | Por crear evidencia | Por consolidar evidencia | No certificado |
| Workflow/Terminar | Evidencia SCRUM-377 | Pendiente de certificación explícita | Certificado por SCRUM-377 | No soportado actualmente |
| Workflow/RutaTrabajo | Legacy por evaluar | Legacy por evaluar | Pendiente | Pendiente |
| Editor documental | Legacy por adaptar | Legacy por evaluar | Pendiente | Pendiente |
| Radicación entrante | Legacy por adaptar | Legacy por evaluar | Pendiente | Pendiente |
| Consulta previa | Por evaluar | Por evaluar | Pendiente | Pendiente |
| Gestión de respuesta | Por evaluar | Por evaluar | Pendiente | Pendiente |

La matriz debe actualizarse con evidencia automatizada, no sólo con inspección de código.

## Alternativas descartadas

### Migrar todo a Entity Framework

No se justifica como requisito previo. Cambiar el ORM aumentaría el alcance y no eliminaría
las diferencias de locks, metadata, funciones, migraciones ni capacidades del motor.
Dapper y el CRUD existente pueden mantenerse.

La decisión vinculante se formaliza en `08-ADR-Seleccion-Dapper-Para-MultiMotor-V2.md`: V2 usa Dapper como micro-ORM interno detrás de contratos neutrales; Entity Framework queda fuera de alcance y `DapperCrudEngine + QueryOptions` permanece únicamente como infraestructura legacy.

### Traducir automáticamente SQL arbitrario

Es frágil. Una traducción textual de `LIMIT`, funciones o hints no garantiza equivalencia
transaccional ni de concurrencia.

### Duplicar repositorios completos por motor

Generaría divergencia, duplicación de reglas y mayor costo. Sólo deben variar las
sentencias o primitivas que realmente lo necesiten.

### Llenar cada repositorio de condiciones por motor

Produce crecimiento combinatorio y dificulta demostrar qué rutas se probaron. La selección
debe resolverse por composición y polimorfismo.

## Riesgos

| Riesgo | Mitigación |
|---|---|
| Declarar soporte demasiado pronto | Certificación por módulo y motor. |
| Cambiar comportamiento MySQL 5.1 durante el refactor | Pruebas de caracterización antes de extraer adaptadores. |
| Suponer equivalencia entre MySQL 5.1 y MySQL 8 | Matriz por versión y ejecución física de la misma suite en ambas. |
| Usar accidentalmente capacidades exclusivas de MySQL 8 | Baseline común MySQL 5.1 y capacidades avanzadas opt-in por versión. |
| Diferencias de charset, collation o SQL mode | Fixture con configuración productiva representativa y validación al arrancar. |
| Ocultar SQL específico dentro de campos `Raw*` | Regla de arquitectura y revisión de escapes SQL. |
| Crear un dialecto monolítico | Contratos pequeños y adaptadores por capacidad/caso. |
| Diferencias de aislamiento o locks | Pruebas físicas de concurrencia y rollback. |
| Diferencias de esquema y tipos | Migraciones versionadas por proveedor. |
| Proliferación de ramas DI | Registro de un paquete único por proveedor. |
| Mantener implementaciones sin evidencia | Matriz de pruebas obligatoria en CI. |

## Estimación cualitativa

La decisión de convivencia reduce el alcance inmediato. Deben distinguirse dos
iniciativas:

### Primera entrega: infraestructura V2 y contención de deuda

| Trabajo | Estimación inicial |
|---|---:|
| Contratos V2 y capacidades | 2–3 días-persona |
| Fábrica de conexiones y proveedor tipado | 2–3 días-persona |
| Sesión y UoW neutral | 2–3 días-persona |
| Executor Dapper V2 mínimo | 4–6 días-persona |
| Proveedor MySQL con perfiles 5.1 y 8 | 3–5 días-persona |
| Pruebas contractuales físicas MySQL 5.1 y 8 | 4–6 días-persona |
| Adaptación del proveedor SQL Server desde SCRUM-377 | 2–4 días-persona |
| Pruebas contractuales físicas SQL Server 2022 | 2–3 días-persona |
| Registro DI y configuración | 1–2 días-persona |
| Reglas de arquitectura y CI | 2–3 días-persona |
| Repositorio de referencia y guía | 1–2 días-persona |
| Total de referencia | **25–41 días-persona** |

Este rango no incluye migrar los 18 archivos legacy ni certificar esos módulos en los tres
objetivos iniciales. Puede reducirse reutilizando directamente los métodos V2 actuales de
`DapperCrudEngine`, pero esa decisión debe compararse contra la deuda de mantener sus
rutas duplicadas.

### Migración posterior

La migración se presupuestará por módulo. El análisis actual identifica 18 archivos
legacy directamente acoplados, con una superficie conjunta aproximada de 6.716 líneas.
Los principales centros de costo son `DapperCrudEngine`, Radicación entrante, Editor,
Workflow/RutaTrabajo y metadata dinámica.

La certificación completa en otro motor se trata como una iniciativa posterior, estimada
preliminarmente en 45–70 días-persona adicionales o parcialmente solapables, dependiendo
del DDL, los módulos requeridos y las pruebas físicas. Esta cifra no bloquea la adopción
inmediata de V2 para funcionalidad nueva.

| Trabajo | Complejidad esperada |
|---|---|
| Consolidar el núcleo de proveedor | Media |
| Preservar MySQL 5.1 y certificar MySQL 8 durante la extracción | Media, con riesgo controlable |
| Adaptar CRUD basado íntegramente en `QueryOptions` | Baja |
| Adaptar una consulta SQL simple | Baja |
| Adaptar locks, metadata o identidad manual | Media |
| Adaptar un módulo con SQL complejo | Media/alta según sus operaciones |
| Incorporar MariaDB después de la consolidación | Baja/media, con certificación física |
| Incorporar PostgreSQL después de la consolidación | Media |
| Incorporar Oracle | Alta |

El ahorro no proviene de evitar todo trabajo por proveedor, sino de realizar una vez la
separación correcta y no duplicar lógica de negocio en cada incorporación.

## Decisiones que conviene formalizar

Antes de implementar, una propuesta OpenSpec debería fijar:

1. nombre y responsabilidad exacta de los contratos transversales;
2. motor candidato para validar la extensibilidad, recomendado PostgreSQL;
3. primer módulo legacy que será portado después de `Workflow/Terminar`;
4. política para campos `Raw*` de `QueryOptions`;
5. ubicación canónica de adaptadores y migraciones por proveedor;
6. capacidades mínimas obligatorias del producto;
7. criterio para declarar un módulo y motor como certificados;
8. tratamiento de PostgreSQL mientras `Workflow/Terminar` aún no lo soporte, evitando que una decisión de un módulo bloquee accidentalmente toda la API.
9. política de convivencia y fecha desde la cual V2 será obligatoria para desarrollos
   nuevos;
10. inventario base de deuda permitido y mecanismo de CI que impida su crecimiento;
11. criterios para retirar definitivamente `IDapperCrudEngine` y la fábrica legacy.
12. versiones menores exactas soportadas dentro de las familias MySQL 5.1 y MySQL 8,
    junto con charset, collation y `sql_mode` de certificación.
13. edición y nivel de compatibilidad exactos de SQL Server 2022, incluyendo collation,
    aislamiento y configuración usada por las pruebas.

## Resultado de la exploración

La adaptación multi-motor es viable sin una reescritura masiva. La arquitectura actual
ya ofrece conexión multiplexada, CRUD parcialmente consciente del proveedor y un piloto
funcional en SCRUM-377. La brecha está concentrada en la falta de un proveedor transversal
cohesivo y en un conjunto acotado, aunque relevante, de repositorios con SQL MySQL
incrustado.

La dirección acordada es implementar primero una infraestructura V2 pequeña, certificarla
en MySQL 5.1, MySQL 8 y SQL Server 2022, y hacerla obligatoria para toda funcionalidad nueva. El legado seguirá
operando sin reescritura inmediata, pero su deuda no podrá crecer. Cada módulo se migrará
posteriormente mediante caracterización, CRUD declarativo y adaptadores estrechos,
respetando siempre sus límites transaccionales.

Con esta estrategia, la organización obtiene extensibilidad desde la primera fase sin
condicionar el avance a portar todo el sistema. Agregar motores y retirar el legado se
convierte en un proceso incremental, medible y certificable.
