# Plan detallado de implementación — Infraestructura multi-motor V2

## 1. Objetivo del plan

Implementar una infraestructura de datos V2 limpia y extensible, certificada inicialmente
en MySQL 5.1, MySQL 8 y SQL Server 2022, de manera que toda funcionalidad nueva pueda
construirse sobre V2 sin esperar la migración de los repositorios existentes.

Después de liberar V2, el legado se migrará gradualmente por módulo y límite
transaccional.

## 2. Principio de secuenciación

El plan tiene dos programas estrictamente ordenados:

```text
PROGRAMA A — CONSTRUIR V2
  Contratos → Proveedores → Executor/UoW → Pruebas → CI → Piloto
                                    |
                                    v
                  HITO H1: V2 LISTA PARA DESARROLLO NUEVO
                                    |
                                    v
PROGRAMA B — MIGRAR LEGADO
  Caracterizar → Delimitar transacción → Migrar → Certificar → Retirar deuda
```

Regla principal:

> No se inicia la migración masiva de repositorios existentes hasta que V2 haya alcanzado
> H1. La única migración anterior a H1 será un repositorio piloto pequeño, usado para
> validar y documentar el camino de adopción.

## 3. Cobertura

### 3.1 Primera liberación V2

Debe soportar físicamente:

- MySQL 5.1;
- MySQL 8;
- SQL Server 2022.

### 3.2 Modalidad operativa

- Un solo motor por despliegue.
- Selección única durante el arranque.
- Sin cambio de proveedor en caliente.
- Sin transacciones distribuidas.
- Sin selección de proveedor por solicitud o tenant.

### 3.3 Convivencia

- El legado conserva temporalmente `IDapperCrudEngine` e `IDbConnectionFactory`.
- Los desarrollos nuevos utilizan exclusivamente V2.
- La deuda legacy queda congelada mediante un baseline y reglas CI.
- Un flujo atómico no puede combinar dos conexiones o transacciones.

## 4. Definition of Ready del programa

Antes de iniciar código deberán resolverse y registrarse:

- [ ] Versión menor exacta de MySQL 5.1.
- [ ] Rango inicial de versiones MySQL 8.
- [ ] Edición y compatibility level de SQL Server 2022.
- [ ] Charset, collation y `sql_mode` de ambos perfiles MySQL.
- [ ] Collation y nivel de aislamiento de SQL Server.
- [ ] Estrategia reproducible para la fixture MySQL 5.1.
- [ ] Ubicación definitiva de proyectos y namespaces V2.
- [ ] Responsable técnico de la plataforma.
- [ ] Repositorio piloto elegido.
- [ ] Fecha desde la cual V2 será obligatoria.

Si una decisión de versión permanece abierta, podrá desarrollarse el contrato, pero no
cerrarse la certificación correspondiente.

## 5. Estructura objetivo de trabajo

Los nombres definitivos se ratificarán en diseño. La separación lógica esperada es:

```text
Infrastructure.Data
  Abstractions/
    Providers/
    Connections/
    Sessions/
    Execution/
    Capabilities/
    Failures/

  Common/
    Dapper/
    UnitOfWork/
    Compilation/
    Validation/
    Observability/

  Providers/
    MySql/
      Connections/
      Capabilities/
      Dialects/
      Metadata/
      Errors/
      Tests/
    SqlServer/
      Connections/
      Capabilities/
      Dialects/
      Metadata/
      Errors/
      Tests/

  Legacy/
    Adapters/
    Baseline/
```

No es obligatorio crear un repositorio físico por cada bloque. Sí es obligatorio
preservar sus fronteras de dependencia.

## 6. Fases y puertas

| Fase | Resultado | Puerta |
|---|---|---|
| F0 | Baseline, decisiones y pruebas de caracterización | G0 |
| F1 | Contratos V2 neutrales compilando | G1 |
| F2 | Selección, conexión, versión y capacidades | G2 |
| F3 | Sesión, UoW y executor mínimo | G3 |
| F4 | Proveedor MySQL 5.1/8 certificado | G4 |
| F5 | Proveedor SQL Server 2022 certificado | G5 |
| F6 | Observabilidad, CI y protección de deuda | G6 |
| F7 | Repositorio piloto y guía de adopción | **H1** |
| F8+ | Migración progresiva del legado | puertas por módulo |

## 7. Fase F0 — Preparación y baseline

### F0-T01 — Ratificar matriz de versiones

Afecta: arquitectura, DevOps y QA.

Acciones:

1. Definir versión menor de MySQL 5.1.
2. Definir versiones MySQL 8 inicialmente aceptadas.
3. Definir edición y compatibility level de SQL Server 2022.
4. Registrar drivers .NET soportados.
5. Definir configuración de charset, collation, zona horaria y aislamiento.
6. Documentar combinaciones explícitamente no soportadas.

Salida:

- Matriz versionada de compatibilidad.
- Configuraciones de fixture reproducibles.

Verificación:

- Arquitectura, DevOps y QA aprueban la matriz.
- Cada objetivo posee mecanismo de prueba disponible.

Trazabilidad: RS-02, RS-03, RF-002, RNF-001.

### F0-T02 — Congelar inventario de deuda legacy

Afecta: `MiApp.Repository` y pipeline.

Acciones:

1. Registrar archivos existentes con SQL o tipos específicos.
2. Clasificar coincidencias por proveedor y excepción autorizada.
3. Guardar el conteo y ubicación como baseline.
4. Asignar propietario funcional a cada grupo.
5. Definir que un cambio no puede incrementar el baseline.

Baseline inicial observado:

- 25 archivos con acoplamiento detectable.
- 5 pertenecientes al soporte multi-motor de `Workflow/Terminar`.
- 18 archivos legacy fuera de ese módulo.
- Aproximadamente 6.716 líneas en la superficie legacy directamente acoplada.

Salida:

- Inventario legible por humanos y CI.

Verificación:

- Ejecutar el detector sobre el commit base no produce un fallo.
- Agregar deliberadamente una coincidencia de prueba sí produce un fallo.

Trazabilidad: RF-014, RA-005, RA-006.

### F0-T03 — Caracterizar infraestructura actual

Afecta:

- `DbConnectionFactory.cs`;
- `DapperCrudEngine.cs`;
- registros DI de ambos hosts;
- pruebas existentes.

Acciones:

1. Crear pruebas que capturen comportamiento actual de alias.
2. Caracterizar quoting, paginación e identidad.
3. Caracterizar conteos de filas y resultados.
4. Caracterizar commit, rollback y disposición.
5. Registrar comportamientos que V2 no copiará por ser defectos.
6. Separar compatibilidad requerida de accidentes legacy.

Salida:

- Suite de caracterización.
- Registro de compatibilidad intencional.

Verificación:

- La suite aprueba antes de comenzar el refactor.

### Puerta G0

- [ ] Matriz de versiones aprobada.
- [ ] Fixtures disponibles.
- [ ] Baseline legacy congelado.
- [ ] Suite de caracterización verde.
- [ ] Repositorio piloto seleccionado.

## 8. Fase F1 — Contratos V2 neutrales

### F1-T01 — Crear tipos fundamentales

Crear contratos o value objects para:

- `DatabaseEngine`;
- `DatabaseAlias`;
- `DatabaseServerInfo`;
- `DatabaseProfile`;
- `DatabaseCapabilities`;
- `DatabaseFailure`;
- `DatabaseFailureKind`;
- opciones de transacción;
- opciones de paginación.

Reglas:

- No referenciar Dapper.
- No referenciar MySql.Data.
- No referenciar Microsoft.Data.SqlClient.
- No transportar cadenas de conexión.
- Validar invariantes en construcción.

Verificación:

- Pruebas unitarias de valores válidos e inválidos.
- Prueba de arquitectura de referencias prohibidas.

Trazabilidad: RF-001 a RF-003, RF-012.

### F1-T02 — Definir contratos de proveedor

Contratos mínimos:

- `IDatabaseProvider`;
- `IDatabaseProviderResolver`;
- `IServerVersionReader`;
- `IDatabaseCapabilityGate`.

Responsabilidades:

- resolver proveedor;
- detectar versión real;
- construir perfil;
- validar capacidades;
- rechazar combinaciones desconocidas.

No incluir consultas de negocio.

### F1-T03 — Definir contratos de conexión y sesión

Contratos mínimos:

- `IDatabaseConnectionFactory`;
- `IDatabaseSessionFactory`;
- `IDatabaseSession`;
- `IDatabaseUnitOfWork`.

Definir explícitamente:

- propiedad de conexión;
- propiedad de transacción;
- reglas de commit y rollback;
- cancelación;
- disposición;
- comportamiento ante commit incierto.

Trazabilidad: RF-004 a RF-006.

### F1-T04 — Definir executor mínimo

Contrato inicial:

- query de colección;
- query de uno o ninguno;
- query de exactamente uno;
- insert exacto;
- insert con identidad `long`;
- update exacto;
- delete exacto;
- ejecución con sesión;
- ejecución autónoma no transaccional.

No portar todavía toda la API de `IDapperCrudEngine`.

Trazabilidad: RF-007.

### F1-T05 — Definir capacidades SQL pequeñas

Contratos internos:

- quoting;
- compilación de identificadores;
- paginación;
- identidad;
- lock;
- metadata;
- clasificación de errores.

Evitar un `IDatabaseDialect` monolítico.

### Puerta G1

- [ ] Contratos compilan sin paquetes concretos de proveedor.
- [ ] Pruebas unitarias de invariantes aprueban.
- [ ] Aplicación y dominio no referencian infraestructura concreta.
- [ ] Revisión arquitectónica aprueba responsabilidades.
- [ ] No se agregó funcionalidad legacy a V2.

## 9. Fase F2 — Selección, conexión, versión y capacidades

### F2-T01 — Implementar resolver de proveedor

Acciones:

1. Leer configuración tipada.
2. Resolver exactamente un paquete registrado.
3. Rechazar motor ausente, ambiguo o desconocido.
4. Mantener proveedor inmutable.
5. Eliminar selección repetida dentro de V2.

Verificación:

- Casos `mysql`, `sqlserver`, ausente y desconocido.
- Prueba de que un repositorio V2 no consulta `DbEngine`.

### F2-T02 — Implementar conexión por alias

Acciones:

1. Resolver alias lógico.
2. Obtener secreto desde configuración.
3. Crear conexión con el proveedor activo.
4. Abrir con cancelación.
5. Disponer recursos si falla la apertura.
6. Sanitizar errores.

Verificación:

- Alias válido.
- Alias inexistente.
- Secreto vacío.
- Tipo de conexión incorrecto.
- Cancelación durante apertura.
- No exposición de cadena de conexión.

### F2-T03 — Implementar detección de servidor

MySQL:

- leer versión efectiva;
- clasificar perfil 5.1 u 8;
- validar charset, collation y `sql_mode`.

SQL Server:

- leer versión y edición;
- validar compatibility level;
- validar collation y aislamiento requerido.

Verificación física en los tres objetivos.

### F2-T04 — Implementar gate de capacidades

Acciones:

1. Cada módulo activo declara capacidades.
2. El perfil publica capacidades.
3. El gate compara ambas colecciones.
4. Una ausencia impide Ready.
5. El fallo identifica módulo y capacidad sin secretos.

### F2-T05 — Unificar registro de ambos hosts

Afecta:

- `DocuArchi.Api/Program.cs`;
- `DocuArchiCore/Program.cs`.

Acciones:

1. Crear una extensión común de registro.
2. Invocarla desde ambos hosts.
3. Evitar ramas duplicadas.
4. Agregar prueba de composición para cada perfil.

### Puerta G2

- [ ] Cada objetivo inicial llega a un perfil correcto.
- [ ] Versiones no soportadas fallan antes de Ready.
- [ ] Ambos hosts registran la misma infraestructura.
- [ ] Aliases y capacidades se validan.
- [ ] No existe fallback silencioso.

## 10. Fase F3 — Sesión, UoW y executor

### F3-T01 — Implementar sesión

Estados mínimos:

- creada;
- abierta;
- en transacción;
- confirmada;
- revertida;
- fallida;
- dispuesta.

Verificación:

- no permite doble commit;
- rollback no confirma;
- dispone transacción antes de conexión;
- no usa una transacción de otra conexión;
- rechaza comandos después de completarse.

### F3-T02 — Implementar unidad de trabajo

Algoritmo:

1. abrir sesión;
2. iniciar transacción;
3. ejecutar delegado;
4. validar cancelación antes del commit;
5. confirmar exactamente una vez;
6. ante error, intentar rollback con token independiente;
7. preservar el error original;
8. registrar un fallo adicional de rollback;
9. disponer recursos.

Pruebas:

- commit;
- excepción antes de escritura;
- excepción después de escritura;
- cancelación;
- fallo de commit;
- fallo de rollback;
- disposición.

### F3-T03 — Implementar compilador de comandos

Cubrir:

- identificadores simples y calificados;
- parámetros;
- filtros exactos;
- null/not null;
- listas;
- orden;
- paginación;
- inserción;
- actualización y eliminación con filtro obligatorio.

Regla:

- update/delete sin predicado deben rechazarse salvo contrato administrativo explícito.

### F3-T04 — Implementar executor Dapper

Acciones:

1. Recibir especificación interna.
2. Compilar con capacidades activas.
3. Usar sesión proporcionada o abrir conexión autónoma.
4. Parametrizar valores.
5. mapear resultados.
6. devolver conteos exactos.
7. clasificar excepciones.
8. propagar cancelación.

### F3-T05 — Implementar estrategia de identidad

MySQL:

- misma conexión;
- compatible con 5.1 y 8;
- una fila y clave positiva.

SQL Server:

- misma conexión y scope;
- una fila y clave positiva.

Pruebas físicas para concurrencia de inserciones.

### F3-T06 — Implementar paginación y locks

Paginación:

- orden determinista;
- límites validados;
- equivalencia entre `LIMIT` y `TOP/OFFSET`.

Locks:

- intención neutral;
- estrategia MySQL;
- estrategia SQL Server;
- timeout y cancelación;
- prueba de dos sesiones concurrentes.

### F3-T07 — Implementar clasificación de errores

Mapear por proveedor:

- duplicado;
- deadlock;
- timeout;
- cancelación;
- conexión;
- integridad;
- concurrencia;
- contrato/esquema;
- desconocido.

Verificación:

- ninguna excepción concreta cruza hacia aplicación.
- mensaje público sanitizado.
- excepción original disponible sólo para diagnóstico interno.

### Puerta G3

- [ ] Executor mínimo cubierto unitariamente.
- [ ] UoW demuestra un commit y rollback.
- [ ] Identidad, paginación y locks tienen contratos comunes.
- [ ] No hay cast de proveedor fuera de paquetes permitidos.
- [ ] Ningún repositorio V2 abre conexión dentro de una UoW.

## 11. Fase F4 — Proveedor MySQL 5.1 y MySQL 8

### F4-T01 — Construir paquete MySQL

Implementar:

- connection factory;
- version reader;
- perfiles 5.1 y 8;
- quoting;
- identidad;
- paginación;
- lock;
- metadata;
- exception classifier;
- session factory.

### F4-T02 — Definir baseline común

La ruta común debe funcionar en MySQL 5.1. Capacidades exclusivas de MySQL 8 deberán:

- ser opt-in;
- declararse en el perfil;
- rechazarse en 5.1;
- tener pruebas separadas;
- no cambiar semántica del contrato común.

### F4-T03 — Crear fixture MySQL 5.1

La fixture debe registrar:

- imagen o instancia;
- versión;
- driver;
- charset;
- collation;
- `sql_mode`;
- zona horaria;
- aislamiento;
- scripts de esquema.

Si no existe una imagen reproducible, usar una instancia controlada con proceso
documentado. Sin evidencia física no se cierra G4.

### F4-T04 — Crear fixture MySQL 8

Usar exactamente los mismos escenarios contractuales y datos de MySQL 5.1, añadiendo
casos de compatibilidad:

- palabras reservadas;
- charset y collation;
- modo estricto;
- fechas;
- booleanos;
- identidad;
- locks;
- metadata.

### F4-T05 — Ejecutar suite de equivalencia

Comparar:

- resultado canónico;
- filas afectadas;
- identidad;
- rollback;
- concurrencia;
- errores neutrales;
- rendimiento baseline.

### Puerta G4

- [ ] MySQL 5.1 aprueba suite contractual física.
- [ ] MySQL 8 aprueba la misma suite.
- [ ] Diferencias de capacidades están documentadas.
- [ ] No se utilizan capacidades de 8 en el baseline 5.1.
- [ ] Evidencia ligada a commit y driver.

## 12. Fase F5 — Proveedor SQL Server 2022

### F5-T01 — Inventariar y reutilizar SCRUM-377

Revisar componentes existentes:

- dialecto SQL Server;
- UoW SQL Server;
- session factory;
- task lock reader;
- idempotency lock reader;
- topology metadata reader;
- pruebas Testcontainers.

Clasificar cada pieza:

- reutilizable directamente;
- extraíble a capacidad transversal;
- específica de Workflow;
- reemplazable.

No portar nombres o reglas Workflow al núcleo común.

### F5-T02 — Construir paquete SQL Server

Implementar o adaptar:

- connection factory;
- version reader;
- perfil SQL Server 2022;
- quoting;
- identidad;
- paginación;
- lock;
- metadata;
- exception classifier;
- session factory.

### F5-T03 — Crear fixture contractual SQL Server

Usar los mismos contratos y datos lógicos de MySQL.

Agregar validaciones de:

- edición;
- compatibility level;
- collation;
- esquema;
- identidad;
- hints/locks equivalentes;
- deadlock;
- timeout;
- metadata `sys.*`.

### F5-T04 — Probar equivalencia cruzada

La suite debe producir resultados canónicos equivalentes a ambas versiones MySQL.

### Puerta G5

- [ ] SQL Server 2022 aprueba suite contractual física.
- [ ] Las piezas reutilizadas de SCRUM-377 mantienen sus pruebas.
- [ ] El núcleo común no contiene SQL Server específico.
- [ ] No se codifican esquemas de negocio globales en el proveedor.
- [ ] Evidencia ligada a commit, driver y servidor.

## 13. Fase F6 — Operación y protección arquitectónica

### F6-T01 — Implementar validación de arranque

Validar antes de Ready:

- motor;
- versión;
- aliases;
- configuración;
- capacidades de módulos;
- conectividad;
- contrato mínimo de esquema cuando aplique.

### F6-T02 — Implementar observabilidad

Dimensiones:

- proveedor;
- perfil;
- versión;
- alias;
- operación lógica;
- duración;
- filas;
- categoría de error;
- resultado de transacción;
- correlación.

Nunca registrar:

- contraseña;
- cadena de conexión;
- valores sensibles;
- SQL interpolado.

### F6-T03 — Crear regla CI anti-deuda

Detectar fuera de rutas autorizadas:

- tipos MySQL, SqlClient y Npgsql;
- `DbEngine`;
- cadenas de conexión;
- `LAST_INSERT_ID`;
- `SCOPE_IDENTITY`;
- `RETURNING`;
- `LIMIT`, `TOP`;
- `FOR UPDATE`, `UPDLOCK`;
- `information_schema` y catálogos `sys.*`;
- nuevos consumidores legacy.

La regla debe diferenciar:

- código nuevo;
- baseline legacy;
- proveedor autorizado;
- migración;
- prueba física.

### F6-T04 — Diseñar matriz CI

Por pull request:

- build;
- unitarias;
- arquitectura;
- smoke contractual de proveedores disponibles.

Programada o previa a release:

- matriz física completa;
- concurrencia;
- rollback;
- rendimiento;
- evidencia persistida.

### F6-T05 — Crear health checks

Separar:

- liveness;
- readiness;
- conectividad;
- compatibilidad de versión;
- capacidades;
- esquema de módulos activos.

### Puerta G6

- [ ] Nueva deuda falla en CI.
- [ ] Baseline existente no bloquea la adopción.
- [ ] Logs y métricas son sanitizados.
- [ ] Readiness refleja incompatibilidades.
- [ ] Matriz completa se ejecuta reproduciblemente.

## 14. Fase F7 — Piloto y habilitación de desarrollo nuevo

### F7-T01 — Elegir repositorio piloto

Criterios:

- lectura o CRUD sencillo;
- sin transacción distribuida;
- sin metadata dinámica;
- sin SQL complejo;
- pruebas existentes;
- impacto funcional acotado.

No elegir inicialmente:

- `RegistrarRadicacionEntranteRepository`;
- Editor completo;
- Workflow/RutaTrabajo;
- repositorios con metadata;
- un flujo que combine múltiples commits.

### F7-T02 — Crear puerto funcional

El puerto debe expresar la operación de aplicación y no exponer:

- Dapper;
- `QueryOptions`;
- conexión;
- transacción;
- motor;
- SQL.

### F7-T03 — Implementar adaptador V2 piloto

Usar exclusivamente:

- executor V2;
- UoW V2 si aplica;
- especificaciones internas;
- proveedor activo.

No agregar ramas por motor.

### F7-T04 — Certificar piloto

Ejecutar los mismos escenarios en:

- MySQL 5.1;
- MySQL 8;
- SQL Server 2022.

Comparar resultado funcional, errores y rendimiento.

### F7-T05 — Publicar guía de adopción

Debe mostrar:

1. cómo definir un puerto funcional;
2. cuándo usar executor;
3. cuándo usar UoW;
4. cómo solicitar una capacidad;
5. cómo crear un adaptador específico;
6. cómo escribir pruebas reutilizables;
7. qué dependencias están prohibidas;
8. cómo registrar un módulo;
9. cómo declarar capacidades;
10. cómo actualizar la matriz.

### F7-T06 — Activar política V2

Desde la fecha acordada:

- todo desarrollo nuevo usa V2;
- no se aceptan nuevos consumidores legacy;
- las excepciones requieren decisión arquitectónica temporal;
- cada módulo nuevo nace con matriz de tres objetivos.

## 15. Hito H1 — V2 lista para nuevas implementaciones

H1 se alcanza cuando:

- [ ] G0 a G6 están cerradas.
- [ ] El piloto aprueba en MySQL 5.1, MySQL 8 y SQL Server 2022.
- [ ] Ambos hosts usan el mismo composition root V2.
- [ ] La guía está publicada.
- [ ] La regla anti-deuda está activa.
- [ ] Existe plantilla de pruebas por módulo.
- [ ] Los equipos pueden implementar un repositorio nuevo sin tocar infraestructura base.
- [ ] No se requiere migrar un repositorio legacy para crear funcionalidad independiente.
- [ ] Las limitaciones y capacidades están visibles.
- [ ] Arquitectura, QA y plataforma aprueban la salida.

Resultado:

> A partir de H1, nuevas funcionalidades pueden desarrollarse y liberarse sobre V2. La
> migración del legado se ejecuta en paralelo según prioridad, sin volver a construir sobre
> la infraestructura anterior.

## 16. Programa B — Migración gradual del legado

Este programa empieza después de H1.

### F8-T01 — Priorizar backlog

Clasificar módulos por:

- valor de negocio;
- frecuencia de cambio;
- deuda de proveedor;
- riesgo transaccional;
- cobertura existente;
- necesidad de desplegar en SQL Server;
- volumen y rendimiento.

Orden técnico recomendado:

1. consultas/CRUD sencillos;
2. módulos sin transacción;
3. módulos con una sola tabla;
4. Workflow/Terminar;
5. Workflow/RutaTrabajo;
6. metadata dinámica;
7. Editor;
8. Radicación entrante.

La prioridad de negocio puede alterar el orden, pero no omitir las puertas.

### F8-T02 — Crear ficha de migración por módulo

Registrar:

- propietario;
- puertos funcionales;
- repositorios;
- tablas;
- aliases;
- SQL específico;
- transacciones;
- locks;
- identidades;
- metadata;
- DDL;
- pruebas existentes;
- dependencias con otros módulos;
- estado de certificación.

### F8-T03 — Caracterizar comportamiento

Antes de modificar:

- happy paths;
- vacíos;
- errores;
- conteos;
- transacciones;
- concurrencia;
- rendimiento;
- compatibilidad MySQL.

### F8-T04 — Delimitar atomicidad

Determinar si el módulo:

- es sólo lectura;
- escribe sin transacción coordinada;
- posee UoW propia;
- comparte transacción con otros repositorios;
- abre conexiones ocultas;
- ejecuta commits internos.

No dividir una unidad atómica entre legacy y V2.

### F8-T05 — Migrar operaciones portables

Sustituir CRUD simple por executor V2 sin crear variantes por proveedor.

### F8-T06 — Extraer operaciones especiales

Crear adaptadores específicos sólo para:

- locks;
- identidad especial;
- metadata;
- consultas optimizadas;
- funciones no portables.

### F8-T07 — Crear DDL por proveedor

Entregar scripts idempotentes o versionados para los tres objetivos iniciales.

### F8-T08 — Certificar módulo

Ejecutar:

- caracterización;
- integración;
- rollback;
- concurrencia;
- errores;
- rendimiento;
- matriz física completa.

### F8-T09 — Cambiar composición

Activar el adaptador V2 del módulo mediante DI. No seleccionar dentro del repositorio.

### F8-T10 — Retirar deuda

Cuando no queden consumidores:

- eliminar adaptador temporal;
- reducir baseline;
- retirar contratos legacy correspondientes;
- actualizar matriz y documentación.

## 17. Puerta de migración por módulo

Un módulo se marca “V2 cobertura inicial completa” cuando:

- [ ] Tiene puertos funcionales neutrales.
- [ ] No referencia contratos legacy.
- [ ] No abre conexiones dentro de una UoW.
- [ ] No contiene SQL específico fuera de adaptadores.
- [ ] Su DDL existe para los tres objetivos.
- [ ] Aprueba MySQL 5.1.
- [ ] Aprueba MySQL 8.
- [ ] Aprueba SQL Server 2022.
- [ ] Demuestra rollback y concurrencia cuando aplican.
- [ ] Cumple presupuesto de rendimiento.
- [ ] Actualiza inventario y matriz.
- [ ] Tiene procedimiento de rollback de despliegue.

## 18. Plan específico para SCRUM-377

SCRUM-377 no debe reimplementarse. Debe migrarse después de estabilizar V2.

Pasos:

1. Mapear `IWorkflowDatabaseDialect` a capacidades V2.
2. Reutilizar perfiles y factories comunes.
3. Conservar en Workflow sólo topología y reglas de dominio.
4. Adaptar su UoW a `IDatabaseUnitOfWork`.
5. Mantener stores y locks especializados cuando sean realmente propios.
6. Evitar esquemas globalmente codificados.
7. Ejecutar pruebas existentes MySQL y SQL Server.
8. Agregar certificación explícita MySQL 8.
9. Retirar duplicación DI por proveedor.
10. Reducir contratos específicos sólo cuando no tengan consumidores.

## 19. Estrategia de ramas y entregas

Entregas recomendadas:

| Entrega | Contenido |
|---|---|
| E1 | Baseline, decisiones y contratos V2 |
| E2 | Selección, conexión, versión y capacidades |
| E3 | Sesión, UoW y executor |
| E4 | MySQL 5.1 y MySQL 8 certificados |
| E5 | SQL Server 2022 certificado |
| E6 | CI, observabilidad y health checks |
| E7 | Piloto, guía y activación V2 |
| E8+ | Un módulo legacy por entrega o límite transaccional |

Cada entrega debe ser compilable, testeable y reversible. No mantener ramas largas con
todos los proveedores sin integración frecuente.

## 20. Paralelización segura

Después de G1 pueden avanzar en paralelo:

- proveedor MySQL;
- proveedor SQL Server;
- suite contractual;
- regla de arquitectura;
- observabilidad.

No paralelizar sin contrato estable:

- executor y estrategias de identidad;
- sesión y UoW;
- perfiles y capability gate.

Después de H1 pueden avanzar en paralelo módulos legacy independientes. Los módulos que
comparten transacción deben permanecer en la misma línea de trabajo.

## 21. Estimación

### Programa A — V2 lista para nuevas implementaciones

| Área | Días-persona |
|---|---:|
| F0 Preparación y baseline | 3–5 |
| F1 Contratos | 3–5 |
| F2 Proveedor, conexión y validación | 3–5 |
| F3 Sesión, UoW y executor | 7–11 |
| F4 MySQL 5.1 y 8 | 7–11 |
| F5 SQL Server 2022 | 4–7 |
| F6 Operación y CI | 3–5 |
| F7 Piloto y guía | 3–5 |
| Total con solapamiento razonable | **25–41 días-persona** |

Calendario orientativo:

- una persona: 6–9 semanas;
- dos personas coordinadas: 4–6 semanas;
- tres personas: 3–5 semanas, manteniendo ownership claro del núcleo.

### Programa B — Legado

Se estima por módulo después de caracterización. La evaluación inicial ubica la
certificación global restante en aproximadamente 45–70 días-persona, pero no bloquea H1.

## 22. Riesgos de ejecución

| Riesgo | Control |
|---|---|
| Copiar completo `DapperCrudEngine` a V2 | API mínima y revisión G1 |
| Diseñar sólo para MySQL 8 | Suite MySQL 5.1 desde F4 |
| Declarar SQL Server por evidencia de un solo módulo | Suite transversal y matriz |
| Comenzar migración antes de estabilizar V2 | Prohibición explícita antes de H1 |
| Mezclar transacciones legacy/V2 | Puerta por límite transaccional |
| Frenar desarrollo durante la migración | V2 obligatoria para nuevo desarrollo desde H1 |
| Crear excepciones permanentes | Propietario y fecha de retiro |
| CI demasiado lento | Smoke por PR y matriz completa programada |
| Dos hosts divergen | Composition root compartido |
| Abstracción monolítica | Capacidades pequeñas y puertos funcionales |

## 23. Responsabilidad sugerida

| Frente | Responsable primario |
|---|---|
| Contratos y fronteras | Arquitectura |
| Executor, sesión y UoW | Plataforma de datos |
| Proveedor MySQL | Plataforma + DBA MySQL |
| Proveedor SQL Server | Plataforma + DBA SQL Server |
| Fixtures y matriz | QA/DevOps |
| Regla CI | Plataforma/DevOps |
| Piloto | Equipo de módulo + plataforma |
| Migración legacy | Equipo propietario del dominio |
| Certificación | QA + propietario + arquitectura |

## 24. Criterio de éxito

El plan tendrá éxito cuando:

1. todo desarrollo nuevo pueda usar V2 sin crear lógica por proveedor;
2. las mismas pruebas aprueben MySQL 5.1, MySQL 8 y SQL Server 2022;
3. el inventario legacy no crezca;
4. los módulos existentes puedan migrarse sin detener nuevas entregas;
5. cada operación atómica conserve una única sesión;
6. agregar un proveedor futuro no requiera modificar aplicación o dominio.

