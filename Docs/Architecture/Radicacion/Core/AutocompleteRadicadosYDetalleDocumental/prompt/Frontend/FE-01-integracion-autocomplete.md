# Prompt FE-01 — Integración del autocomplete de radicados

Fecha: 2026-11-06. Estado: instrucciones autocontenidas para implementar en React; sin SCRUM asignado ni ejecución de aceptación acreditada. Este archivo incluye los contratos y criterios necesarios para su responsabilidad y puede utilizarse individualmente.

Actualización de contrato: 2026-11-18, contrastada con la implementación backend de SCRUM-495. No asigna SCRUM al trabajo React ni acredita su integración o aceptación. Los ejemplos JSON siguen siendo ilustrativos.

## ROL Y ENTORNO DE TRABAJO

Actúa como arquitecto frontend y desarrollador senior React/TypeScript en el workspace React donde se ejecute este prompt. Lee sus AGENTS.md, package.json, convenciones, configuración de pruebas y documentación local. Todas las rutas de código mencionadas son relativas a ese workspace; localizar los símbolos por nombre si cambiaron de carpeta. Registrar la rama/commit y preservar trabajo ajeno.

## OBJETIVO Y ALCANCE

Conectar Buscar Radicado con la API de autocomplete utilizando el cliente HTTP y AppInputTags existentes. Implementar transporte, tipos, hook de búsqueda y estados de consulta. Mantener una única fuente de verdad de relaciones; no reconstruir su presentación o modalidad cuando ya existan.

## INSPECCIÓN LOCAL Y CONDICIONES DE INTEGRACIÓN

Buscar en src/modules/radicacion: components/RadicacionForm.tsx, hooks/RadicacionTabs.tsx, types y servicios. Revisar src/app/Components/UI/AppInputTags/AppInputTags.tsx, src/api/Clienteaxios.ts y src/shared/api/appResponseError.ts, o sus equivalentes locales.

El formulario conoce plantilla.IdPlantillaRadicado. El control genérico AppInputTags ofrece onSearch, onSelectOption, onRemoveTag/onRemoveAll, options con metadata e inputReadOnly. Verificar su versión local antes de extenderlo.

La API debe estar disponible con el contrato incluido abajo y cuerpos HTTP reales sanitizados de éxito, vacío y fallo. Si aún no existe, pueden prepararse tipos, hook y pruebas aisladas fieles al contrato, sin declarar integración ni poner mocks en producción. La fuente real de dirección debe provenir del contexto acreditado por el servicio o metadata local consumida; no suplirla con modalidad/interna/externa ni un valor por defecto inventado.

## CONTRATO HTTP DEL AUTOCOMPLETE

Endpoint de lectura: POST /api/radicacion/radicados/autocomplete. Se consume con el cliente HTTP y autenticación existentes del workspace.

Request:
~~~json
{
  "idPlantilla": 67,
  "texto": "2600",
  "tipo": "entrante",
  "limite": 10
}
~~~

idPlantilla es el entero seguro positivo de la plantilla seleccionada, obtenido de plantilla.IdPlantillaRadicado. texto se normaliza con trim y admite entre 2 y 60 caracteres. tipo es dirección entrante/saliente, no interna/externa ni Nuevo/Anexo/Relacionado. limite es entero de 1 a 20, predeterminado 10 si se omite; null explícito es inválido. No enviar tabla, columnas SQL ni alias de base de datos.

Éxito HTTP 200:
~~~json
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
        "remitente": "Remitente de ejemplo",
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
    "RequestId": "ejemplo-busqueda-001",
    "ResponseVersion": "1.0",
    "RetryAfterMs": null,
    "Metadata": null
  },
  "errors": []
}
~~~

Vacío HTTP 200:
~~~json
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
    "RequestId": "ejemplo-busqueda-002",
    "ResponseVersion": "1.0",
    "RetryAfterMs": null,
    "Metadata": null
  },
  "errors": []
}
~~~

Los ejemplos son ilustrativos, no fixtures reales. Todos los campos del item están presentes; asunto, remitente y fechaRadicacion admiten null. idRadicado es el ID documental; idPlantilla debe coincidir con el request. Ambos son enteros seguros positivos. radicado y label son strings y coinciden, preservando ceros iniciales; tipo coincide con la dirección validada. El asunto llega completo. remitente es nombre descriptivo, no ID.

fechaRadicacion es fecha civil YYYY-MM-DD, sin hora: mostrar el mismo día como DD/MM/YYYY sin reinterpretarlo como instante UTC. No confundirla con fecha documental o vencimiento. Una ausencia válida se representa con null; no corregir ni inventar contexto inválido desde React.

data.items siempre es una lista. data.hasMore indica que hay otra identidad válida fuera del límite; invitar a refinar el texto, sin inventar cursor o paginación. Orden servidor: consecutivo ascendente y desempate por plantilla/ID. La búsqueda es contiene sobre consecutivo; los comodines se tratan literalmente en servidor. No agregar filtros frontend por asunto/remitente que cambien el alcance.

AppResponses usa success/message/data/meta/errors en minúscula. Los campos de data y sus items son camelCase; AppMeta conserva Total, Page, PageSize, Status, RequestId, ResponseVersion, RetryAfterMs y Metadata. meta.Total cuenta los items entregados, no el total de la base de datos. No transformar Axios globalmente.

Error de validación HTTP 400:
~~~json
{
  "success": false,
  "message": "Escriba entre 2 y 60 caracteres para buscar el radicado.",
  "data": null,
  "meta": {
    "Total": 0,
    "Page": 0,
    "PageSize": 0,
    "Status": "error",
    "RequestId": "ejemplo-busqueda-003",
    "ResponseVersion": "1.0",
    "RetryAfterMs": null,
    "Metadata": {
      "Stage": "validacion",
      "Operation": "ValidarSolicitudAutocompleteRadicados",
      "TechnicalCode": "LONGITUD_TEXTO_INVALIDA",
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
~~~

El fallo tiene success=false, data=null, errors con Type/Code/Message/UserMessage/Field y meta.RequestId. Mostrar UserMessage funcional y conservar RequestId; el diagnóstico técnico de Metadata no es el mensaje principal.

En esta API, meta.Status es "error" para los fallos funcionales/técnicos y "dependency-unavailable" para HTTP 503; no usar "validation-error". La longitud inválida detectada tras normalizar texto tiene TechnicalCode="LONGITUD_TEXTO_INVALIDA". Es un diagnóstico, no el código público: decidir por HTTP y errors[].Code. Una causa técnica desconocida conserva TechnicalCode=null; no fabricarla ni convertirla en un texto de proveedor.

Códigos públicos del endpoint: HTTP 400 para SOLICITUD_INVALIDA, PLANTILLA_INVALIDA, TEXTO_INVALIDO, TIPO_INVALIDO, LIMITE_INVALIDO o CONTEXTO_INVALIDO; 404 para PLANTILLA_NO_ENCONTRADA; 409 para IDENTIDAD_INCONSISTENTE; 500 para CONFIGURACION_INVALIDA o CONSULTA_FALLIDA; 503 para DEPENDENCIA_NO_DISPONIBLE. Todos llevan prefijo RADICADOS_AUTOCOMPLETE_. Un 404 no equivale a búsqueda vacía. No mostrar resultados parciales de una respuesta fallida.

Los 401/403 pertenecen a la seguridad central y pueden tener cuerpo vacío: mantener el flujo de sesión/permisos del cliente. Una cancelación por concurrencia no es error funcional.

La API es independiente de /api/radicacion/consulta-previa/query y del autocomplete de campos de Consulta Previa. No crea relaciones ni consume consecutivos. La tabla de la plantilla y las identidades las resuelve servidor; React conserva la habilitación existente para relacionar.

## TAREAS

1. Obtener idPlantilla de la selección vigente y tipo de dirección acreditado. Validar ambos antes de habilitar la consulta.
2. Crear o adaptar tipos de transporte/resultado y servicio para el POST del contrato, usando el cliente autenticado existente y AbortSignal.
3. Normalizar trim, validar 2..60 caracteres y limite 10. No consultar con texto inválido, contexto incompleto o entrada bloqueada.
4. Implementar un solo debounce de 300 ms, distinguiendo idle, debounce, loading, resultados, vacío y error. No combinar debounce del hook con otro del control.
5. Validar la respuesta en la frontera: success, data/items, hasMore, IDs positivos enteros seguros, plantilla/dirección coincidentes y campos de contexto con nulabilidad definida. Tratar respuesta incompatible como error de integración, no como vacío.
6. Conectar AppInputTags al hook: onSearch consulta; onSelectOption entrega la opción vigente con identidad completa a la operación canónica de selección del formulario. No relacionar desde onAddTag o texto aislado.
7. Conservar la lista radicadoRelacionados como fuente de selecciones confirmadas; cada relación mantiene value/label/radicado con el consecutivo y ambos IDs. Reutilizar la operación utilizada por Consulta Previa si ya existe. El alcance de búsqueda no requiere duplicar el gestor de relaciones.
8. Cancelar timers y solicitudes, limpiar sugerencias y descartar respuestas obsoletas al cambiar texto, plantilla, dirección, sesión, seleccionar, resetear o desmontar. Comprobar generación/contexto además de cancelar.
9. Preservar el bloqueo de escritura mientras existan relaciones y no consultar después de confirmar una opción. La eliminación se mantiene disponible a través del control según su estado.
10. Revisar Enter del componente: la confirmación automática por coincidencia exacta de texto no equivale a seleccionar una opción activa. Ajustar de forma compatible para que solo una selección explícita vigente genere una relación.
11. Mostrar hasMore como invitación a refinar el texto; conservar estado y datos entregados para el renderer de sugerencias sin recortar el asunto en transporte.
12. Preservar los permisos existentes para relacionar y el manejo central de sesión. La selección solo modifica el borrador; no invocar APIs persistentes de anexar/relacionar.

## PRUEBAS Y CRITERIOS DE ACEPTACIÓN

- Temporizadores controlados: ninguna petición antes de 300 ms y solo consulta del último texto al vencer el plazo.
- Texto vacío, espacios, un carácter, más de 60, contexto incompleto y entrada bloqueada: ninguna petición.
- Request exacto con plantilla seleccionada y tipo válido; IDs y ceros iniciales preservados en respuesta.
- Loading, items vacío, hasMore, HTTP 400/404/409/500/503, success=false, cuerpo incompatible y 401/403 vacío correctamente diferenciados.
- A respondida después de B, selección mientras busca, cambio de plantilla/sesión, reset y desmontaje: ninguna respuesta vieja repuebla el control o altera loading/error nuevos.
- Enter sin opción activa, pegado y blur no crean relaciones; teclado sobre opción activa y click seleccionan identidad completa sin enviar el formulario.
- Interceptar tráfico al escribir: cero llamadas al query de Consulta Previa o a su autocomplete de campos.
- Verificar el transporte real con el servicio disponible antes de aceptar integración; mantener separado el resultado de fixtures/mocks.

## APLICABILIDAD / CONTRATO DE ERRORES

Tipo: frontend. Cambiar únicamente React/TypeScript y documentación local de esta responsabilidad. Mantener tipos estrictos, clientes HTTP, autenticación y helpers existentes. Las APIs son fronteras de consumo: cualquier corrección servidor necesaria se comunica mediante contrato, caso reproducible y respuesta HTTP, sin editar servidor desde esta implementación.

Aplicabilidad ERR-01 a ERR-08: este trabajo consume el contrato y diagnóstico existentes, sin crear ni modificar APIs servidor. Preservar el significado de message, los códigos públicos, estados HTTP, casing, null y correlación. El backend conserva las responsabilidades de causa, sanitización y logs; React no las fabrica ni las sustituye. Exigir evidencia del contrato HTTP serializado del entorno integrado, de compatibilidad del consumidor, de manejo seguro de causas conocidas/desconocidas y de correlación visible en Network bajo Production. Una revisión de prompt o pruebas con mocks no acreditan esas ejecuciones.

Distinguir éxito vacío, error HTTP, success=false, respuesta incompatible y cancelación. Mostrar errors[].UserMessage funcional, conservar errors[].Code y meta.RequestId y usar un mensaje seguro de respaldo si el cuerpo falta. No decidir comportamiento por comparación de textos de message. No registrar ni mostrar excepciones crudas, SQL sensible, rutas, stack traces, tokens, passwords, connection strings o contenido documental. El diagnóstico técnico seguro sirve a soporte; no prometer salida automática en Console.

Reutilizar componentes, estado y normalizadores del módulo. Conservar trabajos ajenos y contratos públicos del detalle y alta. Cambios en controles compartidos deben ser compatibles u opt-in y verificarse sobre sus consumidores. No crear mocks de producción ni identidades a partir de texto.

## DOCUMENTACIÓN, VERIFICACIÓN Y ENTREGA

Ubicar la documentación del componente dentro del propio workspace React y actualizarla con el cambio, contratos consumidos, decisiones, pruebas y límites. Si hay SCRUM asignado, crear su carpeta técnica propia según convenciones locales y enlazar la documentación previa sin acumular tickets distintos en la implementación original ni reescribir evidencias históricas. No inventar un ticket.

Documentar componentes/hooks/funciones afectados, parámetros, retornos, estados y errores reales, así como flujos y diagramas que correspondan al cambio. Mantener documentación y evidencia junto al proyecto frontend según sus instrucciones locales; no exigir herramientas, rutas o archivos que no existan allí.

Leer package.json y la configuración de pruebas del workspace. Ejecutar pruebas unitarias/componentes focales de los archivos afectados, build con el script local y recorrido de navegador cuando exista el entorno autorizado. Usar los comandos reales del proyecto; por ejemplo, npm test -- --run <archivos> y npm run build si esos scripts están declarados. Adaptar la invocación a la shell. No instalar dependencias ni crear scripts de validación solo para suplir convenciones inexistentes.

Registrar comandos efectivamente ejecutados, resultados, omisiones y bloqueos, junto con versión/commit frontend y versión del servicio integrada cuando estén disponibles. Ejemplos y fixtures incluidos en el prompt no son capturas reales. Las pruebas con mocks no acreditan funcionamiento del servidor. No declarar aceptación de integración solo por build ni por una revisión textual.

Entregar archivos cambiados, comportamiento final, contratos utilizados, pruebas/evidencia y pendientes. Conservar autonomía entre documento de instrucciones e implementación: este prompt no acredita que el código o las pruebas ya estén realizados.
