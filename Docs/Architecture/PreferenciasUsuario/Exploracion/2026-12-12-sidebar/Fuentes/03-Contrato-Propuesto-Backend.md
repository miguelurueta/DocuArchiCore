# Backend: preferencias personales del sidebar

Actualizado: 2026-12-11. Estado: **especificación funcional y contrato técnico propuesto para diseño e implementación por el equipo backend**. La estructura backend y sus relaciones físicas todavía no están definidas. Este documento establece el comportamiento esperado y los datos necesarios; el equipo backend define su implementación sobre el sistema real. No acredita endpoints existentes ni modifica el servidor.

## Cómo utilizar este documento

- **Requisitos del producto:** cada usuario conserva su color y figura, las preferencias sobreviven a la sesión, las fechas son confiables y ninguna cuenta recibe preferencias de otra. Estos comportamientos son el objetivo de la entrega.
- **Contrato propuesto para coordinar los equipos:** campos JSON, catálogos, defaults, revisión y operaciones de lectura/guardado. Backend debe confirmar su correspondencia con la API real y comunicar cualquier ajuste antes de integrar frontend.
- **Diseño a cargo de backend:** tablas, claves, relaciones, motor, migraciones, módulos internos, transacciones y mecanismos operativos. Los nombres de entidades de este documento son conceptuales; no obligan a crear tablas duplicadas ni una arquitectura específica.

La falta de un esquema físico definido no impide usar esta especificación como entrada de trabajo. El resultado del diseño backend debe completar la sección 12 y mantener los requisitos de usuario aquí descritos.

## 1. Objetivo y límites

Persistir por usuario autenticado dos preferencias: color del sidebar y patrón decorativo. Deben recuperarse al recargar, iniciar otra sesión y usar otro equipo. Guardar ambas como una única operación atómica.

El backend almacena identificadores de catálogo, no colores hexadecimales, CSS, SVG, imágenes, URLs ni HTML. El frontend conserva los recursos y decide degradados, contraste, tamaño, opacidad y distribución inferior de las figuras, incluyendo su adaptación móvil.

No incluye tema global, tipografía, densidad, notificaciones ni administración de otros usuarios. La elección no cambia permisos ni datos documentales. Cerrar sesión no elimina las preferencias guardadas.

### Qué significa conservarlas en la sesión

La preferencia **pertenece a la cuenta y se almacena de forma durable**, no únicamente a una sesión, token o caché temporal. Cada sesión carga una copia de esa preferencia para mostrar la interfaz.

| Momento | Comportamiento requerido |
| --- | --- |
| Primer acceso sin preferencias | Mostrar azul oscuro y sin figuras; no insertar por consultar |
| Usuario cambia la vista previa | No guardar nada hasta pulsar Guardar |
| Guardado confirmado | Persistir color y figura juntos; devolver valores, revisión y fecha; frontend aplica el resultado |
| Navegación por módulos | Conservar la apariencia activa sin nuevas escrituras por navegar |
| Recarga de la aplicación | Recuperar el último valor confirmado de la misma cuenta |
| Renovación del token | Mantener preferencias; no crear un propietario nuevo |
| Expiración o cierre de sesión | Retirar estado activo y preservar preferencias en almacenamiento durable |
| Nuevo inicio de sesión, incluso en otro equipo | Consultar y aplicar el último valor persistido |
| Cambio de usuario | Limpiar el estado anterior, ignorar sus respuestas tardías y cargar las preferencias del nuevo usuario |
| Otro equipo guarda una combinación diferente | El siguiente GET devuelve esa combinación; no se exige sincronización en vivo de una sesión ya abierta |
| Falla de lectura | Permitir apariencia base sin presentar esa base como una consulta exitosa ni sobrescribir el registro |

Ejemplo: el usuario A guarda `sky` + `technology`, cierra sesión y vuelve al día siguiente. Recibe esa combinación con la misma fecha y revisión mientras no haya otra actualización. El usuario B que entra en el mismo equipo recibe su propia combinación o los valores predeterminados.

## 2. Compatibilidad con el proyecto

El frontend existente define el sobre `success`, `message`, `data`, `errors` en `src/api/ApiResponse.ts`; `meta` es opcional. El cliente compartido `src/api/Clienteaxios.ts` utiliza `VITE_API_URL`, autenticación Bearer y credenciales.

Las rutas de este documento son **nombres propuestos relativos a la URL base real del API**, sin fijar dominio, prefijo de despliegue ni versión. Antes de implementar, backend debe comprobar si existe un módulo de preferencias reutilizable y confirmar el modelo de identidad/organización. No se ha inspeccionado el repositorio backend ni su esquema de base de datos.

## 3. Catálogos compartidos

Valores exactos, sensibles a mayúsculas, que frontend y backend deben acordar:

| Campo | Valor | Significado |
| --- | --- | --- |
| `sidebarColor` | `blue` | Azul oscuro actual; predeterminado |
| | `violet` | Violeta |
| | `lightBlue` | Azul claro |
| | `sky` | Azul cielo |
| | `white` | Blanco sólido con letras negras |
| | `gray` | Gris |
| `sidebarPattern` | `none` | Sin figuras; predeterminado |
| | `school` | Escolar: agenda, lápiz y útiles |
| | `technology` | Tecnología: circuitos y dispositivos |
| | `documents` | Oficina: documentos y carpetas |
| | `geometry` | Geometría |
| | `nature` | Naturaleza |

Todas las combinaciones son válidas, incluido blanco con figuras. El blanco no tiene degradado; los demás colores sí. Ese comportamiento es responsabilidad del frontend. No se necesita un endpoint de catálogo en esta primera versión: los identificadores se mantienen como contrato versionado entre ambos equipos.

## 4. Identidad y autorización

- Ambos endpoints requieren autenticación y acceso vigente a la aplicación. No requieren permisos de administración por tratarse de preferencias propias.
- Resolver el usuario desde la identidad autenticada validada por el servidor.
- No aceptar `userId`, `usuarioId`, `tenantId` ni `organizacionId` en el body o query para seleccionar al propietario.
- Si el sistema distingue organizaciones, obtener también ese ámbito del contexto autenticado validado y aplicarlo en todas las lecturas y escrituras.
- Usar la identidad estable de la cuenta como clave. No usar token, correo mutable ni identificador efímero de sesión.
- Las respuestas autenticadas no deben compartirse en cachés públicas: enviar `Cache-Control: no-store`.

## 5. Modelo lógico de persistencia; diseño físico a cargo de backend

Reutilizar el almacenamiento de preferencias existente si soporta aislamiento, validación y concurrencia. Si no existe, crear una entidad equivalente a `UserSidebarPreference` con estos campos lógicos:

| Campo interno | Regla |
| --- | --- |
| Usuario | Referencia a la identidad estable del modelo existente |
| Organización | Solo si forma parte del ámbito real de la cuenta |
| Color | Identificador del catálogo; máximo 16 caracteres |
| Patrón | Identificador del catálogo; máximo 16 caracteres |
| Revisión | Entero positivo que aumenta al cambiar el registro |
| Fecha de creación | UTC, generada por el servidor |
| Fecha de actualización | UTC, generada por el servidor |

**Relación lógica sugerida:** una cuenta puede no tener todavía preferencias explícitas o tener un único registro vigente. Un registro de preferencias pertenece a una sola cuenta. Muchos usuarios pueden elegir los mismos identificadores de color y figura sin compartir el registro.

```mermaid
erDiagram
    CUENTA_EXISTENTE ||--o| PREFERENCIA_SIDEBAR : conserva
    PREFERENCIA_SIDEBAR {
        referencia propietario
        identificador color
        identificador figura
        entero revision
        fechaUTC createdAt
        fechaUTC updatedAt
    }
```

Este diagrama expresa cardinalidad y propiedad, no nombres de tablas ni tipos SQL. Backend debe identificar la entidad real de usuarios y definir la FK o mecanismo equivalente de integridad, el índice único y la política ante eliminación/desactivación de cuentas. Si reutiliza una tabla genérica de preferencias, debe garantizar la misma unicidad lógica para esta configuración.

El alcance base es la cuenta. Si una misma identidad trabaja en distintas organizaciones, backend debe proponer y documentar si la preferencia sigue a la cuenta o es independiente por organización, y acordarlo con frontend/producto. No introducir silenciosamente una separación que impida recuperar la apariencia esperada. Si se adopta el ámbito organizativo, la cardinalidad de una preferencia vigente se aplica a cada pareja cuenta-organización autorizada.

**Catálogos:** no es obligatorio crear tablas para colores o figuras. Backend puede validar los identificadores mediante enums, configuración o tablas existentes. Si opta por tablas de catálogo, debe definir relaciones, códigos estables y tratamiento de valores retirados. Los recursos SVG y las reglas visuales continúan en frontend.

### Fechas y trazabilidad

- `createdAt` se asigna en UTC al persistir por primera vez; no cambia al actualizar.
- `updatedAt` se asigna en UTC al crear y cambia cuando se confirma una modificación real de color o figura.
- Ambos timestamps los genera el servidor o su base de datos; el cliente no puede imponerlos.
- Consultar, navegar, renovar token o iniciar sesión no modifica estas fechas.
- Guardar los mismos valores con revisión vigente no modifica fecha ni revisión.
- Restablecer cuenta como modificación si cambia la combinación; preserva `createdAt`.
- La respuesta expone `updatedAt` en formato ISO 8601 UTC. Sin fila persistida se devuelve `null`. `createdAt` es un requisito interno de trazabilidad, no un campo obligatorio del DTO frontend de esta versión.
- La revisión resuelve concurrencia; no utilizar la fecha como sustituto de esa comparación.
- Si existe auditoría corporativa, reutilizarla para actor, operación, resultado y correlación. No crear un historial completo de preferencias como requisito implícito ni registrar tokens.

Crear una restricción única por propietario efectivo: usuario, o usuario + organización si corresponde. No asumir un motor de base de datos ni inventar nombres de tablas de identidad. Validar catálogo en la capa de aplicación y añadir restricciones de integridad según el motor.

No es necesario insertar registros para todos los usuarios durante la migración. La ausencia de fila significa `blue` + `none`, revisión `0` en la API. GET no crea registros. Una fila persistida comienza en revisión `1`.

## 6. Consulta

**GET `/usuarios/me/preferencias/sidebar`**

Sin body ni identificador de usuario. Respuesta HTTP 200 con registro persistido:

```json
{
  "success": true,
  "message": "Preferencias del menú lateral consultadas.",
  "data": {
    "sidebarColor": "sky",
    "sidebarPattern": "technology",
    "revision": 3,
    "updatedAt": "2026-12-10T15:30:00Z"
  },
  "errors": []
}
```

Si no existe registro, responder HTTP 200 con el mismo sobre y:

```json
{
  "sidebarColor": "blue",
  "sidebarPattern": "none",
  "revision": 0,
  "updatedAt": null
}
```

Una falla de base de datos NO debe responder con valores predeterminados y `success: true`; se devuelve el error correspondiente. El frontend podrá utilizar una apariencia base como degradación controlada sin confundirla con una lectura exitosa.

## 7. Guardado

**PUT `/usuarios/me/preferencias/sidebar`**

Reemplaza solamente estas dos preferencias, no otras configuraciones de la cuenta. Body completo y obligatorio:

```json
{
  "sidebarColor": "sky",
  "sidebarPattern": "technology",
  "expectedRevision": 3
}
```

- Ambos campos deben ser strings del catálogo. Rechazar valores desconocidos, nulos, vacíos y tipos incorrectos.
- `expectedRevision` es un entero entre 0 y 2147483647; debe proceder de la última consulta o guardado confirmado.
- Rechazar campos adicionales en este DTO; nunca interpretar CSS ni URLs enviados por el cliente.
- Validar y persistir en una transacción. No guardar color si falla patrón, ni viceversa.
- En primera escritura usar `expectedRevision: 0`, insertar una sola fila y devolver revisión `1`.
- En actualización comparar revisión y propietario dentro de la misma operación atómica. Con cambios, incrementar revisión y actualizar fecha UTC.
- Si la revisión coincide y el contenido es idéntico, devolver el registro actual sin incrementar revisión ni modificar fecha.
- No enviar HTTP 200 antes de confirmar la persistencia.

Responder HTTP 200 tanto en creación como actualización, con el mismo sobre y DTO que GET, la revisión resultante y mensaje «Preferencias del menú lateral guardadas.».

**Restablecer** utiliza el mismo PUT con `sidebarColor: "blue"`, `sidebarPattern: "none"` y la revisión conocida. No requiere DELETE ni un endpoint adicional. Descartar o cambiar la vista previa no genera escrituras.

## 8. Conflictos y reintentos

### Qué significa `expectedRevision`, explicado con un ejemplo

Cada configuración guardada tiene una etiqueta de versión, llamada `revision`. Cuando el frontend solicita las preferencias, el backend devuelve esa etiqueta junto al color y la figura.

Al guardar, el frontend devuelve la etiqueta que recibió, usando el campo `expectedRevision`. Significa: **«Quiero guardar este cambio sobre la versión que yo estaba viendo»**. No es la versión nueva que desea crear ni un número que deba escribir el usuario.

Ejemplo: el backend responde «Tu color es azul y esta es la versión 3». El usuario selecciona violeta. El frontend pide «Guarda violeta; yo estaba viendo la versión 3», enviando `expectedRevision: 3`.

- Si la versión almacenada sigue siendo 3, el backend acepta el cambio y devuelve `revision: 4`.
- Si ya es 4, otra operación guardó un cambio mientras el usuario elegía. El backend rechaza esa escritura con HTTP 409 y conserva lo que ya estaba guardado.

### Ejemplo con la misma cuenta en dos equipos

| Paso | Equipo A | Equipo B | Estado del backend |
| --- | --- | --- | --- |
| 1 | Consulta y recibe azul, revisión 3 | Consulta y recibe azul, revisión 3 | Azul, revisión 3 |
| 2 | Elige violeta y envía `expectedRevision: 3` | Todavía conserva la revisión 3 que leyó | Acepta A: violeta, revisión 4 |
| 3 | Recibe confirmación con revisión 4 | Elige gris y envía `expectedRevision: 3` | Rechaza B con 409; mantiene violeta, revisión 4 |
| 4 | Mantiene su resultado confirmado | Consulta y recibe violeta, revisión 4; conserva gris como borrador | Sin nuevas escrituras |
| 5 | No se actualiza automáticamente en vivo | Si el usuario confirma reemplazarlo, envía gris con `expectedRevision: 4` | Acepta B: gris, revisión 5 |

La comparación y escritura deben ser una sola operación atómica. Si dos peticiones con revisión 3 llegan simultáneamente, solo una puede modificar esa versión; la otra recibe conflicto.

### Responsabilidad de cada parte

- **Backend:** mantiene la revisión, compara la recibida y devuelve la revisión resultante. Sin registro devuelve 0; la primera escritura crea revisión 1. Una actualización sin cambios con revisión vigente conserva el número.
- **Frontend:** conserva la última revisión confirmada para esa cuenta, la envía al guardar y la reemplaza por la devuelta tras un éxito. No incrementa el número por su cuenta ni realiza un GET justo antes de cada PUT para sustituir silenciosamente la versión del borrador.
- **Usuario:** únicamente elige apariencia y guarda. Si existe conflicto, ve un mensaje comprensible y decide si recarga o confirma reemplazar la configuración más reciente. No necesita ver ni editar números de revisión.

Mensaje sugerido: «Tu apariencia cambió en otra sesión. Revisa la configuración actual antes de guardar tus cambios».

### Tratamiento técnico del conflicto y del reintento

Si la revisión no coincide, devolver HTTP 409 sin modificar el registro. Debe cubrir dos dispositivos editando y dos primeras escrituras simultáneas con revisión 0; la restricción única no debe terminar como un error 500.

El frontend conserva el borrador, consulta el estado actual y ofrece recargar o confirmar de nuevo con la revisión actual. No debe sustituir automáticamente la revisión y repetir PUT, porque sobrescribiría otra edición sin conocimiento del usuario.

Si se pierde la respuesta tras un guardado, consultar mediante GET antes de decidir un reintento. Si los valores ya coinciden con el borrador, reconciliar el estado; si difieren, tratarlo como conflicto. La misma petición antigua puede responder 409: no se promete éxito repetido para una revisión obsoleta.

## 9. Errores

| HTTP | Código propuesto | Comportamiento |
| --- | --- | --- |
| 400 | `SIDEBAR_PREFERENCE_INVALID` | Body o valores inválidos; sin escritura |
| 401 | Según autenticación existente | Token ausente, inválido o expirado |
| 403 | Según autorización existente | Cuenta o ámbito sin acceso vigente |
| 409 | `SIDEBAR_PREFERENCE_CONFLICT` | Revisión obsoleta; consultar y reconciliar |
| 500 | `SIDEBAR_PREFERENCE_ERROR` | Error inesperado; mensaje público genérico |
| 503 | `SIDEBAR_PREFERENCE_UNAVAILABLE` | Dependencia temporalmente no disponible, si se identifica así |

Ejemplo de validación, compatible con `errors?: unknown[]` del frontend actual:

```json
{
  "success": false,
  "message": "La opción de apariencia no es válida.",
  "data": null,
  "errors": [
    {
      "code": "SIDEBAR_PREFERENCE_INVALID",
      "field": "sidebarPattern",
      "message": "Selecciona un patrón permitido."
    }
  ]
}
```

En 409 usar el mismo formato con código `SIDEBAR_PREFERENCE_CONFLICT`, campo `expectedRevision` y mensaje que indique que la preferencia cambió desde la última consulta. No enviar SQL, stack traces, tokens ni datos de otras cuentas. Reutilizar middleware de autenticación y error existente; confirmar su forma final con frontend antes de integrar.

## 10. Secuencia de integración

1. Backend entrega migración compatible, validación, servicio/repositorio, endpoints autenticados y contrato OpenAPI según su arquitectura existente.
2. Publicar backend antes de habilitar el formulario conectado. Si la API aún no existe, el frontend no debe afirmar que una preferencia está persistida.
3. Frontend consulta usando el cliente compartido, aplica apariencia y conserva la revisión.
4. Al guardar, envía ambos identificadores y revisión; aplica el resultado confirmado sin remontar las pantallas.
5. Al cerrar o cambiar sesión, descarta estado activo y respuestas pendientes de la cuenta anterior.
6. En otro equipo, GET recupera la misma combinación; cambios en tiempo real entre equipos no forman parte de esta entrega.

## 11. Verificaciones que debe entregar backend

- Consulta sin registro devuelve predeterminados y no inserta filas.
- Primera escritura y actualización sobreviven reinicio del servidor y nueva sesión.
- GET desde otra sesión/equipo de la misma cuenta recupera los valores.
- Otra cuenta recibe únicamente sus datos; validar también aislamiento organizativo cuando aplique.
- Probar los 6 colores y 6 patrones permitidos, incluyendo sus combinaciones.
- Valores desconocidos, tipos inválidos, campos extra e intentos de elegir otro propietario se rechazan sin escritura.
- Expiración de sesión y falta de acceso aplican las reglas del API.
- Escrituras concurrentes y creación concurrente producen un ganador y un conflicto, sin duplicados ni actualización parcial.
- PUT sin cambios con revisión vigente conserva revisión y fecha.
- Restablecer persiste `blue` + `none`; cerrar sesión no borra la fila.
- Un fallo de persistencia devuelve error, nunca éxito simulado ni modificación parcial.
- Entregar ejemplos de petición/respuesta, errores y revisión en OpenAPI, con evidencia de pruebas.

## 12. Diseño y procesos que debe completar el equipo backend

El equipo backend recibe esta especificación para **definir el esquema real y la implementación**, no para esperar una relación de tablas diseñada desde este repositorio frontend. Debe entregar un anexo de diseño con las siguientes decisiones y su justificación:

| Decisión | Resultado esperado del equipo backend |
| --- | --- |
| Identidad | Entidad real de usuarios, clave estable y origen del contexto autenticado |
| Organización | Confirmación de alcance por cuenta o cuenta-organización y autorización del ámbito |
| Reutilización | Identificar si existen preferencias y justificar reutilizarlas o crear almacenamiento nuevo |
| Relaciones | Diagrama real con entidades, cardinalidades, FK o equivalente y política de ciclo de vida |
| Esquema físico | Campos, tipos, longitudes, nulabilidad, defaults, índices únicos y restricciones |
| Catálogos | Mecanismo para validar códigos, evolución y compatibilidad con versiones frontend anteriores |
| Lectura | Flujo autenticación → propietario → consulta → DTO, sin insertar durante GET |
| Escritura | Flujo validación → comparación atómica → persistencia → confirmación; creación concurrente y rollback |
| Fechas | Fuente de hora UTC y garantía de reglas de creación/actualización |
| Capas internas | Ubicación real de endpoints, servicios, validadores y acceso a datos conforme a la arquitectura existente |
| API final | Rutas definitivas y OpenAPI con ejemplos, enums, nulabilidad, códigos de error y revisión |
| Operación | Manejo de fallos, logs/correlación y uso de observabilidad existente sin exponer información sensible |
| Migración | Script o migración versionada, despliegue compatible, comprobación y estrategia de reversión sin pérdida silenciosa |
| Validación | Pruebas automáticas e integración con frontend para los escenarios de la sección 11 |

### Flujo interno orientativo de escritura

1. Resolver identidad y ámbito permitido con los mecanismos existentes.
2. Validar el DTO completo y los identificadores de catálogo.
3. Abrir la unidad de trabajo/transacción apropiada.
4. Crear con unicidad si la revisión esperada es 0, o actualizar comparando propietario y revisión atómicamente.
5. Ante conflicto o fallo, no persistir parcialmente y mapear a la respuesta definida.
6. Confirmar la transacción; construir respuesta con valores realmente persistidos y fecha UTC.
7. Frontend aplica esa respuesta solo si sigue perteneciendo a la sesión activa.

Backend puede elegir ORM, consultas parametrizadas, procedimientos o mecanismos equivalentes según su stack. La condición es que la comparación de revisión y el cambio sean atómicos; una lectura seguida de una escritura sin protección no satisface el requisito.

### Coordinación antes de integrar

Backend y frontend deben dejar acordados rutas, propiedad, códigos de catálogo, DTO, errores, revisión y compatibilidad. Las discrepancias se resuelven actualizando este contrato, no con adaptaciones silenciosas. El anexo debe distinguir decisiones confirmadas de pendientes.

La entrega se considera apta para validación de producción cuando existen esquema y migración revisados, API implementada, integración real y evidencia de persistencia, aislamiento, concurrencia y recuperación ante fallos. La maqueta y este documento, por sí solos, no acreditan esos resultados.

## 13. Diagramas técnicos para implementar el backend

Estos diagramas distinguen **capacidades de la API**, **control de acceso**, **lectura** y **escritura transaccional**. Describen estados del procesamiento de una petición; no requieren una columna `estado` en la base de datos. Los códigos de operación permiten vincular el gráfico, las reglas y las pruebas.

Los nombres de tablas, ORM, motor y clases siguen a cargo del equipo backend. Las condiciones de acceso, atomicidad y contrato de respuesta sí son requisitos. Las rutas mencionadas siguen siendo propuestas.

### 13.1. Casos de uso de la API

El límite del sistema es **el backend**. El actor consumidor es el frontend actuando por el usuario autenticado. La identidad se valida mediante el mecanismo existente. La base de datos es interna, no un actor. Las flechas `include` indican obligaciones de cada operación, no orden temporal. Se utiliza Mermaid `flowchart` como representación visual de casos de uso.

[Abrir diagrama de casos de uso en SVG](./diagramas/backend-casos-de-uso.svg).

```mermaid
flowchart LR
    FE["Frontend<br/>Usuario autenticado"]

    subgraph API["Backend"]
        direction TB
        CU01(["CU-01 Consultar preferencias propias<br/>GET /usuarios/me/preferencias/sidebar"])
        CU02(["CU-02 Guardar color y figura<br/>PUT /usuarios/me/preferencias/sidebar"])
        CU03(["CU-03 Resolver propietario autorizado<br/>Identidad y ámbito de cuenta"])
        CU04(["CU-04 Leer configuración efectiva<br/>Registro o defaults sin INSERT"])
        CU05(["CU-05 Validar contrato de escritura<br/>Catálogos y expectedRevision"])
        CU06(["CU-06 Persistir con concurrencia<br/>Unicidad, revisión y atomicidad"])
    end

    FE --- CU01
    FE --- CU02
    CU01 -.->|include| CU03
    CU01 -.->|include| CU04
    CU02 -.->|include| CU03
    CU02 -.->|include| CU05
    CU02 -.->|include| CU06

    classDef actor fill:#f1f5f9,stroke:#475569,color:#0f172a;
    classDef operation fill:#eff6ff,stroke:#2563eb,color:#172554;
    classDef rule fill:#f0fdf4,stroke:#15803d,color:#14532d;
    class FE actor;
    class CU01,CU02 operation;
    class CU03,CU04,CU05,CU06 rule;
```

| Caso | Entrada y precondición | Trabajo requerido en backend | Salida |
| --- | --- | --- | --- |
| CU-01 | GET autenticado, sin propietario enviado por cliente | Resolver cuenta y ámbito, filtrar la lectura por ese propietario, construir DTO | 200 con registro o defaults; 401/403/5xx según causa |
| CU-02 | PUT autenticado con ambos códigos y revisión esperada | Validar DTO y aplicar la política transaccional de la vista C | 200 después de commit; 400, 409 o error según causa |
| CU-03 | Contexto de autenticación existente | Validar identidad, vigencia, cuenta y ámbito; producir `ownerKey` estable y confiable | Propietario autorizado o rechazo 401/403, sin consultar preferencias ajenas |
| CU-04 | `ownerKey` validado | Consultar por clave única; distinguir ausencia real de error de lectura | Registro real o `blue` + `none`, revisión 0, fecha nula; nunca INSERT |
| CU-05 | DTO de CU-02 | Campos obligatorios y tipos; códigos permitidos; revisión entera en rango; rechazar propiedades extra | Entrada válida o 400 sin cambios de datos |
| CU-06 | Propietario y DTO válidos | Proteger lectura/comparación/escritura frente a concurrencia; garantizar un solo registro, rollback y fechas UTC | Estado confirmado después de commit o conflicto/error sin escritura parcial |

**Restablecer** es CU-02 con `blue` + `none`, no un endpoint DELETE. **Reconciliar** es CU-01 seguido, solo con confirmación del usuario si difiere, de un nuevo CU-02. **Previsualizar y descartar** son acciones locales del frontend y no pertenecen a esta API. No hay una operación para modificar preferencias de otra cuenta.

### 13.2. Estados del procesamiento backend

Cada petición recorre primero A. Si es autorizada, continúa en B para GET o en C para PUT. El nodo final de A cierra la validación de acceso: los rechazos terminan la petición y A3 continúa en B/C. Los finales de B/C terminan la petición, no la sesión del usuario. Azul significa procesamiento; verde, resultado confirmado; ámbar, rechazo controlado. Los textos especifican el resultado sin depender del color.

#### A. Autenticación y resolución del propietario — común a GET y PUT

[Abrir SVG](./diagramas/backend-acceso.svg).

```mermaid
stateDiagram-v2
    direction TB
    state "A1 · Validar autenticación" as Identidad
    state "A2 · Resolver cuenta y ámbito" as Propietario
    state "A3 · Contexto autorizado" as Autorizado
    state "HTTP 401 · Sin autenticación válida" as NoAutenticado
    state "HTTP 403 · Sin acceso al ámbito" as NoAutorizado

    [*] --> Identidad: GET o PUT
    Identidad --> NoAutenticado: token ausente, inválido o expirado
    Identidad --> Propietario: identidad válida
    Propietario --> NoAutorizado: cuenta o ámbito no permitido
    Propietario --> Autorizado: ownerKey validado
    Autorizado --> [*]: continuar en B o C
    NoAutenticado --> [*]
    NoAutorizado --> [*]

    classDef work fill:#eff6ff,stroke:#2563eb,color:#172554
    classDef ok fill:#ecfdf5,stroke:#047857,color:#064e3b
    classDef reject fill:#fffbeb,stroke:#b45309,color:#78350f
    class Identidad,Propietario work
    class Autorizado ok
    class NoAutenticado,NoAutorizado reject
```

`ownerKey` representa la identidad estable de cuenta y, si se acuerda ese alcance, organización autorizada. No es un campo del body ni un identificador de sesión. Las validaciones ocurren antes de consultar preferencias. Los fallos técnicos de autenticación no se convierten en «usuario inválido» indiscriminadamente: se conserva el manejo de infraestructura existente, sin permitir acceso si no se pudo validar.

#### B. GET — consulta del estado efectivo

[Abrir SVG](./diagramas/backend-consulta.svg).

```mermaid
stateDiagram-v2
    direction TB
    state "B1 · Leer por ownerKey" as Leer
    state "B2 · Mapear registro persistido" as Registro
    state "B3 · Construir defaults en memoria" as Defaults
    state "B4 · HTTP 200 + DTO" as Responder
    state "B5 · HTTP 500 o 503" as Fallo

    [*] --> Leer: acceso A3 confirmado
    Leer --> Registro: existe registro válido
    Leer --> Defaults: consulta correcta sin registro
    Leer --> Fallo: fallo técnico o dato inconsistente
    Registro --> Responder: valores, revisión y updatedAt reales
    Defaults --> Responder: blue + none, revisión 0, fecha null
    Responder --> [*]
    Fallo --> [*]

    classDef work fill:#eff6ff,stroke:#2563eb,color:#172554
    classDef ok fill:#ecfdf5,stroke:#047857,color:#064e3b
    classDef reject fill:#fffbeb,stroke:#b45309,color:#78350f
    class Leer,Registro,Defaults work
    class Responder ok
    class Fallo reject
```

| Estado | Obligación concreta |
| --- | --- |
| B1 | Consulta parametrizada o equivalente por propietario completo. Leer datos confirmados, sin mezclar cuentas ni devolver escrituras parciales. |
| B2 | Mapear ambos códigos, revisión positiva y `updatedAt` UTC del registro. No generar una fecha nueva por consultar. |
| B3 | Crear solo el objeto de respuesta; no crear fila, transacción de escritura ni fecha ficticia. |
| B4 | Sobre `success: true`, `data` válido, `errors: []` y `Cache-Control: no-store`. |
| B5 | Distinguir error inesperado de indisponibilidad identificable. No devolver defaults como éxito ante error o registro inconsistente. Registrar correlación sin exponer datos internos. |

Este mismo GET resuelve carga inicial, nueva sesión y reconciliación tras un 409 o una respuesta de PUT perdida. Backend no necesita conocer qué pantalla lo invocó.

#### C. PUT — validación, transacción y respuesta

[Abrir SVG](./diagramas/backend-guardado.svg).

```mermaid
stateDiagram-v2
    direction TB
    state "C1 · Validar DTO y catálogos" as Validar
    state "HTTP 400 · Entrada inválida" as Invalido
    state "Unidad de trabajo protegida" as TX {
        [*] --> LeerActual
        state "C2 · Leer y proteger estado actual" as LeerActual
        state "C3 · Resolver caso de escritura" as Decidir
        state "C4 · INSERT con clave única" as Crear
        state "C5 · UPDATE de ambos valores" as Actualizar
        state "C6 · Conservar registro sin cambios" as Conservar
        state "C7 · Confirmar transacción" as Commit

        LeerActual --> Decidir: ausencia o registro actual
        Decidir --> Crear: T1 · no existe y revisión 0
        Decidir --> Actualizar: T3 · revisión igual, valores distintos
        Decidir --> Conservar: T4 · revisión igual, valores idénticos
        Crear --> Commit: revisión 1 y fechas UTC
        Actualizar --> Commit: revisión + 1 y updatedAt UTC
        Conservar --> Commit: preservar revisión y fechas
    }
    state "C8 · Revertir unidad de trabajo" as Rollback
    state "C9 · HTTP 409 · Conflicto" as Conflicto
    state "C10 · HTTP 500 o 503" as ErrorTecnico
    state "C11 · HTTP 200 + DTO confirmado" as Exito

    [*] --> Validar: acceso A3 confirmado
    Validar --> Invalido: campos, tipos o códigos inválidos
    Validar --> TX: DTO válido / iniciar transacción
    TX --> Rollback: T2, T5, colisión única o fallo técnico
    Commit --> Exito: commit confirmado
    Rollback --> Conflicto: revisión o creación concurrente
    Rollback --> ErrorTecnico: fallo técnico
    Invalido --> [*]
    Conflicto --> [*]
    ErrorTecnico --> [*]
    Exito --> [*]

    classDef work fill:#eff6ff,stroke:#2563eb,color:#172554
    classDef ok fill:#ecfdf5,stroke:#047857,color:#064e3b
    classDef reject fill:#fffbeb,stroke:#b45309,color:#78350f
    class Validar,LeerActual,Decidir,Crear,Actualizar,Conservar,Commit work
    class Exito ok
    class Invalido,Rollback,Conflicto,ErrorTecnico reject
```

La salida de `TX` a C8 aplica a cualquier fase interna anterior a la confirmación. Una falla al iniciar la transacción devuelve C10 sin intentar revertir una transacción inexistente. Una falla de respuesta HTTP posterior al commit no permite deshacer automáticamente una operación confirmada.

##### Tabla exhaustiva de decisión en C3

`R` es `expectedRevision` recibido; `V` es la revisión persistida. La igualdad compara **color y patrón juntos**. El registro leído y la decisión se protegen con bloqueo/transacción apropiada o un mecanismo equivalente que garantice comparación y escritura atómicas.

| Regla | Registro | Revisión | Contenido | Acción | Resultado |
| --- | --- | --- | --- | --- | --- |
| T1 | No existe | R = 0 | Cualquier combinación permitida | INSERT de ambos valores, V = 1, createdAt = updatedAt = hora UTC | 200 después de commit |
| T2 | No existe | R > 0 | Cualquiera | No insertar; revertir unidad | 409; cliente consultaba un estado que ya no coincide |
| T3 | Existe | R = V | Uno o ambos valores distintos | UPDATE de ambos, V + 1, conservar createdAt, renovar updatedAt | 200 después de commit |
| T4 | Existe | R = V | Ambos idénticos | No UPDATE; preservar revisión y fechas | 200 con estado confirmado |
| T5 | Existe | R != V, incluido R = 0 | Cualquiera, incluso idéntico | No modificar; revertir unidad | 409; reconciliación por GET |

**Carrera en T1:** dos transacciones pueden observar ausencia. La clave única por propietario debe garantizar una sola fila. Solo la violación de esa restricción concreta se traduce en 409; no tratar cualquier excepción de integridad como conflicto de revisión. La petición perdedora revierte; no cambia silenciosamente a UPDATE.

**T4 también necesita concurrencia correcta:** la revisión debe ser vigente en el punto de decisión protegido. Un SELECT sin protección seguido de una respuesta no basta para garantizar ese requisito. Una modificación posterior a ese punto puede ocurrir legítimamente; la revisión devuelta protege el próximo guardado del cliente.

##### Responsabilidades dentro de la escritura

| Estado | Operación y control obligatorio |
| --- | --- |
| C1 | Exigir exactamente `sidebarColor`, `sidebarPattern`, `expectedRevision`. Validar tipos, catálogos y rango; rechazar identidad o CSS introducidos por cliente. |
| C2 | Acceder solo al registro del ownerKey autorizado. Backend documenta aislamiento/bloqueo o control equivalente para lectura, decisión y actualización. |
| C3 | Aplicar T1 a T5; no «última escritura gana» ni reintento silencioso con una revisión nueva. |
| C4 | Insertar una configuración completa; integridad referencial y unicidad según el modelo real. |
| C5 | Comparar propietario y revisión dentro del mecanismo atómico. Si usa UPDATE condicional, exigir una fila afectada; cero por conflicto equivale a 409. No incrementar revisión hasta que pueda actualizar de forma segura. |
| C6 | Devolver la versión vigente verificada, sin tocar fechas ni revisión. |
| C7 | Confirmar y conservar una instantánea exacta del resultado de esta operación para responder; evitar un GET posterior que pudiera devolver cambios de otra escritura. |
| C8 | Revertir cuando sea posible y clasificar causa; no dejar color actualizado sin figura o viceversa. |
| C9 | `success: false`, `data: null`, código `SIDEBAR_PREFERENCE_CONFLICT`. No sustituir revisión ni repetir internamente para forzar éxito. |
| C10 | Error genérico público y correlación interna. No exponer SQL, excepciones o credenciales. |
| C11 | Responder únicamente después de confirmar commit con color, patrón, revisión y updatedAt de la operación; no devolver el body como si ya estuviera persistido. |

**Resultado incierto del commit:** si se pierde la conexión durante la confirmación, el servidor puede no conocer si la base de datos persistió. Registrar la incertidumbre y cerrar/liberar la unidad según el driver; no prometer rollback exitoso sin evidencia ni repetir la escritura ciegamente. El cliente consulta por GET antes de decidir otro PUT, conforme a la sección 8.

**Límite de revisión:** ante una modificación real con V = 2147483647, no desbordar, reiniciar a cero ni alterar datos parcialmente. Rechazar de forma controlada con el error técnico de esta versión y registrar la causa; una ampliación del rango exige cambio de contrato. No es un conflicto por revisión obsoleta.

### 13.3. Datos y efectos por operación

| Operación | Fila | Color / patrón | createdAt | updatedAt | Revisión |
| --- | --- | --- | --- | --- | --- |
| GET sin registro | No crea | Defaults en respuesta | No existe | null en respuesta | 0 en respuesta |
| GET con registro | Conserva | Devuelve valores reales | Conserva | Conserva | Conserva |
| Primer PUT válido | Crea | Guarda ambos | UTC servidor | Misma hora inicial | 1 |
| PUT con cambios y R vigente | Actualiza | Guarda ambos atómicamente | Conserva | UTC de modificación | V + 1 |
| PUT idéntico y R vigente | Conserva | Conserva | Conserva | Conserva | V |
| Restablecer con cambios y R vigente | Actualiza | blue + none | Conserva | UTC de modificación | V + 1 |
| 400, 401, 403 o 409 | Sin cambios de esta petición | Conserva | Conserva | Conserva | Conserva |
| Falla anterior a commit con rollback confirmado | Sin cambios de esta petición | Conserva | Conserva | Conserva | Conserva |
| Pérdida de respuesta o commit incierto | Determinar por nueva consulta | No asumir éxito ni fracaso | Consultar | Consultar | Consultar |
| Cerrar sesión o renovar token | Conserva | Conserva | Conserva | Conserva | Conserva |

Restablecer sin cambios aplica T4. Un PUT explícito de defaults sin fila aplica T1, aunque el frontend normalmente no habilite Guardar para un borrador sin cambios.

### 13.4. Integración frontend y escenarios que prueban el diseño

| Situación | Backend | Frontend |
| --- | --- | --- |
| Consulta inicial correcta | B4 con propietario y DTO válidos | Aplica apariencia y conserva revisión |
| Consulta inicial fallida | B5; no defaults presentados como éxito | Puede mostrar apariencia base; no inventa revisión 0 ni habilita PUT sin lectura válida |
| Escritura confirmada | C11 | Aplica respuesta, no el borrador a ciegas; conserva nueva revisión |
| Error de validación | C1 → 400 | Conserva borrador y permite corregir |
| Conflicto | C9, sin sobrescritura | GET; si coincide con intención adopta estado; si difiere solicita decisión del usuario |
| Respuesta de guardado perdida | Puede haberse completado commit | GET antes de reintentar; no incrementa revisión localmente |
| Cambio de cuenta con petición pendiente | Solo opera para el propietario autenticado de esa petición | Ignora respuesta tardía y carga la cuenta nueva; cancelar HTTP no garantiza rollback |
| 401 / 403 | Rechazo en A sin lectura/escritura de preferencias | Sigue autenticación/autorización existente; sin bucles de reintento |

Pruebas específicas para backend e integración:

1. **Acceso:** identidad inválida → 401; ámbito no autorizado → 403; un body con usuario ajeno → 400 sin escritura.
2. **Lectura:** distinguir ausencia real, registro persistido y fallo de base de datos; GET no cambia timestamps ni crea filas.
3. **Tabla T1–T5:** ejecutar cada regla, incluyendo revisión obsoleta con valores idénticos.
4. **Creación simultánea:** dos PUT con R = 0 para el mismo propietario → una fila, un éxito, un conflicto.
5. **Actualización simultánea:** dos cambios con R = V → un éxito, un conflicto; revisión incrementada una sola vez.
6. **Atomicidad:** inyectar fallo antes de commit → no queda una combinación parcial ni revisión adelantada.
7. **Respuesta perdida después de commit:** GET devuelve lo persistido; reconciliar sin una segunda escritura innecesaria.
8. **Conflicto repetido:** cambio externo entre GET de reconciliación y confirmación → nuevo 409, sin sobrescritura forzada.
9. **Aislamiento de cuentas:** una cuenta nunca consulta, modifica ni recibe el color/figura de otra, también cuando se comparte navegador.
10. **Fechas:** validar exactamente los efectos de la tabla 13.3, incluido restablecimiento y PUT sin cambios.

**Entrega del equipo backend:** relacionar A/B/C y T1–T5 con sus controladores, servicios y acceso a datos reales; indicar el mecanismo transaccional elegido y adjuntar evidencia de estas pruebas. Los SVG se generan desde los bloques Mermaid con Mermaid 11.4.1 y deben regenerarse si cambia la fuente.
