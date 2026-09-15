# Exploración arquitectónica — Autocompletado de campos en Consulta Previa de Radicados

**Estado:** Exploración técnica  
**Fecha:** 2026-09-15  
**Ámbito:** DocuArchiCore — Radicación / Consulta Previa  
**Naturaleza del documento:** análisis previo; no autoriza ni representa una implementación

## 1. Objetivo

Determinar la brecha técnica y la arquitectura recomendada para ofrecer autocompletado en los campos configurados de la consulta previa de radicados, conservando la seguridad multiempresa, la semántica de cada campo y los contratos existentes.

La exploración responde específicamente a estas preguntas:

1. ¿La solución actual ya dispone de un repositorio que resuelva valores para autocompletar cada campo?
2. ¿Qué componentes existentes pueden reutilizarse?
3. ¿Es suficiente agregar un repositorio?
4. ¿Cuál sería el contrato y el flujo objetivo sin exponer detalles físicos de base de datos al frontend?
5. ¿Qué decisiones deben cerrarse antes de implementar?

## 2. Conclusión ejecutiva

La implementación actual de Consulta Previa **no tiene un flujo de autocompletado de extremo a extremo**. La carencia no se limita a un repositorio: también faltan el contrato de dominio, el servicio de resolución, el endpoint especializado, la publicación de metadata de control, el consumo frontend y las pruebas funcionales/E2E.

Existe una API genérica de autocompletado asociada a `PlantillaRadicado`, pero no debe consumirse directamente desde Consulta Previa porque permite que el cliente remita nombres físicos como `tbl_control` y `name_campo`. Ese esquema acopla el frontend al almacenamiento y amplía innecesariamente la superficie de consulta.

La recomendación es crear un flujo específico de Consulta Previa basado en **proveedores de autocompletado resueltos en servidor**. El cliente solo debe identificar la plantilla, el campo canónico, el tipo de radicado y el texto buscado. El backend debe determinar la fuente física, validar que el campo esté habilitado y aplicar aislamiento por empresa, autorización, límites y reglas de cada proveedor.

Adicionalmente, el nuevo flujo debe ser compatible con el modelo de controles ya implementado en `DocuArchiCore.react`. La compatibilidad no consiste en reutilizar el request legado: consiste en preservar el estado controlado `value[field.id]`, el callback `onFieldChange(field.id, value)`, la aplicación explícita mediante **Consultar**, el borrado mediante **Limpiar** y el mapeo final hacia `Filtros[].Valor`.

## 3. Alcance y fuera de alcance

### Incluye

- Inventario del flujo actual de Consulta Previa.
- Identificación de la brecha por capa.
- Evaluación de componentes reutilizables.
- Arquitectura objetivo propuesta.
- Borrador de contratos HTTP y de dominio.
- Reglas de seguridad, rendimiento y observabilidad.
- Estrategia mínima de pruebas, incluidas pruebas E2E reales.
- Decisiones pendientes antes de convertir la exploración en tareas de implementación.

### No incluye

- Creación del endpoint o de clases productivas.
- Cambios de base de datos.
- Modificación del frontend.
- Definición definitiva del catálogo de campos/proveedores.
- Migración de consumidores del endpoint legado.

## 4. Estado actual verificado

### 4.1 Flujo de Consulta Previa

El controlador `ConsultaPreviaRadicadoController` expone actualmente operaciones para:

- obtener la estructura de una plantilla;
- consultar radicados;
- obtener el detalle de un radicado;
- copiar datos;
- anexar a expediente;
- relacionar radicados.

No se identificó un endpoint de autocompletado bajo `/api/radicacion/consulta-previa`.

La estructura de campos se construye desde `detalle_plantilla_radicado`. El repositorio recupera metadata como `ComportamientoCampo`, pero el servicio normaliza el campo y entrega `Opciones` vacío. Por tanto, el contrato publicado no informa de forma suficiente si un campo debe representarse como texto libre, selección o autocompletado, ni cuál es su estrategia de consulta.

El frontend de Consulta Previa reconoce controles `text`, `date`, `number` y `select`. Aunque existen propiedades opcionales heredadas como `autocompleteName`, `name_campo`, `tbl_control` e `idScript`, el renderizador activo no contiene un control de autocompletado de Consulta Previa.

La implementación concreta usa controles HTML controlados para texto, número, fecha y selección. El componente `ConsultaPreviaRadicadoFilters` no utiliza `Form` de Ant Design ni mantiene un formulario paralelo: recibe el valor desde el contenedor y notifica cada cambio con `onFieldChange`. Tampoco ejecuta la consulta principal en cada pulsación; el usuario debe presionar **Consultar**.

En el mismo módulo funcional de Radicación ya existe `CamposPlantillaAutoCompleteRenderer`, construido con `AutoComplete` de Ant Design, `useDebouncedValue(..., 300)` y `useAutocompleteCamposPlantilla`. Esta implementación es una referencia válida para interacción, accesibilidad, debounce y normalización, pero su hook y su request están acoplados a endpoints y metadata de radicación de plantilla y no deben conectarse directamente a Consulta Previa.

### 4.2 Evidencia por componente

| Capa | Componente | Hallazgo |
|---|---|---|
| API | `ConsultaPreviaRadicadoController` | No expone operación de autocompletado. |
| DTO | `ConsultaPreviaRadicadoCampoDto` | No tiene un contrato explícito de control/proveedor de autocompletado. |
| Modelo | `ConsultaPreviaRadicadoCampoMetadata` | Recupera `ComportamientoCampo`, pero esta señal no llega completa al contrato normalizado. |
| Repositorio | `ConsultaPreviaRadicadoEstructuraRepository` | Lee configuración de campos; no consulta sugerencias. |
| Servicio | `ConsultaPreviaRadicadoEstructuraService` | Normaliza tipos y retorna `Opciones = []`; no resuelve estrategia de autocomplete. |
| Frontend | `ConsultaPreviaRadicadoFilters` | Renderiza select/fecha/número/texto; no ejecuta búsquedas de sugerencias. |
| Frontend | `ConsultaPreviaCampoTipo` | Unión cerrada: `text | date | number | select`; requiere incorporar `autocomplete`. |
| Frontend | `ConsultaPreviaFiltros` | Almacena escalares `string | number | null | undefined`; el autocomplete debe conservar este contrato. |
| Frontend | `mapConsultaPreviaQueryRequest` | Convierte cada valor a `Filtros[].Valor` con operador `contains`; el valor seleccionado debe ser directamente consultable. |
| Frontend | `CamposPlantillaAutoCompleteRenderer` | Patrón reusable de Ant Design `AutoComplete`, debounce de 300 ms y opciones normalizadas. |
| Pruebas | Suite de Consulta Previa | No se identificó un escenario E2E real de escritura, búsqueda y selección de una sugerencia. |

### 4.3 Flujo actual simplificado

```text
Frontend Consulta Previa
        |
        +--> GET estructura de plantilla
        |        |
        |        +--> metadata normalizada (sin estrategia autocomplete)
        |
        +--> POST query de radicados
                 |
                 +--> filtros escritos/seleccionados por el usuario

No existe hoy:
campo configurable --> buscar sugerencias --> seleccionar valor --> aplicar filtro
```

## 5. API similar existente y reutilización posible

Se encontró el endpoint legado:

```http
POST /api/PlantillaRadicado/solicitaAutoCompleteCampos
```

Su solicitud utiliza `ParameterAutoComplete`, que contiene, entre otros:

- `TextoBuscado`;
- `defaultDbAlias`;
- `tbl_control`;
- `name_campo`.

El repositorio `CamposDinamicosPlantillaRepository` arma la consulta a partir de la tabla y la columna suministradas, limita resultados y elimina duplicados. También existen flujos especializados para terceros y destinatarios, consumidos por `useAutocompleteCamposPlantilla` en el frontend.

### 5.1 Elementos reutilizables

| Elemento | Reutilización recomendada |
|---|---|
| `DapperCrudEngine` y `QueryOptions` | Sí, detrás de una resolución de fuente controlada por servidor. |
| Metadata y mapeo canónico de estructura | Sí, como lista permitida de campos consultables. |
| Resolución de tablas de entrante/saliente del query de Consulta Previa | Sí, evitando duplicar reglas de origen. |
| Servicios especializados de tercero/destinatario | Potencialmente, mediante adaptadores y solo si conservan la misma semántica y autorización. |
| Patrón frontend de debounce, caché y cancelación | Sí, adaptado al nuevo contrato de Consulta Previa. |
| `AutoComplete` de Ant Design | Sí, como control visual ya utilizado en Radicación y compatible con valores escalares. |
| Convención de opciones `{ value, label }` | Sí; coincide con los controles de selección y evita introducir otra forma de datos en Consulta Previa. |
| Límite de resultados | Sí como concepto; el valor definitivo debe ser configurable y acotado en servidor. |

### 5.2 Elementos que no deben reutilizarse como contrato público

| Elemento | Razón |
|---|---|
| `ParameterAutoComplete` | Expone alias, tabla y columna al consumidor. |
| Selección directa de `tbl_control`/`name_campo` | Genera acoplamiento físico y eleva el riesgo de acceso a fuentes no autorizadas. |
| Respuesta genérica sin contexto de campo | Dificulta evolución, trazabilidad y validación tipada. |
| Propagación de `ex.Message` | Puede revelar información interna. Debe sustituirse por errores estables y trazables. |

La existencia de la API similar permite reutilizar infraestructura y patrones, pero **no elimina la necesidad de un contrato de dominio propio**.

## 6. Brecha por capa

```text
Metadata de plantilla
        |
        | falta: control + proveedor + restricciones
        v
Contrato de estructura
        |
        | falta: DTO de solicitud/respuesta autocomplete
        v
Endpoint de Consulta Previa
        |
        | falta: servicio resolver/orquestador
        v
Proveedor según semántica del campo
        |
        | falta: repositorio seguro y/o adaptadores especializados
        v
Frontend
        |
        | falta: control, debounce, selección y mapeo al filtro
        v
Pruebas unitarias, integración y E2E
```

Agregar únicamente una clase repository dejaría sin resolver quién autoriza el campo, cómo se publica su comportamiento, cómo se selecciona el proveedor, cuál es el contrato HTTP y cómo lo consume el frontend.

## 7. Arquitectura objetivo propuesta

### 7.1 Endpoint de dominio

```http
POST /api/radicacion/consulta-previa/plantillas/{idPlantilla}/campos/{nombreCanonico}/autocomplete
Authorization: Bearer {token}
Content-Type: application/json
```

El identificador de empresa/tenant y el usuario deben obtenerse de claims validados. No deben aceptarse en el body nombres de conexión, tablas, columnas ni alias de base de datos.

### 7.2 Solicitud propuesta

```json
{
  "tipo": "entrante",
  "texto": "car",
  "limite": 20,
  "contexto": {}
}
```

Reglas iniciales:

- `tipo`: catálogo cerrado, inicialmente `entrante` o `saliente`.
- `texto`: normalizado y con longitud mínima definida por proveedor.
- `limite`: opcional, con máximo impuesto por servidor.
- `contexto`: reservado para filtros dependientes explícitamente permitidos; no admite SQL ni nombres físicos.

### 7.3 Respuesta propuesta

```json
{
  "success": true,
  "message": "Sugerencias obtenidas correctamente.",
  "data": {
    "nombreCanonico": "remitente",
    "items": [
      {
        "value": "900123456",
        "label": "Cámara de Comercio de Ejemplo"
      }
    ],
    "hasMore": false
  },
  "errors": []
}
```

El valor enviado después al query debe ser el `value`; `label` es exclusivamente la representación visible. Cuando el valor y la etiqueta sean iguales, ambos pueden contener el mismo texto.

Para garantizar compatibilidad con `mapConsultaPreviaQueryRequest`, `value` debe contener el valor realmente almacenado y filtrable en la columna del radicado. Un proveedor especializado no debe retornar automáticamente un identificador técnico como valor si el campo consultado guarda el nombre o descripción. Si se necesita conservar identidad técnica para React o trazabilidad, puede agregarse una propiedad opcional `key`, sin utilizarla como `Filtros[].Valor`.

### 7.4 Extensión propuesta al contrato de estructura

```json
{
  "nombreCanonico": "remitente",
  "etiqueta": "Remitente",
  "tipoDato": "text",
  "control": "autocomplete",
  "autocomplete": {
    "enabled": true,
    "minSearchLength": 2,
    "maxResults": 20
  }
}
```

La estructura no debe publicar el nombre de la tabla, la columna ni el identificador interno del proveedor. Si el frontend requiere capacidades adicionales, deben expresarse como comportamiento (`minSearchLength`, selección única, etc.), no como detalles de persistencia.

## 7.5 Compatibilidad obligatoria con los controles de Consulta Previa en React

La evolución frontend debe ser aditiva y respetar el contrato de los controles existentes:

```text
ConsultaPreviaRadicadoFilters
        |
        +--> date         -> dos <input type="date"> -> fieldDesde / fieldHasta
        +--> select       -> <select>                 -> string
        +--> number       -> <input type="number">   -> string normalizado
        +--> text         -> <input type="text">     -> string
        +--> autocomplete -> Antd AutoComplete        -> string
                                                       |
                                                       +--> onFieldChange(field.id, value)
```

### Reglas de integración

1. Ampliar `ConsultaPreviaCampoTipo` de forma aditiva con `"autocomplete"`.
2. Mantener `ConsultaPreviaFilterValue` como valor escalar; no almacenar el objeto completo de la opción.
3. Mantener como llave de estado el `field.id` canónico resuelto por `resolveConsultaPreviaFields`.
4. El nuevo control debe ser controlado mediante `value={getValue(value, field.id)}`.
5. Tanto escritura libre como selección deben notificar `onFieldChange(field.id, nextValue)`.
6. La búsqueda de sugerencias no debe invocar `onApply`; la consulta principal continúa siendo explícita mediante el botón **Consultar**.
7. **Limpiar** debe seguir vaciando el mismo mapa de filtros; el control no debe conservar una selección interna obsoleta.
8. Debe funcionar en las presentaciones `popup` y `embedded` sin crear un estado de formulario alterno.
9. Debe conservar `aria-label={field.etiqueta}`, navegación por teclado, foco inicial y cierre por `Escape` del panel.
10. Debe usar la misma convención visual del módulo; si se reutiliza Ant Design `AutoComplete`, se adaptará a las clases de `ConsultaPreviaRadicadoFilters.module.css`.
11. No se reutilizarán en el nuevo request `defaultDbAlias`, `tbl_control`, `name_campo` ni `idScript` como selectores físicos enviados por el navegador.
12. Los campos provenientes del fallback permanecen con su tipo actual salvo que exista una regla segura y explícita para habilitar autocomplete; no se inferirá autocomplete por el nombre del campo.

### Componente y hook sugeridos

Para evitar cargar lógica asíncrona dentro del renderizador general:

```text
consulta/components/ConsultaPreviaRadicadoAutocompleteField.tsx
consulta/hooks/useConsultaPreviaRadicadoAutocomplete.ts
consulta/services/consultaPreviaRadicado.service.ts
```

El componente recibe `field`, `idPlantilla`, `tipo`, `value` y `onChange`. El hook encapsula React Query, debounce, habilitación por longitud mínima, caché y cancelación. El servicio conoce únicamente la ruta de dominio propuesta.

No se recomienda reutilizar directamente `useAutocompleteCamposPlantilla`, porque selecciona endpoints mediante nombres físicos/especiales (`REMITENTE_COR`, `DESTINATARIO_COR`) y construye cargas incompatibles con el aislamiento buscado. Sí pueden extraerse o replicarse sus patrones ya probados:

- React Query con llave determinística;
- debounce de 300 ms;
- `retry: false` para no multiplicar pulsaciones fallidas;
- normalización de respuestas a opciones;
- exposición de `isLoading`, `isFetching` y `error`.

### Tabla de compatibilidad contractual

| Aspecto actual | Decisión para autocomplete | Compatibilidad |
|---|---|---|
| Estado `Record<string, scalar>` | Guardar solo `option.value` | Conservada |
| `onFieldChange(field.id, value)` | Misma firma | Conservada |
| Query con `NombreCanonico` | Usar el mismo `field.id` | Conservada |
| Operador por defecto `contains` | Se mantiene inicialmente | Conservada; revisar por proveedor |
| Aplicación por botón | Buscar sugerencias sin ejecutar query principal | Conservada |
| Fallback de campos | No habilitar autocomplete implícito | Conservada |
| Opciones `{label, value}` | Mismo shape en respuesta normalizada | Conservada |
| `text/date/number/select` | Agregar un quinto tipo | Cambio aditivo |
| Endpoint autocomplete legado | Sustituir por endpoint de Consulta Previa | Cambio interno, sin afectar filtros actuales |

### 7.6 Componentes backend sugeridos

```text
ConsultaPreviaRadicadoController
        |
IConsultaPreviaRadicadoAutocompleteService
        |
ConsultaPreviaAutocompleteProviderResolver
        |
        +--> DistinctValuesProvider
        +--> StaticCatalogProvider
        +--> TerceroProviderAdapter
        +--> DestinatarioRestriccionProviderAdapter
        +--> RadicadoProvider
        |
IConsultaPreviaRadicadoAutocompleteRepository
```

Ubicación sugerida del repositorio:

```text
MiApp.Repository/
  Repositorio/Radicador/ConsultaPrevia/Autocomplete/
    IConsultaPreviaRadicadoAutocompleteRepository.cs
    ConsultaPreviaRadicadoAutocompleteRepository.cs
```

El resolver debe recibir una definición lógica previamente validada. El repositorio nunca debe recibir nombres arbitrarios procedentes del request.

## 8. Estrategias por tipo de campo

No todos los campos deben resolverse con `SELECT DISTINCT`. La estrategia debe depender de la semántica:

| Estrategia | Uso previsto | Fuente |
|---|---|---|
| `none` | Fecha, rango o campo no autorizado para sugerencias | Sin consulta autocomplete |
| `static_catalog` | Estados u opciones cerradas | Configuración/catálogo controlado |
| `distinct_values` | Texto histórico no sensible y expresamente habilitado | Tabla de radicados resuelta por servidor |
| `tercero` | Remitente u otros campos de tercero | Servicio especializado/adaptador |
| `destinatario_restriccion` | Destinatario sujeto a reglas | Servicio especializado/adaptador |
| `radicado` | Número/token de radicado | Proveedor específico con reglas de acceso |

La asignación `campo canónico -> estrategia` debe residir en configuración confiable o código de dominio controlado. No debe inferirse exclusivamente del texto enviado por el cliente.

Para `tercero`, `destinatario_restriccion` y `radicado`, el adaptador deberá traducir el resultado especializado al valor que la consulta de radicados espera. El contrato de Consulta Previa no debe heredar `idValue/texValue` sin comprobar cuál de ambos corresponde a la columna filtrada.

## 9. Reglas de seguridad obligatorias

1. Mantener `[Authorize]` y las políticas/scopes aplicables a Consulta Previa.
2. Resolver empresa y usuario desde claims; nunca confiar en un alias recibido del frontend.
3. Validar que `idPlantilla` sea accesible para la empresa y el usuario.
4. Validar que `nombreCanonico` exista en la plantilla y tenga autocomplete habilitado.
5. Aplicar una lista permitida servidor-campo-fuente antes de construir `QueryOptions`.
6. Parametrizar el texto de búsqueda; no concatenarlo en SQL.
7. Imponer longitud mínima, límite máximo y timeout en servidor.
8. Excluir o enmascarar datos sensibles que no sean necesarios para seleccionar el filtro.
9. No registrar tokens, cadenas de conexión ni datos completos de carácter sensible.
10. No retornar excepciones internas; responder códigos estables y un identificador de correlación.
11. Aplicar rate limiting por usuario/cliente/tenant según la infraestructura disponible.
12. Conservar aislamiento multiempresa en todas las rutas de proveedores y adaptadores.

## 10. Rendimiento y experiencia de usuario

- Debounce recomendado en frontend: 250–400 ms.
- Longitud mínima inicial recomendada: 2 caracteres; configurable por proveedor.
- Máximo inicial recomendado: 20 elementos; máximo absoluto definido por servidor.
- Cancelar la solicitud anterior cuando cambie el texto.
- Mantener la consulta principal desacoplada: cargar sugerencias no modifica la grilla hasta presionar **Consultar**.
- Cachear por `idPlantilla + tipo + nombreCanonico + texto + contexto`, con vigencia corta.
- Evitar consultas de catálogo histórico para texto vacío, salvo proveedores estáticos expresamente habilitados.
- Ordenar de forma determinística y eliminar duplicados en la consulta o antes de responder.
- Revisar índices para los campos que se habiliten; no habilitar búsquedas costosas por defecto.
- Medir latencia, cantidad de resultados, timeouts y rechazos sin registrar el dato sensible completo.

## 11. Errores propuestos

| HTTP | Código | Caso |
|---:|---|---|
| 400 | `CONSULTA_PREVIA_AUTOCOMPLETE_REQUEST_INVALID` | Texto, tipo, límite o contexto inválido. |
| 401 | `UNAUTHENTICATED` | Token ausente o inválido. |
| 403 | `CONSULTA_PREVIA_AUTOCOMPLETE_FORBIDDEN` | Plantilla/campo no accesible o no habilitado. |
| 404 | `CONSULTA_PREVIA_FIELD_NOT_FOUND` | Campo canónico inexistente en la plantilla. |
| 422 | `CONSULTA_PREVIA_AUTOCOMPLETE_UNSUPPORTED` | Campo válido, pero sin proveedor compatible. |
| 429 | `RATE_LIMITED` | Frecuencia de búsqueda excedida. |
| 500 | `INTERNAL_ERROR` | Error no controlado, sin detalle técnico en la respuesta. |

## 12. Estrategia de pruebas

### 12.1 Unitarias

- Resolución de proveedor por campo canónico.
- Rechazo de campos inexistentes o no habilitados.
- Normalización de texto, límites y tipo de radicado.
- Mapeo estable `value`/`label`.
- Selección y escritura libre conservan un valor escalar y llaman la misma firma `onFieldChange`.
- El control autocomplete no ejecuta `onApply` durante `onSearch` ni `onChange`.
- La limpieza externa del mapa elimina el texto visible y la selección interna.
- No exposición de fuente física en DTOs.
- Tratamiento de excepciones sin filtrar detalles internos.

### 12.2 Integración de repositorio/API

- La empresa se toma del claim y determina la fuente correcta.
- Entrante y saliente consultan únicamente su tabla permitida.
- La búsqueda es parametrizada y respeta límite y orden.
- Los duplicados se eliminan de forma determinística.
- Un campo deshabilitado no ejecuta consulta de datos.
- Adaptadores de terceros conservan sus restricciones funcionales.

### 12.3 E2E reales obligatorias

Las pruebas E2E no deben limitarse a mocks del hook o del controlador. Deben ejecutarse contra una API desplegada y una base de certificación con datos semilla controlados.

Escenarios mínimos:

1. Autenticarse con un usuario autorizado de empresa A.
2. Obtener la estructura de una plantilla real y comprobar que un campo habilitado llega como `control = autocomplete`.
3. Escribir al menos la longitud mínima y verificar que la UI ejecuta el nuevo endpoint.
4. Confirmar que las sugerencias corresponden a datos reales accesibles de empresa A.
5. Seleccionar una sugerencia y ejecutar la consulta previa; comprobar que el filtro enviado usa `value` y retorna el radicado esperado.
6. Comprobar en red que escribir o seleccionar una sugerencia no dispara `POST /consulta-previa/query` antes de presionar **Consultar**.
7. Cambiar rápidamente el texto y comprobar cancelación/debounce, sin respuestas obsoletas visibles.
8. Pulsar **Limpiar** después de seleccionar y comprobar que se borran el estado y el texto visible.
9. Ejecutar el mismo campo en presentación `popup` y `embedded`.
10. Consultar un texto sin coincidencias y validar estado vacío sin error.
11. Intentar usar un campo no habilitado y esperar `403` o `422` conforme al contrato definitivo.
12. Intentar acceder a una plantilla o dato exclusivo de empresa B y comprobar que no se filtra información.
13. Validar entrante y saliente con fuentes físicas distintas.
14. Validar un proveedor especializado, por ejemplo remitente/destinatario, incluyendo su restricción funcional.
15. Forzar límite y rate limit, comprobando respuesta controlada y recuperación de la UI.

Evidencia mínima a conservar por ejecución:

- versión/commit de backend y frontend;
- ambiente y plantilla utilizada;
- identificador de usuario de prueba no sensible;
- request/response sanitizados;
- captura o traza de selección y aplicación del filtro;
- resultado de aislamiento entre tenants;
- tiempos observados y resultado final.

## 13. Compatibilidad y evolución

La propuesta es aditiva:

- no modifica las rutas existentes de estructura, query o detalle;
- agrega propiedades opcionales al DTO de estructura;
- los campos sin configuración de autocomplete conservan su control actual;
- el endpoint legado de `PlantillaRadicado` permanece disponible para sus consumidores actuales;
- el frontend puede habilitar el nuevo control gradualmente por campo/plantilla.

Para evitar una regresión, la ausencia de `control` o `autocomplete.enabled` debe interpretarse como el comportamiento actual. No se recomienda cambiar masivamente todos los campos de texto a autocomplete.

## 14. Alternativas evaluadas

### A. Consumir directamente `solicitaAutoCompleteCampos`

**Descartada como solución objetivo.** Reduce trabajo inicial, pero mantiene exposición de tabla/columna, acoplamiento físico y un contrato ajeno al dominio de Consulta Previa.

### B. Crear únicamente un repositorio nuevo

**Insuficiente.** No resuelve metadata, contrato HTTP, proveedor, seguridad, frontend ni pruebas E2E.

### C. Endpoint específico con proveedor único `DISTINCT`

**Viable solo para un subconjunto.** No cubre catálogos ni campos con reglas especializadas o datos sensibles.

### D. Endpoint específico con resolución de proveedores

**Recomendada.** Encapsula las fuentes, permite reutilización segura y evoluciona por campo sin cambiar el contrato público.

## 15. Decisiones pendientes antes de implementar

1. Definir el significado y catálogo real de `Comportamiento_Campo`.
2. Confirmar si la configuración existente identifica hoy una fuente/control de autocomplete en otra tabla o columna.
3. Aprobar el catálogo inicial de campos habilitados y su proveedor.
4. Definir cuáles campos contienen información sensible y sus reglas de visualización.
5. Acordar longitud mínima, límite, ordenamiento y política de caché por proveedor.
6. Determinar si se requieren autocompletados dependientes/cascada mediante `contexto`.
7. Confirmar el comportamiento esperado para campos numéricos y número de radicado.
8. Validar que los servicios legados de tercero/destinatario soporten el mismo aislamiento y contrato; si no, implementar proveedores propios.
9. Definir datos semilla, usuarios y ambiente para las pruebas E2E reales.
10. Decidir si la configuración campo-proveedor residirá en base de datos, en código o en un esquema híbrido versionado.

## 16. Próximo paso recomendado

Convertir esta exploración en una propuesta formal de cambio separada, con diseño, especificación y tareas atómicas. La primera tarea debe ser una prueba de caracterización de la metadata actual (`Comportamiento_Campo` y configuración relacionada); solo después debe cerrarse el catálogo de proveedores y el contrato definitivo.

La implementación debe tratarse como una capacidad vertical completa:

```text
metadata -> contrato -> endpoint -> servicio/resolver -> proveedor/repositorio
         -> frontend -> pruebas de integración -> E2E real
```

Como entregable obligatorio del mismo cambio se deberá actualizar `FLUJO-TECNICO-AS-BUILT-AUTOCOMPLETE.md`. El documento contiene el flujo vigente verificado y una plantilla con marcadores `[POR IMPLEMENTAR]`; la implementación no se considerará terminada hasta sustituirlos por clases, métodos, parámetros, decisiones, filtros, respuestas, códigos HTTP y pruebas que existan realmente en el commit final.

La ejecución coordinada se encuentra definida en:

- `PROMPT-BE-AUTOCOMPLETE-CONSULTA-PREVIA.md` para backend, contrato, seguridad, acceso a datos y pruebas API.
- `PROMPT-FE-AUTOCOMPLETE-CONSULTA-PREVIA.md` para controles React, estado, consumo, accesibilidad y pruebas de interfaz.

El backend debe estabilizar primero el contrato/OpenAPI. El frontend puede avanzar con tipos y componentes, pero no debe cerrar integración ni crear adaptadores permisivos hasta validar el contrato realmente publicado.

## 17. Referencias inspeccionadas

Backend y contratos relacionados:

- `DocuArchi.Api/Controllers/Radicacion/ConsultaPrevia/ConsultaPreviaRadicadoController.cs`
- `MiApp.DTOs/DTOs/Radicacion/ConsultaPrevia/ConsultaPreviaRadicadoDtos.cs`
- `MiApp.Models/Models/Radicacion/ConsultaPrevia/ConsultaPreviaRadicadoModels.cs`
- `MiApp.Repository/Repositorio/Radicador/ConsultaPrevia/Estructura/ConsultaPreviaRadicadoEstructuraRepository.cs`
- `MiApp.Services/Servicios/Radicacion/ConsultaPrevia/Estructura/ConsultaPreviaRadicadoEstructuraService.cs`
- `DocuArchi.Api/Controllers/PlantillaRadicacionController.cs`
- `MiApp.DTOs/DTOs/General/GeneralDtos.cs`
- `MiApp.Repository/Repositorio/Radicador/CamposDinamicosPlantillaRepository.cs`

Frontend relacionado:

- `src/modules/radicacion/consulta/types/consultaPreviaRadicado.types.ts`
- `src/modules/radicacion/consulta/components/ConsultaPreviaRadicadoFilters.tsx`
- `src/modules/radicacion/consulta/components/ConsultaPreviaRadicadoFilters.test.tsx`
- `src/modules/radicacion/consulta/adapters/consultaPreviaRadicado.filters.ts`
- `src/modules/radicacion/consulta/adapters/consultaPreviaRadicado.mapper.ts`
- `src/modules/radicacion/consulta/services/consultaPreviaRadicado.service.ts`
- `src/modules/radicacion/components/CamposPlantillaAutoCompleteRenderer.tsx`
- `src/modules/radicacion/hooks/useAutocompleteCamposPlantilla.ts`

Documentación base:

- `Docs/Architecture/Radicacion/ConsultaPrevia/PROMPT-BE-00-GUIA-IMPLEMENTACION-CONSULTA-PREVIA-RADICADO.md`
- `Docs/Architecture/Radicacion/ConsultaPrevia/PROMPT-BE-01-ESTRUCTURA-CAMPOS-CONSULTA-PREVIA.md`
- `Docs/Architecture/Radicacion/ConsultaPrevia/PROMPT-BE-02-QUERY-RADICADOS-CONSULTA-PREVIA-APPTABLE.md`
