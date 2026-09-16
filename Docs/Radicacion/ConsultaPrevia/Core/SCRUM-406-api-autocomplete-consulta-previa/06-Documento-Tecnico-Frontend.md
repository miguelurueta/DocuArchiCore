# Documento técnico para integración frontend

## Objetivo

Este documento define cómo un frontend debe consumir la implementación backend de SCRUM-406. Describe contratos HTTP, casing real, metadata, validaciones, estados y entrega del valor al endpoint Query.

No afirma que la integración React ya esté implementada. El backend y sus E2E están implementados; la integración futura corresponde a `DocuArchiCore.react/src/modules/radicacion/consulta`. No debe incorporarse en `documentalWorkbench` ni reutilizar el endpoint legacy de autocomplete.

Fuentes verificadas:

- `DocuArchi.Api/Controllers/Radicacion/ConsultaPrevia/ConsultaPreviaRadicadoController.cs`.
- `MiApp.DTOs/DTOs/Radicacion/ConsultaPrevia/ConsultaPreviaRadicadoDtos.cs`.
- `MiApp.DTOs/DTOs/Utilidades/AppResponses.cs`.
- `MiApp.Services/Service/Radicacion/ConsultaPrevia/Autocomplete/`.
- `MiApp.Services/Service/Radicacion/ConsultaPrevia/Estructura/ConsultaPreviaRadicadoEstructuraService.cs`.
- evidencia `Tools/e2e-agent/reports/scrum-406-remitente-ems/contract-output.json`.

## Tabla De Flujo Frontend

| Paso | Contrato | Decisión frontend | Salida |
|---|---|---|---|
| 1. Cargar estructura | GET plantilla/tipo | Adaptar `data.Campos`; respetar `Control` y `Autocomplete`. | Controles del formulario. |
| 2. Escribir | Estado local escalar | Si no alcanza `MinSearchLength`, no solicitar. | Texto controlado. |
| 3. Buscar | POST autocomplete | Debounce; cancelar/ignorar respuesta anterior. | `Items` o estado vacío/error. |
| 4. Seleccionar | `{ Value, Label }` | Mostrar `Label`, conservar `Value`. | Valor funcional del filtro. |
| 5. Consultar | POST query | Mapear `Value` a `Filtros[].Valor`. | Resultados de radicados. |

### Recorrido detallado

```text
Abrir Consulta Previa
  |
  +-> GET estructura de plantilla
  |     |
  |     +-> Control == "autocomplete" y Autocomplete.Enabled == true
  |     |      -> renderizar control autocomplete
  |     |
  |     +-> Control == "date"
  |     |      -> conservar control de fecha/rango
  |     |
  |     +-> otro control
  |            -> conservar comportamiento actual
  |
  +-> Usuario escribe
  |     |
  |     +-> longitud < MinSearchLength -> no llamar API
  |     +-> longitud suficiente -> POST autocomplete
  |
  +-> Usuario selecciona item
  |     -> mostrar Label
  |     -> guardar Value como valor funcional del filtro
  |     -> NO consultar la grilla todavía
  |
  +-> Usuario pulsa Consultar
        -> POST query con Filtros[].Valor = Value
```

## 3. Consideración crítica de serialización

La API configura `JsonSerializerOptions.PropertyNamingPolicy = null`. El contrato observado es mixto:

- `AppResponses<T>` declara en minúscula: `success`, `message`, `data`, `meta`, `errors`.
- Los DTOs de Consulta Previa declaran propiedades PascalCase y se serializan así: `NombreCanonico`, `Items`, `Value`, `Label`, `HasMore`, `Control`, `Autocomplete`.
- `AppMeta` también se serializa en PascalCase (`Status`, `RequestId`, `ResponseVersion`, `Metadata`) cuando se consume directamente desde la API. La evidencia E2E sanitizada normaliza algunos campos de meta a minúscula y no debe usarse para inferir el casing del DTO compilado.
- La solicitud E2E aceptó propiedades en camelCase (`tipo`, `texto`, `limite`, `contexto`). Para evitar depender de tolerancia implícita, el cliente debe centralizar el mapper HTTP y cubrir el casing real con una prueba de contrato.

No se debe implementar un normalizador recursivo que acepte múltiples shapes. El adaptador debe reconocer un único contrato backend y fallar de forma controlada si cambia.

## 4. Contrato de estructura

### 4.1 Endpoint relacionado

```http
GET /api/radicacion/consulta-previa/plantillas/{idPlantilla}/estructura?tipo={entrante|saliente}
Authorization: Bearer {token}
```

El frontend necesita este contrato antes de decidir qué control renderizar. La respuesta no es un arreglo directo: `data` contiene `ConsultaPreviaRadicadoEstructuraDto` y dentro se encuentra `Campos`.

### 4.2 Propiedades relevantes de estructura

| Propiedad HTTP | Tipo | Obligatoria en DTO | Uso frontend |
|---|---:|---:|---|
| `data.IdPlantilla` | `number`/entero de 64 bits | Sí | Identificador que se reutiliza en ruta de autocomplete y Query. |
| `data.NombrePlantilla` | `string` | Sí | Información de presentación. |
| `data.Tipo` | `string` | Sí | Tipo efectivo de estructura. |
| `data.Campos` | arreglo | Sí | Metadata de controles. Puede estar vacío. |
| `data.Limits.MaxCampos` | `number` | Sí | Límite aplicado por backend. |
| `data.Limits.Truncated` | `boolean` | Sí | Indica truncamiento de campos. |

### 4.3 Contrato de cada campo

| Propiedad HTTP | Tipo | Semántica |
|---|---:|---|
| `NombreCampo` | `string` | Nombre lógico/original. No debe usarse como columna SQL. |
| `NombreCanonico` | `string` | Identidad pública del campo; se envía en la ruta y en `Filtros[].NombreCanonico`. |
| `Etiqueta` | `string` | Texto visible y base para accesibilidad. |
| `TipoDato` | `string` | Tipo normalizado del valor. |
| `Control` | `string` | Control efectivo: por esta implementación puede ser `text`, `date` o `autocomplete`; otros valores preexistentes deben conservarse. |
| `Autocomplete` | objeto o ausente | Solo se serializa cuando no es `null` por `JsonIgnoreCondition.WhenWritingNull`. |
| `Operador` | `string` | Operador publicado para construir el filtro posterior. |
| `Orden` | `number` | Orden de presentación. |
| `Visible` | `boolean` | El frontend no debe presentar campos no visibles. |
| `Requerido` | `boolean` | Regla visual/funcional de obligatoriedad existente. |
| `PermiteRango` | `boolean` | Mantiene el flujo Desde/Hasta, particularmente fechas. |
| `EsFijo` | `boolean` | Metadata informativa; no autoriza autocomplete por sí sola. |
| `Origen` | `string` | Origen publicado, normalmente fijo o plantilla. |
| `LongitudMaxima` | `number \| null` | Restricción informativa del campo. |
| `Opciones` | arreglo `{ Value, Label }` | Opciones de controles select; no deben convertirse automáticamente en autocomplete. |

`CampoSistema` y `ComportamientoCampo` existen en el DTO interno, pero tienen `[JsonIgnore]`: el frontend no los recibe ni debe reconstruirlos.

### 4.4 Configuración autocomplete

| Propiedad | Tipo | Regla |
|---|---:|---|
| `Enabled` | `boolean` | Solo renderizar/buscar si es `true`. |
| `MinSearchLength` | `number` | Longitud mínima; actualmente la policy produce `2`. |
| `MaxResults` | `number` | Máximo que el campo permite; actualmente hasta `50`. |

Ejemplo parcial fiel al DTO:

```json
{
  "NombreCanonico": "remitente",
  "Etiqueta": "Remitente",
  "TipoDato": "text",
  "Control": "autocomplete",
  "Autocomplete": {
    "Enabled": true,
    "MinSearchLength": 2,
    "MaxResults": 50
  },
  "Operador": "contains",
  "Visible": true,
  "PermiteRango": false,
  "Opciones": []
}
```

Ausencia de `Autocomplete`, `Enabled == false` o `Control != "autocomplete"` significa que el frontend debe conservar el control declarado. No se debe inferir autocomplete por nombres como `remitente` o `destinatario`.

## 5. Contrato de solicitud autocomplete

### 5.1 Endpoint

```http
POST /api/radicacion/consulta-previa/plantillas/{idPlantilla}/campos/{nombreCanonico}/autocomplete
Authorization: Bearer {token}
Content-Type: application/json
```

Parámetros de ruta:

| Parámetro | Tipo backend | Regla |
|---|---:|---|
| `idPlantilla` | `long` | Mayor que cero; procede de estructura/estado funcional, no del DOM. |
| `nombreCanonico` | `string` | No vacío; usar exactamente el publicado en `Campos[].NombreCanonico`; codificar con `encodeURIComponent`. |

### 5.2 Body público

```json
{
  "tipo": "entrante",
  "texto": "EMS",
  "limite": 20,
  "contexto": {}
}
```

| Propiedad | Tipo C# | Obligatoriedad/regla implementada | Resultado inválido |
|---|---:|---|---|
| `tipo` | `string` | Obligatorio lógico; tras `Trim().ToLowerInvariant()` debe ser `entrante` o `saliente`. | HTTP 400, field `tipo`. |
| `texto` | `string` | Se acepta string, se aplica `Trim`; debe alcanzar `MinSearchLength` de la policy, actualmente 2. | HTTP 400, field `texto`. |
| `limite` | `int?` | Opcional; ausente usa 20. Si viene debe estar entre 1 y 50. El límite efectivo es `min(limite, policy.MaxResults)`. | HTTP 400, field `limite`. |
| `contexto` | `IReadOnlyDictionary<string, object?>` | Debe existir y estar vacío en v1. | HTTP 400, field `contexto`. |

El body nunca debe incluir `defaultDbAlias`, `usuarioid`, tabla, columna, provider, SQL, `tbl_control`, `name_campo` ni `idScript`. Tenant y usuario se obtienen exclusivamente de claims.

## 6. Contrato de respuesta autocomplete

### 6.1 Tipo completo

```text
AppResponses<ConsultaPreviaRadicadoAutocompleteResponseDto>
```

| Nivel | Propiedad | Tipo | Descripción |
|---|---|---:|---|
| Envelope | `success` | `boolean` | `true` únicamente para respuesta válida, incluso si está vacía. |
| Envelope | `message` | `string` | `OK` con coincidencias; `Sin resultados` cuando no hay items. No usar como lógica de negocio. |
| Envelope | `data` | objeto | Payload tipado. En errores puede ser nulo por construcción del factory. |
| Envelope | `errors` | arreglo o `null` | Errores tipados lógicamente como `AppError`, aunque la propiedad compilada es `Object[]?`. |
| Envelope | `meta` | objeto o `null` | Trazabilidad y versión. |
| Data | `NombreCanonico` | `string` | Campo efectivo resuelto por backend. |
| Data | `Items` | arreglo | Sugerencias ordenadas y sin duplicados. |
| Data | `HasMore` | `boolean` | Existen más resultados que el límite retornado. No representa paginación disponible. |
| Item | `Value` | `string` | Valor funcional que debe guardarse y enviarse luego en `Filtros[].Valor`. |
| Item | `Label` | `string` | Texto visible. Actualmente backend asigna el mismo string que `Value`. |
| Meta | `Status` | `string` | `ok` o `empty` en éxito. |
| Meta | `RequestId` | `string` | Correlación para soporte. |
| Meta | `ResponseVersion` | `string` | Actualmente `1.0`. |
| Meta | `Metadata.catalogVersion` | `string` | Versión de policy, actualmente `1`. |

### 6.2 Respuesta real observada: remitente con semilla EMS

```json
{
  "success": true,
  "message": "OK",
  "data": {
    "NombreCanonico": "remitente",
    "Items": [
      {
        "Value": "EMSA",
        "Label": "EMSA"
      }
    ],
    "HasMore": false
  },
  "errors": [],
  "meta": {
    "Status": "ok",
    "ResponseVersion": "1.0"
  }
}
```

La evidencia sanitizada omite `RequestId`; la implementación sí lo asigna.

### 6.3 Respuesta válida vacía

```json
{
  "success": true,
  "message": "Sin resultados",
  "data": {
    "NombreCanonico": "remitente",
    "Items": [],
    "HasMore": false
  },
  "errors": [],
  "meta": {
    "Status": "empty",
    "ResponseVersion": "1.0"
  }
}
```

Vacío no es error: debe mostrarse como estado local “Sin coincidencias”.

## Manejo De Errores

| HTTP | Código funcional | Causa implementada | Tratamiento recomendado |
|---:|---|---|---|
| 400 | `CONSULTA_PREVIA_AUTOCOMPLETE_REQUEST_INVALIDO` | Body nulo, plantilla/campo inválido, tipo, contexto, límite o texto mínimo. | Asociar al campo cuando `Field` lo permita; no reintentar automáticamente. |
| 400 | `CONSULTA_PREVIA_AUTOCOMPLETE_CLAIM_REQUIRED` | JWT aceptado pero claim interno ausente/inválido. | Tratar como sesión/configuración inválida; no solicitar alias al usuario. |
| 400 | `CONSULTA_PREVIA_AUTOCOMPLETE_CAMPO_NO_PERMITIDO` | No se obtuvo estructura autorizada. | Invalidar metadata y evitar fallback inseguro. |
| 400 | `CONSULTA_PREVIA_AUTOCOMPLETE_NO_HABILITADO` | Campo/policy/provider no habilitado; incluye `fechaRadicacion`. | Conservar control original; no insistir con autocomplete. |
| 401 | No aplica | Middleware `[Authorize]` rechaza autenticación. | Usar interceptor/manejo global de sesión. |
| 500 | `CONSULTA_PREVIA_AUTOCOMPLETE_REPOSITORY_ERROR` | Fallo controlado de acceso a datos. | Error recuperable local y `RequestId` para soporte. |
| 500 | `CONSULTA_PREVIA_AUTOCOMPLETE_UNEXPECTED` | Excepción inesperada sanitizada. | Error recuperable; no mostrar detalles técnicos. |

Shape lógico de cada elemento de `errors`:

```ts
type AppError = {
  Type: "Validation" | "Business" | "Technical" | string;
  Code?: string | null;
  Message: string;
  UserMessage?: string | null;
  Field?: string | null;
};
```

El frontend debe priorizar `UserMessage` para el usuario, conservar `Code` para decisiones controladas y `RequestId` para soporte. No debe mostrar `Message` técnico sin revisar su propósito.

La operación no implementa 403, 404, 409, 422 ni 429.

## 8. Campos actualmente habilitados

| Nombre canónico | Control esperado | Estrategia backend | Observación frontend |
|---|---|---|---|
| `radicado` | autocomplete | `radicado` | Guarda texto del consecutivo. |
| `codigoBarras` | autocomplete | `distinct_values` | Guarda texto histórico. |
| `fechaRadicacion` | date | ninguna | No llamar autocomplete; conserva rango. |
| `remitente` | autocomplete | `remitente` | Valor textual; E2E EMS retornó EMSA. |
| `destinatario` | autocomplete | `destinatario` | Valor textual, no ID técnico. |
| `cargoDestinatario` | autocomplete | `distinct_values` | Valor textual. |
| `areaDestinatario` | autocomplete | `distinct_values` | Valor textual. |
| `asunto` | autocomplete | `distinct_values` | Valor textual. |
| `expedienteRelacionado` | autocomplete | `distinct_values` | E2E positivo ejecutado con tipo saliente. |
| `descripcionTramite` | autocomplete | `distinct_values` | Valor textual; puede ser largo. |

Los campos dinámicos solo se publican como autocomplete si backend confirma visibilidad, no sistema, `DIGITACION` y nombre físico seguro. El frontend no conoce ni replica esas reglas.

## 9. Entrega del valor al contrato Query

Seleccionar una sugerencia no ejecuta Query. Debe actualizar la única fuente de verdad del filtro con `item.Value`. Al pulsar **Consultar**, el mapper existente debe producir, conceptualmente:

```json
{
  "NombreCanonico": "remitente",
  "Operador": "contains",
  "Valor": "EMSA",
  "ValorDesde": null,
  "ValorHasta": null
}
```

Este objeto pertenece a `ConsultaPreviaRadicadoFiltroDto`. No enviar el item completo, `Label`, un ID de tercero ni metadata física.

## 10. Tipos TypeScript recomendados para el adaptador HTTP

Estos tipos representan el contrato backend observado; sus nombres frontend pueden adaptarse a la convención del repositorio, pero no su shape:

```ts
type ConsultaPreviaAutocompleteRequestDto = {
  tipo: "entrante" | "saliente";
  texto: string;
  limite?: number;
  contexto: Record<string, never>;
};

type ConsultaPreviaAutocompleteItemDto = {
  Value: string;
  Label: string;
};

type ConsultaPreviaAutocompleteResponseDto = {
  NombreCanonico: string;
  Items: ConsultaPreviaAutocompleteItemDto[];
  HasMore: boolean;
};

type AppResponses<T> = {
  success: boolean;
  message: string;
  data: T | null;
  meta?: {
    Status?: string | null;
    RequestId?: string | null;
    ResponseVersion?: string | null;
    Metadata?: Record<string, unknown> | null;
  } | null;
  errors?: AppError[] | null;
};
```

Se recomienda adaptar inmediatamente DTO HTTP PascalCase a modelos internos camelCase. Esa transformación debe ser explícita y probada, no recursiva ni tolerante a shapes arbitrarios.

## Estados UI

| Estado | Condición | Resultado UI |
|---|---|---|
| `idle` | Campo cerrado, deshabilitado o texto bajo mínimo. | Sin request ni mensaje de error. |
| `loading` | Primera solicitud activa. | Indicador local; demás filtros operables. |
| `fetching` | Refresco de sugerencias. | Mantener coherencia sin mostrar respuesta obsoleta. |
| `success` | `Items.length > 0`. | Lista usando `Label`. |
| `empty` | HTTP 200 y `Items.length == 0`. | “Sin coincidencias”; no error global. |
| `error` | 400 funcional o 500/red. | Mensaje local y acción recuperable según tabla de errores. |

Requisitos de interacción:

- aplicar debounce antes de llamar la API;
- cancelar o ignorar respuestas obsoletas al cambiar texto/campo/plantilla/tipo;
- incluir plantilla, tipo, campo y texto normalizado en la clave de cache;
- limpiar texto, opción, error y request pendiente cuando el padre limpia filtros;
- escribir o seleccionar nunca debe disparar `onApply` ni Query;
- respetar teclado, foco, `aria-label` basado en `Etiqueta` y comportamiento de Escape del diálogo padre.

## 12. Seguridad y límites arquitectónicos

- Bearer se envía mediante el cliente HTTP/interceptor existente; no implementar autenticación paralela.
- El frontend nunca envía claims, tenant, alias, tabla, columna o provider.
- No consumir `/api/PlantillaRadicado/solicitaAutoCompleteCampos`.
- No modificar `CampoPlantillaDTO`, `useAutocompleteCamposPlantilla` ni `CamposPlantillaAutoCompleteRenderer` para esta integración.
- No agregar dependencias desde `documentalWorkbench` hacia Consulta Previa.
- No inferir autorización por nombre del campo ni por metadata legacy.
- No convertir todos los campos `text` a autocomplete.

## 13. Pruebas frontend mínimas

### Adaptador y servicio

- estructura se lee desde `data.Campos`, no como arreglo directo;
- casing PascalCase se transforma explícitamente;
- `Autocomplete` ausente no habilita el control;
- URL codifica `idPlantilla` y `nombreCanonico`;
- body contiene solamente `tipo`, `texto`, `limite`, `contexto: {}`;
- respuesta conserva semántica `Value`/`Label` y `HasMore`;
- shape inesperado produce error observable, no campos inventados.

### Hook/componente

- no consulta bajo `MinSearchLength`;
- debounce y carrera de respuestas;
- loading, resultados, vacío, 400, 401 y 500;
- selección muestra `Label` y guarda `Value`;
- limpiar padre elimina estado local;
- escribir/seleccionar no ejecuta Query;
- controles text/date/select existentes no presentan regresión;
- popup y embedded conservan comportamiento.

### Integración

- al presionar **Consultar**, `Filtros[].Valor` contiene el `Value` seleccionado;
- `fechaRadicacion` no llama autocomplete;
- no aparecen identificadores físicos en request;
- suites del autocomplete general de Radicación permanecen verdes.

## 14. Evidencia y límites pendientes

Backend verificado mediante E2E real: nueve campos fijos recorrieron estructura → autocomplete → Query con HTTP 200; `fechaRadicacion` produjo el 400 esperado y conservó control date. `remitente` con semilla `EMS` retornó `EMSA`.

Pendientes del frontend:

- inspeccionar y adaptar las firmas reales de `clienteApi`, React Query y componentes del repositorio React al implementar;
- ejecutar pruebas de regresión del repositorio frontend;
- ejecutar E2E de navegador en popup y embedded;
- confirmar aislamiento multiempresa desde el navegador con dos identidades reales.

Estos pendientes no deben presentarse como implementados hasta existir cambios y evidencia en `DocuArchiCore.react`.

## Valores Que Frontend Debe Conservar

| Valor | Fuente | Motivo |
|---|---|---|
| `idPlantilla` | Estado/estructura | Construye rutas de estructura/autocomplete y el request Query. |
| `tipo` | Contexto funcional | Distingue `entrante`/`saliente`; forma parte de requests y cache key. |
| `NombreCanonico` | Metadata del campo | Identidad pública del campo; nunca sustituir por columna física. |
| `Operador` | Metadata del campo | Conserva la semántica del filtro posterior. |
| texto actual | Estado controlado | Permite edición, debounce y limpieza coherentes. |
| `item.Value` | Selección | Es el valor que se envía en `Filtros[].Valor`. |
| `item.Label` | Opción seleccionada | Presentación; no sustituye `Value` en Query. |
| `RequestId` | Error/meta | Correlación de soporte; no es estado de negocio. |

## Checklist

- [ ] Consumir estructura desde `data.Campos`, no como arreglo directo.
- [ ] Adaptar explícitamente PascalCase HTTP a modelos internos frontend.
- [ ] Renderizar autocomplete solo con `Control == "autocomplete"` y `Autocomplete.Enabled == true`.
- [ ] Respetar `MinSearchLength` y `MaxResults`.
- [ ] Enviar exactamente tipo, texto, límite y `contexto: {}`.
- [ ] No enviar alias, usuario, tenant, tabla, columna, provider ni metadata legacy.
- [ ] Codificar `nombreCanonico` en la URL.
- [ ] Cancelar o ignorar respuestas obsoletas.
- [ ] Mostrar `Label` y guardar `Value`.
- [ ] No ejecutar Query al escribir o seleccionar.
- [ ] Mapear `Value` a `Filtros[].Valor` al pulsar **Consultar**.
- [ ] Tratar HTTP 200 vacío como estado válido, no como error.
- [ ] Delegar 401 al manejo global de sesión.
- [ ] Conservar `RequestId` para soporte en fallos.
- [ ] Mantener `fechaRadicacion` como date/rango sin autocomplete.
- [ ] No modificar `documentalWorkbench` ni el autocomplete general de Radicación.
- [ ] Cubrir mapper, servicio, hook, componente, regresiones y E2E real.
