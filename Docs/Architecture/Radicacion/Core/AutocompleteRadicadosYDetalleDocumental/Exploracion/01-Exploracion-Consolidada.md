# Exploración de autocomplete de radicados y detalle documental

Fecha: 2026-11-06. Estado: exploración consolidada para definir la implementación. No se ha asignado un SCRUM a esta exploración.

El objetivo es buscar un radicado existente desde el campo Buscar Radicado, reconocerlo con información documental y relacionarlo con una nueva radicación. La exploración identificó una dependencia fija de rad_gestion en Consulta Previa que afecta búsquedas, detalle y acciones cuando la tabla real de la plantilla es diferente.

La propuesta consolidada comprende una API nueva de autocomplete independiente de Consulta Previa, la corrección de la resolución documental en las APIs existentes y ajustes de estado, modalidad y presentación en React. La API de detalle existente podrá reutilizarse después de corregir su resolución de tabla y su consumo frontend. Se incorpora expresamente al alcance la corrección de identidades de remitente/destinatario al copiar datos, incluida la propagación del nombre con ID cruzado identificada en la sección 6.5.

Decisiones posteriores consolidadas: buscar solo en la tabla de la plantilla seleccionada para radicación, resuelta por backend a partir de idPlantilla; definir un contrato nuevo para autocomplete y conservar el contrato público del detalle existente. Se documentan en el [contrato nuevo de autocomplete v1](02-Contrato-Autocomplete-Radicados.md) y la [guía de integración frontend](03-Guia-Integracion-Frontend.md). Son diseño para los futuros prompts, no implementación ni pruebas ejecutadas.

## 1 Alcance y estado de las conclusiones

Se distinguen tres niveles para conservar la intención del requerimiento:

| Nivel | Significado |
|---|---|
| Confirmado en código | Comportamiento identificado por inspección de los archivos enlazados. |
| Requisito o aclaración del usuario | Comportamiento solicitado, aclaración expresa sobre habilitación para relacionar y decisiones de presentación consolidadas en esta conversación. |
| Recomendación o pendiente | Decisión técnica propuesta que debe cerrarse en diseño; no se presenta como requisito ya aprobado. |

La revisión corresponde al código local de React en D:/imagenesda/React/DocuArchiCore.react y a los repositorios backend en D:/imagenesda/GestorDocumental/DocuArchiCore. El workspace inicial de la conversación fue el repositorio legacy DocuArchiNet; el formulario moderno y las APIs examinadas están en los repositorios hermanos indicados.

No se ejecutaron APIs autenticadas, consultas de base de datos, E2E, carga ni integración HTTP/backend durante esta exploración. Se ejecutó un arnés diagnóstico local con datos sintéticos sobre mappers React, con tres casos y seis aserciones satisfactorias; alcance y evidencia en 6.5. En la revisión posterior del control existente se ejecutaron pruebas unitarias focales: 63 aprobadas en dos archivos de mappers y, por separado, una aprobada/una fallida en dos casos de formulario seleccionados; resultado y limitaciones en 10.6. No se modificó código de aplicación. Estas comprobaciones acreditan únicamente el recorrido local descrito, no la versión desplegada ni el caso concreto del usuario o el número de afectados. Las pruebas históricas citadas se distinguen de estas ejecuciones.

## 2 Requerimiento funcional original

### 2.1 Búsqueda y selección

Implementar autocomplete para Buscar Radicado en RadicacionForm. El usuario escribe parte del consecutivo, selecciona una sugerencia y la relaciona con la nueva radicación.

El autocomplete debe usar una API específica:

~~~http
POST /api/radicacion/radicados/autocomplete
~~~

Request original:

~~~json
{
  "texto": "2600",
  "tipo": "entrante",
  "limite": 10
}
~~~

Respuesta de éxito original:

~~~json
{
  "success": true,
  "data": {
    "items": [
      {
        "idRadicado": 123,
        "idPlantilla": 67,
        "radicado": "2600496700123",
        "label": "2600496700123"
      }
    ],
    "hasMore": false
  }
}
~~~

Los valores del ejemplo son ilustrativos. No representan registros verificados ni fixtures autorizados para modificar.

El JSON anterior se conserva como requerimiento original. El [contrato v1 posterior](02-Contrato-Autocomplete-Radicados.md) añade idPlantilla obligatorio y los campos de contexto acordados, y adopta AppResponses. Es la referencia compartida para los prompts backend y frontend de 12.1 que intervienen en ese contrato.

La búsqueda debe ser por coincidencia parcial de consecutivo. Debe validar un mínimo de dos caracteres y limitar resultados entre uno y veinte. La API debe ser de lectura y no crear relaciones, consumir consecutivos o modificar documentos.

No debe reutilizar POST /api/radicacion/consulta-previa/query ni el autocomplete de campos de Consulta Previa: CONSECUTIVO_RADICADO puede no estar habilitado como campo consultable de la plantilla.

### 2.2 Comportamiento del formulario

Aplicar debounce de 300 ms y no consultar con menos de dos caracteres. Mostrar loading, Sin coincidencias y error funcional. Al seleccionar una sugerencia, guardar en radicadoRelacionados:

~~~json
{
  "value": "2600496700123",
  "label": "2600496700123",
  "radicado": "2600496700123",
  "idRadicado": 123,
  "idPlantilla": 67
}
~~~

El consecutivo debe copiarse a Buscar Radicado, la modalidad calculada debe pasar a Relacionado y el campo debe quedar readOnly con apariencia gris. Escribir, pegar, presionar Enter sin seleccionar o perder el foco no debe convertir texto libre en una relación válida.

Relacionar radicado desde Consulta Previa debe llenar y bloquear el mismo campo. Al limpiar el formulario o eliminar la última relación debe habilitarse nuevamente.

## 3 Aclaraciones del usuario y decisiones de experiencia

### 3.1 Habilitación para relacionar

El usuario aclaró que no existe una política adicional de acceso por registro para este caso: si puede relacionar desde Consulta Previa, la misma habilitación aplica al autocomplete.

La implementación debe mantener esa habilitación y el contexto autenticado existente, sin inventar filtros de propietario o una política nueva de autorización documental. Los claims y las reglas existentes de acciones backend deben respetarse donde ya apliquen. Esta aclaración no elimina la validación de identidad, la separación entre contextos autenticados ni los permisos existentes.

### 3.2 Campos de búsqueda y contexto visible

El criterio original de búsqueda es únicamente el consecutivo. El usuario señaló que ver solo ese número aporta poco contexto para reconocer el documento.

Se acuerda enriquecer las sugerencias con asunto, remitente y fecha de radicación. El consecutivo se presenta destacado; el tipo o nombre de plantilla se muestra cuando ayude a distinguir resultados, especialmente si la búsqueda abarca varias plantillas. Esta decisión amplía la información mostrada y mantiene la búsqueda únicamente por consecutivo.

Ejemplo ilustrativo:

~~~text
2600496700123                         06/11/2026
Solicitud de certificación laboral para realizar
trámite ante una entidad financiera…
Remitente: María Pérez · Entrante
~~~

| Dato | Función y presentación acordadas |
|---|---|
| Consecutivo | Identificación principal destacada, criterio de coincidencia parcial y valor seleccionado. |
| Asunto | Reconocer el contenido del documento; máximo dos líneas visibles. |
| Remitente | Distinguir documentos similares. |
| Fecha de radicación | Ubicar temporalmente el documento. |
| Tipo o nombre de plantilla | Distinguir el origen si la búsqueda abarca varias plantillas. |
| idRadicado e idPlantilla | Identidad para relacionar y consultar el detalle; no son el texto de búsqueda. |

Buscar también por asunto se planteó como ampliación posible, no como decisión tomada. Requiere ajustar explícitamente alcance, ayuda del campo, contrato y pruebas.

#### Longitud y presentación del asunto

El asunto ocupa como máximo dos líneas visibles en cada opción. Si el texto supera ese espacio, se muestran puntos suspensivos. El límite se aplica por líneas y ancho disponible, sin fijar una cantidad de caracteres para el recorte visual, de modo que se adapte a computador y móvil.

La API debe entregar el asunto completo; el recorte se realiza únicamente en la presentación de la lista. El texto completo se consulta mediante Ver detalle del radicado seleccionado. Esta regla visual no cambia los límites de almacenamiento del dominio ni define la longitud máxima del texto de búsqueda.

Al seleccionar, Buscar Radicado conserva el consecutivo y la relación guarda idRadicado e idPlantilla. Los campos de contexto sirven para reconocer la sugerencia y no reemplazan esa identidad.

### 3.3 Detalle del radicado

Se acuerda ofrecer Ver detalle sobre el radicado seleccionado para consultar información completa bajo demanda, incluido el asunto completo cuando se haya recortado visualmente en la sugerencia. El detalle complementa el contexto de la lista.

El requerimiento original relaciona al seleccionar. Añadir un paso obligatorio de previsualización y confirmación antes de relacionar sería una modificación funcional pendiente de decisión.

## 4 Hallazgos en React

| Hallazgo | Estado observado | Consecuencia |
|---|---|---|
| Buscar Radicado | Es un Input en RadicacionForm. [S01] | Falta implementar autocomplete y sus estados. |
| Relación desde Consulta Previa | applyConsultaPreviaRelacion llena radicadoRelacionados y copia los consecutivos; el formulario actual deriva la modalidad de los vínculos. [S01] | Compartir la actualización y el bloqueo con el nuevo autocomplete. |
| Identidad de la relación | buildConsultaPreviaRelacion conserva consecutivo, idRadicado e idPlantilla. [S02] | Existe una estructura aprovechable. |
| Varias relaciones | Mapper y hook admiten replace/append, pero el workbench inicia en replace y no expone un cambio visible de modo en el recorrido inspeccionado. [S01] [S02] [S35] | Integrar las capacidades existentes y concretar el acceso de usuario para acumular; no presentar append como interacción ya conectada. |
| Envío de la relación | buildRadicadoRelacionados transforma los IDs a los campos del request de alta. [S03] [S04] | Verificar su conservación de extremo a extremo. |
| Modalidad documental | La revisión posterior confirma resolveModalidadRadicacion compartido por UI/request, con TipoRadicado independiente y sin checkboxes manuales. [S01] [S03] | Reutilizar el cálculo y el indicador existentes; el hallazgo inicial de mezcla ya no describe este checkout. |
| Control reutilizable de etiquetas | AppInputTags admite modo simple/múltiple, selección, quitar uno/todos e inputReadOnly; Buscar Radicado aún usa Input. [S34] [S01] | Integrar el control existente con radicadoRelacionados y el endpoint nuevo; verificar compatibilidad de eventos y renderer. |
| Campos del detalle | El tipo frontend declara campos como diccionario y el mapper lo expande como objeto. [S10] [S11] | Normalizar la lista de campos del backend. |
| Limpieza | useRadicacionFormReset reinicia el formulario y otros estados. [S25] | Integrar limpieza de búsqueda, selección, loading y respuestas pendientes. |

La discrepancia de campos es un problema de consumo independiente de la tabla fija. El backend devuelve una lista con NombreCampo, NombreCanonico, Etiqueta, Valor, TipoDato, Orden, Destacado y Visible. [S19] Si React expande esa lista como diccionario, puede perder el mapeo semántico o mostrar información incompleta; la forma exacta del síntoma requiere una prueba de integración del contrato.

### 4.1 Alcance frontend aprobado: interpretación y prioridad del detalle

Se incorpora expresamente al alcance frontend corregir la interpretación y presentación del detalle existente. El contrato público del GET se conserva: la respuesta contiene data.Campos en PascalCase como lista, con los nombres actuales de cada elemento. React debe normalizar esa respuesta en la frontera del módulo y conservar nombre canónico, etiqueta, valor, tipo, orden, visibilidad y condición de destacado. No expandir la lista como diccionario ni aplicar al detalle el contrato nuevo del autocomplete. [S19] [S27]

El detalle confirmado para el documento vigente tiene prioridad sobre los datos anteriores del listado. El mapper actual consulta row[key] antes del dato del detalle; esa prioridad debe corregirse en frontend. [S11] Mientras carga, el listado puede aportar información provisional. Una vez recibido un detalle válido de la misma identidad, sus valores explícitos, incluido null, no se sustituyen silenciosamente por valores anteriores. No aplicar una respuesta correspondiente a otra selección ni usar campos ocultos del listado para eludir la visibilidad del detalle.

Ejemplo ilustrativo: si el listado contiene asunto «Solicitud de certificación» y el detalle devuelve «Solicitud de certificación laboral para trámite bancario», Ver detalle debe presentar el segundo valor completo con su etiqueta y configuración. El ejemplo explica la regla; no es una observación de un documento real ni una prueba ejecutada.

Modificar únicamente consumidores activos, verificando sus usos antes de editar. El renderer usa consultaPreviaRadicado.mapper.ts; del mapper anterior consultaPreviaRadicacionForm.mapper.ts solo se encontraron usos de su función de copia en pruebas. [S11] [S02] La copia activa tiene normalización propia mediante useCopiarDatosRadicado y RadicacionFormCopyAdapter. [S32] [S31] No ampliar el refactor a código histórico sin uso ni atribuir a esta corrección la solución del ID cruzado de 6.5.

La responsabilidad de este apartado es frontend. Backend mantiene como correcciones separadas la resolución de la tabla real del detalle y el origen semántico de IDs al copiar datos. La implementación futura debe probar el JSON real, metadatos de los campos, prioridad del detalle, null explícito y cambios de selección, sin cambiar ruta, parámetros ni estructura pública del detalle. Véase la [guía frontend](03-Guia-Integracion-Frontend.md).

## 5 API de detalle existente y sus consumidores

### 5.1 Ruta y contrato actuales

~~~http
GET /api/radicacion/consulta-previa/{radicado}/detalle?idPlantilla=67&tipo=entrante
~~~

La API recibe consecutivo, idPlantilla y tipo; no recibe el nombre de una tabla. Su controller usa autenticación y obtiene el contexto backend desde claims. [S12]

El contrato ConsultaPreviaRadicadoDetalleDto incluye Radicado, IdRadicado, IdPlantilla, Tipo, NombrePlantilla, Campos, AccionesDisponibles y RequestId con ese casing dentro de data. La API conserva los nombres del DTO al serializar. [S19] [S27] El servicio identifica como destacados los nombres canónicos radicado, fechaRadicacion, remitente, destinatario, asunto y expedienteRelacionado. La estructura incorpora asunto y otros campos fijos visibles; los configurables dependen de la configuración visible de la plantilla. [S13] [S28]

No requiere ejecutar previamente /consulta-previa/query. Reutilizar este GET al pedir Ver detalle no contradice la independencia del autocomplete, siempre que escribir no dispare búsquedas de Consulta Previa.

### 5.2 Consumo activo en React

~~~mermaid
flowchart TD
  A[Radicación en RadicacionTabs] --> B[ConsultaPreviaRadicadoWorkbench]
  B --> C[Acción detalle_radicado]
  C --> D[openDetail]
  D --> E[fetchConsultaPreviaDetalle]
  E --> F[GET detalle de Consulta Previa]
  F --> G[ConsultaPreviaRadicadoDetalleOverlay]
~~~

RadicacionTabs monta el workbench con la plantilla seleccionada. El workbench llama directamente a fetchConsultaPreviaDetalle al abrir el detalle. La función de servicio construye la ruta indicada y ejecuta el GET; el overlay presenta el resultado. [S05] [S06] [S07] [S09]

También existe obtenerDetalle en useConsultaPreviaRadicadoActions, exportado desde el módulo. La búsqueda realizada identifica su implementación, pero no acredita un uso activo adicional fuera del recorrido directo del workbench. [S08]

### 5.3 Consumidor interno del backend

CopiarDatosAsync, dentro de ConsultaPreviaRadicadoActionService, utiliza LoadOrigenDetalle y el mismo servicio de detalle para recuperar el documento origen antes de mapear campos hacia la plantilla destino. El defecto de tabla puede afectar esa preparación de copia aunque no se invoque directamente el GET. [S17]

El recorrido frontend activo de copia prepara y normaliza la respuesta de POST /api/radicacion/consulta-previa/copiar-datos mediante useCopiarDatosRadicado y la aplica con RadicacionFormCopyAdapter, invocado desde applyConsultaPreviaCopyPreview de RadicacionForm. [S32] [S31] [S01] La función consultaPreviaRadicadoToRadicacionFormValues del mapper anterior solo mostró referencias en sus pruebas durante esta inspección; no atribuirle el recorrido activo ni suponer que corregir su expansión de detail.campos resuelve las referencias especiales de la copia actual. [S02]

### 5.4 Diferencia entre acciones de formulario y APIs de persistencia

El recorrido React inspeccionado aplica Relacionar radicado y Anexar expediente al formulario mediante applyConsultaPreviaAction. Copiar datos tiene su flujo de preparación y previsualización. La existencia de APIs backend de anexar o relacionar no demuestra que esas acciones de formulario las invoquen automáticamente. [S05] [S01]

Distinguir ambos recorridos es necesario para no atribuir escrituras a la selección de una sugerencia ni ampliar el alcance observado.

## 6 Defecto de tabla fija en el backend

### 6.1 Causa confirmada

ConsultaPreviaRadicadoRepository declara TableName = "rad_gestion AS r". QueryRadicadosAsync utiliza esa tabla para los resultados y el conteo. GetDetalleRadicadoAsync utiliza la misma constante. idPlantilla filtra filas de rad_gestion; no resuelve otra tabla documental. [S14]

El autocomplete de Consulta Previa también declara una tabla fija y devuelve valores distintos, no identidades documentales completas. Su servicio depende de estructura y configuración de campos. [S15] [S16]

Por tanto, el origen de la búsqueda en la tabla equivocada está en backend. React ya transmite la plantilla al pedir detalle. El problema de interpretación de campos en React es adicional y tiene una corrección separada.

### 6.2 Alcance confirmado

| Operación | Dependencia observada | Consecuencia para documentos en otra tabla |
|---|---|---|
| Query de Consulta Previa | Resultados y COUNT sobre rad_gestion. [S14] | Puede omitir documentos existentes. |
| Detalle | Lectura sobre rad_gestion. [S14] | Puede devolver no encontrado. |
| Autocomplete de campos | Lectura sobre rad_gestion. [S15] | Puede omitir coincidencias. |
| Copiar datos | Servicio de detalle y referencias de origen. [S17] [S18] | Puede fallar al recuperar el origen o sus referencias. |
| Anexar expediente por API | GetRadicadoAsync y UPDATE rad_gestion explícito. [S18] | Puede rechazar el documento o no actualizar su tabla real. |
| Relacionar por API | Lectura de origen y destino mediante GetRadicadoAsync. [S18] | Puede rechazar documentos existentes en otras tablas. |

AnexarExpedienteAsync contiene una escritura fija además de las lecturas. La corrección debe revisar esa operación transaccional; cambiar solo el GET de detalle deja dependencias incorrectas.

No se ha demostrado una escritura sobre un documento ajeno ni pérdida de datos. El defecto confirmado es la selección de tabla fija en un modelo con tablas variables.

### 6.3 Confusión entre dirección y modalidad

Query y detalle filtran entrante/saliente convirtiéndolos a 1/2 y comparándolos con Tipo_radicado_plantilla. [S14] El alta actual calcula Nuevo = 1, Anexo = 2 y Relacionado = 3 como modalidad documental. [S22]

Se debe contrastar la semántica y el almacenamiento real de esas columnas. No se debe copiar la conversión de Consulta Previa al nuevo autocomplete sin resolver esta discrepancia. El análisis estático señala la inconsistencia potencial; no sustituye la validación del esquema y de registros de prueba autorizados.

### 6.4 Pruebas existentes que perpetúan la suposición

ConsultaPreviaRadicadoServiceTests contiene aserciones explícitas que esperan rad_gestion AS r, incluida Repository_GetDetalleRadicadoAsync_UsaQueryOptionsParametrosYWhitelist. [S24]

Esas pruebas verifican la implementación fija, no la selección correcta de una tabla por plantilla. Deben conservar sus garantías de parámetros y campos permitidos, sustituyendo la suposición por casos que demuestren dos plantillas en tablas distintas.

### 6.5 Alcance incorporado: identidad de destinatario y remitente al copiar datos

El usuario reporta que Copiar datos trae el nombre del destinatario con un ID incorrecto y solicita incluir su corrección en esta exploración. La revisión encontró una inconsistencia concreta entre la escritura del alta entrante y la lectura de referencias para el preview. Es independiente del defecto de tabla fija y de la interpretación de Campos en React.

| Dato semántico en el alta entrante inspeccionada | Columna física donde se escribe | Interpretación actual en la lectura de copia |
|---|---|---|
| Destinatario interno: request.Destinatario.id_Remit_Dest_Int | Destinatario_Externo_id_Dest_Ext | IdTerceroExterno, usado para el remitente. |
| Remitente externo: request.Remitente.id_Dest_Ext | Remit_Dest_Interno_id_Remit_Dest_Int | IdRemitenteInterno, usado para el destinatario. |

RegistroPlantillaBuilder y CamposRadicacionRequestMap conservan expresamente esa correspondencia física histórica del alta entrante. [S29] [S30] GetReferenciasEspecialesOrigenAsync interpreta las columnas por el significado aparente de sus nombres y las proyecta con los roles opuestos. [S18] No generalizar esa correspondencia a todas las plantillas o a saliente: acreditar el mapeo real por contexto antes de corregirlo.

El texto del destinatario llega de los campos del detalle; EnrichReferenciasEspecialesAsync adjunta por separado el ID leído. Su validación comprueba que ese número exista como interno activo, sin acreditar que sea el destinatario del documento origen. Si el número del remitente externo también existe como otro interno activo, puede adjuntar el ID cruzado al nombre correcto. [S13] [S17] React conserva referencia.id como value del selector y lo envía en Destinatario.id_Remit_Dest_Int al preparar el alta. [S31] [S03] La misma inversión exige revisar también el remitente externo.

La corrección queda dentro del alcance backend y frontend:

1. Resolver la tabla documental real y acreditar el origen semántico de cada ID según plantilla/dirección; corregir la lectura de referencias sin renombrar columnas históricas ni modificar el almacenamiento para ocultar el fallo.
2. Mantener coherencia entre documento origen, rol, tipo y referencia. No inferir IDs desde etiquetas ni usar igualdad textual del nombre como única validación de identidad. Distinguir ausencia/inactividad de una referencia de fallos técnicos de su consulta.
3. Revisar conjuntamente NombreCampoIdDestino y las listas de combinaciones permitidas en backend, normalizador y RadicacionFormCopyAdapter. Cambiar solo ese valor puede hacer que React omita la referencia; conservar la estructura pública de copiar-datos y verificar compatibilidad de sus valores con consumidores.
4. Aplicar nombre e ID de forma atómica en el formulario y preservar el ID hasta el request tipado del alta. Si falta referencia válida, no permitir que texto visible o un ID anterior se presenten como identidad confirmada. Definir el tratamiento compatible y probarlo, conservando preparación y confirmación de copia.
5. Probar almacenamiento, preview HTTP, normalización, selector y request final con IDs distintos por dominio y con colisión numérica entre externo e interno. Conservar contratos públicos del detalle y alta; cualquier cambio explícito del contrato o errores de copiar-datos exige diseño de compatibilidad y evidencia ERR-01..08.

Las pruebas de servicio existentes mockean IdRemitenteInterno y comprueban su propagación; la prueba del repositorio verifica presencia de columnas y parámetros, sin contrastar el significado contra el escritor del alta. [S24] El arnés E2E histórico también obtiene sus expectativas con la interpretación actual de columnas. [S33] Su inspección no demuestra que el defecto haya quedado cubierto ni se reporta aquí una nueva ejecución de esas suites.

Diagnóstico ejecutado desde el coordinador: `node .tmp/revision-destinatario-copia.cjs`. Se conservan el [resultado exacto](Evidencias/diagnostico-destinatario-copia.json) y la [copia exacta del arnés ejecutado](Evidencias/revision-destinatario-copia.cjs.txt), originalmente ubicado en .tmp. El arnés transpila y ejecuta en memoria los módulos React originales, lee del código C# las columnas de la proyección y no ejecuta SQL ni el servicio C#. El resultado registra hashes de las tres fuentes utilizadas.

| Caso sintético | Resultado observado |
|---|---|
| Destinatario esperado 7001; remitente externo 8002; preview con referencia cruzada 8002. | Conserva el nombre del destinatario y prepara request con id_Remit_Dest_Int=8002. |
| Mismo recorrido con referencia interna correcta 7001. | Prepara request con id_Remit_Dest_Int=7001. |
| Nombre sin referencia técnica. | El adaptador conserva texto; el mapper del request rechaza por identificador inválido. |

Se aprobaron seis aserciones sobre esos tres casos diagnósticos. La condición de que el número cruzado exista como interno activo se modela como entrada del preview, no se verificó en base de datos. No se consultó el consecutivo concreto del usuario, no se ejecutó una E2E y no se implementó la corrección; no convertir esta reproducción en evidencia de aceptación de la solución futura.

## 7 Identidad documental y resolución compartida propuesta

La validación actual de relacionados del alta consulta ra_registro_general_radicacion, resuelve la identidad y contrasta la fila del documento en su tabla real. Distingue ausencia, ambigüedad e incoherencia. [S20] [S21]

Este precedente es útil para consolidar un mecanismo compartido de resolución; no obliga a acoplar todos los consumidores a la clase concreta de registro del alta.

Origen de idPlantilla aprobado por el usuario: React lo obtiene de `plantilla.IdPlantillaRadicado`, del objeto de plantilla seleccionado que RadicacionTabs entrega a RadicacionForm y cuyo ID ya pasa al workbench de Consulta Previa. [S05] El autocomplete enviará ese valor vigente; backend lo validará en el contexto autenticado y consultará la configuración para resolver la tabla documental. El 67 de los ejemplos no es una constante ni un ID deducido del consecutivo. Esta aprobación cierra el origen del ID de plantilla, sin dar por resueltos los demás pendientes de dirección e integración.

| Entrada | Resolución propuesta |
|---|---|
| Plantilla seleccionada para listado | Consultar la configuración backend para obtener y validar su tabla documental. |
| Documento existente | Resolver y contrastar consecutivo, idPlantilla, idRadicado y tabla mediante el registro general y la configuración aplicable. |
| Sugerencia de autocomplete | Devolver identidad documental real y datos de contexto coherentes con el documento. |
| Acción de lectura o escritura | Utilizar la misma resolución, verificando la referencia antes de operar. |

idRadicado debe ser el identificador del documento en su tabla, no el identificador de la fila del registro general. La identidad debe contrastarse con la plantilla y el consecutivo.

El nombre de tabla debe provenir de metadata backend validada. Los identificadores SQL requieren validación propia; los valores de búsqueda deben parametrizarse. Si la resolución falla, devolver un error funcional correlacionado, sin usar rad_gestion como respaldo silencioso.

El alcance acordado limita el autocomplete a la tabla de la plantilla seleccionada. Backend resuelve esa tabla mediante configuración validada y restringe también por idPlantilla, aunque varias plantillas compartan tabla. La búsqueda parcial comienza en ese alcance documental; si se utiliza el registro general para contrastar identidades, queda limitado al mismo alcance. Se sustituye así la propuesta inicial de entrada por búsqueda global en el registro general. Evitar una consulta adicional por cada sugerencia cuando se puedan obtener los resúmenes en conjunto.

### 7.1 Política aprobada de plantilla activa por dirección

Decisión funcional aprobada por el usuario el 2026-11-06: dentro del contexto de configuración autenticado debe existir una única plantilla activa para `RADICACION ENTRANTE` y una única para `RADICACION SALIENTE`. La dirección se identifica mediante `system_plantilla_radicado.Tipo_Plantilla`; la activación mediante `Estado_Plantilla = 1` y la marca de predeterminada mediante `util_default_radicado = 1`. El modelo declara esos campos y `TipologiasDocumentalesDireccion.TryParse` ya reconoce ambos valores en MiApp.Services/Service/GestorDocumental/TipologiasDocumentales/TipologiasDocumentalesContextStrategies.cs. Esta política es diseño aprobado; el selector actual todavía filtra únicamente la marca y elige el mayor ID, según la [auditoría estática](Evidencias/AuditoriaDefault-2026-11-06/informe-auditoria.json).

- Resolver una predeterminada exige dirección resuelta internamente con evidencia y coherencia entre tipo, estado y marca. Validar primero que solo exista una activa de ese tipo y después que esa misma fila esté marcada como predeterminada. Dos activas son una inconsistencia aunque solo una tenga `util_default_radicado = 1`; filtrar únicamente la marca no detectaría ese caso.
- Para comprobar cardinalidad, consultar hasta dos activas por tipo, dentro del contexto existente. Cero activas, varias activas o una activa sin marca producen error de configuración en una operación que requiere esa plantilla. No elegir por mayor ID, cambiar de dirección, usar rad_gestion de respaldo ni devolver éxito vacío ante ese error. La consulta de predeterminada incluye tipo, estado y marca; su `LIMIT 2` no sustituye el control de activas sin filtro de marca.
- El autocomplete conserva `idPlantilla` seleccionado y contrasta que corresponda a la activa válida de la dirección solicitada. Una selección incompatible se rechaza; no se sustituye silenciosamente por otra plantilla.
- La exclusividad corresponde a la configuración operativa. Documentos de plantillas inactivas conservan su identidad y deben poder consultarse o relacionarse según permisos y reglas existentes; no aplicar indiscriminadamente `Estado_Plantilla = 1` a la resolución histórica del detalle y las referencias.
- Al activar o cambiar la predeterminada, el mantenimiento de configuración debe preservar la exclusividad de forma atómica y resistente a concurrencia, con restricciones persistentes cuando el esquema lo permita. No desactivar registros ni reparar datos reales automáticamente desde las lecturas. La adaptación del alta, pendientes y administración de configuración identificada en la auditoría requiere alcance de implementación propio; esta decisión no agrega su migración incidental a BE-01..05.

Criterios de aceptación: una activa entrante y otra saliente; cero activas para el tipo requerido; dos activas del mismo tipo con una o ambas marcadas default; default inactiva; activa sin marca; selección de dirección incompatible; activaciones concurrentes y documentos históricos de plantilla inactiva. Verificar errores HTTP compatibles y correlacionados al integrar cada consumidor. Conservar los ejemplos de tablas distintas/compartidas mediante fixtures compatibles con la política; los casos deliberadamente inválidos deben terminar en rechazo.

Restricción adicional del usuario: la adopción de esta política en las APIs existentes debe preservar sus contratos HTTP y no exigir modificaciones frontend. No agregar `tipoPlantilla`, `tipo` ni otro parámetro público, obligatorio u opcional, como solución incidental. Una firma interna de servicio/repositorio puede recibir la dirección resuelta por backend; eso no autoriza cambiar la firma pública del controller ni sus DTOs. Reutilizar datos ya recibidos y relaciones persistidas comprobadas: identidad del estado/documento, trámite y su plantilla, o contexto funcional explícitamente acreditado. No fijar entrante por conveniencia, deducir dirección del módulo/modalidad ni asumir el ámbito de una ruta genérica.

Para las APIs cuyo contrato y contexto actuales no permitan determinar dirección de forma inequívoca, registrar la fuente pendiente y el impedimento específico de adopción. No declarar su corrección completa ni convertir dos activas válidas de tipos distintos en una configuración duplicada. La revisión no ha acreditado una fuente suficiente para todas esas APIs ni compatibilidad de sus consumidores React. La política de unicidad está aprobada; el transporte de un parámetro público nuevo no lo está. El contrato nuevo de autocomplete mantiene el `tipo` ya acordado para ese endpoint futuro; no se extiende a rutas existentes.

Aclaración funcional posterior del usuario: las capacidades se destinan a entrante y saliente, pero el flujo saliente todavía no tiene código. La estrategia de compatibilidad para el flujo entrante actual consiste en que su servicio solicite internamente la predeterminada entrante mediante contexto de operación explícito; no requiere un dato nuevo desde React. Registrar ese ámbito por consumidor y probar los requests actuales, sin imponer entrante en el resolver compartido. Esta aclaración aporta contexto funcional; no equivale a una inspección de todos los consumidores frontend.

El resolver interno admite ambas direcciones y valida cada una por separado: una activa entrante y una activa saliente es una configuración válida. Las operaciones que reciben identidad documental o de trámite contrastan su plantilla persistida y preservan las reglas históricas; no se reemplaza esa identidad por la default entrante. Antes de habilitar saliente en rutas genéricas debe acreditarse una fuente inequívoca de dirección en esa integración futura; el nombre genérico de la API no basta. La elección de rutas/contexto para saliente queda para su implementación, sin crear ahora código saliente ni nuevos argumentos HTTP en las APIs existentes.

La corrección del selector default y sus diez consumidores actuales se concreta en [BE-06](../prompt/Backend/BE-06-correccion-plantilla-predeterminada.md), con once combinaciones HTTP, pruebas PD-01..10 y E2E-PD-01..14 obligatorias. Cada servicio tiene verificación E2E por HTTP autenticado/base real y comprobación independiente de datos; incluir GET y POST del listado, el recorrido de los diez consumidores, configuración inválida, aislamiento, concurrencia y errores Production. El inventario de runners, mocks, dry-run y pruebas omitidas no sustituyen esa ejecución. Conserva contratos y el alcance entrante actual; enviar/tomar mantienen los rechazos vigentes para plantilla distinta de la operativa, usuario y estado, sin habilitar transiciones históricas adicionales. La administración de activación/exclusividad persistente y el flujo saliente conservan entregas separadas. Esta redacción no acredita implementación ni E2E ejecutadas.

## 8 APIs nuevas y correcciones de APIs existentes

### 8.1 API nueva obligatoria

Construir POST /api/radicacion/radicados/autocomplete en un controller, servicio y repositorio propios de búsqueda de radicados. Puede compartir infraestructura y resolución documental con otras capacidades.

La separación debe ser funcional y de contratos: no llamar al query de Consulta Previa ni depender de que CONSECUTIVO_RADICADO sea visible o consultable en esa pantalla.

### 8.2 API de detalle existente por corregir

Corregir GET /api/radicacion/consulta-previa/{radicado}/detalle para que use la identidad y tabla reales, manteniendo el contrato público y sus consumidores. Normalizar su presentación en React.

Esta es la recomendación consolidada después de revisar los consumidores. La propuesta inicial de construir otra API de detalle no resuelve por sí sola los defectos de Consulta Previa.

### 8.3 Ruta independiente de detalle descartada para esta entrega

Durante la exploración inicial se planteó:

~~~http
GET /api/radicacion/radicados/{idRadicado}/detalle?idPlantilla=67
~~~

Se conserva como antecedente, pero las aclaraciones posteriores mantienen el GET de Consulta Previa y su contrato público. No crear esta ruta en la entrega acordada. La corrección backend será interna y React adaptará el JSON existente, sin renombrar campos públicos ni aplicar al detalle el contrato nuevo del autocomplete.

### 8.4 Operaciones existentes que deben revisarse

Corregir resultados y conteo de Consulta Previa, detalle, autocomplete de campos, preparación de copiar datos y resolución documental de las APIs de anexar y relacionar. Mantener contratos, mensajes y estados HTTP existentes salvo modificación expresamente diseñada y probada.

La composición de servicios actual está en ConsultaPreviaRadicadoServiceCollectionExtensions. La incorporación del resolver y de la capacidad nueva debe registrarse allí o en la composición específica correspondiente. [S23]

## 9 Precisiones del contrato del autocomplete

### 9.1 Reglas del contrato nuevo v1

| Aspecto | Regla de diseño definida en el contrato v1 |
|---|---|
| Normalización | Aplicar trim antes de validar la longitud mínima. |
| Texto menor de dos caracteres | No consultar desde React; rechazo HTTP 400 si se invoca directamente con entrada inválida. |
| Límite omitido | Predeterminado 10. Null explícito es inválido. |
| Límite fuera de 1 a 20 | Rechazar con error de validación; evitar ajustes silenciosos. |
| Coincidencia | Contiene el fragmento dentro del consecutivo completo. |
| Comodines | Buscar %, _ y escape como literales, escapando el patrón y parametrizando valores. |
| Longitud máxima del texto | 60 caracteres normalizados en la API nueva; verificar compatibilidad de consecutivos con el detalle actual antes de integrar. |
| Consecutivo | Mantenerlo como cadena para conservar ceros iniciales. |
| Orden | Consecutivo ascendente según comparación del proveedor, con desempate por idPlantilla e idRadicado. |
| Duplicados | Identidades únicas antes del corte; rechazar ambigüedad o contradicción documental sin devolver resultados parciales. |
| hasMore | Obtener hasta limite + 1 identidades dentro del alcance y devolver como máximo limite. |
| Vacío | Éxito con items vacío y hasMore false. |
| Alcance de plantillas | Solo plantilla seleccionada: idPlantilla obligatorio, tabla resuelta por backend y filtro por plantilla aun cuando se comparta tabla. |

El usuario cerró expresamente el alcance a la tabla seleccionada para radicación. El contrato no admite nombres de tabla enviados por el cliente ni una búsqueda en otras plantillas como respaldo.

### 9.2 Contexto adicional en las sugerencias

La ampliación acordada incluye asunto, remitente y fechaRadicacion. El contrato v1 entrega también tipo como dirección validada y conserva label igual al consecutivo; el renderer muestra el contexto definido en 3.2. Al limitar la consulta a una plantilla, su nombre visible proviene del contexto seleccionado del formulario y no se añade nombrePlantilla a los items. El asunto se entrega completo desde la API y se limita visualmente a dos líneas con puntos suspensivos en React.

La respuesta original se conserva como antecedente en 2.1. El [contrato nuevo](02-Contrato-Autocomplete-Radicados.md) define nombres JSON, tipos, nulabilidad, estados y ejemplos de éxito/vacío/error. Asunto y remitente vacíos se representan como null; fechaRadicacion es fecha civil YYYY-MM-DD o null, sin hora ni desplazamiento UTC. El origen real por tabla y la fuente de dirección deberán acreditarse en la implementación; no confundir fecha documental con fecha de radicación ni sustituir fallos de consulta por null.

### 9.3 Envelope de respuesta y errores

Se adopta AppResponses<T> para el autocomplete nuevo: success, message, data, meta y errors. [S26] Esta decisión sustituye el ejemplo original de solo success y data; el contrato v1 incluye ejemplos completos.

Fijar explícitamente camelCase de los DTOs nuevos sin cambiar la configuración JSON global. AppMeta y AppError mantienen sus nombres actuales: meta.RequestId y errors[].Code/UserMessage, entre otros. El contrato de detalle existente conserva Campos en PascalCase y su lista de elementos; la API mantiene PropertyNamingPolicy=null. [S27] React debe normalizarlo en su frontera y revisar los dos mappers que expanden detail.campos, incluido el usado para datos del formulario. [S02] [S11]

No basta una prueba del DTO en memoria: verificar casing, tipos, nulabilidad, lista de items y estructura real de la respuesta HTTP.

## 10 Estado compartido de relaciones y modalidad

### 10.1 Fuente de verdad

radicadoRelacionados debe representar las selecciones confirmadas. Buscar Radicado contiene el texto de búsqueda o la representación de la selección, sin generar relaciones automáticamente.

Una operación compartida debe aplicar selecciones provenientes del autocomplete o de Consulta Previa, conservar IDs, actualizar el texto, cerrar sugerencias y recalcular la modalidad. El bloqueo debe derivarse de la lista confirmada y responder también a actualizaciones programáticas del formulario.

### 10.2 Estados esperados

| Estado | Campo Buscar Radicado | Sugerencias y relación |
|---|---|---|
| Vacío o texto menor de dos caracteres | Editable. | Sin petición ni relación nueva. |
| Debounce pendiente | Editable. | Esperar 300 ms desde la última entrada válida. |
| Consulta en curso | Editable con loading. | Solo datos de la búsqueda vigente. |
| Sin resultados | Editable. | Mostrar Sin coincidencias. |
| Error | Editable. | Mostrar mensaje funcional y permitir reintentar. |
| Selección confirmada | Consecutivo, readOnly y gris. | Conservar identidad y mostrar contexto o Ver detalle. |
| Varias relaciones | Representación definida por diseño, bloqueada. | Permitir retirar relaciones individualmente. |
| Última relación eliminada | Vacío y editable. | Cancelar pendientes y recalcular modalidad. |
| Reset completo | Estado inicial editable. | Vaciar relaciones, sugerencias, error y loading. |

Se conserva la capacidad de varias relaciones del modelo y sus mappers, y se desbloquea al eliminar la última. La inspección actual distingue capacidad interna de interacción visible: el workbench inicia en replace y no conecta updateSelectionMode a un control de acumulación. [S02] [S35] [S06] Integrar esa capacidad según 10.6; no convertir el modelo en selección única ni afirmar que append ya está disponible para el usuario.

Un campo readOnly requiere una acción accesible para quitar la relación. AppInputTags ya dispone de eliminación individual/todos y separa inputReadOnly de disabled. [S34] Los checkboxes Nuevo Radicado y Relacionar a Radicado ya no existen en el formulario actual: se retiró el pendiente basado en marcarlos/desmarcarlos. Conservar el indicador de modalidad calculada existente. [S01]

### 10.3 Modalidad documental independiente

El backend actual utiliza esta precedencia después de validar vínculos. [S22]

| Vínculos válidos | Modalidad |
|---|---|
| Uno o más radicados relacionados | RELACIONADO, código 3. |
| Sin radicados relacionados y con expediente válido | ANEXO, código 2. |
| Sin radicados relacionados ni expediente válido | NUEVO, código 1. |

Al eliminar la última relación, mantener el expediente independiente y volver a Anexo si aún existe. TipoRadicado interna/externa no debe modificarse por este cálculo. La modalidad calculada debe reflejarse en la UI y en el request, conservando la validación final del backend.

La revisión posterior confirmó que resolveModalidadRadicacion ya implementa este cálculo en React y se reutiliza en pantalla y mapper del request; además muestra «Relacionado con expediente» cuando coexisten ambos vínculos. [S01] [S03] Su reutilización y regresión forman parte del alcance; no reconstruir la modalidad ni reinstalar controles manuales.

### 10.4 Envío y revalidación

El mapper existente envía consecutivoRelacionadohijo, idregistroradicadohijo e idplantillahijo. [S03] La selección nueva debe conservar los IDs hasta esos campos.

El backend debe seguir contrastando la referencia aunque venga de una sugerencia. La compatibilidad actual permite completar IDs omitidos en otros consumidores; no debe eliminarse sin analizar contratos. Las selecciones del autocomplete nuevo sí deben entregar ambos IDs positivos.

### 10.5 Concurrencia y caché

Cancelar temporizadores y peticiones cuando corresponda y descartar respuestas obsoletas. Una respuesta anterior no debe repoblar opciones después de cambiar el texto, seleccionar desde Consulta Previa, limpiar o cambiar el contexto.

Si se utiliza caché, la clave debe incluir el contexto autenticado pertinente, tipo, texto normalizado y alcance de plantillas. Limpiar o invalidar al cambiar de sesión o contexto.

### 10.6 Alcance aprobado: reutilizar e integrar controles React existentes

Se incorpora al alcance reutilizar el control y el cálculo existentes, completando su integración con el autocomplete y radicadoRelacionados. La revisión del checkout actual sustituye las observaciones anteriores que suponían checkboxes manuales y un cálculo de modalidad aún por implementar.

| Capacidad existente | Estado confirmado | Trabajo de integración requerido |
|---|---|---|
| resolveModalidadRadicacion | Usado en UI y request; distingue modalidad de interna/externa. [S01] [S03] | Reutilizarlo al agregar/quitar relaciones, conservar expediente independiente y verificar regresión. |
| Indicador de modalidad | Muestra modalidad calculada; checkboxes manuales retirados. [S01] | Conservarlo y actualizarlo desde la fuente de verdad, sin un selector paralelo. |
| Bloqueo de Buscar Radicado | Input actual usa readOnly cuando la lista de relaciones no está vacía. [S01] | Mantener la regla al integrar el autocomplete y permitir retirar vínculos. |
| AppInputTags | Modo simple/múltiple, onSelectOption, onRemoveTag, onRemoveAll e inputReadOnly; la eliminación permanece disponible con lectura bloqueada si no está disabled. [S34] | Reutilizarlo para presentar/retirar relaciones, enlazando sus valores con objetos de identidad completos y el contexto visible. Aún no está montado en Buscar Radicado. |
| replace/append | Disponibles en mapper y hook; el workbench usa replace por defecto y no expone updateSelectionMode. [S02] [S35] [S06] | Concretar y conectar el acceso a acumulación que se adopte; no duplicar las funciones de merge ni cambiar el bloqueo sin decisión expresa. |

La integración de AppInputTags debe conservar idRadicado e idPlantilla mediante la opción y su metadata/estado canónico; los strings de etiquetas no sustituyen la identidad. Usar onSelectOption para la confirmación y conectar onRemoveTag/onRemoveAll a la lista confirmada. Deshabilitar valores libres y evitar debounce duplicado entre control y hook. Adaptar el renderer de sugerencias para el contexto acordado sin romper consumidores existentes del componente.

Revisar también su semántica actual de Enter: AppInputTags puede confirmar una opción por coincidencia exacta de texto aunque no se haya seleccionado una opción activa. [S34] allowCustomValue=false por sí solo no demuestra el requisito de no convertir texto libre en relación. Resolver la compatibilidad de eventos para este uso y probar Enter con/sin selección activa, readOnly y ausencia de llamadas después de confirmar. Conservar navegación accesible y no cambiar globalmente el comportamiento de otros consumidores para este caso.

Ejecuciones focales efectivamente realizadas desde D:/imagenesda/React/DocuArchiCore.react, conservadas en el [resumen de revisión del control](Evidencias/revision-control-relaciones-react.json):

- Dos archivos de mappers: radicacionRegistroRequest.mapper.test.ts y consultaPreviaRadicacionForm.mapper.test.ts, 63 pruebas aprobadas, exit 0. Incluyen cálculo/separación de modalidad y operaciones de relaciones.
- Dos casos seleccionados de RadicacionForm.spec.test.tsx: uno aprobado para relación, bloqueo y reset conservando independencia del expediente; uno fallido porque la aserción espera «Modalidad Nuevo» dentro del elemento de estado que contiene «Nuevo», con la etiqueta «Modalidad» fuera del elemento. Exit 1; las otras 62 pruebas quedaron fuera del filtro de nombres. No se modificó el test ni se declara resuelto el fallo.

El resumen registra comandos exactos y alcance; no es un log íntegro, una E2E ni aceptación completa. La prueba de estado fallida debe revisarse al implementar y su corrección debe observar el indicador/etiqueta reales, sin ocultar una regresión. La integración del autocomplete con AppInputTags y los nuevos casos de selección/eliminación siguen pendientes.

## 11 Flujo propuesto

~~~mermaid
sequenceDiagram
    actor Usuario
    participant Formulario as RadicacionForm
    participant Busqueda as Autocomplete nuevo
    participant Resolver as Resolución documental
    participant Detalle as API de detalle corregida
    participant Alta as API de alta existente
    Usuario->>Formulario: Escribir fragmento del consecutivo
    Formulario->>Formulario: Validar mínimo y debounce de 300 ms
    Formulario->>Busqueda: POST idPlantilla seleccionada, texto, tipo y límite
    Busqueda->>Resolver: Resolver coincidencias e identidades reales
    Resolver-->>Busqueda: Identidades y contexto
    Busqueda-->>Formulario: items y hasMore
    Usuario->>Formulario: Seleccionar sugerencia
    Formulario->>Formulario: Guardar IDs, mostrar Relacionado y bloquear
    opt Ver detalle
        Usuario->>Formulario: Solicitar detalle
        Formulario->>Detalle: GET del documento seleccionado
        Detalle->>Resolver: Resolver identidad y tabla real
        Detalle-->>Formulario: Campos con etiquetas y valores
    end
    Usuario->>Formulario: Radicar
    Formulario->>Alta: Enviar relacionados e IDs
    Alta->>Resolver: Revalidar identidad documental
    Alta-->>Formulario: Resultado del alta
~~~

El diagrama es una propuesta de integración. El resolver compartido debe diseñarse sin alterar las garantías transaccionales actuales del alta. Un error al leer el detalle debe conservar la selección y ofrecer recuperación; hacer del detalle un requisito para registrar sería un cambio funcional adicional.

## 12 Plan de corrección e implementación

| Paso | Área | Resultado esperado |
|---|---|---|
| 1 | Dominio y contratos | Implementar el contrato v1 acordado y acreditar fuente de dirección, metadata documental y compatibilidad con detalle. |
| 2 | Backend de resolución | Definir un mecanismo compartido para tabla e identidad documental. |
| 3 | Consulta Previa backend | Corregir listado, conteo, detalle, autocomplete de campos y acciones afectadas, incluida la resolución semántica de IDs de remitente/destinatario al copiar datos. |
| 4 | Detalle y copia en React | Implementar 4.1: normalizar Campos y sus metadatos en consumidores activos, priorizar detalle vigente y preservar contrato público; por separado, corregir referencias de copia según 6.5 hasta el request del alta. |
| 5 | API nueva | Implementar autocomplete independiente usando la resolución compartida. |
| 6 | Formulario React | Reutilizar AppInputTags, indicador y resolveModalidadRadicacion existentes según 10.6; conectar autocomplete, identidad, acumulación/eliminación y bloqueo, sin reconstruir controles manuales. |
| 7 | Pruebas de integración | Verificar varias tablas, consumidores, contratos y ausencia de llamadas indebidas; recorrer almacenamiento → preview de copia → formulario → request con IDs distintos y colisión entre dominios. |

La corrección existente y la nueva capacidad se desglosan en los prompts de 12.1, con responsabilidades separadas y dependencias explícitas. La nueva UI no debe depender de un detalle aún incompatible ni de un query con tabla fija.

### 12.1 Listado consolidado de prompts por responsabilidad

Distribución acordada con el usuario: conservar el desglose por responsabilidad y asignar un identificador único a cada prompt. Autocomplete nuevo, su contrato, validaciones y errores forman un solo prompt, BE-05. Se descarta la agrupación anterior de todo backend en un único BE-01 y todo frontend en un único FE-01.

Los once archivos están redactados en [prompt/Backend y prompt/Frontend](../prompt/README.md), con índice, dependencias y [revisión textual local](../prompt/Revision/README.md). Su creación no acredita implementación; los pendientes de esta exploración continúan aplicando.

Registro backend solicitado por el usuario: BE-01..06 se publicaron como SCRUM-491..496 en el proyecto Jira DocuAchiCore (SCRUM), sprint CORRECION-RADICACION (1892). Consultar el [registro por prompt y sus dependencias](../prompt/README.md#registro-jira-backend) y la [evidencia](../prompt/Revision/registro-jira-backend.json). Frontend permanece sin registrar; esta publicación no implementa ni acepta las correcciones.

| Prompt | Responsabilidad | Descripción | Motivo |
|---|---|---|---|
| BE-01 | Resolución documental compartida | Resolver y validar tabla por plantilla e identidad del documento, con reglas para ausencias, ambigüedades e inconsistencias. | Evitar tablas incorrectas y referencias documentales incoherentes. |
| BE-02 | Corrección de consultas de Consulta Previa | Aplicar la resolución correcta a listado, conteo, detalle y autocomplete de campos. Corregir la confusión entre dirección y modalidad. Conservar el contrato del detalle. | Recuperar los documentos correctos sin romper consumidores existentes. |
| BE-03 | Corrección de anexar y relacionar | Corregir las lecturas y escrituras afectadas por la tabla fija, preservando transacciones. | Evitar que estas acciones sigan operando sobre documentos o tablas incorrectos. |
| BE-04 | Identidades al copiar datos | Corregir los IDs de remitente y destinatario en /consulta-previa/copiar-datos, según el mapeo real de plantilla y dirección. | Evitar copiar un nombre correcto con un ID cruzado. |
| BE-05 | Autocomplete nuevo, contrato y errores | Crear /api/radicacion/radicados/autocomplete: plantilla seleccionada, búsqueda por consecutivo, contexto documental, AppResponses, validaciones, orden, límites, hasMore y diagnóstico seguro. | Proporcionar una búsqueda independiente de Consulta Previa y un contrato claro para React. |
| BE-06 | Corrección de plantilla predeterminada por dirección | Aplicar tipo/estado/marca/unicidad en el selector default y diez servicios consumidores actuales, conservando contratos HTTP y frontend. | Evitar selección global por mayor ID y errores ocultos como vacío, preservando reglas de alta/pendientes. |
| FE-01 | Integración del autocomplete | Conectar el endpoint nuevo con AppInputTags, enviar la plantilla vigente y manejar debounce, carga, vacío y error. | Reutilizar el control existente y habilitar la búsqueda documental. |
| FE-02 | Presentación y administración de relaciones | Mostrar contexto y asunto de dos líneas; conectar selección, conservación de IDs, eliminación individual/todos, bloqueo y modalidad existente. | Permitir reconocer documentos y administrar sus vínculos sin perder identidad. |
| FE-03 | Consulta y presentación del detalle | Incorporar Ver detalle, reutilizar el GET existente, normalizar Campos y priorizar el detalle vigente. | Mostrar información completa y correctamente interpretada, conservando la relación ante errores. |
| FE-04 | Consumo de referencias de copia | Adaptar las referencias backend corregidas y aplicar nombre e ID juntos hasta el request final. | Completar la corrección de identidades en el recorrido frontend. |
| FE-05 | Concurrencia y accesibilidad | Verificar respuestas obsoletas, cancelación, cambios de contexto, teclado, foco y selección explícita. | Evitar relaciones accidentales y datos provenientes de búsquedas anteriores. |

Cada prompt incluye sus propias tareas, pruebas requeridas, compatibilidad, documentación y evidencia exigida, aplicando ERR, LEG y DOC según corresponda. Estos identificadores organizan la redacción; no son tickets SCRUM asignados ni acreditan implementación o aceptación. Las entregas se documentarán en sus carpetas propias por SCRUM y enlazarán esta exploración y los antecedentes.

### 12.2 Dependencias y límites entre prompts

BE-01 aporta la resolución que reutilizan BE-02, BE-03 y BE-05, y la lectura documental aplicable a BE-04. BE-04 debe coordinarse con el detalle corregido de BE-02 y acreditar su mapeo específico de referencias; no copiar por suposición los nombres históricos de columnas. BE-03 conserva sus garantías transaccionales al consumir la resolución compartida.

El orden acordado con el usuario el 2026-11-11 es BE-06 (SCRUM-496) antes de BE-01 (SCRUM-491). BE-06 implementa el selector único de predeterminada por dirección y su adopción en los diez servicios identificados por auditoría, y entrega su contrato interno, DI, diagnóstico y garantías transaccionales. BE-01 consume ese contrato para selección operativa y desarrolla resolución de tabla e identidad documental explícita e histórica. BE-06 reutiliza la infraestructura actual y conserva su independencia de BE-01. Sus pruebas PD-01..10 pertenecen al prompt propio y complementan esta matriz, sin renumerar pruebas históricas BE/FE. La activación administrativa y saliente conservan alcance separado.

BE-05 implementa el [contrato nuevo v1](02-Contrato-Autocomplete-Radicados.md). FE-01 y FE-02 comparten la integración de ese contrato y el estado canónico de radicadoRelacionados; FE-01 conecta consulta/transporte y FE-02 presentación/vínculos, reutilizando el mismo control y la misma fuente de verdad. FE-03 depende del detalle corregido de BE-02; FE-04 depende de las referencias corregidas de BE-04. La [guía frontend](03-Guia-Integracion-Frontend.md) sirve para coordinar la redacción. Por instrucción expresa del usuario, los cinco prompts frontend se ejecutarán fuera de este repositorio: son autocontenidos, incorporan directamente contratos/reglas/pruebas y no requieren leer archivos, normas o prompts de este repositorio.

FE-05 verifica y completa garantías transversales en esos recorridos; no introduce una segunda implementación de búsqueda, estado o normalización. Los demás prompts deben incorporar esas garantías desde su implementación y sus pruebas focales. Ningún prompt puede declarar aceptado el recorrido completo solo por sus mocks, por compilación o por prompt-review: la integración debe acreditar los contratos reales y las versiones/commits efectivamente utilizados.

Los pendientes de 14 se resolverán antes de aprobar los prompts afectados. Cada redacción debe transportar explícitamente normas y obligaciones a los repositorios hermanos; la tabla resume responsabilidades y no sustituye los requisitos detallados de la exploración.

## 13 Matriz de verificación requerida

Las siguientes son pruebas futuras; no se reportan como ejecutadas.

Los IDs BE/FE de esta matriz identifican pruebas y conservan su trazabilidad previa; son un espacio distinto de los IDs de prompts de 12.1. Al citarlos, escribir «Prompt BE-01» o «Prueba BE-01» según corresponda para evitar confusión.

| ID de prueba | Escenario | Resultado esperado |
|---|---|---|
| BE-01 | Mismo usuario habilitado para relacionar desde Consulta Previa. | Habilitación equivalente en autocomplete, sin política adicional por registro. |
| BE-02 | Contextos autenticados distintos. | Resolución dentro del contexto correcto, sin reutilizar datos de otra sesión. |
| BE-03 | Texto vacío, espacios o un carácter tras trim. | Rechazo funcional sin consulta documental. |
| BE-04 | Límites 1, 20, 0 y 21. | Aceptar extremos válidos y rechazar valores fuera de rango. |
| BE-05 | Coincidencia al principio, en medio y al final del consecutivo. | Resultados coherentes con búsqueda parcial. |
| BE-06 | Ceros iniciales y caracteres especiales de búsqueda. | Consecutivo preservado y criterio literal definido. |
| BE-07 | Cantidades 0, limite y limite + 1. | items y hasMore correctos. |
| BE-08 | Respuesta HTTP serializada. | Estructura, casing, nulabilidad e IDs según contrato final. |
| BE-09 | CONSECUTIVO_RADICADO deshabilitado como filtro de Consulta Previa. | El autocomplete nuevo sigue funcionando. |
| BE-10 | Dos plantillas con tablas documentales distintas. | Cada búsqueda y detalle consulta la tabla correspondiente. |
| BE-11 | Listado y conteo con filtros. | Misma resolución documental y totales coherentes. |
| BE-12 | Copiar datos desde otra tabla. | Lectura y referencias de origen correctas. |
| BE-13 | APIs de anexar y relacionar con documentos de otras tablas. | Lecturas y escrituras en documentos correctos, preservando transacción. |
| BE-14 | Referencia inexistente, ambigua o con IDs cruzados. | Rechazo seguro sin corregir silenciosamente identidades incoherentes. |
| BE-15 | API de autocomplete ejecutada repetidamente. | No crea relaciones, consume consecutivos ni modifica documentos. |
| BE-16 | Sugerencias con contexto documental y asunto largo. | Respuesta HTTP con identidad y campos de contexto según el contrato ampliado; asunto completo, sin truncado para ajustar la lista. |
| BE-17 | Plantillas con tablas distintas y plantillas que comparten tabla. | Consultar solo la tabla resuelta y el idPlantilla solicitado, sin coincidencias de otras plantillas ni nombres SQL enviados por React. |
| BE-18 | Copiar remitente/destinatario desde un documento escrito con el mapeo real de la plantilla. | Referencia.Id y rol/tipo corresponden al documento origen; contrastar lectura con escritor, sin interpretar columnas históricas por su nombre. |
| BE-19 | El ID del remitente externo coincide numéricamente con otro interno activo. | No asociar ese interno al nombre del destinatario; comprobar también el caso recíproco del remitente y la ausencia/inactividad de referencias. |
| FE-01 | Escritura con temporizadores controlados. | Ninguna petición antes de 300 ms; solo la búsqueda vigente al cumplirlos. |
| FE-02 | Texto menor de dos caracteres y campo bloqueado. | Ninguna petición de autocomplete. |
| FE-03 | Request de búsqueda. | Endpoint nuevo, texto, tipo y límite correctos. |
| FE-04 | Loading, vacío y error HTTP o funcional. | Estados distinguibles y recuperación disponible. |
| FE-05 | Selección y envío de alta. | Objeto completo y ambos IDs preservados en el request final. |
| FE-06 | Texto libre, Enter sin selección y blur. | No se crea relación válida. |
| FE-07 | Selección desde Consulta Previa. | Mismo bloqueo, texto y modalidad que desde autocomplete. |
| FE-08 | Eliminación de una relación entre varias y de la última. | Mantener bloqueo mientras queden relaciones; desbloquear al final. |
| FE-09 | Relación con expediente independiente. | Al eliminar la última relación, conservar expediente y calcular Anexo. |
| FE-10 | Reset, cambio de contexto y selección mientras hay petición pendiente. | Ninguna respuesta vieja restaura sugerencias o relaciones. |
| FE-11 | Detalle con campos como lista. | Etiquetas, valores, tipos y orden correctos. |
| FE-12 | Ver detalle con loading, error o selección nueva. | Mostrar solo el documento vigente y conservar la relación ante fallo de lectura. |
| FE-13 | Interceptación de tráfico al escribir. | Cero llamadas a /consulta-previa/query y al autocomplete de campos de Consulta Previa. |
| FE-14 | Mapeo de modalidad frente a interna/externa. | Dominios separados y precedencia igual al backend. |
| FE-15 | Sugerencias con asunto corto y largo en computador y móvil. | Consecutivo destacado, remitente y fecha visibles; asunto de máximo dos líneas con puntos suspensivos solo si desborda, adaptado al ancho disponible. |
| FE-16 | Selección de una sugerencia cuyo asunto está recortado y apertura de Ver detalle. | Buscar Radicado conserva el consecutivo y ambos IDs; el detalle permite leer el asunto completo sin alterar la relación. |
| FE-17 | Cuerpos reales del autocomplete nuevo y detalle existente. | Leer el contrato v1, adaptar Campos PascalCase como lista para sus consumidores y priorizar el detalle vigente sobre valores anteriores del listado. |
| FE-18 | Copia activa desde preview HTTP con referencias corregidas. | Hook y RadicacionFormCopyAdapter admiten las combinaciones acordadas, aplican nombre/ID juntos y preservan identidad en el selector y request tipado final. |
| FE-19 | Preview sin referencia válida o con referencia incompatible. | No presentar texto como selección documental confirmada ni conservar un ID anterior asociado al nuevo nombre; comportamiento compatible probado. |
| FE-20 | Listado y detalle vigente con valores distintos, null explícito y configuración de campos. | Presentar el valor confirmado del detalle, respetar etiqueta/tipo/orden/visibilidad/destacado y no restaurar el valor anterior del listado; aplicar solo respuestas de la identidad vigente. |
| FE-21 | AppInputTags conectado a radicadoRelacionados, con inputReadOnly y eliminación individual/todos. | Conservar objetos e IDs, permitir quitar sin habilitar texto libre, mantener expediente y reutilizar la modalidad existente; no duplicar controles ni debounce. |
| FE-22 | Enter con texto coincidente pero sin opción activa y Enter con selección activa. | Confirmar únicamente la selección explícita vigente; sin relación por coincidencia textual, sin envío accidental ni regresión de accesibilidad/otros consumidores. |

Las pruebas de escritura e integración deben usar fixtures y ambientes autorizados. La validación del defecto de tabla exige comprobar operaciones reales o dobles que observen la resolución de dos tablas; una prueba que espere siempre rad_gestion no acredita esa corrección.

La búsqueda parcial con dos caracteres puede recorrer muchos registros. Medir su coste con datos representativos y revisar el plan de consulta e índices antes de aceptar rendimiento; limitar la respuesta a veinte filas no garantiza bajo coste de búsqueda.

## 14 Decisiones pendientes antes de implementar

| Decisión | Motivo |
|---|---|
| Aplicación de dirección y unicidad activa | Política cerrada en 7.1: Tipo_Plantilla distingue RADICACION ENTRANTE/SALIENTE. Verificar valores/configuración reales e implementar sus validaciones; no usar modalidad documental ni interna/externa. |
| Origen del contexto por tabla | Contrato de campos y null definido en v1; acreditar columnas y metadata reales, distinguiendo ausencia válida de fallo técnico. |
| Referencias especiales de copiar datos | Corrección incluida en alcance: acreditar mapeo por plantilla/dirección, compatibilidad de NombreCampoIdDestino/listas permitidas y tratamiento de referencias inválidas; contrastar el caso real del usuario cuando se disponga de su consecutivo. |
| Compatibilidad de longitudes con detalle | V1 fija texto de búsqueda de 2 a 60; comprobar que las identidades del alcance puedan consultarse con la validación actual del detalle. |
| Implementación de validación y errores | Contrato y estados definidos en v1; ejecutar binding, catálogo, serialización y pruebas ERR, sin asumir cumplimiento por los ejemplos. |
| Acceso de usuario a relaciones adicionales | Reutilización de control, modalidad y eliminación incluida en alcance; falta concretar el punto de acceso a append/acumulación, que aún no está expuesto en el workbench. No queda pendiente una política de checkboxes retirados. |
| Cambio de plantilla con relaciones confirmadas | Verificar la política vigente y definirla antes de integrar; cancelar sugerencias no decide por sí solo conservar o retirar vínculos. |
| Uso del detalle como confirmación | La selección original relaciona inmediatamente; una confirmación previa amplía el flujo. |
| SCRUM y alcance de entrega | Backend registrado por prompt como SCRUM-491..496; respetar carpeta propia por ticket al implementar. Frontend conserva asignación pendiente; la exploración compartida no recibe un SCRUM ficticio. |

## 15 Aplicabilidad del contrato de errores y normas

Tipo de este entregable: documentación de exploración. No acredita implementación ni conformidad runtime de las APIs.

Para el autocomplete nuevo y cualquier cambio explícito de contrato o errores, aplicar ERR-01 a ERR-08 durante diseño, implementación y pruebas. Separar código público estable, mensaje funcional y diagnóstico técnico; preservar la causa entre capas, sanitizar antes de truncar y correlacionar respuesta y logs mediante requestId. Mantener diagnóstico seguro visible en Production y verificar compatibilidad de consumidores y estados HTTP existentes. [N02]

La futura aprobación debe incluir pruebas de respuesta HTTP serializada, causa conocida y desconocida, resultado fallido sin excepción, fallos secundarios cuando apliquen, sanitización y correlación observable. Registrar la evidencia ejecutada por requisito en architecture-review.json.apiErrorReview. No declarar cumplimiento por compilación, revisión textual o por este documento.

Aplicar las reglas de legibilidad a métodos C# nuevos o modificados y la validación documental local según el alcance de la implementación. Los traspasos a repositorios hermanos deben incluir enlaces explícitos a las normas y sus obligaciones; las instrucciones del coordinador no se heredan automáticamente. [N01] [N03] [N04]

Cada implementación deberá tener su carpeta técnica con el SCRUM asignado, enlazando esta exploración y los antecedentes. Se conserva esta carpeta como exploración, no como sustituto de las evidencias de la futura entrega.

## 16 Antecedentes técnicos relacionados

- [Radicación relacionada del SCRUM-485][A01]: documenta validación de identidad, resolución de documento real, persistencia de relaciones y antecedentes del alta. Sus pruebas y E2E históricos no son pruebas del autocomplete ni autorizaciones reutilizables.
- [Contexto documental del workbench][A02]: separa identificadores y contratos del contexto documental; sirve para evitar mezclar modalidad, plantilla y trámite. Conserva su trazabilidad independiente.
- [Referencias especiales de copiar datos del SCRUM-391][A03]: antecedente de la API y su preparación de copia. El nuevo alcance conserva esa trazabilidad; no se reescriben sus evidencias históricas como validación de la corrección de 6.5.
- [Instrucciones del coordinador][N01], [diagnóstico de errores API][N02], [legibilidad][N03] y [validación documental local][N04].

## 17 Inventario de fuentes revisadas

Los enlaces relativos apuntan a los checkouts locales indicados al inicio; los del frontend requieren conservar su ubicación relativa en D:/imagenesda/React.

Nota de disponibilidad al crear los prompts: D:/imagenesda/React/DocuArchiCore.react dejó de existir durante la validación final. Hay copias fechadas, sin confirmar cuál es el checkout activo. Se conservan las referencias y evidencias de las inspecciones anteriores; no se reasignan automáticamente a una copia. Confirmar la ruta/commits antes de implementar frontend y actualizar enlaces con trazabilidad cuando se acredite el destino.

| Fuente | Archivo o responsabilidad | Símbolos relevantes |
|---|---|---|
| [S01] | RadicacionForm.tsx | Buscar Radicado, applyConsultaPreviaRelacion, applyConsultaPreviaAction. |
| [S02] | consultaPreviaRadicacionForm.mapper.ts | buildConsultaPreviaRelacion, mergeConsultaPreviaRelaciones. |
| [S03] | radicacionRegistroRequest.mapper.ts | buildRadicadoRelacionados, buildRegistrarRadicacionEntranteRequest. |
| [S04] | radicacionRegistro.types.ts | RadicacionRelacionadoFormValue y DTO de relaciones. |
| [S05] | RadicacionTabs.tsx | Montaje de Consulta Previa y aplicación de acciones. |
| [S06] | ConsultaPreviaRadicadoWorkbench.tsx | openDetail y manejo de detalle_radicado. |
| [S07] | consultaPreviaRadicado.service.ts | buildConsultaPreviaDetalleEndpoint, fetchConsultaPreviaDetalle. |
| [S08] | useConsultaPreviaRadicadoActions.ts | obtenerDetalle. |
| [S09] | ConsultaPreviaRadicadoDetalleOverlay.tsx | Presentación del detalle. |
| [S10] | consultaPreviaRadicado.types.ts | ConsultaPreviaDetalleResponse. |
| [S11] | consultaPreviaRadicado.mapper.ts | mergeDetailSources, mapConsultaPreviaRadicadoDetail. |
| [S12] | ConsultaPreviaRadicadoController.cs | Rutas de query, detalle y acciones. |
| [S13] | ConsultaPreviaRadicadoDetalleService.cs | GetDetalleAsync, MapDetalleToDto. |
| [S14] | ConsultaPreviaRadicadoRepository.cs | TableName, QueryRadicadosAsync, GetDetalleRadicadoAsync. |
| [S15] | ConsultaPreviaRadicadoAutocompleteRepository.cs | GetDistinctValuesAsync y tabla fija. |
| [S16] | ConsultaPreviaRadicadoAutocompleteService.cs | Dependencia de estructura y catálogo de campos. |
| [S17] | ConsultaPreviaRadicadoActionService.cs | CopiarDatosAsync, LoadOrigenDetalle, validación de permisos. |
| [S18] | ConsultaPreviaRadicadoActionRepository.cs | GetRadicadoAsync, referencias, anexar y relacionar. |
| [S19] | ConsultaPreviaRadicadoDtos.cs | Contratos de detalle y autocomplete de Consulta Previa. |
| [S20] | ConsultaRadicadosRelacionados.cs | ConsultarIdentidadRadicadoRelacionadoAsync. |
| [S21] | ValidacionRadicadosRelacionadosService.cs | ValidarRadicadosRelacionadosAntesDelAltaAsync. |
| [S22] | ModalidadDocumentalRadicacionService.cs | ResolverModalidadDocumentalDesdeRelacionesValidadas. |
| [S23] | ConsultaPreviaRadicadoServiceCollectionExtensions.cs | Composición de servicios. |
| [S24] | ConsultaPreviaRadicadoServiceTests.cs | Pruebas que esperan rad_gestion AS r. |
| [S25] | useRadicacionFormReset.ts | Reinicio del formulario. |
| [S26] | AppResponses.cs | Envelope compartido y AppMeta. |
| [S27] | Program.cs de DocuArchi.Api | Configuración JSON PropertyNamingPolicy=null. |
| [S28] | ConsultaPreviaRadicadoEstructuraService.cs | CamposFijos, normalización de estructura y nombre genérico de plantilla. |
| [S29] | RegistroPlantillaBuilder.cs | Escritura del alta entrante, correspondencia física de destinatario interno/remitente externo. |
| [S30] | CamposRadicacionRequestMap.cs | Proyección semántica del request a campos físicos históricos. |
| [S31] | RadicacionFormCopyAdapter.ts | applyCopiarDatosRadicadoPreview, validación de combinaciones y aplicación atómica de referencias. |
| [S32] | useCopiarDatosRadicado.ts | Preparación de copia activa, normalización del preview y referencias. |
| [S33] | consultaPreviaRadicadoCopiarDatos.live.e2e.test.js | Construcción histórica de expectativas y validación de referencias especiales. Solo inspeccionado en esta revisión. |
| [S34] | AppInputTags.tsx | Selección simple/múltiple, metadata de opciones, inputReadOnly, callbacks de eliminación y coincidencia por Enter. |
| [S35] | useConsultaPreviaRadicado.ts | selectionMode inicial replace, updateSelectionMode y capacidad de append. |

## 18 Resultado consolidado

La redacción queda distribuida en once prompts por responsabilidad, BE-01 a BE-06 y FE-01 a FE-05, según 12.1; se conserva junto el autocomplete nuevo con su contrato y errores. BE-06 incorpora la corrección transversal de predeterminada en su alcance propio, sin agrupar todas las correcciones backend o frontend en un único prompt.

Se requiere una API nueva obligatoria de autocomplete con el [contrato v1](02-Contrato-Autocomplete-Radicados.md). Buscará solo en la tabla de la plantilla seleccionada, resuelta por backend y restringida también por idPlantilla. Se reutiliza la API de detalle existente, corrigiendo internamente su resolución y conservando su contrato público; no se crea otra ruta de detalle. La dependencia fija de rad_gestion se corrige en el backend de Consulta Previa y sus acciones afectadas. React aplicará la [guía de integración](03-Guia-Integracion-Frontend.md), normalizando el detalle y manteniendo relaciones y modalidad coherentes.

Se incluye expresamente el alcance frontend de 4.1: interpretar data.Campos como lista, conservar sus metadatos y priorizar los valores del detalle vigente frente al listado, modificando consumidores activos y manteniendo el contrato de la API.

Se incorpora el alcance de 10.6: reutilizar AppInputTags y el indicador/cálculo de modalidad ya implementados, conectando el nuevo autocomplete, preservación de identidades y eliminación de relaciones. Buscar Radicado aún renderiza Input; no se da por hecha esa integración. Los checkboxes manuales ya fueron retirados y no deben reconstruirse. Queda por concretar el acceso visible a acumulación de relaciones, además de verificar los eventos de selección del control.

El alcance incluye corregir las identidades de remitente/destinatario en Copiar datos. La inversión entre escritura del alta entrante y lectura de referencias permite propagar nombre correcto con ID cruzado, reproducido localmente con datos sintéticos. La solución debe cubrir el origen backend, compatibilidad de referencias en React y request final del alta; ajustar únicamente el mapper del detalle no resuelve ese recorrido. La implementación y su prueba HTTP/integración siguen pendientes.

La habilitación para relacionar se conserva igual a Consulta Previa. La búsqueda continúa siendo por consecutivo. Se acuerdan las sugerencias con asunto, remitente, fecha de radicación y tipo cuando aporte claridad; la plantilla visible proviene del contexto seleccionado. El asunto se muestra en un máximo de dos líneas adaptadas al ancho, con puntos suspensivos si desborda; la API conserva el texto completo y Ver detalle permite consultarlo. Buscar también por asunto sigue siendo una ampliación pendiente. Las decisiones y verificaciones abiertas de la sección 14 deben cerrarse antes de aprobar los futuros prompts y su implementación.

[S01]: <../../../../../../../../../React/DocuArchiCore.react/src/modules/radicacion/components/RadicacionForm.tsx>
[S02]: <../../../../../../../../../React/DocuArchiCore.react/src/modules/radicacion/consulta/adapters/consultaPreviaRadicacionForm.mapper.ts>
[S03]: <../../../../../../../../../React/DocuArchiCore.react/src/modules/radicacion/adapters/radicacionRegistroRequest.mapper.ts>
[S04]: <../../../../../../../../../React/DocuArchiCore.react/src/modules/radicacion/types/radicacionRegistro.types.ts>
[S05]: <../../../../../../../../../React/DocuArchiCore.react/src/modules/radicacion/hooks/RadicacionTabs.tsx>
[S06]: <../../../../../../../../../React/DocuArchiCore.react/src/modules/radicacion/consulta/components/ConsultaPreviaRadicadoWorkbench.tsx>
[S07]: <../../../../../../../../../React/DocuArchiCore.react/src/modules/radicacion/consulta/services/consultaPreviaRadicado.service.ts>
[S08]: <../../../../../../../../../React/DocuArchiCore.react/src/modules/radicacion/consulta/hooks/useConsultaPreviaRadicadoActions.ts>
[S09]: <../../../../../../../../../React/DocuArchiCore.react/src/modules/radicacion/consulta/components/ConsultaPreviaRadicadoDetalleOverlay.tsx>
[S10]: <../../../../../../../../../React/DocuArchiCore.react/src/modules/radicacion/consulta/types/consultaPreviaRadicado.types.ts>
[S11]: <../../../../../../../../../React/DocuArchiCore.react/src/modules/radicacion/consulta/adapters/consultaPreviaRadicado.mapper.ts>
[S12]: <../../../../../../../DocuArchi.Api/Controllers/Radicacion/ConsultaPrevia/ConsultaPreviaRadicadoController.cs>
[S13]: <../../../../../../../MiApp.Services/Service/Radicacion/ConsultaPrevia/Detalle/ConsultaPreviaRadicadoDetalleService.cs>
[S14]: <../../../../../../../MiApp.Repository/Repositorio/Radicador/ConsultaPrevia/Query/ConsultaPreviaRadicadoRepository.cs>
[S15]: <../../../../../../../MiApp.Repository/Repositorio/Radicador/ConsultaPrevia/Autocomplete/ConsultaPreviaRadicadoAutocompleteRepository.cs>
[S16]: <../../../../../../../MiApp.Services/Service/Radicacion/ConsultaPrevia/Autocomplete/ConsultaPreviaRadicadoAutocompleteService.cs>
[S17]: <../../../../../../../MiApp.Services/Service/Radicacion/ConsultaPrevia/Acciones/ConsultaPreviaRadicadoActionService.cs>
[S18]: <../../../../../../../MiApp.Repository/Repositorio/Radicador/ConsultaPrevia/Acciones/ConsultaPreviaRadicadoActionRepository.cs>
[S19]: <../../../../../../../MiApp.DTOs/DTOs/Radicacion/ConsultaPrevia/ConsultaPreviaRadicadoDtos.cs>
[S20]: <../../../../../../../MiApp.Repository/Repositorio/Radicador/Tramite/ConsultaRadicadosRelacionados.cs>
[S21]: <../../../../../../../MiApp.Services/Service/Radicacion/Tramite/ValidacionRadicadosRelacionadosService.cs>
[S22]: <../../../../../../../MiApp.Services/Service/Radicacion/Tramite/ModalidadDocumentalRadicacionService.cs>
[S23]: <../../../../../../../DocuArchi.Api/Infrastructure/DependencyInjection/ConsultaPreviaRadicadoServiceCollectionExtensions.cs>
[S24]: <../../../../../../tests/TramiteDiasVencimiento.Tests/ConsultaPreviaRadicadoServiceTests.cs>
[S25]: <../../../../../../../../../React/DocuArchiCore.react/src/modules/radicacion/hooks/useRadicacionFormReset.ts>
[S26]: <../../../../../../../MiApp.DTOs/DTOs/Utilidades/AppResponses.cs>
[S27]: <../../../../../../../DocuArchi.Api/Program.cs>
[S28]: <../../../../../../../MiApp.Services/Service/Radicacion/ConsultaPrevia/Estructura/ConsultaPreviaRadicadoEstructuraService.cs>
[S29]: <../../../../../../../MiApp.Repository/Repositorio/Radicador/Tramite/RegistroPlantillaBuilder.cs>
[S30]: <../../../../../../../MiApp.Services/Service/Radicacion/Tramite/CamposRadicacionRequestMap.cs>
[S31]: <../../../../../../../../../React/DocuArchiCore.react/src/modules/radicacion/consulta/adapters/RadicacionFormCopyAdapter.ts>
[S32]: <../../../../../../../../../React/DocuArchiCore.react/src/modules/radicacion/consulta/hooks/useCopiarDatosRadicado.ts>
[S33]: <../../../../../../Tools/e2e-agent/test/consultaPreviaRadicadoCopiarDatos.live.e2e.test.js>
[S34]: <../../../../../../../../../React/DocuArchiCore.react/src/app/Components/UI/AppInputTags/AppInputTags.tsx>
[S35]: <../../../../../../../../../React/DocuArchiCore.react/src/modules/radicacion/consulta/hooks/useConsultaPreviaRadicado.ts>
[A01]: <../../../../../Radicacion/Tramite/Core/SCRUM-485-correccion-propietario-inicial-workflow/32-Implementacion-Y-E2E-Radicacion-Relacionada.md>
[A02]: <../../ContextoDocumentalWorkbench/README.md>
[A03]: <../../../../../Radicacion/ConsultaPrevia/Core/SCRUM-391-correcion-consulta-previa/README.md>
[N01]: <../../../../../../AGENTS.md>
[N02]: <../../../../Core/REGLA-DIAGNOSTICO-ERRORES-API.md>
[N03]: <../../../../Core/REGLA-LEGIBILIDAD-METODOS.md>
[N04]: <../../../../Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md>
