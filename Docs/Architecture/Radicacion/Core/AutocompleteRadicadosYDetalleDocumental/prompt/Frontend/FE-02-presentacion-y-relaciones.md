# Prompt FE-02 — Presentación y administración de relaciones

Fecha: 2026-11-06. Estado: instrucciones autocontenidas para implementar en React; sin SCRUM asignado ni ejecución de aceptación acreditada. Este archivo incluye los contratos y criterios necesarios para su responsabilidad y puede utilizarse individualmente.

Actualización de contrato: 2026-11-18, contrastada con la implementación backend de SCRUM-495. No asigna SCRUM al trabajo React ni acredita su integración o aceptación. Los ejemplos JSON siguen siendo ilustrativos.

## ROL Y ENTORNO DE TRABAJO

Actúa como arquitecto frontend y desarrollador senior React/TypeScript en el workspace React donde se ejecute este prompt. Lee sus AGENTS.md, package.json, convenciones, configuración de pruebas y documentación local. Todas las rutas de código mencionadas son relativas a ese workspace; localizar los símbolos por nombre si cambiaron de carpeta. Registrar la rama/commit y preservar trabajo ajeno.

## OBJETIVO Y ALCANCE

Mostrar sugerencias con contexto documental y administrar relaciones confirmadas conservando IDs, bloqueo y modalidad calculada. Reutilizar AppInputTags, el estado canónico y los mappers existentes. El transporte de búsqueda se comparte con el módulo vigente; no crear otra búsqueda ni otro gestor de relaciones.

## INSPECCIÓN LOCAL

Localizar en src/modules/radicacion RadicacionForm.tsx, RadicacionTabs.tsx, consultaPreviaRadicacionForm.mapper.ts, useConsultaPreviaRadicado.ts, ConsultaPreviaRadicadoWorkbench.tsx, radicacionRegistroRequest.mapper.ts y useRadicacionFormReset.ts. Revisar AppInputTags en src/app/Components/UI y sus pruebas.

Verificar el estado real del workspace: hay capacidad de replace/append en helpers, modalidad calculada mediante resolveModalidadRadicacion y bloqueo derivado de la lista de relaciones. No reincorporar los checkboxes manuales Nuevo/Relacionar. AppInputTags admite selección simple/múltiple, opciones con metadata, onSelectOption, onRemoveTag, onRemoveAll e inputReadOnly; verificar qué está conectado actualmente al campo.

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

## REPRESENTACIÓN DE UNA RELACIÓN

radicadoRelacionados contiene selecciones confirmadas, por ejemplo:
~~~json
{
  "value": "2600496700123",
  "label": "2600496700123",
  "radicado": "2600496700123",
  "idRadicado": 123,
  "idPlantilla": 67
}
~~~

Mantener también el contexto de la selección necesario para detalle, incluido tipo. Puede almacenarse en estado interno tipado sin ampliar el contrato público de relacionados del alta. Los strings que usa AppInputTags representan consecutivos; no sustituyen los objetos de identidad ni permiten reconstruir IDs desde el texto.

En el request de alta existente, el mapper conserva consecutivoRelacionadohijo, idregistroradicadohijo e idplantillahijo. Verificar que corresponden al consecutivo, idRadicado e idPlantilla seleccionados.

## TAREAS

1. Conectar AppInputTags a radicadoRelacionados, reutilizando la misma operación canónica de selección para autocomplete y Consulta Previa. Evitar estados duplicados que diverjan por actualizaciones programáticas.
2. Renderizar cada sugerencia con consecutivo destacado, asunto de máximo dos líneas con elipsis según ancho disponible, remitente y fecha. Conservar asunto completo en datos; no recortar por una cantidad fija de caracteres.
3. Mostrar null como Sin asunto, Remitente no disponible y Fecha no disponible; no enviar esos textos como valores reales. Mostrar fecha civil DD/MM/YYYY sin conversión UTC y texto escapado, no HTML.
4. Si falta un renderer adecuado, extender el control con una opción compatible u opt-in, conservando sus labels string y consumidores actuales.
5. Confirmar solo una opción vigente con IDs válidos. Guardar identidad, cerrar sugerencias y aplicar readOnly con apariencia gris mientras queden relaciones. No consultar con el campo bloqueado.
6. Separar inputReadOnly de disabled: la entrada bloqueada sigue permitiendo retirar vínculos si el formulario no está deshabilitado por submit/permisos.
7. Conectar eliminación individual/todos. Quitar una mantiene las restantes y su bloqueo; quitar la última vacía/habilita Buscar Radicado, cancela pendientes y actualiza el estado de detalle de forma coherente.
8. Reutilizar resolveModalidadRadicacion en pantalla/request: con relaciones, Relacionado (código 3); sin relaciones y con expediente válido, Anexo (2); sin ambos, Nuevo (1). Puede mostrarse Relacionado con expediente cuando coexistan. No alterar TipoRadicado interna/externa.
9. Conservar el expediente independiente al eliminar radicados y ambos IDs hasta el request final del alta. Seleccionar solo modifica el borrador, sin persistir relaciones.
10. Habilitar Ver detalle sobre una relación vigente usando GET /api/radicacion/consulta-previa/{radicado}/detalle?idPlantilla=...&tipo=..., con consecutivo/plantilla/dirección de esa selección. Reutilizar la normalización y componente locales del detalle; no hacer obligatoria su lectura para relacionar/radicar ni quitar la relación si el GET falla.
11. Mantener reset completo y la política acreditada de cambio de contexto; una respuesta vieja no puede restaurar relaciones después de limpiar.

## DECISIONES FUNCIONALES QUE DEBEN CERRARSE

El modelo admite varias relaciones, pero el workbench puede iniciar en replace sin exponer append. Acreditar en el workspace el acceso visible existente para agregar otra relación. Si falta, presentar una propuesta concreta de acceso a acumulación conservando el bloqueo acordado y cerrar esa decisión antes de cambiar la interacción dependiente; no asumir selección única, desbloqueo automático o un botón nuevo. Continuar las tareas independientes.

Definir también qué ocurre al cambiar plantilla con relaciones confirmadas. Cancelar sugerencias no decide por sí solo conservar o eliminar vínculos. No trasladar relaciones silenciosamente a otro contexto.

## PRUEBAS Y CRITERIOS DE ACEPTACIÓN

- Sugerencias con asunto corto/largo en móvil y escritorio, null y fechas civiles sin cambio de día por zona horaria.
- Selección por click/teclado conserva identidad completa y produce el mismo estado que Consulta Previa.
- Texto, pegado, blur y Enter sin opción activa no relacionan, aunque el texto coincida exactamente con una opción.
- Varias relaciones, retirar una, retirar la última y quitar todas: lista, texto, foco, bloqueo y modalidad coherentes.
- Conservar expediente al quitar relaciones y observar Anexo; sin expediente observar Nuevo; interna/externa intacta.
- Request final del alta mantiene los IDs de cada relación, sin convertir etiquetas o valores auxiliares en identidad.
- Probar replace con confirmación vigente y acumulación desde el acceso funcional que se acuerde.
- Ver detalle mantiene selección ante error y conserva contexto de identidad; reset/cambio de contexto invalida solicitudes antiguas.
- Si un test del indicador espera la palabra Modalidad dentro de un nodo que solo contiene Nuevo, revisar la etiqueta asociada mediante aria-labelledby y el comportamiento real; no alterar la UI para satisfacer un selector incorrecto.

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
