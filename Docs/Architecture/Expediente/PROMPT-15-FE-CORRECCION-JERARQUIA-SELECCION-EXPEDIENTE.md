# PROMPT-15-FE-CORRECCION-JERARQUIA-SELECCION-EXPEDIENTE

## Objetivo

Corregir el formulario frontend existente para respetar la jerarquía de selección del expediente, separar la hidratación inicial de los eventos del usuario y evitar estados o respuestas obsoletas.

Este prompt se ejecuta solamente después de integrar y estabilizar `PROMPT-14-BE-CORRECCION-DEFAULTS-DEPENDENCIAS-CREACION`.

No iniciar la implementación frontend mientras el contrato final de las ocho APIs, su OpenAPI y sus pruebas E2E no estén publicados y aprobados por `PROMPT-14`.

## Contexto obligatorio

Leer completamente:

```text
Docs/Architecture/Expediente/Exploracion/DEFAULTS-CREATE-MODEL-RESPONSABLE.md
Docs/Architecture/Expediente/Exploracion/FLUJO-TECNICO-CREACION-EXPEDIENTE.md
Docs/Architecture/Expediente/PROMPT-14-BE-CORRECCION-DEFAULTS-DEPENDENCIAS-CREACION.md
Docs/GestorDocumental/Expedientes/Core/SCRUM-420-correccion-defaults-dependencias-creacion/05-Contratos-Api.md
Docs/GestorDocumental/Expedientes/Core/SCRUM-420-correccion-defaults-dependencias-creacion/06-Documento-Tecnico-Frontend.md
Docs/GestorDocumental/Expedientes/Core/SCRUM-420-correccion-defaults-dependencias-creacion/10-Matriz-Trazabilidad-Apis.md
Docs/GestorDocumental/Expedientes/Core/SCRUM-420-correccion-defaults-dependencias-creacion/Referencias-Frontend/
```

El formulario, clientes HTTP, componentes, hooks y APIs ya existen. No reconstruir el módulo ni crear nuevas rutas.

Los documentos consolidados de SCRUM-420 y el OpenAPI implementado son la fuente contractual. Si existe una diferencia entre este prompt y la firma finalmente publicada por backend, detener la implementación, registrar la diferencia y corregir este prompt; no inferir parámetros ni compensar el contrato en el frontend.

## Jerarquía que debe respetarse

```text
Organigrama ─► Área ───────────────┐
       │                           ├─► Serie ─► Subserie
       └────────► Instrumento ◄────┘
                       │
                       └─► Tipo de instrumento ─► Ciclo
```

Reglas:

```text
Serie = Área + Instrumento
Subserie = Instrumento + Serie
Ciclo = Tipo del instrumento
Instrumento seleccionable = Organigrama + Área + alcance efectivo + series disponibles
```

El organigrama abre dos ramas conceptuales, pero no dos flujos independientes: el área debe resolverse antes de determinar cuáles instrumentos son seleccionables para crear el expediente.

## APIs existentes que debe consumir

```text
GET  /api/gestion-expedientes/create-model
GET  /api/estructura-organica/areas?organigramaId={id}
GET  /api/instrumentos-archivisticos?soloActivos=true&organigramaId={idOrganigrama}&areaId={idArea}
GET  /api/instrumentos-archivisticos/{idInstrumento}/ciclos
GET  /api/instrumentos-archivisticos/{idInstrumento}/series?areaId={idArea}
GET  /api/instrumentos-archivisticos/{idInstrumento}/series/{idSerie}/subseries
POST /api/gestion-expedientes/campos/autocomplete
POST /api/gestion-expedientes
```

Usar exactamente las firmas, parámetros, códigos funcionales y DTO publicados en `05-Contratos-Api.md`, el OpenAPI y las referencias frontend consolidadas por `PROMPT-14`. La consulta contextual de instrumentos debe enviar juntos `organigramaId` y `areaId`; omitir ambos conserva el modo global para otros consumidores, pero no es válido para resolver opciones del formulario. No enviar solo uno de los dos parámetros ni inventar rutas alternativas.

El frontend debe consumir el alcance calculado por backend sin ampliarlo ni reconstruirlo:

```text
Usuario restringido → área principal válida + áreas explícitamente permitidas del organigrama
Manager global       → áreas activas del organigrama seleccionado
```

## Correcciones obligatorias

### 1. Hidratación inicial

Separar explícitamente:

```text
hydrateInitialModel
userChangedField
```

Aplicar defaults en este orden:

```text
organigrama
→ área
→ instrumento
→ ciclo
→ catálogos independientes
```

El contrato esperado de `create-model` puede entregar exclusivamente estos defaults:

```text
idOrganigrama
idArea
idInstrumento
idCiclo
idTipoExpediente
idTipoUnidadDocumental
idFondo
idUnidadConservacion
fechaExtremaInicial
```

No esperar ni fabricar `idSerie` o `idSubSerie`. Después de hidratar área e instrumento, cargar las series compatibles y dejar serie/subserie sin selección, salvo que el contrato backend aprobado sea ampliado explícitamente en el futuro.

Aplicar automáticamente todos los defaults no nulos y válidos para que el usuario tenga que seleccionar la menor cantidad posible. La hidratación no debe disparar los manejadores de limpieza. Antes de aplicar un default, verificar que exista en la colección correspondiente y que sus padres continúen vigentes. Un default `null` o ausente del catálogo debe dejar el campo sin selección; nunca seleccionar automáticamente el primer elemento ni usar ID, nombre o posición como fallback.

Si `defaults.idArea` viene informado, debe coincidir con el área de pertenencia válida retornada por backend. Si viene `null`, solicitar selección al usuario sin sustituirla por otra área permitida.

### 2. Cambio de organigrama

Limpiar:

```text
área
instrumento
ciclo
serie
subserie
```

Después:

```text
1. consultar las áreas visibles del nuevo organigrama;
2. dejar el área sin selección;
3. cuando exista un área seleccionada, consultar los instrumentos seleccionables para organigrama + área;
4. mantener ciclo, serie y subserie vacíos hasta que exista un instrumento válido.
```

No consultar instrumentos seleccionables sin el contexto de área requerido por el contrato final. No conservar un instrumento del organigrama anterior.

Los defaults recibidos desde `create-model` pertenecen exclusivamente a la hidratación inicial. `GET /api/estructura-organica/areas` no retorna un default contextual; por tanto, después de un cambio explícito de organigrama no se debe reutilizar `defaults.idArea`, aunque el usuario vuelva al organigrama inicial.

### 3. Cambio de área

Limpiar serie y subserie. Reconsultar instrumentos seleccionables usando el organigrama y la nueva área.

Conservar el instrumento solamente si aparece en la respuesta vigente para el nuevo contexto. Si deja de ser seleccionable, limpiar también instrumento y ciclo. Si continúa siendo válido, conservarlo junto con su ciclo vigente, recargar sus series mediante `idInstrumento + idArea` y mantener la serie sin selección. Esta regla específica prevalece sobre cualquier resumen anterior que ordene limpiar siempre instrumento y ciclo al cambiar el área.

Una lista anterior de instrumentos no constituye evidencia de compatibilidad para la nueva área.

### 4. Cambio de instrumento

Limpiar ciclo, serie y subserie. Consultar ciclos y series del nuevo instrumento; ambas consultas pueden ejecutarse en paralelo.

La consulta de series solo puede ejecutarse cuando exista un área vigente y autorizada. Si no existe, dejar instrumento, ciclo, serie y subserie sin selección según permita el componente y no enviar una consulta incompleta.

No seleccionar ciclos por ID, nombre o posición.

### 5. Cambio de serie

Limpiar subserie y consultar subseries mediante `idInstrumento + idSerie`. Si no hay serie, la subserie debe quedar vacía y deshabilitada.

Si backend responde que la serie no pertenece al instrumento o está fuera del alcance, limpiar serie y subserie, conservar el error funcional y no intentar recuperar datos mediante otro catálogo.

### 6. Tipo de expediente

Si `requiereUnidadConservacion` es verdadero, habilitar y exigir una unidad válida. Si es falso, limpiar, deshabilitar y enviar `null`.

No limpiar fondo ni tipo de unidad documental por cambios en la jerarquía archivística.

### 7. Responsable

Usar nombre e identificación opcionales. `idResponsable` fue eliminado completamente y no debe existir en tipos, estado, payloads, adaptadores ni compatibilidad frontend.

El usuario autenticado es el creador; no inferir que también es el responsable. Enviar solamente `nombreResponsable` e `identificacionResponsable` cuando el usuario los diligencie.

### 8. Autocomplete textual

Aplicar autocomplete a `nombreExpediente`, `aliasExpediente`, `nombreResponsable` e `identificacionResponsable` mediante la única ruta publicada por backend. Normalizar con `trim`, usar debounce y consultar solo cuando el texto normalizado tenga entre 2 y 120 caracteres. Enviar `limite` entre 1 y 20. No enviar tabla, columna, tenant, alias de BD ni alcance.

La sugerencia es ayuda opcional: permitir texto libre, borrar el valor y mantener `null`. Al seleccionar una sugerencia de responsable, completar nombre e identificación de la misma opción; no combinar resultados de consultas distintas. Si el usuario modifica posteriormente uno de los dos textos, conservar su edición y no tratar la sugerencia como identidad relacional.

Cancelar o ignorar respuestas de autocomplete cuya clave `campo + texto normalizado + limite` ya no coincida con el estado actual. No cachear PII en almacenamiento persistente ni incluir texto/nombre/identificación en telemetría frontend. Fechas, folios y selectores jerárquicos no usan esta API.

### 9. Concurrencia

Cancelar o ignorar solicitudes iniciadas para un organigrama, área, instrumento o serie anterior. Aplicar la respuesta solo si coincide con la clave completa que la originó:

```text
áreas         → organigrama
instrumentos  → organigrama + área
ciclos        → instrumento
series        → instrumento + área
subseries     → instrumento + serie
```

Una respuesta obsoleta nunca puede sobrescribir el estado actual.

### 10. Envío y errores

Antes del POST, validar los campos obligatorios, la unidad condicional y la coherencia del estado actual. El payload no debe incluir `idResponsable` ni valores descendientes eliminados por un cambio de selección.

Enviar `fechaExtremaInicial` y `fechaExtremaFinal` como fechas civiles `YYYY-MM-DD`, sin convertirlas a UTC ni aplicar desplazamientos de zona horaria.

Mostrar diferenciadamente `400`, `401`, `403`, `404`, `422` y `500`. Las respuestas de dominio usan `AppResponses<T>` y exponen `meta.requestId`; un `400` producido por model binding puede usar `ValidationProblemDetails` y exponer `traceId`. El adaptador frontend debe soportar ambas formas sin asumir que todo error contiene el mismo envelope. `401` se delega al flujo global de sesión; los demás errores conservan el identificador disponible para soporte.

No reintentar automáticamente `POST /api/gestion-expedientes` cuando la respuesta sea incierta por timeout, cancelación o pérdida de conexión: la operación puede haberse persistido y consumir consecutivo aunque el cliente no haya recibido el `201`.

La validación frontend mejora la experiencia, pero el `POST` sigue siendo la barrera final de integridad. No duplicar ni relajar las reglas de autorización del backend.

## Pruebas obligatorias

- Hidratación sin limpiezas.
- Aplicación automática de todos los defaults válidos y no nulos.
- Defaults nulos o ausentes del catálogo, sin selección del primer elemento.
- `defaults.idArea` válido selecciona exactamente el área de pertenencia; `null` exige selección explícita.
- Ausencia de defaults de serie y subserie no genera selección artificial.
- Cambio de organigrama, área, instrumento y serie.
- Cambio de organigrama consulta primero áreas y solo después instrumentos con área válida.
- Cambio de organigrama deja el área vacía y no reutiliza los defaults de la hidratación inicial.
- Cambio de área reconsulta instrumentos; conserva el actual si continúa disponible y lo limpia junto con el ciclo si deja de ser válido.
- Usuario restringido consume únicamente área principal + permitidas; manager global consume las áreas activas retornadas para el organigrama.
- Instrumento de otro organigrama, incompatible con el área o sin series no puede seleccionarse.
- Ciclos TRD/TVD.
- Series filtradas por área.
- Serie ajena al instrumento o al alcance limpia serie/subserie y conserva el error funcional.
- Subseries compatibles exclusivamente con instrumento + serie.
- Unidad requerida/no requerida.
- Responsable vacío y textual.
- Tipos, estado y payload nunca contienen `idResponsable`.
- Autocomplete de los cuatro campos permitidos con texto normalizado de 2..120 caracteres, límite 1..20, debounce y texto libre.
- Seleccionar responsable completa nombre e identificación de la misma sugerencia; editar después no crea relación ni restaura valores.
- Respuesta obsoleta de autocomplete por `campo + texto normalizado + limite` no sobrescribe el texto vigente.
- Fechas, folios y selectores no invocan autocomplete textual.
- PII no se guarda en storage ni telemetría frontend.
- Solicitudes fuera de orden.
- Respuestas obsoletas para áreas, instrumentos, ciclos, series y subseries.
- Errores `400`, `401`, `403`, `404`, `422` y `500`; cubrir `AppResponses<T>` y `ValidationProblemDetails`, conservando `RequestId` o `traceId` cuando exista.
- Fechas civiles `YYYY-MM-DD` sin desplazamiento por zona horaria.
- Timeout o pérdida de conexión del POST no genera reintento automático.
- Creación exitosa 201.
- E2E obligatorio del flujo completo contra el backend estabilizado por PROMPT-14, usando las ocho APIs y terminando en creación `201`.
- El E2E debe demostrar que los defaults aplicados y las selecciones producidas por el formulario son aceptados por el POST.

## Restricciones críticas

- No crear APIs.
- No duplicar reglas empresariales del backend.
- No reconstruir el formulario.
- No mezclar cambios backend en este prompt.
- No conservar hijos después de cambiar su padre.
- No aplicar respuestas correspondientes a selecciones anteriores.
- No ampliar en frontend las áreas ni los instrumentos retornados por backend.
- No asumir parámetros distintos de los publicados por PROMPT-14.
- No ejecutar contra documentación u OpenAPI desactualizados.

## Criterio de aceptación

El formulario hidrata automáticamente todos los defaults válidos sin borrarlos, reduce al mínimo las selecciones manuales y nunca conserva una selección descendiente incompatible después de cambiar organigrama, área, instrumento o serie.

Cada consulta utiliza la clave completa de dependencia publicada por backend; el payload final no contiene `idResponsable` ni valores obsoletos y es aceptado por `POST /api/gestion-expedientes`.

## Entregable final

Reportar:

- archivos modificados;
- transición corregida por archivo;
- firma contractual consumida por cada una de las ocho APIs;
- defaults aplicados y campos dejados para selección manual;
- pruebas ejecutadas y resultados;
- evidencia E2E completa con códigos funcionales y `RequestId`;
- evidencia de que el payload final fue aceptado por el POST;
- riesgos o diferencias pendientes respecto de PROMPT-14.
