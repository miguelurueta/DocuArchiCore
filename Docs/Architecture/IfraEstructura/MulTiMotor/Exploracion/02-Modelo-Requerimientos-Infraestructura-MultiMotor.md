# Modelo de requerimientos — Infraestructura de datos multi-motor V2

## 1. Control del documento

| Campo | Valor |
|---|---|
| Tipo | Modelo de requerimientos arquitectónicos |
| Dominio | Infraestructura de acceso a datos |
| Iniciativa | Multi-motor V2 |
| Estado | Exploración lista para propuesta y diseño |
| Fuente principal | `01-Exploracion-Estrategia-MultiMotor.md` |
| Cobertura inicial V2 | MySQL 5.1, MySQL 8 y SQL Server 2022 |
| Modalidad operativa | Un solo motor y versión por despliegue |
| Estrategia de adopción | V2 para desarrollo nuevo y migración gradual del legado |

Este documento define qué debe cumplir la solución. No prescribe todavía la estructura
definitiva de proyectos, nombres finales de clases ni un plan de implementación.

## 2. Propósito

Definir una infraestructura de datos extensible que permita ejecutar el mismo producto
sobre MySQL 5.1, MySQL 8 o SQL Server 2022, seleccionando un único motor durante el
arranque, sin introducir dependencias de proveedor en la lógica de negocio.

La infraestructura debe coexistir temporalmente con el acceso legacy desarrollado para
MySQL, detener el crecimiento de esa deuda y permitir la migración progresiva por módulo
y límite transaccional.

## 3. Objetivos

### O-01 — Detener nueva deuda

Toda funcionalidad nueva debe utilizar la infraestructura V2 y quedar libre de SQL,
tipos, conexiones y decisiones específicas de proveedor fuera de adaptadores autorizados.

### O-02 — Cobertura inicial real

Las capacidades base de V2 deben probarse físicamente en:

- MySQL 5.1;
- MySQL 8;
- SQL Server 2022.

Una compilación exitosa o una prueba con mocks no constituye certificación de motor.

### O-03 — Proteger el legado

La introducción de V2 no debe exigir la migración inmediata de todos los repositorios
legacy ni alterar su comportamiento observable en MySQL.

### O-04 — Migración incremental

Cada módulo debe poder migrarse de manera independiente, excepto cuando comparta un
límite transaccional con otras operaciones. En ese caso se migrará el límite completo o
se utilizará un adaptador transitorio que participe en la misma sesión V2.

### O-05 — Extensibilidad

Agregar un proveedor futuro debe requerir principalmente nuevas implementaciones de
infraestructura y cambios en el composition root. No debe requerir modificar servicios,
reglas de negocio, controladores ni proveedores ya certificados.

## 4. Alcance

### 4.1 Incluido en la primera entrega

- Contratos neutrales de proveedor, conexión, sesión y unidad de trabajo.
- Executor Dapper V2 con operaciones mínimas.
- Selección y validación del proveedor durante el arranque.
- Perfil de capacidades por motor y versión.
- Proveedor MySQL con perfiles MySQL 5.1 y MySQL 8.
- Proveedor SQL Server 2022.
- Pruebas contractuales y físicas para los tres objetivos iniciales.
- Clasificación neutral de errores de persistencia.
- Validación de configuración y compatibilidad.
- Observabilidad básica del proveedor activo.
- Regla automatizada que impida nuevo acoplamiento.
- Inventario base de deuda legacy.
- Un repositorio sencillo migrado como referencia.
- Guía de adopción para desarrollos nuevos.

### 4.2 Incluido progresivamente

- Migración de repositorios y módulos legacy.
- Migraciones DDL por proveedor para cada módulo adoptado.
- Certificación funcional por módulo y motor.
- Adaptación de SCRUM-377 a las primitivas transversales V2.
- Retiro gradual de `IDapperCrudEngine` y `IDbConnectionFactory` legacy.

### 4.3 Fuera del alcance inicial

- Uso simultáneo de motores diferentes en un mismo despliegue.
- Selección de motor por tenant, usuario o solicitud.
- Transacciones distribuidas entre motores.
- Portar todo el legado antes de liberar V2.
- PostgreSQL, Oracle, MariaDB u otros motores.
- Reemplazar Dapper por Entity Framework.

La selección tecnológica está resuelta por `08-ADR-Seleccion-Dapper-Para-MultiMotor-V2.md`: el executor V2 utiliza Dapper internamente y Entity Framework no forma parte de esta iniciativa.
- Traducción automática de SQL arbitrario.
- Optimización avanzada de todas las consultas en todos los motores.
- Eliminación inmediata de la infraestructura legacy.

## 5. Actores y responsabilidades

| Actor | Responsabilidad |
|---|---|
| Equipo de arquitectura | Define fronteras, capacidades, reglas y criterios de certificación. |
| Equipo de plataforma | Implementa proveedores, sesiones, executor, DI y observabilidad. |
| Equipo de dominio | Expresa puertos funcionales sin conocer el motor. |
| Equipo responsable de módulo | Migra y certifica su límite funcional y transaccional. |
| DevOps | Provee configuración, secretos, instancias y matriz CI. |
| QA | Valida equivalencia funcional y evidencia física por motor. |
| Aplicación host | Selecciona exactamente un proveedor durante el arranque. |
| Operador | Configura un motor soportado y recibe fallos de arranque accionables. |

## 6. Supuestos y restricciones

### RS-01 — Motor único

Cada proceso de aplicación usará exactamente un motor y una versión efectiva durante toda
su vida. La configuración no podrá cambiar el proveedor en caliente.

### RS-02 — Cobertura inicial

V2 tendrá como objetivos iniciales MySQL 5.1, MySQL 8 y SQL Server 2022.

### RS-03 — Compatibilidad mínima MySQL

Las operaciones comunes de MySQL deberán respetar el mínimo denominador exigido por
MySQL 5.1. Las capacidades exclusivas de MySQL 8 sólo podrán activarse mediante un perfil
explícito y nunca formar parte implícita del contrato común.

### RS-04 — Persistencia existente

Los nombres, relaciones y semántica del esquema actual no cambiarán salvo mediante una
migración de módulo aprobada y compatible.

### RS-05 — Atomicidad

Una operación atómica debe utilizar una única conexión y una única transacción del
proveedor activo. No se admiten commits independientes ocultos.

### RS-06 — Código legacy

El legacy puede continuar usando la infraestructura actual, pero su inventario de
acoplamientos no podrá crecer.

### RS-07 — Evidencia física

Cada afirmación de soporte debe respaldarse con pruebas contra una instancia real o
contenedor representativo de la versión objetivo.

## 7. Modelo conceptual

```text
                      Application
                           |
                  puerto funcional
                           |
                           v
               Infrastructure.Data V2
          +----------------+----------------+
          |                |                |
          v                v                v
    Provider MySQL   Provider SQL Server  capacidades
      +---------+        2022            transversales
      |         |
      v         v
    5.1         8

Legacy repositories
        |
        v
Infraestructura actual
        |
        +---- convivencia temporal sobre el motor del despliegue
```

La aplicación depende de puertos funcionales. Las conexiones, Dapper, SQL, dialectos y
tipos concretos son detalles internos de infraestructura.

## 8. Requerimientos funcionales

### RF-001 — Selección única de proveedor

La solución debe seleccionar exactamente un proveedor durante el arranque a partir de
configuración confiable del servidor.

Criterios:

1. `mysql` debe resolver el proveedor MySQL.
2. `sqlserver` debe resolver el proveedor SQL Server.
3. Un valor ausente, ambiguo o desconocido debe impedir el arranque.
4. Ningún repositorio debe volver a seleccionar el motor durante una operación.
5. El proveedor resuelto debe ser inmutable durante la vida del proceso.

### RF-002 — Detección de versión efectiva

La solución debe consultar y validar la versión real del servidor abierto.

Criterios:

1. MySQL debe clasificarse como perfil 5.1 u 8 según una política explícita.
2. SQL Server debe validar compatibilidad con SQL Server 2022.
3. Una versión fuera de la matriz debe producir un fallo de disponibilidad accionable.
4. La versión efectiva no debe inferirse únicamente del texto de configuración.
5. La versión detectada debe quedar disponible para diagnóstico, sin exponer secretos.

### RF-003 — Catálogo de capacidades

Cada proveedor y perfil debe publicar capacidades tipadas.

El catálogo mínimo debe representar:

- retorno seguro de identidad;
- paginación;
- bloqueo de fila;
- soporte de esquemas;
- transacción entre esquemas o bases permitidas;
- lectura de metadata;
- DDL transaccional;
- JSON cuando aplique;
- búsqueda especializada cuando aplique.

Una capacidad ausente debe rechazarse antes de iniciar la operación que la exige.

### RF-004 — Resolución de conexiones por alias

V2 debe abrir conexiones usando aliases lógicos confiables.

Criterios:

1. La aplicación no recibe cadenas de conexión.
2. Un alias inexistente debe fallar antes de ejecutar SQL.
3. El tipo de conexión debe corresponder al proveedor activo.
4. La apertura debe aceptar cancelación.
5. Una conexión que falle durante la apertura debe liberarse correctamente.
6. Los secretos no deben aparecer en logs ni errores.

### RF-005 — Sesión neutral

V2 debe entregar una sesión que represente la conexión y, cuando aplique, la transacción
del proveedor activo.

Criterios:

1. La sesión controla propiedad y liberación de recursos.
2. No permite combinar conexión y transacción de instancias diferentes.
3. Los consumidores no realizan cast al tipo concreto del proveedor.
4. La sesión propaga cancelación a las operaciones soportadas.
5. El cierre debe ser seguro después de éxito, error o cancelación.

### RF-006 — Unidad de trabajo

V2 debe ejecutar una operación atómica dentro de una unidad de trabajo neutral.

Criterios:

1. Abre una sola conexión.
2. Inicia una sola transacción.
3. Entrega la misma sesión a todos los participantes.
4. Confirma una sola vez después de completar la operación.
5. Revierte ante excepción o cancelación previa al commit.
6. Preserva el error funcional original si también falla el rollback.
7. No abre conexiones implícitas dentro de los repositorios participantes.

### RF-007 — Executor Dapper V2 mínimo

La primera entrega debe soportar:

- consulta de cero, uno o múltiples registros;
- inserción exacta;
- inserción con identidad generada de tipo `long`;
- actualización exacta;
- eliminación exacta;
- paginación determinista;
- ejecución con y sin sesión transaccional;
- parámetros tipados;
- cancelación;
- reporte exacto de filas afectadas.

Toda operación debe usar parámetros para valores. Los identificadores dinámicos deberán
pasar por validación y quoting del proveedor.

### RF-008 — Identidad generada

V2 debe retornar la identidad generada sin construir SQL específico en el repositorio.

Criterios:

1. MySQL 5.1 y MySQL 8 deben usar una estrategia certificada por el proveedor MySQL.
2. SQL Server 2022 debe usar una estrategia certificada por el proveedor SQL Server.
3. El resultado debe pertenecer a la misma conexión y operación de inserción.
4. Un valor nulo, cero o ambiguo debe tratarse como incumplimiento cuando se espera una identidad positiva.
5. La aplicación no debe conocer `LAST_INSERT_ID`, `SCOPE_IDENTITY` ni equivalentes.

### RF-009 — Paginación

V2 debe expresar límite y desplazamiento mediante un modelo neutral.

Criterios:

1. El repositorio no escribe `LIMIT` ni `TOP`.
2. El proveedor genera la sintaxis correspondiente.
3. La paginación exige orden determinista cuando pueda afectar repetibilidad.
4. Límites negativos o excesivos deben rechazarse según política.
5. La semántica observable debe ser equivalente en los tres objetivos iniciales.

### RF-010 — Bloqueos y concurrencia

V2 debe permitir solicitar un lock semántico sin exponer hints SQL al dominio.

Criterios:

1. El contrato debe expresar intención, no texto SQL.
2. MySQL debe implementar el lock compatible con 5.1 y 8.
3. SQL Server debe implementar la semántica equivalente certificada.
4. Una capacidad no equivalente debe declararse no soportada.
5. Las pruebas deben demostrar exclusión, timeout y rollback.
6. El repositorio no debe escribir `FOR UPDATE`, `UPDLOCK`, `HOLDLOCK` o `ROWLOCK`.

### RF-011 — Metadata de esquema

V2 debe ofrecer un lector tipado de metadata cuando un módulo requiera validar tablas,
columnas o índices.

Criterios:

1. El módulo no consulta directamente `information_schema` ni catálogos `sys.*`.
2. El lector normaliza nombre, tipo, longitud, precisión, nulabilidad e identidad.
3. La implementación distingue semánticas no equivalentes.
4. Los identificadores consultados deben validarse.
5. La metadata se prueba físicamente en cada versión objetivo.

### RF-012 — Clasificación neutral de errores

V2 debe convertir excepciones de proveedor a categorías estables:

- clave duplicada;
- conflicto de concurrencia;
- deadlock;
- timeout;
- cancelación;
- conexión no disponible;
- violación de integridad;
- error de sintaxis o contrato;
- error no clasificado.

La excepción pública no debe obligar a servicios o controladores a referenciar paquetes
MySQL o SQL Server.

### RF-013 — Composición de proveedor

Cada proveedor debe registrarse como un paquete coherente que aporte:

- fábrica de conexión;
- perfil y capacidades;
- estrategias SQL básicas;
- sesión y transacción;
- clasificador de errores;
- lector de metadata;
- adaptadores especializados disponibles.

Agregar un proveedor no debe introducir condiciones nuevas en repositorios existentes.

### RF-014 — Convivencia con legacy

V2 y legacy deben poder convivir temporalmente.

Criterios:

1. Introducir V2 no cambia automáticamente consumidores legacy.
2. Los contratos actuales se conservan mientras tengan consumidores.
3. No se permiten dependencias desde V2 hacia contratos legacy, salvo adaptadores internos documentados.
4. La deuda legacy se registra mediante un inventario base.
5. El inventario no puede aumentar en cambios nuevos.

### RF-015 — Migración por límite transaccional

Cuando un caso de uso combine operaciones V2 y legacy que deban ser atómicas, deberá:

1. migrar todas las operaciones del límite; o
2. adaptar temporalmente la operación legacy para usar la misma sesión V2.

Debe rechazarse cualquier diseño que produzca dos conexiones, dos transacciones o dos
commits para una sola garantía atómica.

### RF-016 — Puerto funcional

Aplicación y dominio deben depender de puertos que expresen operaciones funcionales.

No se permitirán en esas capas:

- cadenas SQL;
- `QueryOptions`;
- `IDbConnection`;
- `IDbTransaction`;
- tipos Dapper;
- tipos concretos de proveedor;
- nombres de motor.

### RF-017 — Adaptadores de consultas especiales

Una operación cuya semántica no pueda expresarse mediante el executor común debe tener
una implementación especializada de infraestructura por proveedor.

La duplicación debe limitarse a la operación o componente realmente diferente; no se
duplicará un módulo completo por defecto.

### RF-018 — Certificación por módulo

El sistema debe mantener una matriz de certificación por módulo, motor y versión.

Estados mínimos:

- Legacy;
- En migración;
- V2 MySQL parcial;
- V2 MySQL completo;
- V2 SQL Server;
- V2 cobertura inicial completa;
- V2 multi-motor ampliado.

Un módulo sólo alcanza “V2 cobertura inicial completa” cuando aprueba MySQL 5.1,
MySQL 8 y SQL Server 2022.

### RF-019 — Validación de arranque

Antes de servir tráfico, el host debe validar:

- proveedor configurado;
- versión efectiva;
- aliases obligatorios;
- capacidades requeridas por módulos activos;
- compatibilidad básica de esquema;
- configuración relevante del motor.

El fallo debe ser fail-closed y producir una causa sanitizada y accionable.

### RF-020 — Observabilidad del proveedor

La solución debe registrar como dimensiones estructuradas:

- proveedor;
- versión normalizada;
- alias lógico;
- operación lógica;
- duración;
- resultado;
- categoría neutral de error;
- estado de transacción cuando aplique.

No debe registrar SQL con valores sensibles, credenciales ni cadenas de conexión.

### RF-021 — Extensión posterior

La arquitectura debe permitir agregar un cuarto objetivo mediante nuevas implementaciones
de infraestructura.

La prueba de extensibilidad será que el cambio no requiera modificar:

- casos de uso;
- reglas de dominio;
- contratos HTTP;
- controladores;
- proveedores MySQL y SQL Server existentes.

El composition root y la matriz explícita de proveedores sí podrán ampliarse.

## 9. Requerimientos no funcionales

### RNF-001 — Compatibilidad

La infraestructura V2 debe comportarse correctamente en MySQL 5.1, MySQL 8 y SQL Server
2022 dentro de la configuración certificada.

### RNF-002 — Equivalencia funcional

Para un mismo contrato y datos equivalentes, los tres objetivos deben producir:

- el mismo resultado canónico;
- las mismas filas lógicamente afectadas;
- las mismas validaciones;
- categorías de error equivalentes;
- garantías transaccionales equivalentes.

Las diferencias internas de SQL no se consideran diferencias funcionales.

### RNF-003 — Rendimiento

V2 no debe introducir una regresión material frente al baseline MySQL del caso migrado.
Cada módulo deberá definir su presupuesto antes de certificarse. En ausencia de uno
específico:

- se compararán p50, p95 y p99;
- se conservará el número esperado de viajes a base de datos;
- una regresión superior al 10 % en p95 exigirá análisis y aceptación explícita.

### RNF-004 — Seguridad

- Todos los valores deben parametrizarse.
- Los identificadores dinámicos deben validarse contra una política estricta.
- Las cadenas de conexión y credenciales deben permanecer fuera de logs.
- Los aliases y esquemas deben provenir de configuración confiable.
- La metadata no puede convertirse en un canal de inyección.

### RNF-005 — Confiabilidad

Las conexiones y transacciones deben liberarse ante éxito, error y cancelación. Una
operación fallida no debe dejar cambios parcialmente confirmados.

### RNF-006 — Mantenibilidad

- Ningún dialecto será un objeto monolítico de consultas de negocio.
- Las capacidades se expresarán mediante contratos pequeños.
- No habrá selección por proveedor dentro de repositorios.
- El SQL especializado permanecerá localizado y probado.
- El código común no referenciará paquetes concretos de proveedor.

### RNF-007 — Testabilidad

Los contratos neutrales deben poder probarse con dobles, pero la certificación exige
además pruebas físicas. Las suites deben reutilizar los mismos escenarios y aserciones
para todos los objetivos.

### RNF-008 — Diagnóstico

Los fallos de configuración, versión, capacidad y esquema deben diferenciarse. El operador
debe poder identificar la causa sin inspeccionar una excepción concreta del proveedor.

### RNF-009 — Compatibilidad hacia atrás

La liberación inicial de V2 no debe exigir cambios simultáneos en todos los consumidores
de `IDapperCrudEngine` o `IDbConnectionFactory`.

### RNF-010 — Escalabilidad arquitectónica

El esfuerzo de agregar un proveedor debe crecer con el número de capacidades especiales,
no con el número total de servicios o controladores.

## 10. Reglas de negocio y arquitectura

### RA-001

Un despliegue no puede usar simultáneamente MySQL y SQL Server.

### RA-002

MySQL 5.1 y MySQL 8 son dos objetivos de certificación distintos, aunque compartan el
mismo proveedor lógico.

### RA-003

Las capacidades de MySQL 8 no pueden degradar o excluir silenciosamente MySQL 5.1.

### RA-004

Un módulo no se considera multi-motor por utilizar abstracciones; se considera certificado
sólo después de aprobar pruebas físicas.

### RA-005

Toda funcionalidad nueva usa V2 desde la fecha de adopción oficial.

### RA-006

No se crean consumidores nuevos de interfaces legacy.

### RA-007

Una corrección urgente puede permanecer en legacy si no amplía su acoplamiento y conserva
su límite funcional.

### RA-008

Una funcionalidad nueva que requiera atomicidad con legacy debe migrar el límite completo
o usar un adaptador transitorio sobre la sesión V2.

### RA-009

No se utiliza un fallback silencioso a otro motor, versión, alias o modo no transaccional.

### RA-010

PostgreSQL y otros proveedores no forman parte de la definición de terminado inicial.

## 11. Escenarios de aceptación

### CA-001 — Arranque MySQL 5.1

**Dado** un despliegue configurado para MySQL  
**Y** una instancia MySQL 5.1 dentro de la matriz soportada  
**Cuando** inicia la aplicación  
**Entonces** se selecciona el proveedor MySQL con perfil 5.1  
**Y** se validan aliases y capacidades  
**Y** la aplicación queda disponible sin activar funciones exclusivas de MySQL 8.

### CA-002 — Arranque MySQL 8

**Dado** un despliegue configurado para MySQL  
**Y** una instancia MySQL 8 dentro de la matriz soportada  
**Cuando** inicia la aplicación  
**Entonces** se selecciona el proveedor MySQL con perfil 8  
**Y** se validan aliases y capacidades  
**Y** las operaciones comunes conservan equivalencia con MySQL 5.1.

### CA-003 — Arranque SQL Server 2022

**Dado** un despliegue configurado para SQL Server  
**Y** una instancia SQL Server 2022 compatible  
**Cuando** inicia la aplicación  
**Entonces** se selecciona el proveedor SQL Server  
**Y** se validan edición, versión, aliases y capacidades  
**Y** no se registran adaptadores MySQL como activos.

### CA-004 — Motor desconocido

**Dado** un valor de motor no registrado  
**Cuando** inicia la aplicación  
**Entonces** el proceso falla antes de servir tráfico  
**Y** reporta un error sanitizado de proveedor no soportado.

### CA-005 — Versión no soportada

**Dado** un proveedor conocido  
**Y** una versión fuera de la matriz certificada  
**Cuando** se valida el arranque  
**Entonces** la aplicación falla de forma cerrada  
**Y** reporta la versión detectada y el rango permitido sin revelar secretos.

### CA-006 — Identidad equivalente

**Dado** el mismo contrato de inserción  
**Cuando** se ejecuta en cada objetivo inicial  
**Entonces** se crea exactamente una fila  
**Y** se retorna su identidad positiva  
**Y** el repositorio no contiene sintaxis de identidad del proveedor.

### CA-007 — Rollback conjunto

**Dado** un caso con varias escrituras en una UoW V2  
**Y** un fallo después de una escritura intermedia  
**Cuando** finaliza la operación  
**Entonces** todas las escrituras quedan revertidas  
**Y** no existe un commit parcial.

### CA-008 — Concurrencia

**Dado** dos operaciones concurrentes sobre el mismo recurso  
**Cuando** ambas solicitan el lock funcional definido  
**Entonces** cada motor conserva la política de exclusión esperada  
**Y** el resultado funcional es determinista.

### CA-009 — Convivencia

**Dado** un módulo legacy no migrado y uno nuevo V2  
**Cuando** se despliega inicialmente  
**Entonces** ambos pueden operar en el motor habilitado para sus respectivas matrices  
**Y** el módulo legacy no se modifica sólo por introducir V2.

### CA-010 — Protección contra nueva deuda

**Dado** un cambio que agrega SQL específico fuera de un adaptador autorizado  
**Cuando** se ejecuta la validación de arquitectura  
**Entonces** el pipeline falla  
**Y** identifica archivo, regla y coincidencia.

### CA-011 — Límite transaccional híbrido inválido

**Dado** un caso de uso que exige atomicidad  
**Y** una propuesta que usa una transacción V2 y otra legacy  
**Cuando** se valida la arquitectura  
**Entonces** la propuesta se rechaza hasta migrar el límite o usar la misma sesión.

### CA-012 — Certificación de módulo

**Dado** un módulo migrado a V2  
**Cuando** aprueba únicamente MySQL 8  
**Entonces** no se marca como cobertura inicial completa  
**Y** permanece pendiente MySQL 5.1 y SQL Server 2022.

## 12. Matriz de trazabilidad

| Objetivo | Requerimientos principales | Evidencia esperada |
|---|---|---|
| O-01 | RF-014, RF-016, RA-005, RA-006 | Regla CI e inventario sin crecimiento |
| O-02 | RF-002, RF-003, RF-018, RNF-001 | TRX o reporte físico por versión |
| O-03 | RF-014, RNF-009, RA-007 | Suite de regresión legacy |
| O-04 | RF-006, RF-015, RA-008 | Pruebas de commit y rollback conjunto |
| O-05 | RF-003, RF-013, RF-021, RNF-010 | Spike o cuarto proveedor sin cambios de negocio |

## 13. Evidencia mínima de certificación

Para cada motor y versión objetivo deberán conservarse:

1. versión exacta del servidor;
2. imagen o instalación utilizada;
3. driver .NET y versión;
4. charset y collation cuando aplique;
5. `sql_mode` para MySQL;
6. edición, compatibility level y collation para SQL Server;
7. nivel de aislamiento;
8. scripts de esquema y seed;
9. resultados de la suite contractual;
10. resultados de integración por módulo;
11. evidencia de commit, rollback y concurrencia;
12. fecha, commit y ambiente de ejecución.

## 14. Definición de terminado de la primera entrega

La primera entrega estará terminada únicamente cuando:

- [ ] Existan contratos V2 neutrales.
- [ ] La selección del proveedor ocurra una sola vez al arrancar.
- [ ] La versión efectiva se detecte y valide.
- [ ] MySQL 5.1 apruebe la suite contractual física.
- [ ] MySQL 8 apruebe la misma suite contractual física.
- [ ] SQL Server 2022 apruebe la misma suite contractual física.
- [ ] Exista equivalencia demostrada de identidad, paginación, transacción y errores.
- [ ] Exista una regla CI que bloquee nueva deuda.
- [ ] Se haya congelado el inventario base legacy.
- [ ] Un repositorio sencillo use V2 como referencia.
- [ ] Los dos hosts utilicen una composición de proveedor coherente.
- [ ] La infraestructura legacy siga compilando y operando.
- [ ] La observabilidad identifique proveedor y versión sin secretos.
- [ ] La guía de adopción indique cómo crear funcionalidad nueva.
- [ ] No se declare portabilidad global de módulos legacy no certificados.

## 15. Dependencias

- Paquetes actuales Dapper, MySql.Data y Microsoft.Data.SqlClient.
- Acceso a instancias descartables o contenedores representativos.
- Scripts de esquema compatibles con las versiones objetivo.
- Inventario de aliases utilizados por los hosts.
- Configuración de CI capaz de ejecutar la matriz física.
- Definición operativa exacta de las versiones menores soportadas.

## 16. Riesgos abiertos

| ID | Riesgo | Impacto | Tratamiento requerido |
|---|---|---|---|
| R-01 | MySQL 5.1 puede no disponer de una imagen automatizable estable | Alto | Definir fixture reproducible o instancia controlada |
| R-02 | Diferencias de driver frente a servidor MySQL 5.1 | Alto | Prueba de compatibilidad física y política de versión |
| R-03 | SQL mode diferente entre 5.1 y 8 | Alto | Declarar configuración certificada |
| R-04 | Collations producen orden o comparación diferente | Alto | Datos contractuales con acentos y mayúsculas |
| R-05 | `DapperCrudEngine` mezcla demasiadas responsabilidades | Alto | V2 mínimo; no copiar toda su superficie |
| R-06 | Consultas `Raw*` ocultan SQL de proveedor | Alto | Regla CI e inventario explícito |
| R-07 | Flujo híbrido genera doble transacción | Crítico | Migrar límite o compartir sesión V2 |
| R-08 | Se confunde soporte de SCRUM-377 con soporte global | Alto | Certificación por módulo |
| R-09 | Pruebas con mocks generan falsa confianza | Alto | Evidencia física obligatoria |
| R-10 | La matriz triplica tiempo de CI | Medio | Separar smoke por PR y suite completa programada |
| R-11 | Dos composition roots divergen | Alto | Registro común y prueba de composición |
| R-12 | Una capacidad SQL Server no es equivalente a MySQL | Alto | Contrato semántico y rechazo explícito |

## 17. Decisiones pendientes

| ID | Decisión |
|---|---|
| DP-01 | Versión menor exacta de MySQL 5.1 soportada. |
| DP-02 | Versiones menores de MySQL 8 incluidas en la matriz. |
| DP-03 | Edición y compatibility level de SQL Server 2022. |
| DP-04 | Charset, collation y `sql_mode` certificados en cada MySQL. |
| DP-05 | Collation y aislamiento certificados en SQL Server. |
| DP-06 | Ubicación física de contratos V2 y paquetes de proveedor. |
| DP-07 | API mínima exacta del executor V2. |
| DP-08 | Repositorio sencillo que servirá como referencia. |
| DP-09 | Formato y responsable del inventario de deuda legacy. |
| DP-10 | Política de excepciones a la regla de arquitectura. |
| DP-11 | Estrategia reproducible para pruebas de MySQL 5.1. |
| DP-12 | Fecha desde la cual V2 será obligatoria. |

## 18. Criterio arquitectónico final

La solución será considerada limpia y extensible cuando:

> agregar un proveedor implique implementar capacidades y adaptadores de infraestructura,
> registrarlo en el composition root y aprobar su matriz física, sin modificar aplicación,
> dominio, controladores ni proveedores existentes.

La solución será considerada incrementalmente adoptable cuando:

> V2 pueda entrar en producción para funcionalidad nueva sin migrar todo el legado, mientras
> una regla automática impide que aumente el acoplamiento existente y cada operación
> atómica conserva una sola sesión y transacción.
