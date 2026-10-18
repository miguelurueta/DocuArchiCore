# Exploración: defaults de creación y responsable del expediente

## Estado del documento

- Tipo: exploración arquitectónica.
- Alcance: `GET /api/gestion-expedientes/create-model` y contrato de creación de expediente.
- Naturaleza: diagnóstico y recomendación; no representa todavía una implementación aprobada.
- Fecha de análisis: 2026-10-15.

## Exploraciones relacionadas

- [`DIAGNOSTICO-EXPEDIENTE-CREATE-FAILED.md`](./DIAGNOSTICO-EXPEDIENTE-CREATE-FAILED.md):
  diagnóstico reproducible del error genérico HTTP 500 durante
  `POST /api/gestion-expedientes`, evidencias verificadas y protocolo para
  retomar la investigación con payload, usuario y `RequestId`.

## Problema observado

El endpoint `GET /api/gestion-expedientes/create-model` entrega correctamente los catálogos necesarios para pintar el formulario, pero el objeto `defaults` solo contiene:

```json
{
  "idOrganigrama": null,
  "idArea": null,
  "idResponsable": 141,
  "fechaExtremaInicial": "2026-10-15T00:00:00Z"
}
```

Faltan selecciones iniciales para organigrama, área, instrumento, ciclo, tipo de expediente, tipo de unidad documental, fondo y unidad de conservación. Adicionalmente, `idResponsable` no representa fielmente el modelo persistente ni el comportamiento histórico de DocuArchiNet.

La respuesta analizada presenta además esta inconsistencia:

- `organigramas` contiene únicamente el organigrama activo `1`.
- `instrumentosIniciales` contiene instrumentos asociados a los organigramas `1`, `3` y `6`.
- `defaults.idOrganigrama` es `null`.
- `areasIniciales` está vacío.

## Diagnóstico del backend actual

### Contrato limitado

`ExpedienteCreateDefaultsDto`, ubicado en `MiApp.DTOs/DTOs/GestorDocumental/Expedientes/ExpedienteCreateDtos.cs`, solo modela:

- `idOrganigrama`;
- `idArea`;
- `idResponsable`;
- `fechaExtremaInicial`.

Los demás defaults solicitados no pueden aparecer en JSON porque no existen en el DTO.

### Alcance global confundido con selección inicial

`InstrumentoArchivisticoScopePolicy.ResolveAsync` retorna para un manager:

```text
EsGlobal = true
IdOrganigrama = null
ScopeEfectivo = GLOBAL
AuthorizedAreaIds = null
```

`ExpedienteCreateModelService.GetAsync` utiliza directamente `scope.IdOrganigrama` para:

1. decidir si consulta `areasIniciales`;
2. poblar `defaults.idOrganigrama`;
3. derivar `defaults.idArea` desde la primera área autorizada.

Por ello, un usuario global recibe organigrama y área nulos, aunque tenga un área principal y exista un único organigrama activo.

El defecto arquitectónico es utilizar un mismo objeto para dos responsabilidades diferentes:

```text
AuthorizationScope
  qué puede consultar el usuario

InitialExpedienteContext
  qué selección debe mostrar inicialmente el formulario
```

Ser global no debe significar carecer de contexto inicial.

### Selección de área no semántica

Para usuarios restringidos, el área predeterminada se obtiene mediante `AuthorizedAreaIds.FirstOrDefault()`. La colección se normaliza y ordena por ID; por tanto, el primer elemento puede ser el menor ID autorizado y no el área principal del usuario.

La fuente correcta para el área inicial es la asignación principal del usuario en `remit_dest_interno.Areas_Dep_Radicacion_id_Areas_Dep`, validada posteriormente contra el organigrama, estado y alcance autorizados.

## Modelo relacional real

La revisión combinó tres fuentes: consultas del backend moderno, implementación legacy y metadatos/esquema de la base MySQL local `docuarchi`. El resultado muestra un modelo de integridad híbrida: algunas relaciones están protegidas mediante claves foráneas, mientras que otras dependen exclusivamente de validaciones del servicio de escritura.

| Entidad | Dependencia empresarial efectiva | Restricción física | Validación moderna |
|---|---|---|---|
| Organigrama | Empresa → Organigrama | FK hacia empresa | Debe estar activo |
| Área | Organigrama → Área | **No existe FK hacia organigrama** | Se valida área activa + organigrama |
| Instrumento | Organigrama → Instrumento | FK hacia organigrama | Se valida activo + organigrama |
| Serie | Instrumento + Área → Serie | FK solamente hacia instrumento; PK compuesta por serie + área | Se valida instrumento + área + serie |
| Subserie | Instrumento + Serie → Subserie | FK solamente hacia instrumento; no existe FK hacia serie | Se valida serie + subserie; falta reforzar instrumento en el lookup final |
| Ciclo | Tipo de instrumento → Ciclo | No existe FK directa; `estado_ciclo_archivo` actúa como discriminador | Se valida contra `instrument.id_tipo_instrumento` |
| Expediente | Agregado de todas las selecciones | FKs parciales; no hay FK para instrumento, serie, subserie ni usuario creador | `ResolveLookupAsync` aplica la consistencia principal |
| Responsable | ID transitorio opcional → snapshot textual | No existe FK persistida del responsable | El ID, si llega, se transforma en nombre e identificación |

La llave funcional de clasificación de un expediente no es una cadena de selecciones independientes. Es la combinación:

```text
Organigrama + Área + Instrumento + Serie + Subserie
```

El ciclo se deriva obligatoriamente del tipo del instrumento:

```text
Organigrama
 ├── Área
 │    └── Serie
 │         └── Subserie
 │
 └── Instrumento
      ├── Serie
      │    └── Subserie
      └── Tipo de instrumento
           └── Ciclo
```

La serie tiene, por tanto, dos padres efectivos: área e instrumento. La ruta actual de consulta de series recibe únicamente `idInstrumento`; para un manager global puede devolver series pertenecientes a varias áreas. Aunque el DTO incluye `idArea`, dejar el filtro exclusivamente al frontend debilita el contrato. La consulta debería recibir y validar también el área seleccionada.

### Alcance de áreas permitidas

La lista de áreas no depende únicamente del organigrama. También depende del alcance del usuario:

| Tipo de usuario | Áreas visibles |
|---|---|
| Usuario restringido | Área principal registrada en `remit_dest_interno` más áreas explícitamente asignadas en `ra_area_departamento_permitida_usuario_gestion`, limitadas al organigrama seleccionado |
| Manager global | Todas las áreas activas del organigrama seleccionado |

La regla efectiva es:

```text
Usuario restringido:
áreas visibles = áreas activas del organigrama
               ∩ (área principal + áreas explícitamente permitidas)

Manager global:
áreas visibles = áreas activas del organigrama seleccionado
```

El área de pertenencia registrada para el usuario es el default prioritario. Debe aparecer en `areasIniciales` y asignarse a `defaults.idArea` cuando esté activa, pertenezca al organigrama seleccionado y forme parte del alcance efectivo. Si no cumple esas condiciones, `defaults.idArea` debe ser `null`; no debe sustituirse arbitrariamente por el menor ID ni por la primera área permitida.

El área principal no reemplaza las áreas adicionales permitidas. El frontend solo presenta la respuesta; nunca debe ampliar el alcance. El backend debe repetir la validación de organigrama y área en las consultas dependientes y en `POST /api/gestion-expedientes`.

Una serie solo es seleccionable si su área pertenece a ese conjunto efectivo. En consecuencia, la visibilidad de instrumentos para creación también debe considerar si existe al menos una serie dentro de alguna de las áreas efectivamente autorizadas.

### Dependencia y validación de ciclos

La ruta existente:

```http
GET /api/instrumentos-archivisticos/{idInstrumento}/ciclos
```

debe resolver los ciclos indirectamente a través del tipo del instrumento:

```text
Instrumento
    │
    ▼
idTipoInstrumento
    │
    ▼
Ciclos compatibles
```

Flujo obligatorio:

```text
1. Buscar el instrumento solicitado.
2. Verificar que exista, esté activo y sea visible para el usuario.
3. Obtener su idTipoInstrumento.
4. Consultar ciclos cuyo discriminador corresponda a ese tipo.
5. Retornar únicamente los ciclos compatibles.
```

Ejemplo funcional:

| Instrumento | Tipo | Ciclo compatible |
|---|---|---|
| 2018 | TRD (`1`) | Archivo Gestión |
| TVD ESTRUC-1 | TVD (`2`) | Archivo Central |

Por tanto, un instrumento TVD no puede retornar ni aceptar Archivo Gestión, y un instrumento TRD no puede retornar ni aceptar Archivo Central.

En el esquema vigente, `ra_de_tipos_ciclos_archivo.estado_ciclo_archivo` funciona como discriminador de `idTipoInstrumento`; no debe interpretarse como un booleano activo/inactivo. Tampoco deben codificarse IDs o nombres de ciclo en el servicio.

Si el instrumento no existe o no es visible dentro del alcance, la API debe responder como instrumento no encontrado, sin exponer ciclos. La misma compatibilidad debe validarse nuevamente en `POST /api/gestion-expedientes`.

### Dependencia y validación de subseries

La ruta existente:

```http
GET /api/instrumentos-archivisticos/{idInstrumento}/series/{idSerie}/subseries
```

no debe interpretar `idInstrumento` e `idSerie` como filtros independientes. Antes de consultar las subseries, el backend debe demostrar que la serie pertenece al instrumento y que la serie está asociada con un área dentro del alcance efectivo del usuario.

```text
Instrumento seleccionado
        +
Serie seleccionada
        │
        ▼
Subseries compatibles
```

La regla efectiva es:

```text
Subserie seleccionable =
    serie.idInstrumento = idInstrumento solicitado
    AND serie.idArea pertenece a las áreas efectivamente autorizadas
    AND subserie.idInstrumento = idInstrumento solicitado
    AND subserie.idSerie = idSerie solicitado
```

Ejemplo:

| Subserie | Instrumento | Serie | Resultado |
|---:|---:|---:|---|
| 40 | 3 | 12 | Incluir |
| 41 | 3 | 15 | Excluir |
| 42 | 5 | 12 | Excluir |

Si la serie `12` pertenece al instrumento `5`, la solicitud `/instrumentos-archivisticos/3/series/12/subseries` no debe devolver información. Debe responder como serie no encontrada dentro del contexto solicitado, conservando el contrato funcional de errores y sin revelar datos fuera del alcance.

La misma tupla debe validarse nuevamente al crear o editar:

```text
idInstrumento + idSerie + idSubSerie
```

### Validación aplicada al crear

`ExpedienteWriteRepository.ResolveLookupAsync` exige actualmente:

```text
instrumento activo y perteneciente al organigrama seleccionado
organigrama activo
área activa y perteneciente al organigrama
serie perteneciente simultáneamente al instrumento y al área
ciclo compatible con el tipo del instrumento
subserie perteneciente a la serie
unidad de conservación activa cuando el tipo de expediente la exige
fondo activo cuando fue informado
```

Esta validación evita nuevas combinaciones inválidas, pero no sustituye las restricciones físicas ausentes ni corrige registros históricos.

### POST como barrera final de integridad

La ruta existente:

```http
POST /api/gestion-expedientes
```

es la última barrera de integridad. No debe confiar en que las selecciones enviadas por el frontend continúan siendo válidas ni asumir que fueron obtenidas previamente desde `create-model`.

Antes de iniciar la transacción debe revalidar:

| Relación | Regla obligatoria |
|---|---|
| Organigrama | Existe y está activo |
| Área | Pertenece al organigrama y forma parte del alcance efectivo del usuario |
| Instrumento | Está activo, es visible y pertenece al organigrama |
| Serie | Pertenece simultáneamente al instrumento y al área |
| Subserie | Pertenece a la serie y al instrumento |
| Ciclo | Es compatible con el tipo del instrumento |
| Unidad de conservación | Es válida y obligatoria cuando el tipo de expediente la requiere |

```text
Organigrama
 ├── Área
 └── Instrumento
      ├── Tipo → Ciclo
      └── Área + Instrumento → Serie → Subserie
```

El creador y el responsable son conceptos diferentes:

```text
Usuario autenticado
└── ID_USUARIO_GESTION = creador

Datos opcionales del request
├── NOMBRE_RESPONSABLE_EXPEDIENTE
└── IDENFICACION_RESPONSABLE_EXPEDIENTE
```

El usuario autenticado no debe copiarse automáticamente como responsable. Cuando no se informen nombre ni identificación, ambos valores deben persistirse como `NULL`.

Resultados funcionales esperados:

| Situación | Resultado |
|---|---|
| Combinación válida | `201 Created` |
| Área fuera del alcance | `403` |
| Instrumento o referencia inexistente/no visible | `404` |
| Serie, subserie o ciclo incompatible | `422` |
| Request incompleto o inválido | `400` |

Las validaciones deben ejecutarse antes de adquirir el consecutivo e iniciar las escrituras. Una vez iniciada la transacción se conservan el bloqueo de consecutivo, inserción del expediente, log, inicialización XML, commit, rollback y compensación existentes.

## Evidencia de integridad de datos

Snapshot de la base local analizado el 2026-10-15:

| Métrica | Resultado |
|---|---:|
| Organigramas activos | 1 |
| Áreas activas | 14 |
| Instrumentos activos | 5 |
| Series | 24 |
| Subseries | 21 |
| Expedientes | 430 |

Los catálogos maestros examinados no presentan rupturas:

| Comprobación | Inconsistencias |
|---|---:|
| Instrumentos sin organigrama | 0 |
| Áreas sin organigrama | 0 |
| Series sin área | 0 |
| Series sin instrumento | 0 |
| Series cuyo área e instrumento pertenecen a organigramas distintos | 0 |
| Subseries sin serie | 0 |
| Subseries sin instrumento | 0 |
| Subseries con instrumento diferente al de su serie | 0 |

La deuda se concentra en `expediente_archivo`:

| Hallazgo histórico | Cantidad | Interpretación |
|---|---:|---|
| Expedientes sin instrumento | 132 | Registros anteriores a la obligatoriedad del instrumento |
| Expedientes con `id_instrumento = 0` | 5 | Valor centinela legado, no una referencia válida |
| Expedientes cuya serie ya no existe | 4 | Referencia histórica eliminada o migrada |
| Expedientes cuya subserie ya no existe | 6 | Referencia histórica eliminada o migrada |
| Expedientes con ciclo incompatible con el instrumento | 6 | TVD almacenados con ciclo correspondiente a TRD |

Los seis ciclos incompatibles se distribuyen así:

- instrumento `5`, tipo `TVD`, con ciclo `4` de Archivo Gestión/TRD: 3 expedientes;
- instrumento `8`, tipo `TVD`, con ciclo `4` de Archivo Gestión/TRD: 3 expedientes.

Esto demuestra que recalcular el ciclo al cambiar el instrumento no es solamente comportamiento visual: protege una regla de integridad que la base de datos no garantiza.

## Contradicción entre instrumentos globales y creación

La respuesta observada contiene solamente el organigrama activo `1`, pero expone instrumentos de los organigramas `1`, `3` y `6`. El estado real de los instrumentos activos es:

| Instrumento | Tipo | Organigrama | Estado del organigrama | Series |
|---:|---|---:|---|---:|
| 3 | TRD | 1 | Activo | 18 |
| 5 | TVD | 3 | Inactivo | 2 |
| 8 | TVD | 6 | Inactivo | 1 |
| 9 | TVD | 1 | Activo | 3 |
| 10 | TRD | 1 | Activo | 0 |

Para un manager, la consulta aplica alcance `GLOBAL` y entrega instrumentos de otros organigramas. Sin embargo, el POST exige simultáneamente que el instrumento pertenezca al organigrama seleccionado y que ese organigrama esté activo. Por ello:

```text
instrumentos 5 y 8
  ├─ son visibles en create-model
  ├─ sus organigramas 3 y 6 no son seleccionables
  └─ no pueden formar un comando de creación válido
```

El instrumento `10` tampoco es seleccionable funcionalmente mientras la serie sea obligatoria, porque no posee series.

Esta contradicción debe resolverse antes de definir defaults de instrumento. La recomendación para creación ordinaria es retornar únicamente instrumentos que puedan completar una combinación válida con un organigrama activo, un área disponible y al menos una serie seleccionable. Si el negocio exige crear expedientes retrospectivos con estructuras inactivas, debe diseñarse una política histórica explícita que exponga también el organigrama y el área correspondientes y ajuste la validación del POST. No deben coexistir ambos comportamientos de forma implícita.

## Paralelo del responsable

### DocuArchiNet legacy

Fuente revisada:

```text
D:\imagenesda\DocuachiNet\DocuArchiNet
```

El formulario `Gestion/FormGaAgregarExpediente.aspx` usa dos controles de texto:

```text
TextBoxNOMBRE_RESPONSABLE_EXPEDIENTE
TextBoxIDENFICACION_RESPONSABLE_EXPEDIENTE
```

El formulario no usa un selector relacional de responsable. Ambos valores son opcionales y se envían a `Registrar_Expediente_Conservacion` como parámetros `String`:

```vb
ByVal nombre_responsable As String,
ByVal identificacion_responsable As String
```

El autocompletado se configura contra los valores históricos de:

```text
expediente_archivo.NOMBRE_RESPONSABLE_EXPEDIENTE
expediente_archivo.IDENFICACION_RESPONSABLE_EXPEDIENTE
```

La persistencia se realiza directamente sobre esas dos columnas textuales. No existe una columna persistida `ID_RESPONSABLE` para el expediente.

El creador se almacena por separado en `ID_USUARIO_GESTION`. En consecuencia, creador y responsable son conceptos independientes.

### Backend moderno

El contrato moderno agregó `idResponsable` como identificador opcional. El repositorio consulta `remit_dest_interno` y transforma el ID en:

```text
Nombre_Remitente  -> NOMBRE_RESPONSABLE_EXPEDIENTE
IDENTIFICACION    -> IDENFICACION_RESPONSABLE_EXPEDIENTE
```

El ID no se persiste en `expediente_archivo`; funciona únicamente como una llave transitoria para obtener un snapshot textual.

El `create-model` asigna actualmente:

```csharp
IdResponsable = currentUser.ResolveUsuarioIdOrThrow()
```

Esto genera una alteración semántica:

```text
usuario autenticado
  ├─ ID_USUARIO_GESTION                  = creador
  └─ NOMBRE/IDENTIFICACION_RESPONSABLE   = responsable automático
```

El usuario queda registrado como responsable aunque nunca haya hecho esa selección. El legacy dejaba ambos textos vacíos cuando no se informaban.

### Conclusión sobre responsable

- `idResponsable` debe eliminarse por completo de `defaults`, requests, DTOs, servicios, repositorios, OpenAPI, documentación y pruebas; se confirmó que ningún consumidor vigente lo utiliza.
- El creador autenticado no debe convertirse automáticamente en responsable.
- El contrato canónico debe representar `nombreResponsable` e `identificacionResponsable` como textos opcionales.
- No se requiere adaptador ni periodo de compatibilidad para `idResponsable`.
- Si en el futuro se necesita una relación persistente con un responsable, debe diseñarse un campo nuevo, inequívoco y versionado; no se debe reutilizar `idResponsable` cambiándole la semántica.

## Autocomplete de campos textuales genéricos

El legacy configuraba autocomplete contra valores históricos de `expediente_archivo` para los campos textuales, incluidos `NOMBRE_RESPONSABLE_EXPEDIENTE` e `IDENFICACION_RESPONSABLE_EXPEDIENTE`. El backend moderno no ofrece un contrato equivalente para el formulario de creación. El frontend no debe consultar datos históricos directamente ni reutilizar el endpoint de Radicación `solicitaAutoCompleteTokenExpedienteRadicado`: esa API busca expedientes completos y retorna identidad/código del expediente, no sugerencias específicas de un campo.

Se requiere una única API de ayuda, no una ruta por campo:

```http
POST /api/gestion-expedientes/campos/autocomplete
```

Campos habilitados inicialmente mediante enum/allowlist fija:

| Campo contractual | Columna histórica | Resultado |
|---|---|---|
| `nombreExpediente` | `TEMA_EXPEDIENTE` | Valor textual |
| `aliasExpediente` | `ALEAS_EXPEDIENTE` | Valor textual |
| `nombreResponsable` | `NOMBRE_RESPONSABLE_EXPEDIENTE` | Pareja nombre + identificación de la misma fila |
| `identificacionResponsable` | `IDENFICACION_RESPONSABLE_EXPEDIENTE` | Pareja identificación + nombre de la misma fila |

Fechas, número de folios y campos de catálogo/selección no usan esta API. Los primeros conservan controles tipados; los segundos mantienen sus APIs jerárquicas.

Request objetivo:

```json
{
  "campo": "nombreResponsable",
  "texto": "Jua",
  "limite": 10
}
```

Respuesta conceptual para responsable:

```json
{
  "valor": "Juan Pérez",
  "relacionados": {
    "identificacionResponsable": "123456789"
  }
}
```

Reglas obligatorias:

- el campo solicitado se resuelve mediante enum/allowlist del servidor; nunca se reciben ni interpolan tabla o columna;
- consulta parametrizada por prefijo, con escape de comodines, mínimo dos caracteres y máximo configurable de 10 a 20 resultados distintos;
- búsqueda limitada al tenant y al alcance efectivo de áreas del usuario: restringido ve históricos de sus áreas autorizadas y global ve los del tenant;
- requiere autenticación y permisos del flujo de creación; no amplía capacidades de consulta;
- nombre e identificación del responsable se retornan emparejados desde la misma fila para evitar combinaciones falsas;
- la sugerencia es opcional: el usuario puede conservar texto libre o dejar el campo `null`;
- no se admiten búsquedas vacías, comodín global ni descarga masiva;
- logs y evidencias no contienen texto buscado, nombres ni identificaciones;
- el POST normaliza y persiste los textos, pero no confía en la sugerencia como autorización o relación.

## Contrato objetivo de defaults

```json
{
  "defaults": {
    "idOrganigrama": 1,
    "idArea": 25,
    "idInstrumento": 3,
    "idCiclo": 4,
    "idTipoExpediente": 7,
    "idTipoUnidadDocumental": 1,
    "idFondo": 1,
    "idUnidadConservacion": 3,
    "fechaExtremaInicial": "2026-10-15T00:00:00Z"
  }
}
```

`idResponsable` queda excluido deliberadamente de todo el contrato, no solamente de `defaults`.

## Política propuesta para los defaults

| Orden | Campo | Regla |
|---:|---|---|
| 1 | `idOrganigrama` | Resolver el organigrama del área principal del usuario, incluso para managers. Si no existe contexto personal y hay un único organigrama activo, usarlo |
| 2 | `idArea` | Usar el área principal si está activa, es pública, pertenece al organigrama y está autorizada |
| 3 | `idInstrumento` | Considerar únicamente instrumentos activos del organigrama inicial. Seleccionar el único elegible o una configuración explícita |
| 4 | `idCiclo` | Resolver después del instrumento; como el DTO no expone actividad, seleccionar el primer ciclo compatible bajo orden backend explícito y estable |
| 5 | `idTipoExpediente` | Obtener de configuración empresarial; no depender del primer ID, nombre u orden accidental |
| 6 | `idTipoUnidadDocumental` | Como el DTO no expone actividad, seleccionar el primer elemento compatible bajo orden backend explícito y estable |
| 7 | `idFondo` | Seleccionar el único fondo activo; si hay varios, exigir configuración |
| 8 | `idUnidadConservacion` | Resolver condicionalmente según `requiereUnidadConservacion` del tipo de expediente |
| 9 | `fechaExtremaInicial` | Mantener la fecha UTC actual normalizada al día |

Regla transversal:

> Todo identificador predeterminado debe existir en el catálogo entregado por la misma respuesta y debe satisfacer las relaciones entre organigrama, área, instrumento y ciclo.

No debe utilizarse `FirstOrDefault()` sobre resultados sin orden ni para sustituir área principal, organigrama, instrumento, tipo de expediente, fondo o unidad de conservación. La única regla de “primero compatible” aplica a catálogos sin atributo de actividad (`tipoUnidadDocumental` y ciclos) y exige orden explícito y estable en backend.

## Dependencias entre defaults

```text
Usuario autenticado
        │
        ▼
Área principal ───────► Organigrama inicial
        │                       │
        │                       ▼
        └──────────────► Instrumentos compatibles
                                  │
                                  ▼
                            Ciclos compatibles

Tipo de expediente ─────► ¿Requiere unidad de conservación?
                                  │
                         ┌────────┴────────┐
                         │ sí              │ no
                         ▼                 ▼
                 Resolver unidad         null
```

### Transiciones e invalidaciones del formulario

La hidratación inicial y una modificación realizada por el usuario deben tratarse como eventos distintos. Aplicar los mismos manejadores de limpieza durante la hidratación puede borrar defaults que sí son coherentes.

| Evento del usuario | Valores que deben invalidarse | Datos que deben recargarse |
|---|---|---|
| Cambio de organigrama | Área, instrumento, ciclo, serie y subserie | Áreas; instrumentos únicamente después de seleccionar un área válida |
| Cambio de área | Serie y subserie; instrumento y ciclo solo si el instrumento deja de ser seleccionable | Instrumentos para organigrama + área; si el instrumento continúa vigente, sus series para el área |
| Cambio de instrumento | Ciclo, serie y subserie | Ciclos por tipo de instrumento y series por área |
| Cambio de serie | Subserie | Subseries por instrumento + serie |
| Cambio de tipo de expediente | Unidad de conservación incompatible | Unidades aplicables |
| Cambio de ciclo | Ningún descendiente | Ninguno |
| Cambio de fondo | Ningún descendiente | Ninguno |

La regla inicialmente planteada —cambiar organigrama limpia solamente el área— no es suficiente para el contrato vigente. El instrumento pertenece físicamente a un organigrama y el POST exige esa coincidencia; por tanto, al cambiar organigrama también deben invalidarse instrumento, ciclo, serie y subserie.

La secuencia segura de hidratación es:

```text
1. cargar catálogos raíz
2. aplicar organigrama inicial
3. cargar y aplicar área inicial
4. cargar y aplicar instrumento compatible
5. derivar ciclo desde el tipo de instrumento
6. cargar series por instrumento + área
7. aplicar serie/subserie solamente cuando exista una regla explícita
```

## Contrato propuesto para responsable

```json
{
  "nombreResponsable": "Juan Pérez",
  "identificacionResponsable": "123456789"
}
```

Reglas:

- ambos campos son `string | null`;
- son opcionales;
- deben normalizarse mediante `Trim`;
- sus longitudes deben corresponder al esquema físico real;
- no participan en autorización ni ownership;
- si no se informan, las columnas persistidas deben permanecer `NULL`;
- `ID_USUARIO_GESTION` continúa representando exclusivamente al creador.

## Compatibilidad contractual

Se confirmó que ningún consumidor vigente envía `idResponsable`; por tanto, no existe una transición que conservar:

1. Agregar `nombreResponsable` e `identificacionResponsable` opcionales al request.
2. Eliminar `idResponsable` de `defaults`, requests, DTOs internos, servicios, repositorios, OpenAPI, ejemplos y pruebas.
3. Persistir exclusivamente los textos normalizados o `NULL`.
4. Agregar el autocomplete como ayuda opcional y desacoplada del POST.
5. No aceptar ni ignorar silenciosamente `idResponsable`; el contrato publicado deja de declararlo.

## Coherencia requerida para instrumentos

Debe cumplirse:

```text
defaults.idInstrumento pertenece a defaults.idOrganigrama
defaults.idInstrumento existe en instrumentosIniciales
defaults.idCiclo es compatible con defaults.idInstrumento
defaults.idArea pertenece a defaults.idOrganigrama
```

Además:

```text
la serie pertenece simultáneamente a defaults.idInstrumento y defaults.idArea
la subserie pertenece a la serie y al instrumento
el instrumento tiene al menos una serie seleccionable para el área
```

Un manager puede conservar capacidad de consulta global, pero la selección inicial debe formar un conjunto utilizable dentro de un mismo organigrama. La visibilidad global no implica que toda combinación sea válida para crear.

## Correcciones arquitectónicas consolidadas

| Prioridad | Corrección | Justificación |
|---:|---|---|
| 1 | Definir la política de instrumentos históricos/globales | Sin esta decisión, el backend seguirá entregando instrumentos visibles pero no creables |
| 2 | Separar `AuthorizationScope` de `InitialExpedienteContext` | El alcance global no debe producir contexto inicial nulo |
| 3 | Filtrar instrumentos iniciales por una combinación realmente utilizable | Deben ser compatibles con organigrama, área activa y series disponibles |
| 4 | Consultar series mediante `idInstrumento + idArea` | La serie depende de ambos valores y el filtro debe aplicarse también en servidor |
| 5 | Derivar ciclos exclusivamente desde `idTipoInstrumento` | Evita repetir la inconsistencia TVD + Archivo Gestión detectada en datos históricos |
| 6 | Ampliar el DTO de defaults y calcularlos como conjunto | Evita IDs individualmente válidos pero incompatibles entre sí |
| 7 | Eliminar `idResponsable` y recuperar los textos opcionales | Restablece la semántica histórica y separa creador de responsable sin compatibilidad innecesaria |
| 8 | Crear un autocomplete seguro para campos textuales genéricos | Recupera la ayuda histórica sin exponer consultas dinámicas ni convertir textos en relaciones |
| 9 | Sanear referencias históricas antes de agregar restricciones | Las FKs nuevas fallarían con instrumentos `0`, series/subseries inexistentes y ciclos incompatibles |
| 10 | Corregir la semántica de `estado_ciclo_archivo` | Hoy se utiliza tanto como supuesto estado activo como tipo de instrumento |

`estado_ciclo_archivo` no representa de forma fiable un estado booleano. En la práctica funciona como relación con el tipo de instrumento (`1 = TRD`, `2 = TVD`, `3 = histórico`). Debe renombrarse conceptualmente o sustituirse por una FK explícita; mientras tanto, ninguna consulta genérica debe filtrar `= 1` suponiendo que significa “activo”.

## APIs que requieren corrección

| API | Cambio | ¿Por qué? |
|---|---|---|
| `GET /api/gestion-expedientes/create-model` | Entregar defaults completos y compatibles. Quitar `idResponsable` del default. | Actualmente entrega valores nulos y combinaciones no utilizables. |
| `GET /api/instrumentos-archivisticos` | Permitir filtrar por `organigramaId` y devolver instrumentos seleccionables. | El instrumento depende del organigrama. |
| `GET /api/instrumentos-archivisticos/{id}/series` | Agregar `areaId` y filtrar por instrumento + área. | La serie depende de ambas ramas. |
| `GET /api/instrumentos-archivisticos/{id}/series/{serie}/subseries` | Validar instrumento + serie. | Impide subseries fuera de la clasificación seleccionada. |
| `GET /api/instrumentos-archivisticos/{id}/ciclos` | Garantizar ciclos según el tipo del instrumento. | Evita seleccionar Archivo Gestión para un instrumento TVD. |
| `POST /api/gestion-expedientes/campos/autocomplete` | Buscar sugerencias históricas por campo permitido, tenant y alcance; emparejar responsable. | El frontend necesita autocomplete sin consultar BD ni reutilizar una API de Radicación con otra semántica. |
| `POST /api/gestion-expedientes` | Aplicar las mismas relaciones, manejar responsable como texto opcional y eliminar `idResponsable`. | Evita combinaciones inválidas y elimina la confusión entre creador y responsable. |

Ejemplo corregido para series:

```http
GET /api/instrumentos-archivisticos/3/series?areaId=25
```

```json
{
  "success": true,
  "data": [
    {
      "idSerie": 12,
      "nombreSerie": "CONTRATOS",
      "idInstrumento": 3,
      "idArea": 25
    }
  ]
}
```

## Impacto por repositorio

| Repositorio | Responsabilidad del cambio |
|---|---|
| `MiApp.DTOs` | Ampliar defaults; agregar textos de responsable y DTOs cerrados de autocomplete; eliminar `idResponsable` |
| `MiApp.Services` | Separar autorización de selección inicial; eliminar responsable automático; aplicar defaults y política de autocomplete por campo/alcance |
| `MiApp.Repository` | Reforzar relaciones; persistir responsable textual; consultar sugerencias parametrizadas mediante mapeo fijo, tenant y áreas autorizadas; eliminar resolución por ID |
| `DocuArchi.Api` | Mantener rutas existentes, agregar únicamente la ruta de autocomplete aprobada y actualizar OpenAPI/errores funcionales |
| `DocuArchiCore` | Actualizar OpenSpec, pruebas, documentación y E2E multi-repositorio |
| Frontend | Separar hidratación de cambios del usuario; aplicar cascadas; manejar responsable como dos entradas textuales opcionales |

## Orden recomendado de implementación

1. Formalizar si la creación admite instrumentos históricos asociados a organigramas inactivos.
2. Auditar y clasificar los registros históricos inconsistentes, sin corregirlos automáticamente.
3. Introducir `InitialExpedienteContext` separado del scope de autorización.
4. Corregir organigrama y área iniciales usando el área principal real del usuario.
5. Limitar instrumentos iniciales a combinaciones utilizables según la política aprobada.
6. Cambiar la consulta de series para recibir y validar `idInstrumento + idArea`.
7. Derivar instrumento, ciclo, serie y subserie respetando el grafo de dependencias.
8. Extender DTOs de defaults de manera aditiva.
9. Resolver tipo de expediente, tipo de unidad documental, fondo y unidad de conservación mediante configuración o unicidad verificable.
10. Eliminar `idResponsable` de todo el flujo e incorporar responsable textual al comando.
11. Implementar la API única de autocomplete con allowlist, alcance, consulta parametrizada y resultados emparejados.
12. Implementar las cascadas y autocomplete del frontend separando hidratación y cambios interactivos.
13. Actualizar OpenAPI, OpenSpec, documentación, pruebas y evidencia E2E.
14. Solo después del saneamiento, evaluar restricciones físicas adicionales y normalización del modelo.

## Pruebas requeridas

### Contexto inicial

- Manager global recibe organigrama y área iniciales sin perder alcance global.
- Usuario restringido recibe su área principal, no el menor ID autorizado.
- El fallback de organigrama único es determinista.
- Ningún default referencia un elemento ausente de su catálogo.
- Instrumento, ciclo, área y organigrama son compatibles.
- Los instrumentos visibles en el modelo pueden completar una creación válida.
- No se ofrece como default un instrumento sin series seleccionables.
- Un instrumento TVD solo ofrece ciclos compatibles con TVD.
- Un instrumento TRD solo ofrece ciclos compatibles con TRD.
- La consulta de series no retorna series de un área distinta a la solicitada.
- Cambiar organigrama invalida instrumento, ciclo, serie y subserie.
- Cambiar área invalida serie y subserie, pero conserva un instrumento compatible.
- Cambiar instrumento invalida ciclo, serie y subserie y deriva un nuevo ciclo.
- La hidratación inicial no dispara limpiezas que eliminen defaults válidos.
- Con múltiples opciones activas y sin configuración no se selecciona arbitrariamente la primera; para `tipoUnidadDocumental` y ciclos se aplica el primer compatible del orden explícito.

### Responsable

- `defaults` no contiene `idResponsable`.
- Crear sin responsable persiste nombre e identificación como `NULL`.
- El creador no se copia automáticamente como responsable.
- Crear con textos persiste ambos valores normalizados.
- El contrato, OpenAPI y payload no contienen `idResponsable`.
- Edición conserva los textos históricos aunque no puedan resolverse a un usuario activo.

### Autocomplete

- Cada campo permitido consulta exclusivamente su columna fija y rechaza campos desconocidos.
- Texto vacío, menor de dos caracteres o comodín global no ejecuta consulta masiva.
- `%`, `_` y el carácter de escape se tratan como texto literal.
- Usuario restringido no recibe valores originados únicamente en áreas no autorizadas; manager global permanece limitado al tenant.
- Nombre e identificación del responsable provienen de la misma fila histórica.
- Resultados vacíos retornan éxito con colección vacía; límite, deduplicación y orden son deterministas.
- Logs, errores y evidencias no contienen PII ni el texto buscado.
- El usuario puede ignorar la sugerencia, escribir texto libre o dejar el campo vacío.

### Integración

- Pruebas unitarias de política y servicio.
- Pruebas de contrato JSON.
- Pruebas de repositorio sobre relaciones reales.
- Reconstrucción multi-repositorio.
- E2E real contra MySQL que verifique la respuesta de `create-model` y las columnas persistidas después de crear.
- Prueba de contrato que garantice que cada default pertenece a las colecciones de la misma respuesta.
- Prueba negativa de creación con instrumento perteneciente a otro organigrama.
- Prueba negativa de creación con serie perteneciente a otra área.
- Prueba negativa de creación con ciclo incompatible con el tipo del instrumento.
- Prueba de regresión sobre expedientes históricos que carecen de instrumento o conservan referencias eliminadas.

## Trazabilidad de la exploración

### Backend moderno

- `MiApp.Services/Service/GestorDocumental/Expedientes/ExpedienteCreateModelService.cs`: construcción de `create-model`, alcance, catálogos y defaults actuales.
- `MiApp.Services/Service/GestorDocumental/InstrumentosArchivisticos/InstrumentoArchivisticoQueryService.cs`: autorización y consulta de series/subseries.
- `MiApp.Repository/Repositorio/GestorDocumental/InstrumentosArchivisticos/InstrumentoArchivisticoRepository.cs`: filtros físicos de instrumento, área, serie y subserie.
- `MiApp.Repository/Repositorio/GestorDocumental/InstrumentosArchivisticos/InstrumentoArchivisticoCicloRepository.cs`: resolución de ciclos por tipo de instrumento.
- `MiApp.Repository/Repositorio/GestorDocumental/Expedientes/ExpedienteWriteRepository.cs`: validación conjunta antes de crear o editar.
- `MiApp.DTOs/DTOs/GestorDocumental/Expedientes/ExpedienteCreateDtos.cs`: contrato vigente de defaults y comando.

### Legacy

- `D:\imagenesda\DocuachiNet\DocuArchiNet\Gestion\FormGaAgregarExpediente.aspx` y su code-behind.
- Consultas legacy de series por instrumento + área y ciclos por tipo de instrumento.
- Persistencia histórica de responsable como nombre e identificación textuales.

### Esquema y datos

- `Docs/DataModel/StorageEngine-Tables.md`.
- Metadatos de `information_schema.COLUMNS` y `information_schema.KEY_COLUMN_USAGE`.
- Consultas agregadas de integridad sobre `docuarchi`, sin modificación de datos.
- Tablas centrales: `registro_organigrama`, `areas_depart_radicacion`, `ra_registro_instrumento_archivistico`, `series_documentales`, `subseries_documentales`, `ra_de_tipos_ciclos_archivo`, `remit_dest_interno` y `expediente_archivo`.

## Fuera de alcance

- Crear una nueva ruta para el modelo inicial.
- Cambiar el esquema de `expediente_archivo` exclusivamente para guardar un ID de responsable.
- Usar responsable como fuente de autorización.
- Precargar responsables masivamente en `create-model`.
- Aceptar tabla o columna desde el cliente para construir el autocomplete.
- Reutilizar `solicitaAutoCompleteTokenExpedienteRadicado` como contrato del formulario de creación.
- Seleccionar elementos por orden accidental de base de datos.
- Modificar código de aplicación durante esta fase de exploración.

## Decisiones cerradas para implementar

- Los instrumentos de organigramas inactivos no son seleccionables en el flujo ordinario.
- Los catálogos con atributo de actividad requieren candidato compatible configurado o único; de lo contrario, el default es `null`.
- `tipoUnidadDocumental` y ciclos, que no exponen atributo de actividad en el contrato, usan el primer candidato compatible bajo orden backend explícito y estable.
- No se codifican nombres, IDs fijos, menor ID ni orden accidental de base de datos.

## Conclusión

La API actual funciona técnicamente, pero su modelo inicial está incompleto, mezcla alcance de autorización con selección inicial y expone combinaciones que el propio endpoint de escritura rechaza. La corrección debe producir un contexto inicial coherente y determinista, no una colección de IDs calculados de manera independiente.

La dependencia central es:

```text
Organigrama + Área + Instrumento
                 │
                 ├── Serie ──► Subserie
                 └── Tipo de instrumento ──► Ciclo
```

Los catálogos maestros actuales son internamente consistentes; la deuda se concentra en expedientes históricos y en la ausencia de restricciones físicas para varias relaciones críticas. Por eso el orden correcto es primero definir la política, después corregir el contrato y las consultas, luego sanear datos y finalmente endurecer el esquema.

En particular, `idResponsable` es una llave transitoria introducida por el backend moderno y no una propiedad persistente del expediente. El contrato canónico debe conservar la semántica histórica: nombre e identificación textuales, opcionales e independientes del usuario creador.
