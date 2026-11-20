# Prompt FE-05 — Concurrencia, selección explícita y accesibilidad

Fecha: 2026-11-06. Estado: instrucciones autocontenidas para implementar en React; sin SCRUM asignado ni ejecución de aceptación acreditada. Este archivo incluye los contratos y criterios necesarios para su responsabilidad y puede utilizarse individualmente.

Actualización de contrato: 2026-11-18, contrastada con la implementación backend de SCRUM-495. No asigna SCRUM al trabajo React ni acredita su integración o aceptación. Los ejemplos JSON siguen siendo ilustrativos.

## ROL Y ENTORNO DE TRABAJO

Actúa como arquitecto frontend y desarrollador senior React/TypeScript en el workspace React donde se ejecute este prompt. Lee sus AGENTS.md, package.json, convenciones, configuración de pruebas y documentación local. Todas las rutas de código mencionadas son relativas a ese workspace; localizar los símbolos por nombre si cambiaron de carpeta. Registrar la rama/commit y preservar trabajo ajeno.

## OBJETIVO Y ALCANCE

Completar y verificar las garantías transversales de búsqueda, relaciones, detalle y copia frente a concurrencia, teclado, foco y cambios de contexto. Corregir brechas sobre los mecanismos existentes; no crear un segundo hook de búsqueda, estado de relaciones o normalizador paralelo.

## INSPECCIÓN LOCAL Y PRECONDICIONES

En el workspace localizar AppInputTags y sus tests; servicio/hook de autocomplete de radicados; RadicacionForm y reset; ConsultaPreviaRadicadoWorkbench/openDetail; servicio/mapper/overlay de detalle; useCopiarDatosRadicado y su operationId/snapshot; contexto de sesión y claves de caché.

La tarea puede revisar recorridos disponibles mientras otros se integran. Para declarar el conjunto aceptado deben estar conectados el autocomplete, selección/eliminación, detalle y copia con contratos reales de los servicios. Las garantías se incorporan desde el inicio de cada recorrido, no solo al final.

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

## OTRAS FRONTERAS DE CONSUMO

Detalle: GET /api/radicacion/consulta-previa/{radicado}/detalle?idPlantilla=...&tipo=... devuelve data con Radicado, IdRadicado, IdPlantilla, Tipo, Campos y RequestId, además de metadatos/capacidades existentes. Campos es lista de NombreCampo, NombreCanonico, Etiqueta, Valor, TipoDato, Orden, Destacado y Visible. Conservar el contrato actual y la normalización local; no reinterpretarlo como data.campos diccionario.

Copia: POST /api/radicacion/consulta-previa/copiar-datos prepara un preview de lectura con RadicadoOrigen, IdPlantillaOrigen, IdPlantillaDestino, TipoDestino, Modo, Campos, CamposNoMapeados, RequiereConfirmacionSobrescritura y RequestId. El request incluye radicadoOrigen, idPlantillaOrigen, idPlantillaDestino, tipoDestino, modo y camposDestinoActuales. Cada campo puede tener Referencia con Rol/Tipo/Id/NombreCampoIdDestino. Revisar el normalizador existente y exigir cuerpos reales de la versión integrada, sin crear otro contrato ni deducir IDs.

El alta conserva radicadoRelacionados con consecutivoRelacionadohijo, idregistroradicadohijo e idplantillahijo, y personas tipadas Destinatario.id_Remit_Dest_Int/Remitente.id_Dest_Ext. Las pruebas de concurrencia no requieren emitir altas reales para verificar esos mappers.

## TAREAS Y GARANTÍAS

1. Identificar propietario único de timer, request, resultados, relaciones, detalle y preview, y sus eventos de invalidación: texto, selección, plantilla, dirección, sesión, reset, cierre y desmontaje.
2. Utilizar AbortSignal cuando se soporte y generación/operationId asociada al contexto. Una respuesta anterior no modifica datos, loading o error de una operación nueva aunque la cancelación llegue tarde.
3. Mantener una sola capa de debounce de 300 ms, validar texto/contexto y cancelar pendientes al seleccionar. No consultar con entrada bloqueada.
4. Si existe caché, incluir sesión/contexto pertinente, idPlantilla, tipo y texto normalizado en la clave y limpiarla/invalidarla al cambiar contexto. No agregar caché solo para esta tarea.
5. Corregir la selección automática por coincidencia textual de Enter si existe en AppInputTags: allowCustomValue=false por sí solo no impide ese recorrido. Distinguir onSearch de onSelectOption y requerir una opción activa vigente con identidad completa.
6. Conservar click, navegación de flechas y Enter sobre opción activa. Pegar, blur, texto libre o Enter sin selección no generan relación ni envían el formulario accidentalmente.
7. Mantener nombres accesibles del campo, opciones, estados de consulta, acciones de quitar, indicador de modalidad y Ver detalle. Asociar instrucciones/errores al control mediante los mecanismos accesibles locales.
8. Separar readOnly de disabled para permitir retirar relaciones con entrada bloqueada. Mantener restricciones de submit/permisos y verificar eliminación individual/todos.
9. Resolver foco de forma predecible al seleccionar, eliminar, abrir/cerrar detalle y reintentar. Permitir consultar asunto completo mediante Ver detalle con teclado, no solo tooltip de mouse.
10. Proteger detalle A→B y cierre en vuelo. No mostrar un documento anterior ni perder relación al fallar su lectura; el detalle confirmado vigente tiene prioridad frente al listado.
11. Proteger preview de copia contra cambios de snapshot, plantilla, persona o selección antes de confirmar. Nombre e ID se aplican juntos o no se aplican; un preview viejo no sobrescribe el formulario.
12. Reutilizar la modalidad calculada existente. Con relaciones prevalece Relacionado; quitar la última mantiene Anexo si hay expediente válido o Nuevo si no hay vínculos. No cambiar interna/externa.
13. Verificar la decisión funcional vigente sobre acceso a acumulación y cambio de plantilla con vínculos confirmados. La capacidad append interna y la cancelación no determinan esas decisiones; si no están cerradas, registrar el caso y continuar escenarios independientes.
14. Verificar regresión de otros consumidores de AppInputTags ante extensiones de renderer/eventos. Mantener cambios compatibles u opt-in y evitar modificaciones globales para satisfacer un solo recorrido.

## PRUEBAS Y CRITERIOS DE ACEPTACIÓN

- Timers controlados y promesas en orden inverso: A después de B, reset/desmontaje/cierre en vuelo, selección durante búsqueda, eliminación de última relación y cambio de sesión/plantilla/dirección.
- Observar que solo el contexto vigente modifica datos/loading/error y que cancelación no genera error funcional.
- Interceptar requests al escribir: no query/autocomplete de campos de Consulta Previa, no GET de detalle ni operaciones persistentes implícitas.
- Teclado y foco: Tab, flechas, Enter con/sin opción activa, Escape, quitar uno/todos y abrir/cerrar/reintentar detalle. Las opciones deben conservar identidad, no solo texto.
- Asunto largo en móvil/escritorio, null y día civil sin cambios por zona horaria; campo readOnly con acciones accesibles.
- Detalle con respuestas invertidas y null confirmado no restaura un valor viejo u oculto; error de detalle conserva relación.
- Copia con snapshot modificado o contexto obsoleto no aplica; nombre/ID se conservan juntos hasta el request.
- Revisar tests del indicador observando etiqueta asociada y estado real, sin alterar UI para satisfacer un selector incorrecto. Las pruebas excluidas por filtro no cuentan como ejecutadas.
- Ejecutar pruebas unitarias/componentes y recorrido de navegador con contratos reales cuando esté disponible. Un snapshot DOM no acredita accesibilidad completa y los mocks no certifican servicio.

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
