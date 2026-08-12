# PROMPT-11 - E2E configurable, reutilizable y descubrible desde el orquestador

## Rol esperado

Actúa como arquitecto e implementador senior de Node.js, pruebas de integración, seguridad RBAC y automatización de repositorios. Debes ampliar la plataforma de pruebas que **ya existe** en este repositorio; no crear un runner paralelo ni sustituir las pruebas E2E específicas que ya son evidencia válida.

El resultado debe proporcionar documentación técnica y comandos reproducibles para descubrir, seleccionar y ejecutar la capacidad E2E adecuada para un ticket, con especial cuidado sobre autenticación, permisos, mutaciones y concurrencia.

## Problema a resolver

El repositorio ya tiene un agente de pruebas en `Tools/e2e-agent/`, pruebas E2E vivas por ticket, flujos declarativos, pruebas de carga y pruebas unitarias de concurrencia. Sin embargo, esas capacidades están distribuidas entre código, documentación, configuraciones locales y archivos `*.live.e2e.test.js`.

Esto facilita que una persona o un agente que recibe una petición genérica de “crear una E2E” no reconozca los insumos existentes y termine proponiendo un runner nuevo, una prueba simulada o cambios ajenos a la prueba (API, base de datos, perfiles o `opsxj.ps1`).

La solución debe convertir el conocimiento existente en una ruta de decisión visible y configurable, sin concentrar la ejecución E2E dentro de `opsxj:orchestrate:new`.

## Contexto obligatorio que debes inspeccionar antes de modificar

Lee completamente, y usa como fuente de diseño, al menos los siguientes archivos y directorios:

- `Tools/e2e-agent/README.md`.
- `Tools/e2e-agent/docs/CONFIGURACION.md` y `Tools/e2e-agent/docs/LOAD_TESTING.md`.
- `Tools/e2e-agent/config.local.example.json`.
- `Tools/e2e-agent/src/flowRegistry.js`, `flowPlanner.js`, `flowRunner.js`, `probeRunner.js`, `auth.js`, `httpClient.js`, `concurrencyRunner.js`, `loadRunner.js`, `loadScheduler.js`, `loadGuards.js`, `loadReporter.js` y los módulos de enmascaramiento o reporte relacionados.
- `Tools/e2e-agent/test/`, con énfasis en los runners vivos de SCRUM-293, SCRUM-325, SCRUM-362 y SCRUM-364, además de `concurrencyRunner.test.js` y `load.test.js`.
- `Docs/Architecture/AgentePruebasE2E/` y la documentación E2E de los tickets anteriores que exista en `Docs/`.
- `tests/TramiteDiasVencimiento.Tests/RegistrarEntranteConcurrencyTests.cs` y `Docs/Radicacion/Tramite/PruebasConcurrencia.md`.
- `Tools/jira-open/opsxj.ps1`, únicamente las funciones que generan artefactos y validan el contenido de tareas E2E de `opsxj:orchestrate:new`.
- Los prompts previos en `Docs/Architecture/orquestador/` para respetar la convención documental.

Documenta qué evidencia concreta reutilizas. No deduzcas capacidades que el código actual no tenga.

## Objetivo

Implementa una extensión incremental del agente E2E existente que permita:

1. Inventariar, sin red ni credenciales, las pruebas, flujos, capacidades y documentación ya disponibles para un ámbito funcional.
2. Declarar escenarios E2E reutilizables y seguros con la infraestructura existente de autenticación, HTTP, validación, reporte y enmascaramiento.
3. Distinguir con precisión entre:
   - prueba E2E HTTP real;
   - prueba E2E específica por ticket;
   - flujo declarativo genérico;
   - prueba de carga;
   - concurrencia unitaria o de integración;
   - verificación de autorización, lectura y operación.
4. Dejar una integración ligera en `opsxj:orchestrate:new` que haga visible el paso de exploración E2E, sin que el orquestador inicie procesos Node.js, acceda a una API, haga login, consulte una base de datos ni ejecute pruebas.

## Decisiones arquitectónicas obligatorias

### 1. Una sola plataforma E2E

La implementación debe vivir en `Tools/e2e-agent/` y reutilizar sus módulos existentes. Está prohibido crear un segundo framework, un segundo cliente HTTP, una segunda ruta de autenticación o una carpeta de runners sin conexión con el agente actual.

Los runners vivos existentes deben continuar ejecutándose como están. Si extraes código común, conserva su semántica y agrega pruebas de regresión; no los reemplaces por una abstracción que reduzca sus aserciones de negocio o RBAC.

### 2. Inventario local, determinista y de solo lectura

Agrega al agente un comando de inventario, por ejemplo:

```powershell
npm.cmd --prefix Tools/e2e-agent run e2e:inventory -- --scope "contexto historico" --format json
```

El nombre definitivo puede variar si encaja mejor con los scripts actuales, pero debe ser corto, documentado y estable.

El inventario debe:

- funcionar sin `config.local.json`, secretos, URL, API ni base de datos;
- explorar los archivos versionados relevantes del agente y la documentación técnica asociada;
- clasificar resultados como `live_e2e`, `declared_flow`, `generic_flow`, `load`, `unit_concurrency`, `contract` o una taxonomía equivalente explícitamente documentada;
- indicar la fuente real de cada hallazgo (ruta de archivo y, cuando sea útil, identificador de flujo o ticket);
- proponer el comando existente más apropiado para continuar, sin afirmar que ya se ejecutó;
- reportar cobertura vacía o ambigua de forma honesta, sin inventar un escenario;
- emitir salida humana y JSON estable, apto para evidencia y automatización;
- no incluir credenciales, tokens, cookies, cadenas de conexión ni contenido de `config.local.json`.

No construyas un catálogo manual duplicado. El inventario debe derivarse de los artefactos existentes y tener pruebas que demuestren que detecta nuevos archivos compatibles sin modificar una lista central.

### 3. Escenarios declarativos seguros

Amplía el mecanismo declarativo existente para modelar escenarios que un flujo genérico no puede expresar bien, especialmente autorización y resultados negativos. Define un esquema versionado y versionable para escenarios sin secretos. Puede ser un archivo bajo una carpeta del agente, o una sección claramente separada de la configuración, pero su ubicación, precedencia y ciclo de vida deben estar documentados.

El esquema debe permitir como mínimo:

- nombre, objetivo, ticket opcional y etiquetas funcionales;
- perfil o alias de autenticación, siempre referenciado desde configuración local y nunca con contraseña en el escenario;
- pasos HTTP explícitos con método, ruta, parámetros permitidos y dependencia entre pasos;
- expectativas de estado HTTP, contrato y campos no sensibles de respuesta;
- aserciones declaradas de permisos o claims presentes y ausentes, sin registrar el JWT completo;
- casos negativos controlados, incluidos intentos de elevar un permiso mediante body, query o header;
- clasificación explícita de mutación, `dryRun` y necesidad de autorización adicional;
- metadatos de seguridad para que un `POST`, `PUT`, `PATCH` o `DELETE` no se ejecute por accidente;
- evidencia sanitizada: estado, duración, identificador de paso, resultado de aserciones y huellas no reversibles si son necesarias.

Reutiliza `auth.js`, `httpClient.js`, validadores, planificador, guardas de carga y reporter existente. Un escenario no debe abrir rutas de red o de autenticación paralelas.

La política segura por defecto es obligatoria:

- las mutaciones están denegadas por defecto;
- `DELETE` permanece denegado salvo una autorización explícita, revisada y documentada;
- una expectativa de `403` no habilita una mutación: debe existir una razón de seguridad y el payload debe ser inocuo o `dryRun` cuando la API lo soporte;
- no se crean usuarios, perfiles, permisos, datos maestros ni cambios de base de datos desde la prueba;
- el runner se detiene antes de una operación si el perfil efectivo no cumple las precondiciones declaradas.

### 4. Carga y concurrencia sin afirmaciones falsas

Reutiliza el programador, guardas, métricas y reportes de carga actuales. No presentes una prueba con un único JWT compartido como una validación de concurrencia entre identidades o perfiles RBAC.

Si se habilita una opción equivalente a `authPerUser`, implementa realmente un login aislado por usuario virtual/perfil y verifica con pruebas que los tokens no se comparten. Si esa capacidad no se implementa en este cambio, déjala explícitamente fuera del comando y de la documentación; no la promociones como disponible.

La documentación debe explicar que la prueba unitaria existente de `RegistrarEntrante...ConcurrencyTests` valida una condición distinta de una E2E HTTP concurrente con identidades y datos persistentes.

### 5. Integración mínima con `opsxj:orchestrate:new`

`opsxj:orchestrate:new` ya coordina muchas responsabilidades. Su integración debe limitarse a orientar y exigir trazabilidad documental:

- actualiza la tarea E2E generada para que remita al inventario del agente E2E y solicite registrar la decisión tomada: reutilizar runner vivo, declarar escenario, usar flujo genérico, usar carga/concurrencia o justificar que no aplica;
- ajusta el validador de prompts/tareas solamente para comprobar que esa exploración y su evidencia están mencionadas;
- no ejecutes el comando de inventario desde PowerShell, no inicies Node.js, no leas archivos de configuración local, no hagas login y no bloquees la creación del ticket por falta de ambiente;
- no modifiques tareas ajenas del orquestador ni conviertas `opsxj.ps1` en dueño de la lógica de descubrimiento, ejecución o reporte E2E.

La fuente de verdad del descubrimiento y de los comandos debe seguir siendo `Tools/e2e-agent/`.

## Comandos que deben quedar documentados

Incluye en la documentación comandos Windows/PowerShell ejecutables y explica el resultado esperado de cada uno. Ajusta los nombres si decides una convención distinta, pero no omitas estas categorías:

```powershell
# Inventario local, sin red ni secretos.
npm.cmd --prefix Tools/e2e-agent run e2e:inventory -- --scope "<modulo o ticket>" --format json

# Pruebas unitarias del inventario, esquema y runner nuevo, más las regresiones de carga/concurrencia.
node --test Tools/e2e-agent/test/<pruebas-nuevas>.test.js Tools/e2e-agent/test/load.test.js Tools/e2e-agent/test/concurrencyRunner.test.js

# Validación de un escenario sin ejecutar mutaciones reales.
npm.cmd --prefix Tools/e2e-agent run <comando-scenario-dry> -- --scenario <id> --config Tools/e2e-agent/config.local.json

# Ejecución E2E real, únicamente con ambiente y credenciales locales autorizadas.
npm.cmd --prefix Tools/e2e-agent run <comando-scenario-run> -- --scenario <id> --config Tools/e2e-agent/config.local.json

# Flujo de carga, solo si el escenario y las credenciales cumplen las guardas declaradas.
npm.cmd --prefix Tools/e2e-agent run <comando-scenario-load> -- --scenario <id> --users 2 --iterations 5

# Creación normal del cambio: no ejecuta E2E; solamente genera la tarea de exploración.
npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:new -- SCRUM-<ID> -NonInteractive
```

No uses valores reales de usuarios, contraseñas, tokens, cadenas de conexión, hosts privados ni datos personales en ejemplos, salidas o evidencias.

## Pruebas obligatorias

Agrega y ejecuta pruebas automatizadas proporcionales al cambio. Como mínimo valida:

1. El inventario detecta artefactos E2E existentes por sus metadatos o convenciones reales, incluidos los runners vivos relevantes, sin una lista manual de tickets.
2. Un ámbito sin coincidencias devuelve una recomendación honesta y no intenta conectarse a un servicio.
3. La salida JSON es determinista, no expone secretos y distingue hallazgos de recomendaciones.
4. El esquema rechaza rutas, métodos, mutaciones y expectativas inseguras o incompletas.
5. Un escenario de autorización puede expresar lectura permitida, operación denegada y manipulación de body/query/header sin registrar el token.
6. Las guardas de mutación se conservan para escenarios nuevos y para los comandos de carga.
7. Si se implementa autenticación por usuario virtual, cada usuario recibe una autenticación aislada; si no, existe una prueba que impide solicitar esa modalidad.
8. Las pruebas existentes de `Tools/e2e-agent` siguen pasando.
9. La generación de tareas de `opsxj:orchestrate:new` incluye la referencia de exploración E2E, pero no invoca procesos ni hace llamadas de red.
10. La E2E real, cuando el ambiente esté disponible, deja evidencia sanitizada de pasos, códigos HTTP, duración y aserciones; su ausencia por falta de ambiente se reporta como bloqueo externo y no se sustituye por una prueba simulada.

Incluye los resultados reales de los comandos ejecutados, sus archivos de evidencia y las limitaciones conocidas. No declares una prueba como E2E real si solamente validaste mocks, planificación o `dry-run`.

## Documentación técnica obligatoria

Crea documentación técnica versionada bajo una ruta coherente, por ejemplo:

`Docs/Architecture/AgentePruebasE2E/Core/SCRUM-<ID>-e2e-configurable-reutilizable/`

Como mínimo debe contener:

- `01-Resumen-ejecutivo.md`: problema, alcance, fuera de alcance y resultado.
- `02-Arquitectura-y-responsabilidades.md`: diagrama o tabla que separe `opsxj:orchestrate:new`, inventario, runner de escenarios, runner de carga y API bajo prueba.
- `03-Modelo-de-escenarios-y-seguridad.md`: esquema, datos locales, manejo de credenciales, permisos, mutaciones, `dryRun`, enmascaramiento y evidencia.
- `04-Comandos-operativos.md`: comandos de inventario, pruebas, `dry-run`, ejecución real, carga y diagnóstico de fallos.
- `05-Estrategia-de-pruebas-y-resultados.md`: matriz de pruebas, resultados, evidencias, límites y distinción entre unidad, integración, E2E y concurrencia.
- `06-Integracion-con-orquestador.md`: el cambio mínimo realizado en el generador, qué no hace el orquestador y cómo un ticket debe dejar trazabilidad de la decisión E2E.

Actualiza además el `README.md` y la documentación del agente E2E que corresponda. Los comandos y contratos documentados deben coincidir exactamente con los scripts y opciones implementados.

## Restricciones críticas

- No modificar la API, su `Program`, hosting, HTTPS, proveedores de logging, base de datos, SQL, permisos ni perfiles para resolver esta tarea.
- No ejecutar ni sugerir cambios de datos o privilegios como sustituto de una prueba.
- No guardar ni imprimir secretos, JWT completos, cookies, cadenas de conexión, contraseñas o datos personales.
- No eliminar ni reescribir pruebas E2E existentes salvo que sea imprescindible para extraer infraestructura compartida y exista cobertura de regresión equivalente.
- No ejecutar E2E viva automáticamente desde `opsxj:orchestrate:new`, ni desde generación de documentación, ni desde pruebas unitarias.
- No alterar el comportamiento de producción de la API para facilitar pruebas locales.
- No usar comandos destructivos de Git ni modificar archivos no relacionados.

## Entrega esperada

Entrega una implementación pequeña pero completa, con:

1. Inventario local y documentado de las capacidades E2E existentes.
2. Soporte declarativo seguro para escenarios que requieren semántica adicional a un flujo genérico.
3. Integración de orientación, no de ejecución, en `opsxj:orchestrate:new`.
4. Comandos PowerShell reproducibles para cada etapa.
5. Pruebas automatizadas y evidencia de sus resultados.
6. Documentación técnica completa que permita a otra persona o agente elegir la capacidad existente antes de crear una prueba nueva.

Antes de cerrar, entrega una tabla de trazabilidad con: requisito, artefacto reutilizado, cambio realizado, comando de validación, resultado y limitación. Si un requisito no pudo validarse por falta de ambiente, indícalo como bloqueo externo con el siguiente comando seguro para retomarlo.
