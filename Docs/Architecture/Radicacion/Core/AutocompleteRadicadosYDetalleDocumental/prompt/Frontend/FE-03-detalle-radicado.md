# Prompt FE-03 — Consulta y presentación del detalle existente

Fecha: 2026-11-06. Estado: instrucciones autocontenidas para implementar en React; sin SCRUM asignado ni ejecución de aceptación acreditada. Este archivo incluye los contratos y criterios necesarios para su responsabilidad y puede utilizarse individualmente.

## ROL Y ENTORNO DE TRABAJO

Actúa como arquitecto frontend y desarrollador senior React/TypeScript en el workspace React donde se ejecute este prompt. Lee sus AGENTS.md, package.json, convenciones, configuración de pruebas y documentación local. Todas las rutas de código mencionadas son relativas a ese workspace; localizar los símbolos por nombre si cambiaron de carpeta. Registrar la rama/commit y preservar trabajo ajeno.

## OBJETIVO Y ALCANCE

Incorporar Ver detalle del radicado seleccionado y corregir su interpretación/presentación en React. Conservar el contrato público de la API; normalizar Campos como lista y dar prioridad al detalle vigente sobre valores anteriores del listado.

## INSPECCIÓN LOCAL Y CONDICIONES DE INTEGRACIÓN

En src/modules/radicacion localizar consultaPreviaRadicado.service.ts, consultaPreviaRadicado.types.ts, consultaPreviaRadicado.mapper.ts, ConsultaPreviaRadicadoDetalleOverlay.tsx, ConsultaPreviaRadicadoWorkbench.tsx, useConsultaPreviaRadicadoActions.ts y los componentes de selección/relaciones.

Inspeccionar usos reales de las funciones antes de modificarlas. La función antigua consultaPreviaRadicadoToRadicacionFormValues puede existir solo para pruebas; la copia activa tiene su propio preview y adaptador. Esta tarea corrige detalle, no resuelve por sí sola IDs cruzados de copia.

Se requiere que el servicio entregue el documento desde su tabla real manteniendo el contrato descrito aquí. Obtener respuestas HTTP reales de la versión integrada; si falta la corrección servidor, registrar el caso y continuar trabajo independiente sin simular éxito de producción.

## CONTRATO HTTP EXISTENTE

GET /api/radicacion/consulta-previa/{radicado}/detalle?idPlantilla={idPlantilla}&tipo={tipo}

radicado es el consecutivo completo string y se codifica en URL. idPlantilla procede de la relación seleccionada, tipo es dirección entrante/saliente de ese documento. No deducirlos del trámite, del nombre de una tabla o de la modalidad. Este GET no exige un query previo de Consulta Previa.

Ejemplo ilustrativo de éxito:
~~~json
{
  "success": true,
  "message": "Consulta realizada.",
  "data": {
    "Radicado": "2600496700123",
    "IdRadicado": 123,
    "IdPlantilla": 67,
    "Tipo": "entrante",
    "NombrePlantilla": "Plantilla de ejemplo",
    "Campos": [
      {
        "NombreCampo": "ASUNTO",
        "NombreCanonico": "asunto",
        "Etiqueta": "Asunto del documento",
        "Valor": "Solicitud de certificación laboral para trámite bancario",
        "TipoDato": "text",
        "Orden": 7,
        "Destacado": true,
        "Visible": true
      }
    ],
    "AccionesDisponibles": {
      "PuedeVerDocumentos": true,
      "PuedeCopiarDatos": true,
      "PuedeAnexarExpediente": true,
      "PuedeRelacionar": true
    },
    "RequestId": "ejemplo-detalle-001"
  },
  "meta": {
    "Status": "ok",
    "RequestId": "ejemplo-detalle-001",
    "ResponseVersion": "1.0"
  },
  "errors": []
}
~~~

La envoltura conserva success/message/data/meta/errors. Dentro de data los nombres son PascalCase: Radicado, IdRadicado, IdPlantilla, Tipo, NombrePlantilla, Campos, AccionesDisponibles y RequestId. IdRadicado puede ser nullable según el contrato existente; no reemplazar un ID válido de la selección por cero ni inventar uno si falta. Cuando esté presente, contrastarlo con el documento seleccionado.

Campos es una lista, no un diccionario. Cada elemento conserva NombreCampo, NombreCanonico, Etiqueta, Valor, TipoDato, Orden, Destacado y Visible. Valor puede ser null, texto, número, booleano u otro JSON permitido por el contrato existente; preservar su tipo y usar el formateador apropiado. El ejemplo muestra un campo; el servicio puede devolver más. AccionesDisponibles expresa las capacidades existentes y no autoriza acciones adicionales.

meta puede contener otras propiedades del tipo compartido, manteniendo su casing. Los errores funcionales preservan el cuerpo existente con errors[].Code/UserMessage y meta.RequestId; tratar HTTP 400/404/500 y otros fallos según el cliente actual. Los 401/403 pueden carecer de cuerpo.

NombrePlantilla puede ser una etiqueta genérica; nunca usarlo para resolver identidad o inferir tabla. No modificar nombres JSON ni exigir camelCase al servidor para compensar un tipo frontend incorrecto.

## TAREAS

1. Definir un tipo de transporte fiel y un adaptador de frontera único para esta respuesta, conservando metadatos y null explícitos. No convertir globalmente respuestas HTTP ni reutilizar los DTOs de autocomplete o copia.
2. Corregir los consumidores activos que expanden Campos como objeto o leen únicamente campos minúscula. No producir claves numéricas como 0/1 para nombres de campos.
3. Renderizar por Etiqueta, Orden, TipoDato, Visible y Destacado, usando NombreCanonico para identificación semántica. No ordenar todo alfabéticamente ni mostrar un índice como etiqueta.
4. Cuando exista detalle confirmado de la identidad vigente, sus valores tienen prioridad frente al listado. Antes de cargar puede usarse representación provisional; null confirmado no debe recuperar silenciosamente un dato anterior.
5. No revelar campos omitidos u ocultos reconstruyéndolos desde row.raw. Identificar duplicados de nombre canónico y tratarlos de forma determinista acreditada, sin perder datos por spread accidental.
6. Incorporar Ver detalle desde la selección/relación vigente reutilizando servicio y componente. Mantener identidad y contexto aunque se requiera un adaptador de fila tipado para el componente existente.
7. Mostrar asunto completo, con texto escapado y sin truncado de la lista de sugerencias. El asunto es un campo fijo visible en la estructura conocida; comprobar el contrato real sin inventar una ampliación de visibilidad.
8. Manejar loading, error, reintento y cierre independientemente de la búsqueda/relación. Si falla el detalle, conservar vínculo y permitir reintentar; su lectura no se vuelve requisito para radicar.
9. Cancelar y descartar respuestas al cambiar selección, cerrar, resetear o desmontar. Comprobar consecutivo, plantilla, dirección y, cuando venga, ID contra la selección vigente.
10. Mantener las acciones ya disponibles del detalle y su autorización actual. Solicitar Ver detalle no persiste relaciones ni ejecuta query o copia automáticamente.

## EJEMPLO DE PRIORIDAD

Listado: asunto = Solicitud de certificación.
Detalle confirmado del mismo documento: asunto = Solicitud de certificación laboral para trámite bancario.

Debe mostrarse el segundo valor con su etiqueta/configuración. Si el detalle confirmado entrega null para un campo, representar su ausencia según UI; no recuperar el texto anterior del listado.

## PRUEBAS Y CRITERIOS DE ACEPTACIÓN

- Fixture fiel a PascalCase y Campos lista; metadatos, orden, valores de tipos diferentes, null explícito, Visible y Destacado correctos.
- Diferencias entre listado/detalle y ejemplo anterior: gana el detalle vigente.
- Campos ocultos/omitidos no reaparecen desde la fila y los nombres canónicos no se sustituyen por índices.
- Ver detalle funciona con teclado y mouse, carga completo el asunto y no necesita query previo.
- Identidad A→B con respuestas invertidas, cierre/reset en vuelo y reintento no presentan un documento anterior.
- Un fallo no elimina la relación ni exige nueva selección para continuar el flujo permitido.
- El tipo nullable existente no fuerza un cambio de contrato servidor ni fabrica IDs.
- Verificar los mappers, overlay/workbench y el recorrido integrado con respuestas reales del servicio; los fixtures aislados no certifican el endpoint.

## RESTRICCIONES Y TRATAMIENTO DE ERRORES

Tipo: frontend. Cambiar únicamente React/TypeScript y documentación local de esta responsabilidad. Mantener tipos estrictos, clientes HTTP, autenticación y helpers existentes. Las APIs son fronteras de consumo: cualquier corrección servidor necesaria se comunica mediante contrato, caso reproducible y respuesta HTTP, sin editar servidor desde esta implementación.

Distinguir éxito vacío, error HTTP, success=false, respuesta incompatible y cancelación. Mostrar errors[].UserMessage funcional, conservar errors[].Code y meta.RequestId y usar un mensaje seguro de respaldo si el cuerpo falta. No decidir comportamiento por comparación de textos de message. No registrar ni mostrar excepciones crudas, SQL sensible, rutas, stack traces, tokens, passwords, connection strings o contenido documental. El diagnóstico técnico seguro sirve a soporte; no prometer salida automática en Console.

Reutilizar componentes, estado y normalizadores del módulo. Conservar trabajos ajenos y contratos públicos del detalle y alta. Cambios en controles compartidos deben ser compatibles u opt-in y verificarse sobre sus consumidores. No crear mocks de producción ni identidades a partir de texto.

## DOCUMENTACIÓN, VERIFICACIÓN Y ENTREGA

Ubicar la documentación del componente dentro del propio workspace React y actualizarla con el cambio, contratos consumidos, decisiones, pruebas y límites. Si hay SCRUM asignado, crear su carpeta técnica propia según convenciones locales y enlazar la documentación previa sin acumular tickets distintos en la implementación original ni reescribir evidencias históricas. No inventar un ticket.

Documentar componentes/hooks/funciones afectados, parámetros, retornos, estados y errores reales, así como flujos y diagramas que correspondan al cambio. Mantener documentación y evidencia junto al proyecto frontend según sus instrucciones locales; no exigir herramientas, rutas o archivos que no existan allí.

Leer package.json y la configuración de pruebas del workspace. Ejecutar pruebas unitarias/componentes focales de los archivos afectados, build con el script local y recorrido de navegador cuando exista el entorno autorizado. Usar los comandos reales del proyecto; por ejemplo, npm test -- --run <archivos> y npm run build si esos scripts están declarados. Adaptar la invocación a la shell. No instalar dependencias ni crear scripts de validación solo para suplir convenciones inexistentes.

Registrar comandos efectivamente ejecutados, resultados, omisiones y bloqueos, junto con versión/commit frontend y versión del servicio integrada cuando estén disponibles. Ejemplos y fixtures incluidos en el prompt no son capturas reales. Las pruebas con mocks no acreditan funcionamiento del servidor. No declarar aceptación de integración solo por build ni por una revisión textual.

Entregar archivos cambiados, comportamiento final, contratos utilizados, pruebas/evidencia y pendientes. Conservar autonomía entre documento de instrucciones e implementación: este prompt no acredita que el código o las pruebas ya estén realizados.
