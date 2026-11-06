# Contrato nuevo de autocomplete de radicados

Fecha: 2026-11-06. Estado: diseño documental v1 para preparar los prompts backend y frontend. No acredita endpoint implementado, respuesta capturada ni pruebas ejecutadas. Sin SCRUM asignado.

Antecedente: [exploración consolidada](01-Exploracion-Consolidada.md). Consumidor: [guía de integración frontend](03-Guia-Integracion-Frontend.md). Este documento es la referencia del contrato nuevo; los prompts deben enlazarlo y conservar los mismos nombres, tipos, estados y ejemplos. Las decisiones técnicas de esta versión son de diseño, no comportamiento observado en producción.

La [distribución consolidada de prompts](01-Exploracion-Consolidada.md#121-listado-consolidado-de-prompts-por-responsabilidad) asigna este endpoint, su contrato y sus errores al Prompt BE-05, apoyado en la resolución de BE-01. FE-01 y FE-02 realizan su integración React, con las garantías transversales de FE-05. Los IDs de prompts no representan tickets SCRUM ni pruebas ya ejecutadas.

## 1 Alcance y compatibilidad

Crear `POST /api/radicacion/radicados/autocomplete`, de lectura autenticada e independiente del query y del autocomplete de campos de Consulta Previa. Buscar únicamente en la tabla documental correspondiente a la plantilla seleccionada para radicación. Backend resuelve esa tabla desde configuración validada del contexto autenticado y restringe también por `idPlantilla`, aunque varias plantillas compartan tabla. El cliente nunca envía nombres de tablas, alias de base de datos ni columnas SQL.

Se reutiliza `AppResponses<T>` para la envoltura. Los DTOs nuevos de request, data e items deben fijar explícitamente los nombres JSON camelCase que aparecen aquí, mediante atributos de serialización o mecanismo equivalente local. Conservar la configuración JSON global y los nombres actuales de `AppMeta` y `AppError`.

El GET de detalle existente conserva ruta, parámetros, estructura, casing y estados HTTP. Corregir su resolución documental y normalizar su consumo React es trabajo separado: no aplicar el contrato de este autocomplete al detalle. El alta existente conserva su contrato de relaciones y su revalidación final.

## 2 Request

`Content-Type: application/json`. Autenticación mediante el mecanismo existente del cliente y la API.

```json
{
  "idPlantilla": 67,
  "texto": "2600",
  "tipo": "entrante",
  "limite": 10
}
```

Todos los valores de los ejemplos son ficticios e ilustrativos; no identifican fixtures autorizados para mutar.

Origen aprobado de `idPlantilla`: React envía `plantilla.IdPlantillaRadicado` de la selección vigente de radicación. Ese objeto ya se entrega a RadicacionForm desde RadicacionTabs. Backend valida el ID en su contexto autenticado y resuelve la tabla mediante configuración; no acepta el nombre de tabla desde React ni deduce la plantilla del fragmento escrito. El valor 67 del ejemplo no se fija en código.

| Campo | Tipo JSON | Obligatorio | Regla v1 |
|---|---|---|---|
| idPlantilla | number entero seguro positivo | Sí | Plantilla seleccionada en el formulario, existente en el contexto autenticado. |
| texto | string | Sí | Aplicar trim; entre 2 y 60 caracteres después de normalizar. Buscar solo en el consecutivo. |
| tipo | string | Sí | Dirección `entrante` o `saliente`; normalizar trim y minúsculas. No significa interna/externa ni Nuevo/Anexo/Relacionado. |
| limite | number entero | No | Omitido: 10. Admitir 1 a 20; null, fracciones y valores fuera de rango son inválidos. |

El máximo de 60 es una decisión del contrato nuevo de búsqueda, coherente con la validación actual del detalle que se va a reutilizar; no se deduce del límite de 120 de las referencias del alta. Antes de dar por lista la integración, verificar que los consecutivos del alcance puedan consultarse por el detalle actual. Si existen consecutivos incompatibles, registrar y resolver la discrepancia explícitamente; no truncarlos ni ampliar el contrato del detalle de forma implícita.

`tipo` conserva la dirección del request original. Según la política aprobada en exploración 7.1, backend la contrasta con `system_plantilla_radicado.Tipo_Plantilla`: `RADICACION ENTRANTE` o `RADICACION SALIENTE`, valores reconocidos por `TipologiasDocumentalesDireccion.TryParse`. Verificar su configuración real al implementar. Está prohibido resolverla con `Tipo_radicado_plantilla` o inferirla desde interna/externa.

Para el autocomplete operativo debe existir una única activa (`Estado_Plantilla = 1`) del tipo requerido, y esa misma fila debe estar marcada `util_default_radicado = 1`. Comprobar hasta dos activas sin filtrar la marca para detectar duplicidad incluso con una sola default. El `idPlantilla` recibido debe corresponder a la activa válida y su dirección. No sustituir la selección por otra plantilla. Ausencia de activa, activas duplicadas o marca incoherente producen HTTP 500 `RADICADOS_AUTOCOMPLETE_CONFIGURACION_INVALIDA`; no éxito vacío. El detalle y las referencias a documentos históricos conservan su resolución aunque su plantilla esté inactiva. Estos controles no cambian los nombres ni tipos JSON y se integran mediante el resolver compartido.

Ausencia de plantilla, texto o tipo, JSON inválido y tipos incorrectos producen HTTP 400 con error funcional del endpoint. Integrar el tratamiento de binding/validación automática para que esos rechazos respeten esta envoltura, reutilizando mecanismos existentes; no asumir que `[ApiController]` lo hace por sí solo.

## 3 Reglas de búsqueda e identidad

1. Validar request y contexto antes de consultar documentos; resolver la tabla de la plantilla exclusivamente en backend, validando su pertenencia y sus identificadores SQL. Un fallo de resolución no habilita una tabla por defecto.
2. Buscar coincidencia parcial literal, equivalente a contiene, parametrizando valores. `%`, `_` y el carácter de escape del proveedor se buscan como caracteres literales; escapar antes de construir el patrón. No buscar por asunto ni remitente.
3. Aplicar la restricción de plantilla antes del límite. La búsqueda documental comienza en la tabla seleccionada, no en un índice global de todas las plantillas. Si se utiliza el registro general para contrastar identidades, limitarlo al mismo alcance.
4. Proyectar la identidad del documento real y su contexto. `idRadicado` identifica la fila documental, no la fila del registro general. Cada item debe corresponder al consecutivo y al `idPlantilla` solicitados.
5. Ordenar por consecutivo ascendente según la comparación del proveedor y desempatar por `idPlantilla`, `idRadicado` ascendentes. Aplicar el mismo orden al corte de resultados; no prometer orden cronológico ni relevancia adicional.
6. Obtener hasta `limite + 1` identidades válidas y únicas. Entregar como máximo `limite`; `hasMore` indica que existe al menos otra identidad válida. Evitar duplicados creados por joins antes de aplicar el corte.
7. Referencias contradictorias, documentos ambiguos para el mismo consecutivo dentro de la plantilla o configuración incompatible producen error funcional de integridad/configuración. No elegir la primera fila ni presentar un resultado parcial como completo. La ausencia normal de coincidencias es éxito vacío.
8. No crear relaciones, consumir consecutivos ni modificar documentos. Propagar cancelación al acceso a datos según las capacidades existentes. Evitar una consulta adicional por cada sugerencia; obtener contexto en conjunto cuando sea posible.

## 4 Éxito HTTP 200

```json
{
  "success": true,
  "message": "Consulta de radicados realizada.",
  "data": {
    "items": [
      {
        "idRadicado": 123,
        "idPlantilla": 67,
        "radicado": "2600496700123",
        "label": "2600496700123",
        "tipo": "entrante",
        "asunto": "Solicitud de certificación laboral para realizar trámite ante una entidad financiera",
        "remitente": "María Pérez",
        "fechaRadicacion": "2026-11-06"
      }
    ],
    "hasMore": false
  },
  "meta": {
    "Total": 1,
    "Page": 1,
    "PageSize": 10,
    "Status": "ok",
    "RequestId": "ejemplo-autocomplete-001",
    "ResponseVersion": "1.0",
    "RetryAfterMs": null,
    "Metadata": null
  },
  "errors": []
}
```

Todos los campos del item son obligatorios en JSON; solo los tres de contexto indicados admiten null. No omitirlos según el valor ni sustituir identidad ausente por cero.

| Campo del item | Tipo | Semántica |
|---|---|---|
| idRadicado | number entero positivo | ID documental. Serializar como número, dentro del rango entero seguro de JavaScript; verificar compatibilidad con las claves reales. |
| idPlantilla | number entero positivo | Igual a la plantilla solicitada. |
| radicado | string no vacío | Consecutivo completo, preservando ceros iniciales. |
| label | string no vacío | Exactamente igual a radicado; el renderer React compone el contexto visual. |
| tipo | `entrante` o `saliente` | Dirección validada por backend e igual al contexto solicitado; sirve también para invocar el detalle existente. |
| asunto | string o null | Texto completo del documento, sin truncado para la lista. Vacío o solo espacios se normaliza a null. |
| remitente | string o null | Nombre descriptivo del remitente documental, no un ID. Vacío o solo espacios se normaliza a null. |
| fechaRadicacion | string o null | Solo fecha civil `YYYY-MM-DD` obtenida de la fecha de radicación persistida; no es fecha documental, de modificación ni vencimiento. |

Esta versión muestra el día de radicación y no transmite hora. Backend extrae la fecha civil del valor documental según su semántica acreditada, sin inventar una zona horaria ni desplazar el día mediante conversión UTC. Si el origen no permite determinar la fecha, entregar null. React conserva ese día sin reinterpretarlo como instante UTC.

Asunto, remitente y fecha deben mapearse desde columnas/backend metadata acreditadas para la tabla seleccionada. Una ausencia documental válida produce null; una columna requerida por el esquema pero inexistente o una consulta fallida produce error. No ocultar fallos técnicos devolviendo contexto vacío.

Con una sola plantilla seleccionada no se incluye `nombrePlantilla`: el formulario ya conoce su contexto visible. No exponer un nombre físico de tabla como etiqueta. La posibilidad de mostrar tipo o plantilla en la exploración queda satisfecha usando el contexto del formulario y `tipo` cuando aporte claridad.

`meta.Total` es la cantidad entregada en items, no un COUNT global. `Page` es 1 y `PageSize` el límite efectivo; no existe paginación por número ni cursor en v1. `hasMore` invita a refinar la búsqueda. Los nombres PascalCase de meta son los del tipo compartido existente. No confundir `meta.RequestId` con un campo `requestId` del item.

## 5 Vacío HTTP 200

```json
{
  "success": true,
  "message": "Consulta de radicados realizada.",
  "data": {
    "items": [],
    "hasMore": false
  },
  "meta": {
    "Total": 0,
    "Page": 1,
    "PageSize": 10,
    "Status": "ok",
    "RequestId": "ejemplo-autocomplete-002",
    "ResponseVersion": "1.0",
    "RetryAfterMs": null,
    "Metadata": null
  },
  "errors": []
}
```

No usar 404 para indicar que la búsqueda no encontró coincidencias.

## 6 Errores

En errores producidos por el endpoint: `success=false`, `data=null`, `message` funcional y seguro, al menos un `AppError`, `meta.RequestId` no vacío y diagnóstico controlado en `meta.Metadata`. `Type`, `Code`, `Message`, `UserMessage` y `Field` conservan el casing del tipo compartido; Message y UserMessage contienen el mismo mensaje funcional en esta API nueva. React decide por HTTP/success/Code, no por el texto de message.

Ejemplo de validación HTTP 400:

```json
{
  "success": false,
  "message": "Escriba entre 2 y 60 caracteres para buscar el radicado.",
  "data": null,
  "meta": {
    "Total": 0,
    "Page": 0,
    "PageSize": 0,
    "Status": "validation-error",
    "RequestId": "ejemplo-autocomplete-003",
    "ResponseVersion": "1.0",
    "RetryAfterMs": null,
    "Metadata": {
      "Stage": "validacion",
      "Operation": "ValidarSolicitudAutocompleteRadicados",
      "TechnicalCode": "TEXT_LENGTH_INVALID",
      "TechnicalDetail": "La longitud del texto normalizado está fuera del rango admitido."
    }
  },
  "errors": [
    {
      "Type": "Validation",
      "Code": "RADICADOS_AUTOCOMPLETE_TEXTO_INVALIDO",
      "Message": "Escriba entre 2 y 60 caracteres para buscar el radicado.",
      "UserMessage": "Escriba entre 2 y 60 caracteres para buscar el radicado.",
      "Field": "texto"
    }
  ]
}
```

En fallos del servidor usar la misma estructura, `Type=Technical`, `Field=null`, `Status=error` o `dependency-unavailable`, y el código correspondiente. Los contadores meta son 0 en errores. Ejemplo del contenido diagnóstico para una causa no disponible: `TechnicalCode=null`, `TechnicalDetail="No se dispone de una causa técnica más precisa."`; no fabricar una causa de proveedor. `RetryAfterMs` solo se completa si hay una espera conocida.

Ejemplo de dependencia efectivamente identificada como no disponible, HTTP 503:

```json
{
  "success": false,
  "message": "La búsqueda de radicados no está disponible temporalmente. Intente nuevamente.",
  "data": null,
  "meta": {
    "Total": 0,
    "Page": 0,
    "PageSize": 0,
    "Status": "dependency-unavailable",
    "RequestId": "ejemplo-autocomplete-004",
    "ResponseVersion": "1.0",
    "RetryAfterMs": null,
    "Metadata": {
      "Stage": "consulta",
      "Operation": "ConsultarSugerenciasRadicados",
      "TechnicalCode": "DEPENDENCY_CONNECTION_UNAVAILABLE",
      "TechnicalDetail": "No fue posible establecer la conexión con la dependencia documental."
    }
  },
  "errors": [
    {
      "Type": "Technical",
      "Code": "RADICADOS_AUTOCOMPLETE_DEPENDENCIA_NO_DISPONIBLE",
      "Message": "La búsqueda de radicados no está disponible temporalmente. Intente nuevamente.",
      "UserMessage": "La búsqueda de radicados no está disponible temporalmente. Intente nuevamente.",
      "Field": null
    }
  ]
}
```

El diagnóstico del ejemplo requiere una clasificación de causa acreditada; no usarlo para cualquier excepción desconocida. Los TechnicalCode son clasificaciones técnicas controladas, distintas del Code público y sin mensajes crudos del proveedor.

| HTTP | Code | Type / Field | Significado |
|---|---|---|---|
| 400 | RADICADOS_AUTOCOMPLETE_SOLICITUD_INVALIDA | Validation / request | JSON o tipos inválidos, request ausente. |
| 400 | RADICADOS_AUTOCOMPLETE_PLANTILLA_INVALIDA | Validation / idPlantilla | ID omitido, no entero o no positivo. |
| 400 | RADICADOS_AUTOCOMPLETE_TEXTO_INVALIDO | Validation / texto | Texto omitido, nulo o longitud inválida. |
| 400 | RADICADOS_AUTOCOMPLETE_TIPO_INVALIDO | Validation / tipo | Dirección ausente, no admitida o incompatible con el contexto de plantilla acreditado. |
| 400 | RADICADOS_AUTOCOMPLETE_LIMITE_INVALIDO | Validation / limite | Límite presente nulo, no entero o fuera de rango. |
| 400 | RADICADOS_AUTOCOMPLETE_CONTEXTO_INVALIDO | Validation / contexto | Claims de contexto requeridos ausentes o incoherentes tras autenticación. |
| 404 | RADICADOS_AUTOCOMPLETE_PLANTILLA_NO_ENCONTRADA | Business / idPlantilla | Plantilla no encontrada en el contexto aplicable. |
| 409 | RADICADOS_AUTOCOMPLETE_IDENTIDAD_INCONSISTENTE | Business / null | Ambigüedad o contradicción documental; sin resultados parciales. |
| 500 | RADICADOS_AUTOCOMPLETE_CONFIGURACION_INVALIDA | Technical / null | No se puede resolver de forma válida la tabla, dirección o esquema documental. |
| 503 | RADICADOS_AUTOCOMPLETE_DEPENDENCIA_NO_DISPONIBLE | Technical / null | Indisponibilidad transitoria de dependencia efectivamente identificada. |
| 500 | RADICADOS_AUTOCOMPLETE_CONSULTA_FALLIDA | Technical / null | Fallo de consulta o mapeo no clasificado como indisponibilidad. |

Los mensajes del catálogo serán funcionales, en español, sin concatenar mensajes crudos de excepción. Los códigos y estados de esta tabla son el diseño de la API nueva; no reemplazan códigos ni estados de Consulta Previa.

HTTP 401 por falta/expiración de autenticación y HTTP 403 de permisos existentes pertenecen al mecanismo de seguridad ya configurado. Su cuerpo no se presupone AppResponses: el cliente debe mantener el tratamiento central existente y admitir cuerpo vacío. No introducir una política adicional de acceso por registro ni modificar globalmente la autenticación para uniformar este endpoint.

## 7 APLICABILIDAD / CONTRATO DE ERRORES

Tipo: documentación de diseño de API nueva. Aplican [ERR-01 a ERR-08](../../../../Core/REGLA-DIAGNOSTICO-ERRORES-API.md) al construir el endpoint. Este texto y sus ejemplos no certifican cumplimiento runtime.

Reutilizar diagnóstico y logging existentes, conservando causa y cadena entre repositorio, servicio y HTTP, incluidos resultados fallidos sin excepción. Identificar antes de editar los puntos donde se pierde causa; no reemplazarla por un mensaje genérico ni registrar excepciones crudas con contenido sensible. Separar cualquier fallo secundario de limpieza del fallo principal. La búsqueda no introduce transacciones de escritura ni compensaciones nuevas.

Sanitizar antes de truncar; prohibir SQL, rutas, stack traces, secretos, datos personales y contenido documental en diagnóstico y logs. Los campos documentales de una respuesta de éxito cumplen su función propia; no copiarlos a mensajes de error o logs. Correlacionar respuesta y evento seguro por requestId e incluir etapa, operación, código, estado, duración y usuario cuando resuelto. Mantener diagnóstico seguro disponible en Production y visible en Network, sin depender de stdout ni prometer salida automática en Console.

Inspeccionar consumidores, serializadores y resolución de estados HTTP. Conservar contratos existentes de detalle y alta. Verificar ERR-01..08 con respuesta HTTP serializada, causa conocida/desconocida, resultado fallido sin excepción, limpieza secundaria cuando aplique, sanitización antes de truncado, correlación con logs y configuración Production. Registrar evidencia ejecutada por requisito en `architecture-review.json.apiErrorReview` del futuro cambio: comandos, resultados, código/pruebas/evidencia con hashes vigentes y commits revisados por repositorio. No emitir PASS por compilación o prompt-review.

Traspasos backend: incluir explícitamente [AGENTS del coordinador](../../../../../../AGENTS.md), [ERR](../../../../Core/REGLA-DIAGNOSTICO-ERRORES-API.md), [LEG](../../../../Core/REGLA-LEGIBILIDAD-METODOS.md) y [DOC](../../../../Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md). Los métodos C# nuevos o modificados requieren nombres descriptivos en español, XML útil de métodos/interfaces/constructores con parámetros y retornos reales, excepciones de compatibilidad justificadas y revisión semántica con evidencia vigente. No ordenar renombrado general del histórico.

## 8 Entrega y verificación antes de integrar

Backend entregará los cuerpos HTTP reales de éxito, vacío, validación y fallo de dependencia según este contrato, con fixtures autorizados y datos sanitizados; comprobará casing, campos null, tipos de IDs, fecha y propagación de requestId. Los fallos pueden inducirse con dobles controlados en pruebas HTTP cuando corresponda; no provocar indisponibilidad de servicios compartidos. Los ejemplos de este documento son diseño y no sustituyen esas capturas.

Verificar dos plantillas con tablas distintas y dos plantillas que compartan tabla: cada request solo consulta su tabla/plantilla; ausencia de CONSECUTIVO_RADICADO como filtro de Consulta Previa no impide buscar. Probar caracteres literales, ceros iniciales, orden, `limite+1` sobre identidades válidas, inconsistencias y ausencia de escrituras. Medir el coste de contiene con dos caracteres y revisar plan/índices con datos representativos antes de aceptar rendimiento.

Pendientes identificados: acreditar fuente real de dirección, comprobar compatibilidad de longitud de consecutivos con el detalle existente, implementar el catálogo y serialización, demostrar el tratamiento de binding y ejecutar pruebas. La sección 10.6 de la exploración incorpora reutilización del control y modalidad React existentes; queda por concretar el acceso visible a acumulación y verificar eventos de selección. Los checkboxes manuales ya fueron retirados. Cada futura implementación tendrá su carpeta propia por SCRUM y enlazará estos antecedentes.
